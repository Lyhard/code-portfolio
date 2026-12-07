var m1 = new Movie();
var m2 = new Movie("The Matrix");
var m3 = new Movie("Inception", "Sci-Fi", 9);
m1.PrintInfo();
m2.PrintInfo();
m3.PrintInfo();
class Movie
{
    public string Title { get; set; }
    public string Genre { get; set; }
    public float Rating { get; set; }
    public Movie() : this("Untitled", "Unknown", 0)
    {
    }
    public Movie(string title) : this(title, "Unknown", 0)
    {
    }
    public Movie(string title, string genre, float rating)
    {
        Title = title;
        Genre = genre;
        Rating = rating;
        if (Rating > 10)
            Rating = 10;

        if (Rating < 0)
            Rating = 0;
    }
    public void PrintInfo()
    {
        Console.WriteLine($"Title: {Title}, Genre: {Genre}, Rating: {Rating}");
    }
}