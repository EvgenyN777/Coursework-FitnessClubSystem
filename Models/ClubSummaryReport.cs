using System.Text;

namespace FitnessClubSystem.Models;

public class ClubSummaryReport : Report
{
    private readonly IReadOnlyList<Client> _clients;
    private readonly IReadOnlyList<MembershipType> _types;
    private readonly IReadOnlyList<Membership> _memberships;
    private readonly IReadOnlyList<Visit> _visits;

    public ClubSummaryReport(
        IReadOnlyList<Client> clients,
        IReadOnlyList<MembershipType> types,
        IReadOnlyList<Membership> memberships,
        IReadOnlyList<Visit> visits)
        : base("Общий отчёт по активности фитнес-клуба")
    {
        _clients = clients;
        _types = types;
        _memberships = memberships;
        _visits = visits;
    }

    public override string Generate()
    {
        DateTime now = DateTime.Now;
        int activeCount = _memberships.Count(m => m.IsActive(now));
        int expiredCount = _memberships.Count - activeCount;

        var sb = new StringBuilder();
        sb.AppendLine($"=== {Title} ===");
        sb.AppendLine($"Сформирован: {GeneratedAt:dd.MM.yyyy HH:mm}");
        sb.AppendLine($"Всего зарегистрировано клиентов: {_clients.Count}");
        sb.AppendLine($"Всего оформлено абонементов: {_memberships.Count} (активных: {activeCount}, неактивных: {expiredCount})");
        sb.AppendLine($"Всего зарегистрировано посещений: {_visits.Count}");

        sb.AppendLine("\nТоп клиентов по количеству посещений:");
        var topClients = _clients
            .Select(c => new
            {
                Client = c,
                VisitsCount = _visits.Count(v => v.ClientId == c.Id)
            })
            .OrderByDescending(x => x.VisitsCount)
            .ThenBy(x => x.Client.FullName)
            .Take(5)
            .ToList();

        if (topClients.Count == 0)
        {
            sb.AppendLine("  Клиенты пока отсутствуют.");
        }
        else
        {
            foreach (var item in topClients)
            {
                sb.AppendLine($"  - {item.Client.FullName} ([#{item.Client.Id}]): {item.VisitsCount} посещ.");
            }
        }

        sb.AppendLine("\nПопулярность типов абонементов:");
        if (_types.Count == 0)
        {
            sb.AppendLine("  Типы абонементов не созданы.");
        }
        else
        {
            foreach (var type in _types)
            {
                int soldCount = _memberships.Count(m => m.MembershipTypeId == type.Id);
                sb.AppendLine($"  - {type.Name}: оформлено {soldCount} шт.");
            }
        }

        return sb.ToString();
    }
}
