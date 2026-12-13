using FitnessClubSystem.Models;
using FitnessClubSystem.Services;

namespace FitnessClubSystem.UI;

public class ConsoleMenu
{
    private readonly FitnessClubService _service;

    public ConsoleMenu(FitnessClubService service)
    {
        _service = service ?? throw new ArgumentNullException(nameof(service));
    }

    public void Run()
    {
        bool isRunning = true;

        while (isRunning)
        {
            PrintMainMenu();
            int choice = InputHelper.ReadInt("Выберите действие: ", 0, 11);
            Console.WriteLine();

            try
            {
                switch (choice)
                {
                    case 1:
                        HandleRegisterClient();
                        break;
                    case 2:
                        HandleListClients();
                        break;
                    case 3:
                        HandleCreateMembershipType();
                        break;
                    case 4:
                        HandleListMembershipTypes();
                        break;
                    case 5:
                        HandleIssueMembership();
                        break;
                    case 6:
                        HandleRenewMembership();
                        break;
                    case 7:
                        HandleListMemberships();
                        break;
                    case 8:
                        HandleRegisterVisit();
                        break;
                    case 9:
                        HandleVisitHistory();
                        break;
                    case 10:
                        HandleSearchFilterSort();
                        break;
                    case 11:
                        HandleReports();
                        break;
                    case 0:
                        isRunning = false;
                        InputHelper.PrintSuccess("Работа программы завершена. До свидания!");
                        break;
                }
            }
            catch (Exception ex)
            {
                InputHelper.PrintError(ex.Message);
            }

            if (isRunning)
            {
                Console.WriteLine("\nНажмите Enter, чтобы вернуться в меню...");
                Console.ReadLine();
            }
        }
    }

    private void PrintMainMenu()
    {
        Console.Clear();
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("================================================");
        Console.WriteLine("      СИСТЕМА УПРАВЛЕНИЯ ФИТНЕС-КЛУБОМ");
        Console.WriteLine("================================================");
        Console.ResetColor();
        Console.WriteLine("1.  Зарегистрировать нового клиента");
        Console.WriteLine("2.  Список всех клиентов");
        Console.WriteLine("3.  Создать тип абонемента (тариф)");
        Console.WriteLine("4.  Список типов абонементов");
        Console.WriteLine("5.  Оформить абонемент клиенту");
        Console.WriteLine("6.  Продлить существующий абонемент");
        Console.WriteLine("7.  Список абонементов и учёт сроков");
        Console.WriteLine("8.  Зарегистрировать посещение клуба");
        Console.WriteLine("9.  Просмотр истории посещений");
        Console.WriteLine("10. Поиск, фильтрация и сортировка");
        Console.WriteLine("11. Формирование отчётов по активности");
        Console.WriteLine("0.  Выход");
        Console.WriteLine("------------------------------------------------");
    }

    private void HandleRegisterClient()
    {
        Console.WriteLine("--- Регистрация клиента ---");
        string fullName = InputHelper.ReadNonEmptyString("Введите ФИО клиента: ");
        string phone = InputHelper.ReadNonEmptyString("Введите номер телефона: ");

        Client client = _service.RegisterClient(fullName, phone);
        InputHelper.PrintSuccess($"Клиент успешно зарегистрирован: {client.GetInfo()}");
    }

    private void HandleListClients()
    {
        Console.WriteLine("--- Список клиентов клуба ---");
        var clients = _service.GetAllClients();
        PrintClientsTable(clients);
    }

    private void HandleCreateMembershipType()
    {
        Console.WriteLine("--- Создание типа абонемента ---");
        string name = InputHelper.ReadNonEmptyString("Название тарифа: ");
        int durationDays = InputHelper.ReadInt("Срок действия (в днях): ", 1, 3650);
        int? visitsLimit = InputHelper.ReadOptionalPositiveInt("Количество посещений (Enter — безлимит): ");
        decimal price = InputHelper.ReadDecimal("Стоимость (руб.): ", 0);

        MembershipType type = _service.CreateMembershipType(name, durationDays, visitsLimit, price);
        InputHelper.PrintSuccess($"Тариф создан: {type.GetInfo()}");
    }

