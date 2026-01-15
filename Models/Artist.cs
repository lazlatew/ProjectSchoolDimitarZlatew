using Humanizer.Localisation;

public class Artist
{
    public int Id { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }

    public List<Song> SongsList { get; set; } = new();
    public List<Genre> GenreList { get; set; } = new();
}
