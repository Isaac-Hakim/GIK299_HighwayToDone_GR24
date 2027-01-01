// Verified serialization and data checks.
using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;
using HighwayToDone.Models;

public class FileManager
{
    private string folder;
    private string savePath;

    public FileManager(string dataFolder)
    {
        folder = dataFolder;
        savePath = Path.Combine(folder, "saved_data.json");
    }

    public bool Load(TodoManager todoManager, GigManager gigManager)
    {
        try
        {
            Directory.CreateDirectory(folder);

            SavedData data;

            if (File.Exists(savePath))
            {
                string json = File.ReadAllText(savePath);

                SavedData? loadedData =
                    JsonSerializer.Deserialize<SavedData>(json);

                if (loadedData == null)
                {
                    throw new InvalidDataException("Sparfilen är tom.");
                }

                data = loadedData;
            }
            else
            {
                // Kalendern läses bara första gången.
                // Annars skulle borttagna spelningar komma tillbaka.
                data = new SavedData();
                data.Gigs = ReadCalendar();
            }

            CheckData(data);

            todoManager.LoadTasks(data.Tasks);
            gigManager.LoadGigs(data.Gigs);

            return true;
        }
        catch (JsonException)
        {
            Console.WriteLine(
                "Sparfilen är felaktig. Den har inte ändrats.");
            return false;
        }
        catch (InvalidDataException error)
        {
            Console.WriteLine("Fel i data: " + error.Message);
            return false;
        }
        catch (IOException error)
        {
            Console.WriteLine("Kunde inte läsa data: " + error.Message);
            return false;
        }
        catch (UnauthorizedAccessException)
        {
            Console.WriteLine(
                "Programmet saknar rättighet att läsa datamappen.");
            return false;
        }
    }

    public bool Save(TodoManager todoManager, GigManager gigManager)
    {
        try
        {
            Directory.CreateDirectory(folder);

            SavedData data = new SavedData();
            data.Tasks = todoManager.GetTasks();
            data.Gigs = gigManager.GetGigs();

            CheckData(data);

            JsonSerializerOptions options = new JsonSerializerOptions();
            options.WriteIndented = true;

            string json = JsonSerializer.Serialize(data, options);

            // Skriv klart den nya filen innan den gamla ersätts.
            string tempPath = savePath + ".tmp";

            File.WriteAllText(tempPath, json);
            File.Move(tempPath, savePath, true);

            return true;
        }
        catch (InvalidDataException error)
        {
            Console.WriteLine("Kunde inte spara: " + error.Message);
            return false;
        }
        catch (IOException error)
        {
            Console.WriteLine("Kunde inte spara: " + error.Message);
            return false;
        }
        catch (UnauthorizedAccessException)
        {
            Console.WriteLine(
                "Programmet saknar rättighet att spara i datamappen.");
            return false;
        }
    }

    private List<Gig> ReadCalendar()
    {
        List<Gig> gigs = new List<Gig>();

        string csvPath = Path.Combine(folder, "rock_calendar.csv");

        if (File.Exists(csvPath) == false)
        {
            Console.WriteLine(
                "rock_calendar.csv saknas. En tom kalender används.");
            return gigs;
        }

        string[] lines = File.ReadAllLines(csvPath);

        if (lines.Length == 0 ||
            lines[0] != "Id;Datum;Tid;Band;Spelställe;Stad;Pris")
        {
            throw new InvalidDataException(
                "Kalenderns rubrikrad är felaktig.");
        }

        // Börja på rad 1 eftersom rad 0 innehåller rubriker.
        for (int i = 1; i < lines.Length; i++)
        {
            if (string.IsNullOrWhiteSpace(lines[i]))
            {
                continue;
            }

            string[] parts = lines[i].Split(';');

            if (parts.Length != 7)
            {
                throw new InvalidDataException(
                    "Fel antal fält på CSV-rad " + (i + 1));
            }

            bool validId = int.TryParse(parts[0], out int id);

            bool validDate = DateTime.TryParseExact(
                parts[1] + " " + parts[2],
                "yyyy-MM-dd HH:mm",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out DateTime date);

            bool validPrice = decimal.TryParse(
                parts[6],
                NumberStyles.AllowDecimalPoint,
                CultureInfo.InvariantCulture,
                out decimal price);

            if (validId == false ||
                validDate == false ||
                validPrice == false)
            {
                throw new InvalidDataException(
                    "Felaktigt tal eller datum på CSV-rad " + (i + 1));
            }

            Gig gig = new Gig(
                id, parts[3], date, parts[4], parts[5], price);

            gigs.Add(gig);
        }

        return gigs;
    }

    private void CheckData(SavedData data)
    {
        // Kontrollera sparfilen innan listorna används.
        if (data.Tasks == null || data.Gigs == null)
        {
            throw new InvalidDataException(
                "En lista saknas i sparfilen.");
        }

        List<int> gigIds = new List<int>();

        foreach (Gig gig in data.Gigs)
        {
            if (gig == null ||
                gig.Id <= 0 ||
                gig.Id == int.MaxValue ||
                gigIds.Contains(gig.Id) ||
                string.IsNullOrWhiteSpace(gig.Band) ||
                string.IsNullOrWhiteSpace(gig.Venue) ||
                string.IsNullOrWhiteSpace(gig.City) ||
                gig.Price < 0 ||
                gig.Date == DateTime.MinValue)
            {
                throw new InvalidDataException(
                    "En spelning har felaktiga eller saknade uppgifter.");
            }

            gigIds.Add(gig.Id);
        }

        List<int> taskIds = new List<int>();

        foreach (TodoItem task in data.Tasks)
        {
            if (task == null ||
                task.Id <= 0 ||
                task.Id == int.MaxValue ||
                taskIds.Contains(task.Id) ||
                string.IsNullOrWhiteSpace(task.Title) ||
                string.IsNullOrWhiteSpace(task.Category) ||
                task.Description == null ||
                task.Priority < 1 ||
                task.Priority > 3)
            {
                throw new InvalidDataException(
                    "En uppgift har felaktiga eller saknade uppgifter.");
            }

            if (task.GigId.HasValue &&
                gigIds.Contains(task.GigId.Value) == false)
            {
                throw new InvalidDataException(
                    "En uppgift är kopplad till en spelning som saknas.");
            }

            taskIds.Add(task.Id);
        }
    }
}

// Båda listorna sparas tillsammans i samma JSON-fil.
public class SavedData
{
    // Båda listorna måste finnas när en sparfil läses.
    [JsonRequired]
    public List<TodoItem> Tasks { get; set; } = new List<TodoItem>();

    [JsonRequired]
    public List<Gig> Gigs { get; set; } = new List<Gig>();
}
