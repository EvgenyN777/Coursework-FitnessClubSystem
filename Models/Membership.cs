using System.Text.Json.Serialization;

namespace FitnessClubSystem.Models;

public class Membership
{
    public int Id { get; private set; }
    public int ClientId { get; private set; }
    public int MembershipTypeId { get; private set; }
    public DateTime StartDate { get; private set; }
    public DateTime EndDate { get; private set; }
    public int? RemainingVisits { get; private set; }

    [JsonConstructor]
    public Membership(int id, int clientId, int membershipTypeId, DateTime startDate, DateTime endDate, int? remainingVisits)
    {
        if (id <= 0 || clientId <= 0 || membershipTypeId <= 0)
            throw new ArgumentException("Идентификаторы должны быть положительными числами.");
        if (endDate < startDate)
            throw new ArgumentException("Дата окончания не может быть раньше даты начала.");

        Id = id;
        ClientId = clientId;
        MembershipTypeId = membershipTypeId;
        StartDate = startDate;
        EndDate = endDate;
        RemainingVisits = remainingVisits;
    }

    public bool IsActive(DateTime currentDate)
    {
        bool notExpired = currentDate.Date <= EndDate.Date;
        bool hasVisits = !RemainingVisits.HasValue || RemainingVisits.Value > 0;
        return notExpired && hasVisits;
    }

    public void Extend(int newMembershipTypeId, int extraDays, int? extraVisits)
    {
        if (newMembershipTypeId <= 0)
            throw new ArgumentException("ID тарифа должен быть положительным.");
        if (extraDays <= 0)
            throw new ArgumentException("Количество дней для продления должно быть больше 0.");

        MembershipTypeId = newMembershipTypeId;
        DateTime baseDate = EndDate.Date >= DateTime.Today ? EndDate.Date : DateTime.Today;
        EndDate = baseDate.AddDays(extraDays);

        if (RemainingVisits.HasValue && extraVisits.HasValue)
            RemainingVisits += extraVisits.Value;
        else if (!extraVisits.HasValue)
            RemainingVisits = null;
    }

    public void UseVisit()
    {
        if (!IsActive(DateTime.Now))
            throw new InvalidOperationException("Абонемент неактивен или закончились посещения.");

        if (RemainingVisits.HasValue)
            RemainingVisits--;
    }

    public string GetStatusText(DateTime currentDate)
    {
        if (currentDate.Date > EndDate.Date)
            return "Истёк срок";
        if (RemainingVisits.HasValue && RemainingVisits.Value <= 0)
            return "Закончились визиты";
        return "Активен";
    }
}
