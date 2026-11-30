using Application.Books.Services.Abstract;
using Application.Common.Interfaces;
using Domain.Books;

namespace Application.Books.Services.Implementation;

public class BookService(IBookRepository bookRepository) : IBookService
{
    public async Task<IReadOnlyList<Book>> GetBooks(CancellationToken cancellationToken)
        => await bookRepository.GetAll(cancellationToken);

    public async Task<Book?> GetBook(Guid id, CancellationToken cancellationToken)
        => await bookRepository.GetById(id, cancellationToken);

    public async Task<Book> Add(
        string title,
        string author,
        int publishedYear,
        Genre genre,
        string isbn,
        CancellationToken cancellationToken)
    {
        var existingBook = await bookRepository.GetByIsbn(isbn, cancellationToken);
        if (existingBook is not null)
        {
            throw new ArgumentException($"Book with ISBN '{isbn}' already exists.");
        }

        var book = Book.New(Guid.NewGuid(), title, author, publishedYear, genre, isbn);
        return await bookRepository.Add(book, cancellationToken);
    }

    public async Task<Book?> Update(
        Guid id,
        string title,
        string author,
        int publishedYear,
        Genre genre,
        string isbn,
        CancellationToken cancellationToken)
    {
        var book = await bookRepository.GetById(id, cancellationToken);
        if (book is null)
        {
            return null;
        }

        var bookWithSameIsbn = await bookRepository.GetByIsbn(isbn, cancellationToken);
        if (bookWithSameIsbn is not null && bookWithSameIsbn.Id != id)
        {
            throw new ArgumentException($"Book with ISBN '{isbn}' already exists.");
        }

        book.UpdateDetails(title, author, publishedYear, genre, isbn);
        return await bookRepository.Update(book, cancellationToken);
    }

    public async Task<bool> Delete(Guid id, CancellationToken cancellationToken)
    {
        var book = await bookRepository.GetById(id, cancellationToken);
        if (book is null)
        {
            return false;
        }

        await bookRepository.Delete(book, cancellationToken);
        return true;
    }
}