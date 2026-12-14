using FitnessClubSystem.Models;
using FitnessClubSystem.Storage;

namespace FitnessClubSystem.Services;

public class FitnessClubService
{
    private readonly DataStorage _storage;
    private readonly ClubData _data;

    public FitnessClubService(DataStorage storage)
    {
        _storage = storage ?? throw new ArgumentNullException(nameof(storage));
        _data = _storage.Load();
        SeedDefaultData();
    }

    public Client RegisterClient(string fullName, string phone)
    {
        string normalizedPhone = phone?.Trim() ?? string.Empty;
        string targetDigits = NormalizePhoneDigits(normalizedPhone);

        bool phoneExists = _data.Clients.Any(c =>
            NormalizePhoneDigits(c.Phone) == targetDigits);

        if (phoneExists)
            throw new InvalidOperationException("Клиент с таким номером телефона уже зарегистрирован.");

        int nextId = _data.Clients.Count > 0 ? _data.Clients.Max(c => c.Id) + 1 : 1;
        var client = new Client(nextId, fullName, normalizedPhone);

        _data.Clients.Add(client);
        _storage.Save(_data);

        return client;
    }

    public IReadOnlyList<Client> GetAllClients()
    {
        return _data.Clients.AsReadOnly();
    }

    public Client? GetClientById(int clientId)
    {
        return _data.Clients.FirstOrDefault(c => c.Id == clientId);
    }

    public MembershipType CreateMembershipType(string name, int durationDays, int? visitsLimit, decimal price)
    {
        string normalizedName = name?.Trim() ?? string.Empty;
        bool nameExists = _data.MembershipTypes.Any(t =>
            string.Equals(t.Name, normalizedName, StringComparison.OrdinalIgnoreCase));

        if (nameExists)
            throw new InvalidOperationException("Тип абонемента с таким названием уже существует.");

        int nextId = _data.MembershipTypes.Count > 0 ? _data.MembershipTypes.Max(t => t.Id) + 1 : 1;
        var membershipType = new MembershipType(nextId, normalizedName, durationDays, visitsLimit, price);

        _data.MembershipTypes.Add(membershipType);
        _storage.Save(_data);

        return membershipType;
    }

    public IReadOnlyList<MembershipType> GetAllMembershipTypes()
    {
        return _data.MembershipTypes.AsReadOnly();
    }

    public MembershipType? GetMembershipTypeById(int typeId)
    {
        return _data.MembershipTypes.FirstOrDefault(t => t.Id == typeId);
    }

    public Membership IssueMembership(int clientId, int membershipTypeId, DateTime? startDate = null)
    {
        Client client = GetClientById(clientId)
            ?? throw new InvalidOperationException($"Клиент с ID {clientId} не найден.");

        MembershipType type = GetMembershipTypeById(membershipTypeId)
            ?? throw new InvalidOperationException($"Тип абонемента с ID {membershipTypeId} не найден.");

        DateTime actualStart = (startDate ?? DateTime.Today).Date;
        DateTime endDate = actualStart.AddDays(type.DurationDays);
        int nextId = _data.Memberships.Count > 0 ? _data.Memberships.Max(m => m.Id) + 1 : 1;

        var membership = new Membership(
            nextId,
            client.Id,
            type.Id,
            actualStart,
            endDate,
            type.VisitsLimit
        );

        _data.Memberships.Add(membership);
        _storage.Save(_data);

        return membership;
    }

    public IReadOnlyList<Membership> GetAllMemberships()
    {
        return _data.Memberships.AsReadOnly();
    }

    public IReadOnlyList<Membership> GetMembershipsByClient(int clientId)
    {
        return _data.Memberships
            .Where(m => m.ClientId == clientId)
            .ToList()
            .AsReadOnly();
    }

    public Membership? GetMembershipById(int membershipId)
    {
        return _data.Memberships.FirstOrDefault(m => m.Id == membershipId);
    }

    public Membership RenewMembership(int membershipId, int membershipTypeId)
    {
        Membership membership = GetMembershipById(membershipId)
            ?? throw new InvalidOperationException($"Абонемент с ID {membershipId} не найден.");

        MembershipType type = GetMembershipTypeById(membershipTypeId)
            ?? throw new InvalidOperationException($"Тип абонемента с ID {membershipTypeId} не найден.");

        membership.Extend(type.Id, type.DurationDays, type.VisitsLimit);
        _storage.Save(_data);

        return membership;
    }

    public Membership? GetClientActiveMembership(int clientId)
    {
        DateTime now = DateTime.Now;
        return _data.Memberships
            .Where(m => m.ClientId == clientId && m.IsActive(now))
            .OrderByDescending(m => m.EndDate)
            .FirstOrDefault();
    }

    public IReadOnlyList<Membership> GetActiveMemberships()
    {
        DateTime now = DateTime.Now;
        return _data.Memberships
            .Where(m => m.IsActive(now))
            .ToList()
            .AsReadOnly();
    }

