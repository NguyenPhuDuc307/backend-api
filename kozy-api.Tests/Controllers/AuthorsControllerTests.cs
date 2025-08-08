using kozy_api.Controllers;
using kozy_api.Data;
using kozy_api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace kozy_api.Tests.Controllers;

public class AuthorsControllerTests : IDisposable
{
    private readonly ApplicationDbContext _context;
    private readonly AuthorsController _controller;

    public AuthorsControllerTests()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new ApplicationDbContext(options);
        _controller = new AuthorsController(_context);
    }

    public void Dispose()
    {
        // Clean up resources
        _context.Dispose();
    }

    // Test data as property
    private static List<Author> SampleAuthors => new()
    {
        new Author { Id = 1, Name = "Author One" },
        new Author { Id = 2, Name = "Author Two" },
        new Author { Id = 3, Name = "Author Three" }
    };

    [Fact]
    public async Task GetAuthors_ReturnsAllAuthors_WhenNoQueryProvided()
    {
        // Arrange
        var authors = SampleAuthors.Take(2);
        _context.Authors.AddRange(authors);
        await _context.SaveChangesAsync();

        // Act
        var result = await _controller.GetAuthors(null);

        // Assert
        var actionResult = Assert.IsType<ActionResult<IEnumerable<Author>>>(result);
        var returnValue = Assert.IsType<List<Author>>(actionResult.Value);
        Assert.Equal(2, returnValue.Count);
    }

    [Fact]
    public async Task GetAuthors_ReturnsFilteredAuthors_WhenQueryProvided()
    {
        // Arrange
        var authors = SampleAuthors.Take(3);

        _context.Authors.AddRange(authors);
        await _context.SaveChangesAsync();

        // Act
        var result = await _controller.GetAuthors("One");

        // Assert
        var actionResult = Assert.IsType<ActionResult<IEnumerable<Author>>>(result);
        var returnValue = Assert.IsType<List<Author>>(actionResult.Value);
        Assert.Single(returnValue);
        Assert.Equal("Author One", returnValue.First().Name);
    }

    [Fact]
    public async Task GetAuthor_ReturnsAuthor_WhenAuthorExists()
    {
        // Arrange
        var author = SampleAuthors.Take(1);

        _context.Authors.AddRange(author);
        await _context.SaveChangesAsync();

        // Act
        var result = await _controller.GetAuthor(1);

        // Assert
        var actionResult = Assert.IsType<ActionResult<Author>>(result);
        var returnValue = Assert.IsType<Author>(actionResult.Value);
        Assert.Equal("Author One", returnValue.Name);
    }

    [Fact]
    public async Task GetAuthor_ReturnsNotFound_WhenAuthorDoesNotExists()
    {
        // Arrange
        var author = SampleAuthors.Take(1);

        _context.Authors.AddRange(author);
        await _context.SaveChangesAsync();

        // Act
        var result = await _controller.GetAuthor(999);

        // Assert
        var actionResult = Assert.IsType<ActionResult<Author>>(result);
        Assert.IsType<NotFoundResult>(actionResult.Result);
    }

    [Fact]
    public async Task PostAuthor_ReturnsCreatedAtAction_WhenAuthorIsValid()
    {
        // Arrange
        var author = new Author { Name = "New Author" };

        // Act
        var result = await _controller.PostAuthor(author);

        // Assert
        var actionResult = Assert.IsType<ActionResult<Author>>(result);
        var createdAtActionResult = Assert.IsType<CreatedAtActionResult>(actionResult.Result);
        var returnValue = Assert.IsType<Author>(createdAtActionResult.Value);

        Assert.Equal("GetAuthor", createdAtActionResult.ActionName);
        Assert.Equal("New Author", returnValue.Name);
        Assert.True(returnValue.Id > 0);
    }

    [Fact]
    public async Task PutAuthor_ReturnsBadRequest_WhenIdDoesNotMatchAuthorId()
    {
        // Arrange
        var author = new Author { Id = 2, Name = "Test Author" };

        // Act - ID in URL (1) doesn't match author.Id (2)
        var result = await _controller.PutAuthor(1, author);

        // Assert
        Assert.IsType<BadRequestResult>(result);
    }

    [Fact]
    public async Task PutAuthor_ReturnsNotFound_WhenAuthorDoesNotExist()
    {
        // Arrange
        var nonExistentAuthor = new Author { Id = 999, Name = "Non-existent Author" };

        // Act
        var result = await _controller.PutAuthor(999, nonExistentAuthor);

        // Assert
        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public async Task PutAuthor_UpdatesExistingAuthor_WhenValidDataProvided()
    {
        // Arrange
        var existingAuthor = new Author { Id = 1, Name = "Original Name" };
        _context.Authors.Add(existingAuthor);
        await _context.SaveChangesAsync();

        // Clear tracking to simulate fresh request
        _context.ChangeTracker.Clear();

        var updatedAuthor = new Author { Id = 1, Name = "Updated Name" };

        // Act
        var result = await _controller.PutAuthor(1, updatedAuthor);

        // Assert
        Assert.IsType<NoContentResult>(result);

        // Verify database was updated
        var authorFromDb = await _context.Authors.AsNoTracking().FirstOrDefaultAsync(a => a.Id == 1);
        Assert.NotNull(authorFromDb);
        Assert.Equal("Updated Name", authorFromDb.Name);
    }

    [Fact]
    public async Task DeleteAuthor_ReturnsNoContent_WhenAuthorExists()
    {
        // Arrange
        var existingAuthor = new Author { Id = 1, Name = "Author to Delete" };
        _context.Authors.Add(existingAuthor);
        await _context.SaveChangesAsync();

        // Act
        var result = await _controller.DeleteAuthor(1);

        // Assert
        Assert.IsType<NoContentResult>(result);

        // Verify the author was actually deleted
        var authorInDb = await _context.Authors.FindAsync(1);
        Assert.Null(authorInDb);
    }

    [Fact]
    public async Task DeleteAuthor_ReturnsNotFound_WhenAuthorDoesNotExist()
    {
        // Act
        var result = await _controller.DeleteAuthor(999);

        // Assert
        Assert.IsType<NotFoundResult>(result);
    }
}