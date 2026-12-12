using System.Text.Json.Serialization;

namespace FitnessClubSystem.Models;

public class Client : Person
{
    public DateTime RegistrationDate { get; private set; }

    [JsonConstructor]
    public Client(int id, string fullName, string phone, DateTime registrationDate)
        : base(id, fullName, phone)
    {
        RegistrationDate = registrationDate;
    }

    public Client(int id, string fullName, string phone)
        : this(id, fullName, phone, DateTime.Now)
    {
    }

    public override string GetInfo()
    {
        return $"[#{Id}] {FullName} | Тел: {Phone} | Регистрация: {RegistrationDate:dd.MM.yyyy}";
    }
}
