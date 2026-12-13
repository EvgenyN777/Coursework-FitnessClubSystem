using FitnessClubSystem.Models;

namespace FitnessClubSystem.Storage;

public class ClubData
{
    public List<Client> Clients { get; set; } = new();
    public List<MembershipType> MembershipTypes { get; set; } = new();
    public List<Membership> Memberships { get; set; } = new();
    public List<Visit> Visits { get; set; } = new();
}
