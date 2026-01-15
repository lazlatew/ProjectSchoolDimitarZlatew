public class GenreService
{
    private StreamingContext _context = new();

    public void Create(string title)
    {
        _context.Genres.Add(new Genre { Title = title });
        _context.SaveChanges();
    }
}
