using HighwayToDone.Models;

public class GigManager
{
    private List<Gig> gigs = new List<Gig>();

    public List<Gig> GetGigs()
    {
        return gigs;
    }

    public void LoadGigs(List<Gig> loadedGigs)
    {
        gigs = loadedGigs ?? new List<Gig>();
    }
}
