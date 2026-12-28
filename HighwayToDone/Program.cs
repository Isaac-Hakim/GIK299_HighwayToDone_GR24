using System;

TodoManager todoManager = new TodoManager();

bool running = true;

while (running)
{
    Console.WriteLine("\n--- Highway To Done ---");
    Console.WriteLine("1. Hantera uppgifter");
    Console.WriteLine("2. Hantera spelningar");
    Console.WriteLine("3. Avsluta");
    Console.Write("Välj ett alternativ: ");

    string choice = Console.ReadLine() ?? "";

    switch (choice)
    {
        case "1":
            TodoMenu(todoManager);
            break;

        case "2":
            GigMenu();
            break;

        case "3":
            running = false;
            Console.WriteLine("Programmet avslutas.");
            break;

        default:
            Console.WriteLine("Ogiltigt val.");
            break;
    }
}

static void TodoMenu(TodoManager todoManager)
{
    bool running = true;

    while (running)
    {
        Console.WriteLine("\n--- Uppgifter ---");
        Console.WriteLine("1. Lägg till uppgift");
        Console.WriteLine("2. Visa aktiva uppgifter");
        Console.WriteLine("3. Ändra uppgift");
        Console.WriteLine("4. Ta bort uppgift");
        Console.WriteLine("5. Markera uppgift som klar");
        Console.WriteLine("6. Sök uppgift");
        Console.WriteLine("7. Sortera efter prioritet");
        Console.WriteLine("8. Sortera efter deadline");
        Console.WriteLine("9. Filtrera efter kategori");
        Console.WriteLine("10. Visa slutförda uppgifter");
        Console.WriteLine("11. Visa kommande deadlines");
        Console.WriteLine("12. Visa uppgifter för en spelning");
        Console.WriteLine("0. Tillbaka");
        Console.Write("Välj ett alternativ: ");

        string choice = Console.ReadLine() ?? "";

        switch (choice)
        {
            case "1":
                AddTask(todoManager);
                break;

            case "2":
                todoManager.ShowTasks();
                break;

            case "3":
                EditTask(todoManager);
                break;

            case "4":
                todoManager.RemoveTask(ReadId());
                break;

            case "5":
                todoManager.CompleteTask(ReadId());
                break;

            case "6":
                string search = ReadText("Ange sökord: ");
                todoManager.SearchTasks(search);
                break;

            case "7":
                todoManager.SortByPriority();
                break;

            case "8":
                todoManager.SortByDeadline();
                break;

            case "9":
                string category = ReadText("Ange kategori: ");
                todoManager.FilterByCategory(category);
                break;

            case "10":
                todoManager.ShowCompletedTasks();
                break;

            case "11":
                todoManager.ShowUpcomingDeadlines();
                break;

            case "12":
                Console.WriteLine("Ange spelningens ID.");
                todoManager.ShowTasksByGig(ReadId());
                break;

            case "0":
                running = false;
                break;

            default:
                Console.WriteLine("Ogiltigt val.");
                break;
        }
    }
}

static void AddTask(TodoManager todoManager)
{
    string title = ReadText("Titel: ");
    string category = ReadText("Kategori: ");

    Console.Write("Beskrivning (valfri): ");
    string? description = Console.ReadLine();

    DateTime? deadline = ReadDeadline();
    int priority = ReadPriority();
    int? gigId = ReadGigId();

    todoManager.AddTask(title, category,
        description, deadline, priority, gigId);

    Console.WriteLine("Uppgiften har lagts till.");
}

static void EditTask(TodoManager todoManager)
{
    int id = ReadId();

    string title = ReadText("Ny titel: ");
    string category = ReadText("Ny kategori: ");

    Console.Write("Ny beskrivning (valfri): ");
    string? description = Console.ReadLine();

    DateTime? deadline = ReadDeadline();
    int priority = ReadPriority();
    int? gigId = ReadGigId();

    todoManager.EditTask(id, title, category,
        description, deadline, priority, gigId);
}

static string ReadText(string message)
{
    while (true)
    {
        Console.Write(message);
        string text = Console.ReadLine() ?? "";

        if (string.IsNullOrWhiteSpace(text) == false)
        {
            return text;
        }

        Console.WriteLine("Fältet får inte vara tomt.");
    }
}

static int ReadId()
{
    while (true)
    {
        Console.Write("Ange ID: ");

        if (int.TryParse(Console.ReadLine(), out int id)
            && id > 0)
        {
            return id;
        }

        Console.WriteLine("Ange ett giltigt ID.");
    }
}

static int ReadPriority()
{
    while (true)
    {
        Console.Write("Prioritet (1 hög, 2 medel, 3 låg): ");

        if (int.TryParse(Console.ReadLine(), out int priority)
            && priority >= 1 && priority <= 3)
        {
            return priority;
        }

        Console.WriteLine("Prioriteten måste vara 1, 2 eller 3.");
    }
}

static DateTime? ReadDeadline()
{
    while (true)
    {
        Console.Write("Deadline (yyyy-MM-dd eller Enter): ");
        string input = Console.ReadLine() ?? "";

        if (string.IsNullOrWhiteSpace(input))
        {
            return null;
        }

        if (DateTime.TryParse(input, out DateTime deadline))
        {
            return deadline;
        }

        Console.WriteLine("Ogiltigt datum. Försök igen.");
    }
}

static int? ReadGigId()
{
    while (true)
    {
        Console.Write("Spelnings-ID (valfritt, Enter för att hoppa över): ");
        string input = Console.ReadLine() ?? "";

        if (string.IsNullOrWhiteSpace(input))
        {
            return null;
        }

        if (int.TryParse(input, out int gigId) && gigId > 0)
        {
            return gigId;
        }

        Console.WriteLine("Ogiltigt spelnings-ID.");
    }
}

static void GigMenu()
{
    bool running = true;

    while (running)
    {
        Console.WriteLine("\n--- Spelningar ---");
        Console.WriteLine("1. Lägg till spelning");
        Console.WriteLine("2. Visa spelningar");
        Console.WriteLine("3. Ändra spelning");
        Console.WriteLine("4. Ta bort spelning");
        Console.WriteLine("0. Tillbaka");
        Console.Write("Välj ett alternativ: ");

        string choice = Console.ReadLine() ?? "";

        switch (choice)
        {
            case "1":
            case "2":
            case "3":
            case "4":
                Console.WriteLine("Funktionen är ännu inte färdig.");
                break;

            case "0":
                running = false;
                break;

            default:
                Console.WriteLine("Ogiltigt val.");
                break;
        }
    }
}