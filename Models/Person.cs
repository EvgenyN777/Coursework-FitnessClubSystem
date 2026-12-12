namespace FitnessClubSystem.Models;

public abstract class Person
{
    public int Id { get; protected set; }
    public string FullName { get; private set; }
    public string Phone { get; private set; }

    protected Person(int id, string fullName, string phone)
    {
        if (id <= 0)
            throw new ArgumentException("ID должен быть положительным числом.");
        if (string.IsNullOrWhiteSpace(fullName))
            throw new ArgumentException("ФИО не может быть пустым.");
        if (string.IsNullOrWhiteSpace(phone))
            throw new ArgumentException("Телефон не может быть пустым.");

        Id = id;
        FullName = fullName.Trim();
        Phone = phone.Trim();
    }

    public void UpdateContactInfo(string fullName, string phone)
    {
        if (string.IsNullOrWhiteSpace(fullName))
            throw new ArgumentException("ФИО не может быть пустым.");
        if (string.IsNullOrWhiteSpace(phone))
            throw new ArgumentException("Телефон не может быть пустым.");

        FullName = fullName.Trim();
        Phone = phone.Trim();
    }

    public abstract string GetInfo();
}
