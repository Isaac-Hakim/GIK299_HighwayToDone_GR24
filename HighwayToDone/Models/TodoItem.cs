public class TodoItem
{
    public int Id { get; set; }
    public string Title { get; set; }
    public string Category { get; set; }
    public string Description { get; set; }
    public DateTime? Deadline { get; set; }
    public int Priority { get; set; }
    public bool IsCompleted { get; set; }
    public int? GigId { get; set; }

    public TodoItem(int id, string title, string category,
        string description, DateTime? deadline,
        int priority, int? gigId)
    {
        Id = id;
        Title = title;
        Category = category;
        Description = description;
        Deadline = deadline;
        Priority = priority;
        GigId = gigId;
        IsCompleted = false;
    }

    public void ShowInfo()
    {
        Console.WriteLine("ID: " + Id);
        Console.WriteLine("Titel: " + Title);
        Console.WriteLine("Kategori: " + Category);
        Console.WriteLine("Beskrivning: " + Description);
        Console.WriteLine("Prioritet: " + Priority);

        if (Deadline.HasValue)
        {
            Console.WriteLine("Deadline: " + Deadline.Value.ToString("yyyy-MM-dd"));
        }
        else
        {
            Console.WriteLine("Ingen deadline");
        }

        if (IsCompleted)
        {
            Console.WriteLine("Status: Klar");
        }
        else
        {
            Console.WriteLine("Status: Inte klar");
        }

        if (GigId.HasValue)
        {
            Console.WriteLine("Spelnings-ID: " + GigId);
        }
    }
}