    public IReadOnlyList<Membership> GetExpiredMemberships()
    {
        DateTime now = DateTime.Now;
        return _data.Memberships
            .Where(m => !m.IsActive(now))
            .ToList()
            .AsReadOnly();
    }

    public Visit RegisterVisit(int clientId)
    {
        Client client = GetClientById(clientId)
            ?? throw new InvalidOperationException($"Клиент с ID {clientId} не найден.");

        Membership activeMembership = GetClientActiveMembership(client.Id)
            ?? throw new InvalidOperationException("У клиента нет действующего абонемента для посещения.");

        activeMembership.UseVisit();

        int nextId = _data.Visits.Count > 0 ? _data.Visits.Max(v => v.Id) + 1 : 1;
        var visit = new Visit(nextId, client.Id, activeMembership.Id);

        _data.Visits.Add(visit);
        _storage.Save(_data);

        return visit;
    }

    public IReadOnlyList<Visit> GetAllVisits()
    {
        return _data.Visits
            .OrderByDescending(v => v.VisitDate)
            .ToList()
            .AsReadOnly();
    }

    public IReadOnlyList<Visit> GetVisitsByClient(int clientId)
    {
        if (GetClientById(clientId) is null)
            throw new InvalidOperationException($"Клиент с ID {clientId} не найден.");

        return _data.Visits
            .Where(v => v.ClientId == clientId)
            .OrderByDescending(v => v.VisitDate)
            .ToList()
            .AsReadOnly();
    }

    public IReadOnlyList<Client> SearchClients(string query)
    {
        if (string.IsNullOrWhiteSpace(query))
            return GetAllClients();

        string normalizedQuery = query.Trim();
        return _data.Clients
            .Where(c => c.FullName.Contains(normalizedQuery, StringComparison.OrdinalIgnoreCase)
                     || c.Phone.Contains(normalizedQuery, StringComparison.OrdinalIgnoreCase))
            .ToList()
            .AsReadOnly();
    }

    public IReadOnlyList<Membership> FilterMembershipsByType(int membershipTypeId)
    {
        return _data.Memberships
            .Where(m => m.MembershipTypeId == membershipTypeId)
            .ToList()
            .AsReadOnly();
    }

    public IReadOnlyList<Client> GetClientsSortedByName()
    {
        return _data.Clients
            .OrderBy(c => c.FullName)
            .ToList()
            .AsReadOnly();
    }

    public IReadOnlyList<Client> GetClientsSortedByVisitsCount()
    {
        return _data.Clients
            .OrderByDescending(c => _data.Visits.Count(v => v.ClientId == c.Id))
            .ThenBy(c => c.FullName)
            .ToList()
            .AsReadOnly();
    }

    public IReadOnlyList<Membership> GetMembershipsSortedByEndDate()
    {
        return _data.Memberships
            .OrderBy(m => m.EndDate)
            .ToList()
            .AsReadOnly();
    }

    public Report BuildClientActivityReport(int clientId)
    {
        Client client = GetClientById(clientId)
            ?? throw new InvalidOperationException($"Клиент с ID {clientId} не найден.");

        var clientMemberships = GetMembershipsByClient(clientId);
        var clientVisits = GetVisitsByClient(clientId);

        return new ClientActivityReport(client, clientMemberships, clientVisits, _data.MembershipTypes);
    }

    public Report BuildClubSummaryReport()
    {
        return new ClubSummaryReport(_data.Clients, _data.MembershipTypes, _data.Memberships, _data.Visits);
    }

    private void SeedDefaultData()
    {
        if (_data.Clients.Count > 0 || _data.MembershipTypes.Count > 0)
            return;

        var singleVisit = CreateMembershipType("Разовый визит", 1, 1, 500m);
        var standard12 = CreateMembershipType("Стандарт (12 занятий)", 30, 12, 3200m);
        var unlimited30 = CreateMembershipType("Безлимит на 30 дней", 30, null, 4500m);

        var client1 = new Client(1, "Соколов Алексей Дмитриевич", "+7-918-111-22-33", DateTime.Now.AddDays(-15));
        var client2 = new Client(2, "Морозова Елена Сергеевна", "+7-918-444-55-66", DateTime.Now.AddDays(-20));
        var client3 = new Client(3, "Волков Максим Андреевич", "+7-918-777-88-99", DateTime.Now.AddDays(-10));
        _data.Clients.AddRange(new[] { client1, client2, client3 });
        _storage.Save(_data);

        IssueMembership(client1.Id, standard12.Id, DateTime.Today.AddDays(-5));
        IssueMembership(client2.Id, unlimited30.Id, DateTime.Today.AddDays(-10));
        IssueMembership(client3.Id, singleVisit.Id, DateTime.Today.AddDays(-3));

        RegisterVisit(client1.Id);
        RegisterVisit(client2.Id);
    }

    private static string NormalizePhoneDigits(string phone)
    {
        string digits = new string(phone.Where(char.IsDigit).ToArray());
        if (digits.Length == 11 && digits.StartsWith('8'))
            return "7" + digits[1..];
        return digits;
    }
}
