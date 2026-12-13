using System.Text.Json.Serialization;

namespace FitnessClubSystem.Models;

public class MembershipType
{
    public int Id { get; private set; }
    public string Name { get; private set; }
    public int DurationDays { get; private set; }
    public int? VisitsLimit { get; private set; }
    public decimal Price { get; private set; }

    [JsonConstructor]
    public MembershipType(int id, string name, int durationDays, int? visitsLimit, decimal price)
    {
        if (id <= 0)
            throw new ArgumentException("ID типа абонемента должен быть положительным.");
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Название тарифа не может быть пустым.");
        if (durationDays <= 0)
            throw new ArgumentException("Срок действия должен быть больше 0 дней.");
        if (visitsLimit.HasValue && visitsLimit.Value <= 0)
            throw new ArgumentException("Количество посещений должно быть больше 0.");
        if (price < 0)
            throw new ArgumentException("Цена не может быть отрицательной.");

        Id = id;
        Name = name.Trim();
        DurationDays = durationDays;
        VisitsLimit = visitsLimit;
        Price = price;
    }

    public string GetInfo()
    {
        string visitsText = VisitsLimit.HasValue ? $"{VisitsLimit.Value} посещ." : "Безлимит";
        return $"[#{Id}] {Name} | Срок: {DurationDays} дн. | {visitsText} | Цена: {Price:F2} руб.";
    }
}
