namespace Domain.Books;

public class Book
{
    public Guid Id { get; }
    public string Title { get; private set; }
    public string Author { get; private set; }
    public int PublishedYear { get; private set; }
    public Genre Genre { get; private set; }
    public string Isbn { get; private set; }
    public DateTime CreatedAt { get; }

    private Book(
        Guid id,
        string title,
        string author,
        int publishedYear,
        Genre genre,
        string isbn,
        DateTime createdAt)
    {
        Id = id;
        Title = title;
        Author = author;
        PublishedYear = publishedYear;
        Genre = genre;
        Isbn = isbn;
        CreatedAt = createdAt;
    }

    public static Book New(
        Guid id,
        string title,
        string author,
        int publishedYear,
        Genre genre,
        string isbn)
        => new(id, title, author, publishedYear, genre, isbn, DateTime.UtcNow);

    public void UpdateDetails(
        string title,
        string author,
        int publishedYear,
        Genre genre,
        string isbn)
    {
        Title = title;
        Author = author;
        PublishedYear = publishedYear;
        Genre = genre;
        Isbn = isbn;
    }
}