public class ArtistService
{
    private StreamingContext _context = new();

    public void Create(string title, string description)
    {
        _context.Artists.Add(new Artist
        {
            Title = title,
            Description = description
        });
        _context.SaveChanges();
    }

    public List<Artist> GetAll()
    {
        return _context.Artists.ToList();
    }

    public void Delete(int id)
    {
        var artist = _context.Artists.Find(id);
        if (artist != null)
        {
            _context.Artists.Remove(artist);
            _context.SaveChanges();
        }
    }
}
