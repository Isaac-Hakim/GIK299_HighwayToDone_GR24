// Verified CRUD and conflict checks.
using HighwayToDone.Models;

public class GigManager
{
    private List<Gig> gigs = new List<Gig>();
    private int nextId = 1;

    public void AddGig(string band, DateTime date,
        string venue, string city, decimal price)
    {
        ShowConflicts(date, 0);

        Gig gig = new Gig(nextId, band, date, venue, city, price);

        gigs.Add(gig);
        nextId++;

        Console.WriteLine("Spelningen har lagts till. ID: " + gig.Id);
    }

    public void ShowGigs()
    {
        if (gigs.Count == 0)
        {
            Console.WriteLine("Inga spelningar finns.");
            return;
        }

        foreach (Gig gig in gigs)
        {
            gig.ShowInfo();
            Console.WriteLine("----------------");
        }
    }

    public Gig? FindGig(int id)
    {
        foreach (Gig gig in gigs)
        {
            if (gig.Id == id)
            {
                return gig;
            }
        }

        return null;
    }

    public void EditGig(int id, string band, DateTime date,
        string venue, string city, decimal price)
    {
        Gig? gig = FindGig(id);

        if (gig == null)
        {
            Console.WriteLine("Spelningen hittades inte.");
            return;
        }

        ShowConflicts(date, id);

        gig.Band = band;
        gig.Date = date;
        gig.Venue = venue;
        gig.City = city;
        gig.Price = price;

        Console.WriteLine("Spelningen har ändrats.");
    }

    public void RemoveGig(int id, List<TodoItem> tasks)
    {
        Gig? gig = FindGig(id);

        if (gig == null)
        {
            Console.WriteLine("Spelningen hittades inte.");
            return;
        }

        foreach (TodoItem task in tasks)
        {
            if (task.GigId == id)
            {
                Console.WriteLine("Spelningen har kopplade uppgifter.");
                Console.WriteLine(
                    "Ändra uppgifterna och lämna spelnings-ID tomt först.");
                return;
            }
        }

        gigs.Remove(gig);

        Console.WriteLine("Spelningen har tagits bort.");
    }

    public void ShowConflicts(DateTime date, int ignoreId)
    {
        foreach (Gig gig in gigs)
        {
            if (gig.Id != ignoreId && gig.Date.Date == date.Date)
            {
                Console.WriteLine(
                    "Möjlig krock samma dag med " + gig.Band
                    + " (ID " + gig.Id + ") kl. "
                    + gig.Date.ToString("HH:mm") + ".");
            }
        }
    }

    public List<Gig> GetGigs()
    {
        return new List<Gig>(gigs);
    }

    public void LoadGigs(List<Gig>? savedGigs)
    {
        gigs = savedGigs != null ? new List<Gig>(savedGigs) : new List<Gig>();
        nextId = 1;

        foreach (Gig gig in gigs)
        {
            if (gig.Id >= nextId)
            {
                nextId = gig.Id + 1;
            }
        }
    }
}
