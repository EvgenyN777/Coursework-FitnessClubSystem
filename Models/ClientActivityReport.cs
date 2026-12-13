using System.Text;

namespace FitnessClubSystem.Models;

public class ClientActivityReport : Report
{
    private readonly Client _client;
    private readonly IReadOnlyList<Membership> _memberships;
    private readonly IReadOnlyList<Visit> _visits;
    private readonly IReadOnlyList<MembershipType> _types;

    public ClientActivityReport(
        Client client,
        IReadOnlyList<Membership> memberships,
        IReadOnlyList<Visit> visits,
        IReadOnlyList<MembershipType> types)
        : base($"Отчёт по активности клиента: {client.FullName}")
    {
        _client = client;
        _memberships = memberships;
        _visits = visits;
        _types = types;
    }

    public override string Generate()
    {
        var sb = new StringBuilder();
        sb.AppendLine($"=== {Title} ===");
        sb.AppendLine($"Сформирован: {GeneratedAt:dd.MM.yyyy HH:mm}");
        sb.AppendLine($"Клиент: {_client.GetInfo()}");
        sb.AppendLine($"Всего оформлено абонементов: {_memberships.Count}");
        sb.AppendLine($"Всего посещений клуба: {_visits.Count}");

        if (_visits.Count > 0)
        {
            DateTime lastVisit = _visits.Max(v => v.VisitDate);
            sb.AppendLine($"Последнее посещение: {lastVisit:dd.MM.yyyy HH:mm}");
        }

        sb.AppendLine("\nАбонементы клиента:");
        if (_memberships.Count == 0)
        {
            sb.AppendLine("  Абонементы не оформлялись.");
        }
        else
        {
            foreach (var m in _memberships)
            {
                string typeName = _types.FirstOrDefault(t => t.Id == m.MembershipTypeId)?.Name ?? "Неизвестный тариф";
                string visitsLeft = m.RemainingVisits.HasValue ? $"{m.RemainingVisits.Value} посещ." : "Безлимит";
                string status = m.GetStatusText(DateTime.Now);
                sb.AppendLine($"  - [#{m.Id}] {typeName} | {m.StartDate:dd.MM.yyyy} - {m.EndDate:dd.MM.yyyy} | Остаток: {visitsLeft} | Статус: {status}");
            }
        }

        sb.AppendLine("\nИстория посещений:");
        if (_visits.Count == 0)
        {
            sb.AppendLine("  Посещений пока не было.");
        }
        else
        {
            foreach (var v in _visits.OrderByDescending(x => x.VisitDate))
            {
                sb.AppendLine($"  - Визит #{v.Id} от {v.VisitDate:dd.MM.yyyy HH:mm} (по абонементу #{v.MembershipId})");
            }
        }

        return sb.ToString();
    }
}
