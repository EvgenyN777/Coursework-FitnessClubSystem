namespace FitnessClubSystem.Models;

public abstract class Report
{
    public string Title { get; protected set; }
    public DateTime GeneratedAt { get; private set; }

    protected Report(string title)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Заголовок отчёта не может быть пустым.");

        Title = title.Trim();
        GeneratedAt = DateTime.Now;
    }

    public abstract string Generate();
}