    private void HandleListMembershipTypes()
    {
        Console.WriteLine("--- Доступные типы абонементов ---");
        var types = _service.GetAllMembershipTypes();

        if (types.Count == 0)
        {
            InputHelper.PrintWarning("Типы абонементов ещё не созданы.");
            return;
        }

        foreach (var type in types)
        {
            Console.WriteLine(type.GetInfo());
        }
    }

    private void HandleIssueMembership()
    {
        Console.WriteLine("--- Оформление абонемента клиенту ---");
        var clients = _service.GetAllClients();
        var types = _service.GetAllMembershipTypes();

        if (clients.Count == 0 || types.Count == 0)
        {
            InputHelper.PrintWarning("Сначала необходимо добавить хотя бы одного клиента и один тип абонемента.");
            return;
        }

        PrintClientsTable(clients);
        int clientId = InputHelper.ReadInt("Введите ID клиента: ", 1);

        Console.WriteLine();
        foreach (var type in types)
        {
            Console.WriteLine(type.GetInfo());
        }
        int typeId = InputHelper.ReadInt("Введите ID типа абонемента: ", 1);

        Membership membership = _service.IssueMembership(clientId, typeId);
        InputHelper.PrintSuccess($"Абонемент #{membership.Id} успешно оформлен до {membership.EndDate:dd.MM.yyyy}!");
    }

    private void HandleRenewMembership()
    {
        Console.WriteLine("--- Продление абонемента ---");
        var memberships = _service.GetAllMemberships();
        var types = _service.GetAllMembershipTypes();

        if (memberships.Count == 0 || types.Count == 0)
        {
            InputHelper.PrintWarning("Нет оформленных абонементов или доступных тарифов.");
            return;
        }

        PrintMembershipsTable(memberships);
        int membershipId = InputHelper.ReadInt("Введите ID абонемента для продления: ", 1);

        Console.WriteLine();
        foreach (var type in types)
        {
            Console.WriteLine(type.GetInfo());
        }
        int typeId = InputHelper.ReadInt("Введите ID тарифа для продления: ", 1);

        Membership updated = _service.RenewMembership(membershipId, typeId);
        InputHelper.PrintSuccess($"Абонемент #{updated.Id} продлён до {updated.EndDate:dd.MM.yyyy}!");
    }

    private void HandleListMemberships()
    {
        Console.WriteLine("--- Учёт абонементов и сроков действия ---");
        Console.WriteLine("1. Все абонементы");
        Console.WriteLine("2. Только активные");
        Console.WriteLine("3. Только просроченные / исчерпанные");

        int filter = InputHelper.ReadInt("Выберите режим: ", 1, 3);
        Console.WriteLine();

        IReadOnlyList<Membership> list = filter switch
        {
            2 => _service.GetActiveMemberships(),
            3 => _service.GetExpiredMemberships(),
            _ => _service.GetAllMemberships()
        };

        PrintMembershipsTable(list);
    }

    private void HandleRegisterVisit()
    {
        Console.WriteLine("--- Регистрация посещения клуба ---");
        var clients = _service.GetAllClients();

        if (clients.Count == 0)
        {
            InputHelper.PrintWarning("В базе нет зарегистрированных клиентов.");
            return;
        }

        PrintClientsTable(clients);
        int clientId = InputHelper.ReadInt("Введите ID клиента: ", 1);

        Visit visit = _service.RegisterVisit(clientId);
        Membership? membership = _service.GetMembershipById(visit.MembershipId);
        string leftText = membership?.RemainingVisits.HasValue == true
            ? $"Осталось посещений: {membership.RemainingVisits.Value}"
            : "Безлимитный абонемент";

        InputHelper.PrintSuccess($"Посещение #{visit.Id} зафиксировано ({visit.VisitDate:dd.MM.yyyy HH:mm}). {leftText}.");
    }

    private void HandleVisitHistory()
    {
        Console.WriteLine("--- История посещений ---");
        Console.WriteLine("1. Общая история по всему клубу");
        Console.WriteLine("2. История посещений конкретного клиента");

        int mode = InputHelper.ReadInt("Выберите вариант: ", 1, 2);
        Console.WriteLine();

        IReadOnlyList<Visit> visits;
        if (mode == 2)
        {
            PrintClientsTable(_service.GetAllClients());
            int clientId = InputHelper.ReadInt("Введите ID клиента: ", 1);
            visits = _service.GetVisitsByClient(clientId);
        }
        else
        {
            visits = _service.GetAllVisits();
        }

        if (visits.Count == 0)
        {
            InputHelper.PrintWarning("Записи о посещениях отсутствуют.");
            return;
        }

        foreach (var visit in visits)
        {
            string clientName = _service.GetClientById(visit.ClientId)?.FullName ?? $"Клиент #{visit.ClientId}";
            Console.WriteLine($"[Визит #{visit.Id}] {visit.VisitDate:dd.MM.yyyy HH:mm} | {clientName} | Абонемент #{visit.MembershipId}");
        }
    }

