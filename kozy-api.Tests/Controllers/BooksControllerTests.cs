using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using kozy_api.Controllers;
using kozy_api.Data;
using kozy_api.Models;
using Xunit;

namespace kozy_api.Tests.Controllers;

public class BooksControllerTests : IDisposable
{
    private readonly ApplicationDbContext _context;
    private readonly BooksController _controller;

    public BooksControllerTests()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new ApplicationDbContext(options);
        _controller = new BooksController(_context);
    }

    // Test data as property
    private static List<Book> SampleBooks => new()
    {
        new Book { Id = 1, Title = "The Great Gatsby" },
        new Book { Id = 2, Title = "To Kill a Mockingbird" },
        new Book { Id = 3, Title = "1984" },
        new Book { Id = 4, Title = "The Catcher in the Rye" }
    };

    public void Dispose()
    {
        _context.Dispose();
    }

    #region GetBooks Tests

    [Fact]
    public async Task GetBooks_ReturnsAllBooks_WhenNoQueryProvided()
    {
        // Arrange
        var books = SampleBooks.Take(3).ToList();
        _context.Books.AddRange(books);
        await _context.SaveChangesAsync();

        // Act
        var result = await _controller.GetBooks(null);

        // Assert
        var actionResult = Assert.IsType<ActionResult<IEnumerable<Book>>>(result);
        var returnValue = Assert.IsType<List<Book>>(actionResult.Value);
        Assert.Equal(3, returnValue.Count);
    }

    [Fact]
    public async Task GetBooks_ReturnsFilteredBooks_WhenQueryProvided()
    {
        // Arrange
        var books = SampleBooks.ToList();
        _context.Books.AddRange(books);
        await _context.SaveChangesAsync();

        // Act
        var result = await _controller.GetBooks("The");

        // Assert
        var actionResult = Assert.IsType<ActionResult<IEnumerable<Book>>>(result);
        var returnValue = Assert.IsType<List<Book>>(actionResult.Value);
        Assert.Equal(2, returnValue.Count); // "The Great Gatsby" and "The Catcher in the Rye"
        Assert.All(returnValue, book => Assert.Contains("The", book.Title));
    }

    #endregion

    #region GetBook Tests

    [Fact]
    public async Task GetBook_ReturnsBook_WhenBookExists()
    {
        // Arrange
        var book = SampleBooks.First();
        _context.Books.Add(book);
        await _context.SaveChangesAsync();

        // Act
        var result = await _controller.GetBook(1);

        // Assert
        var actionResult = Assert.IsType<ActionResult<Book>>(result);
        var returnValue = Assert.IsType<Book>(actionResult.Value);
        Assert.Equal("The Great Gatsby", returnValue.Title);
        Assert.Equal(1, returnValue.Id);
    }

    [Fact]
    public async Task GetBook_ReturnsNotFound_WhenBookDoesNotExist()
    {
        // Act
        var result = await _controller.GetBook(999);

        // Assert
        var actionResult = Assert.IsType<ActionResult<Book>>(result);
        Assert.IsType<NotFoundResult>(actionResult.Result);
    }

    #endregion

    #region PostBook Tests

    [Fact]
    public async Task PostBook_ReturnsCreatedAtAction_WhenBookIsValid()
    {
        // Arrange
        var newBook = new Book { Title = "New Book Title" };

        // Act
        var result = await _controller.PostBook(newBook);

        // Assert
        var actionResult = Assert.IsType<ActionResult<Book>>(result);
        var createdAtActionResult = Assert.IsType<CreatedAtActionResult>(actionResult.Result);
        var returnValue = Assert.IsType<Book>(createdAtActionResult.Value);

        Assert.Equal("GetBook", createdAtActionResult.ActionName);
        Assert.Equal("New Book Title", returnValue.Title);
        Assert.True(returnValue.Id > 0);

        // Verify book was saved to database
        var bookInDb = await _context.Books.FindAsync(returnValue.Id);
        Assert.NotNull(bookInDb);
        Assert.Equal("New Book Title", bookInDb.Title);
    }

    #endregion

    #region PutBook Tests

    [Fact]
    public async Task PutBook_ReturnsNoContent_WhenUpdateIsSuccessful()
    {
        // Arrange
        var existingBook = new Book { Id = 1, Title = "Original Title" };
        _context.Books.Add(existingBook);
        await _context.SaveChangesAsync();

        // Clear tracking to simulate fresh request
        _context.ChangeTracker.Clear();

        var updatedBook = new Book { Id = 1, Title = "Updated Title" };

        // Act
        var result = await _controller.PutBook(1, updatedBook);

        // Assert
        Assert.IsType<NoContentResult>(result);

        // Verify the book was actually updated
        var bookFromDb = await _context.Books.AsNoTracking().FirstOrDefaultAsync(b => b.Id == 1);
        Assert.NotNull(bookFromDb);
        Assert.Equal("Updated Title", bookFromDb.Title);
    }

    [Fact]
    public async Task PutBook_ReturnsBadRequest_WhenIdDoesNotMatchBookId()
    {
        // Arrange
        var book = new Book { Id = 2, Title = "Test Book" };

        // Act - ID in URL (1) doesn't match book.Id (2)
        var result = await _controller.PutBook(1, book);

        // Assert
        Assert.IsType<BadRequestResult>(result);
    }

    [Fact]
    public async Task PutBook_ReturnsNotFound_WhenBookDoesNotExist()
    {
        // Arrange
        var nonExistentBook = new Book { Id = 999, Title = "Non-existent Book" };

        // Act
        var result = await _controller.PutBook(999, nonExistentBook);

        // Assert
        Assert.IsType<NotFoundResult>(result);
    }

    #endregion

    #region DeleteBook Tests

    [Fact]
    public async Task DeleteBook_ReturnsNoContent_WhenBookExists()
    {
        // Arrange
        var existingBook = new Book { Id = 1, Title = "Book to Delete" };
        _context.Books.Add(existingBook);
        await _context.SaveChangesAsync();

        // Act
        var result = await _controller.DeleteBook(1);

        // Assert
        Assert.IsType<NoContentResult>(result);

        // Verify the book was actually deleted
        var bookInDb = await _context.Books.FindAsync(1);
        Assert.Null(bookInDb);
    }

    [Fact]
    public async Task DeleteBook_ReturnsNotFound_WhenBookDoesNotExist()
    {
        // Act
        var result = await _controller.DeleteBook(999);

        // Assert
        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public async Task DeleteBook_RemovesOnlySpecificBook_WhenMultipleBooksExist()
    {
        // Arrange
        var books = SampleBooks.Take(3).ToList();
        _context.Books.AddRange(books);
        await _context.SaveChangesAsync();

        // Act
        var result = await _controller.DeleteBook(2); // Delete "To Kill a Mockingbird"

        // Assert
        Assert.IsType<NoContentResult>(result);

        // Verify correct book was deleted
        var remainingBooks = await _context.Books.ToListAsync();
        Assert.Equal(2, remainingBooks.Count);
        Assert.Contains(remainingBooks, b => b.Title == "The Great Gatsby");
        Assert.Contains(remainingBooks, b => b.Title == "1984");
        Assert.DoesNotContain(remainingBooks, b => b.Title == "To Kill a Mockingbird");
    }

    #endregion
}