public class SongService
{
    private StreamingContext _context = new();

    public void Create(string title, int artistId)
    {
        _context.Songs.Add(new Song
        {
            Title = title,
            ArtistId = artistId,
            Duration = TimeSpan.FromMinutes(3),
            ReleaseDate = DateTime.Now
        });
        _context.SaveChanges();
    }
}