    private void HandleSearchFilterSort()
    {
        Console.WriteLine("--- Поиск, фильтрация и сортировка ---");
        Console.WriteLine("1. Поиск клиента по ФИО или телефону");
        Console.WriteLine("2. Фильтр абонементов по типу (тарифу)");
        Console.WriteLine("3. Сортировка клиентов по ФИО (А-Я)");
        Console.WriteLine("4. Сортировка клиентов по количеству посещений");
        Console.WriteLine("5. Сортировка абонементов по дате окончания");
        int option = InputHelper.ReadInt("Выберите действие: ", 1, 5);
        Console.WriteLine();
        switch (option)
        {
            case 1:
                string query = InputHelper.ReadNonEmptyString("Введите часть имени или номера телефона: ");
                PrintClientsTable(_service.SearchClients(query));
                break;
            case 2:
                HandleListMembershipTypes();
                int typeId = InputHelper.ReadInt("Введите ID типа абонемента: ", 1);
                PrintMembershipsTable(_service.FilterMembershipsByType(typeId));
                break;
            case 3:
                PrintClientsTable(_service.GetClientsSortedByName());
                break;
            case 4:
                var sortedByVisits = _service.GetClientsSortedByVisitsCount();
                foreach (var c in sortedByVisits)
                {
                    int visitsCount = _service.GetVisitsByClient(c.Id).Count;
                    Console.WriteLine($"{c.GetInfo()} | Посещений: {visitsCount}");
                }
                break;
            case 5:
                PrintMembershipsTable(_service.GetMembershipsSortedByEndDate());
                break;
        }
    }
    
    private void HandleReports()
    {
        Console.WriteLine("--- Формирование отчётов ---");
        Console.WriteLine("1. Отчёт по активности конкретного клиента");
        Console.WriteLine("2. Общий отчёт по активности фитнес-клуба");
        int option = InputHelper.ReadInt("Выберите отчёт: ", 1, 2);
        Console.WriteLine();
        Report report;
        if (option == 1)
        {
            var clients = _service.GetAllClients();
            if (clients.Count == 0)
            {
                InputHelper.PrintWarning("Клиенты отсутствуют.");
                return;
            }
            PrintClientsTable(clients);
            int clientId = InputHelper.ReadInt("Введите ID клиента: ", 1);
            report = _service.BuildClientActivityReport(clientId);
        }
        else
        {
            report = _service.BuildClubSummaryReport();
        }
        Console.WriteLine();
        Console.WriteLine(report.Generate());
    }
    
    private void PrintClientsTable(IReadOnlyList<Client> clients)
    {
        if (clients.Count == 0)
        {
            InputHelper.PrintWarning("Список клиентов пуст.");
            return;
        }
        foreach (var client in clients)
        {
            Console.WriteLine(client.GetInfo());
        }
    }
    
    private void PrintMembershipsTable(IReadOnlyList<Membership> memberships)
    {
        if (memberships.Count == 0)
        {
            InputHelper.PrintWarning("Абонементы не найдены.");
            return;
        }
        DateTime now = DateTime.Now;
        foreach (var m in memberships)
        {
            string clientName = _service.GetClientById(m.ClientId)?.FullName ?? $"ID {m.ClientId}";
            string typeName = _service.GetMembershipTypeById(m.MembershipTypeId)?.Name ?? $"Тариф #{m.MembershipTypeId}";
            string visitsLeft = m.RemainingVisits.HasValue ? $"{m.RemainingVisits.Value} посещ." : "Безлимит";
            string status = m.GetStatusText(now);
            Console.WriteLine($"[#{m.Id}] {clientName} | {typeName} | {m.StartDate:dd.MM.yyyy} - {m.EndDate:dd.MM.yyyy} | Остаток: {visitsLeft} | {status}");
        }
    }
}