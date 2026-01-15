namespace ProjectSchoolDimitarZlatew
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using var context = new StreamingContext();
            context.Database.EnsureCreated();

            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== DASHBOARD ===");
                Console.WriteLine($"Artists: {context.Artists.Count()}");
                Console.WriteLine($"Genres: {context.Genres.Count()}");
                Console.WriteLine($"Songs: {context.Songs.Count()}");

                Console.WriteLine("1. Add Artist");
                Console.WriteLine("2. Add Genre");
                Console.WriteLine("3. Add Song");
                Console.WriteLine("0. Exit");

                var choice = Console.ReadLine();
            }
        }
    }
}
