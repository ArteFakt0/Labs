using System.ComponentModel.DataAnnotations;
using Domain.Books;

namespace Api.Dtos;

public record BookDto(
    Guid Id,
    string Title,
    string Author,
    int PublishedYear,
    Genre Genre,
    string Isbn,
    DateTime CreatedAt)
{
    public static BookDto FromDomainModel(Book book)
        => new(
            book.Id,
            book.Title,
            book.Author,
            book.PublishedYear,
            book.Genre,
            book.Isbn,
            book.CreatedAt);
}

public record CreateBookDto(
    [Required, MaxLength(255)] string Title,
    [Required, MaxLength(255)] string Author,
    [Range(1000, 2100)] int PublishedYear,
    [Required] Genre Genre,
    [Required, MaxLength(32)] string Isbn);

public record UpdateBookDto(
    [Required, MaxLength(255)] string Title,
    [Required, MaxLength(255)] string Author,
    [Range(1000, 2100)] int PublishedYear,
    [Required] Genre Genre,
    [Required, MaxLength(32)] string Isbn);