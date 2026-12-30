namespace HighwayToDone.Models;

public class Gig
{
    public int Id { get; set; }
    public string Band { get; set; }
    public DateTime Date { get; set; }
    public string Venue { get; set; }
    public string City { get; set; }
    public decimal Price { get; set; }

    public Gig(int id, string band, DateTime date,
        string venue, string city, decimal price)
    {
        Id = id;
        Band = band;
        Date = date;
        Venue = venue;
        City = city;
        Price = price;
    }

    public void ShowInfo()
    {
        Console.WriteLine("ID: " + Id);
        Console.WriteLine("Band: " + Band);
        Console.WriteLine("Datum: " + Date.ToString("yyyy-MM-dd HH:mm"));
        Console.WriteLine("Spelställe: " + Venue);
        Console.WriteLine("Stad: " + City);
        Console.WriteLine("Pris: " + Price + " kr");
    }
}
