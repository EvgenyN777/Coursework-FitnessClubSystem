using System.Text.Json.Serialization;

namespace FitnessClubSystem.Models;

public class Visit
{
    public int Id { get; private set; }
    public int ClientId { get; private set; }
    public int MembershipId { get; private set; }
    public DateTime VisitDate { get; private set; }

    [JsonConstructor]
    public Visit(int id, int clientId, int membershipId, DateTime visitDate)
    {
        if (id <= 0 || clientId <= 0 || membershipId <= 0)
            throw new ArgumentException("Идентификаторы посещения должны быть положительными числами.");

        Id = id;
        ClientId = clientId;
        MembershipId = membershipId;
        VisitDate = visitDate;
    }

    public Visit(int id, int clientId, int membershipId)
        : this(id, clientId, membershipId, DateTime.Now)
    {
    }
}
