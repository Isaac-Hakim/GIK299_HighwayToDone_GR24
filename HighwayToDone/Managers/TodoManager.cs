public class TodoManager
{
    private List<TodoItem> tasks = new List<TodoItem>();
    private int nextId = 1;

    public void AddTask(string title, string category,
        string? description, DateTime? deadline,
        int priority, int? gigId)
    {
        if (description == null)
        {
            description = "";
        }

        TodoItem task = new TodoItem(nextId, title,
            category, description, deadline, priority, gigId);

        tasks.Add(task);
        nextId++;
    }

    public void ShowTasks()
    {
        bool found = false;

        foreach (TodoItem task in tasks)
        {
            if (task.IsCompleted == false)
            {
                task.ShowInfo();
                Console.WriteLine("----------------");
                found = true;
            }
        }

        if (found == false)
        {
            Console.WriteLine("Inga aktiva uppgifter.");
        }
    }

    public void EditTask(int id, string title,
        string category, string? description,
        DateTime? deadline, int priority, int? gigId)
    {
        if (description == null)
        {
            description = "";
        }

        foreach (TodoItem task in tasks)
        {
            if (task.Id == id)
            {
                task.Title = title;
                task.Category = category;
                task.Description = description;
                task.Deadline = deadline;
                task.Priority = priority;
                task.GigId = gigId;

                Console.WriteLine("Uppgiften har ändrats.");
                return;
            }
        }

        Console.WriteLine("Uppgiften hittades inte.");
    }

    public void RemoveTask(int id)
    {
        for (int i = 0; i < tasks.Count; i++)
        {
            if (tasks[i].Id == id)
            {
                tasks.RemoveAt(i);
                Console.WriteLine("Uppgiften har tagits bort.");
                return;
            }
        }

        Console.WriteLine("Uppgiften hittades inte.");
    }

    public void CompleteTask(int id)
    {
        foreach (TodoItem task in tasks)
        {
            if (task.Id == id)
            {
                task.IsCompleted = true;
                Console.WriteLine("Uppgiften är klar.");
                return;
            }
        }

        Console.WriteLine("Uppgiften hittades inte.");
    }

    public void ShowCompletedTasks()
    {
        bool found = false;

        foreach (TodoItem task in tasks)
        {
            if (task.IsCompleted == true)
            {
                task.ShowInfo();
                Console.WriteLine("----------------");
                found = true;
            }
        }

        if (found == false)
        {
            Console.WriteLine("Inga slutförda uppgifter.");
        }
    }

    public void SortByPriority()
    {
        for (int i = 0; i < tasks.Count - 1; i++)
        {
            for (int j = i + 1; j < tasks.Count; j++)
            {
                if (tasks[i].Priority > tasks[j].Priority)
                {
                    TodoItem temp = tasks[i];
                    tasks[i] = tasks[j];
                    tasks[j] = temp;
                }
            }
        }

        ShowTasks();
    }

    public void SortByDeadline()
    {
        for (int i = 0; i < tasks.Count - 1; i++)
        {
            for (int j = i + 1; j < tasks.Count; j++)
            {
                DateTime? firstDeadline = tasks[i].Deadline;
                DateTime? secondDeadline = tasks[j].Deadline;

                DateTime first = DateTime.MaxValue;
                DateTime second = DateTime.MaxValue;

                if (firstDeadline.HasValue)
                {
                    first = firstDeadline.Value;
                }

                if (secondDeadline.HasValue)
                {
                    second = secondDeadline.Value;
                }

                if (first > second)
                {
                    TodoItem temp = tasks[i];
                    tasks[i] = tasks[j];
                    tasks[j] = temp;
                }
            }
        }

        ShowTasks();
    }

    public void SearchTasks(string search)
    {
        bool found = false;
        search = search.ToLower();

        foreach (TodoItem task in tasks)
        {
            if (task.IsCompleted == false)
            {
                if (task.Title.ToLower().Contains(search) ||
                    (task.Description ?? "").ToLower().Contains(search))
                {
                    task.ShowInfo();
                    Console.WriteLine("----------------");
                    found = true;
                }
            }
        }

        if (found == false)
        {
            Console.WriteLine("Inga uppgifter hittades.");
        }
    }

    public void FilterByCategory(string category)
    {
        bool found = false;

        foreach (TodoItem task in tasks)
        {
            if (task.IsCompleted == false &&
                task.Category.ToLower() == category.ToLower())
            {
                task.ShowInfo();
                Console.WriteLine("----------------");
                found = true;
            }
        }

        if (found == false)
        {
            Console.WriteLine("Inga uppgifter hittades.");
        }
    }

    public void ShowUpcomingDeadlines()
    {
        bool found = false;
        DateTime today = DateTime.Today;
        DateTime nextWeek = today.AddDays(7);

        foreach (TodoItem task in tasks)
        {
            DateTime? deadline = task.Deadline;

            if (task.IsCompleted == false && deadline.HasValue)
            {
                if (deadline.Value.Date >= today &&
                    deadline.Value.Date <= nextWeek)
                {
                    task.ShowInfo();
                    Console.WriteLine("----------------");
                    found = true;
                }
            }
        }

        if (found == false)
        {
            Console.WriteLine("Inga kommande deadlines.");
        }
    }

    public void ShowTasksByGig(int gigId)
    {
        bool found = false;

        foreach (TodoItem task in tasks)
        {
            if (task.GigId == gigId)
            {
                task.ShowInfo();
                Console.WriteLine("----------------");
                found = true;
            }
        }

        if (found == false)
        {
            Console.WriteLine("Inga kopplade uppgifter.");
        }
    }

    public List<TodoItem> GetTasks()
    {
        return new List<TodoItem>(tasks);
    }

    public void LoadTasks(List<TodoItem> savedTasks)
    {
        tasks = new List<TodoItem>(savedTasks);
        nextId = 1;

        foreach (TodoItem task in tasks)
        {
            if (task.Id >= nextId)
            {
                nextId = task.Id + 1;
            }
        }
    }
}