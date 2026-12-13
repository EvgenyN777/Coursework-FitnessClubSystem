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
    }

    public Client RegisterClient(string fullName, string phone)
    {
        string normalizedPhone = phone?.Trim() ?? string.Empty;
        bool phoneExists = _data.Clients.Any(c =>
            string.Equals(c.Phone, normalizedPhone, StringComparison.OrdinalIgnoreCase));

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
}
