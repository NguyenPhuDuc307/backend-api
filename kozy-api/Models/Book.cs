namespace kozy_api.Models;

public class Book
{
    public int Id { get; set; }
    public string? Title { get; set; }
    public string? Genre { get; set; }
    public int PublicationYear { get; set; }
    public string? Synopsis { get; set; }
    public int AuthorId { get; set; }
    public Author? Author { get; set; } // Navigation property to Author
}