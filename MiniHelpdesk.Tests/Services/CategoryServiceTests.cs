using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using MiniHelpdesk.Data;
using MiniHelpdesk.Models;
using MiniHelpdesk.Services;
using MiniHelpdesk.ViewModels.Category;
using Moq;

namespace MiniHelpdesk.Tests.Services;

public class CategoryServiceTests
{
    private readonly ApplicationDbContext _context;
    private readonly CategoryService _service;
    private readonly Mock<ILogger<CategoryService>> _loggerMock;

    public CategoryServiceTests()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new ApplicationDbContext(options);
        _loggerMock = new Mock<ILogger<CategoryService>>();
        _service = new CategoryService(_context, _loggerMock.Object);
    }

    [Fact]
    public async Task GetAllCategoriesAsync_ReturnsAllCategories()
    {
        // Arrange
        _context.Categories.AddRange(
            new Category { Name = "Hardware", Description = "Hardware issues" },
            new Category { Name = "Software", Description = "Software issues" }
        );
        await _context.SaveChangesAsync();

        // Act
        var result = await _service.GetAllCategoriesAsync();

        // Assert
        Assert.NotNull(result);
        Assert.Equal(2, result.Count());
    }

    [Fact]
    public async Task GetCategoryByIdAsync_ExistingCategory_ReturnsCategory()
    {
        // Arrange
        var category = new Category { Name = "Hardware", Description = "Hardware issues" };
        _context.Categories.Add(category);
        await _context.SaveChangesAsync();

        // Act
        var result = await _service.GetCategoryByIdAsync(category.Id);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("Hardware", result.Name);
        Assert.Equal("Hardware issues", result.Description);
    }

    [Fact]
    public async Task GetCategoryByIdAsync_NonExistingCategory_ReturnsNull()
    {
        // Act
        var result = await _service.GetCategoryByIdAsync(999);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task CreateCategoryAsync_ValidCategory_CreatesSuccessfully()
    {
        // Arrange
        var viewModel = new CategoryCreateViewModel
        {
            Name = "Network",
            Description = "Network issues"
        };

        // Act
        var result = await _service.CreateCategoryAsync(viewModel);

        // Assert
        Assert.True(result > 0);
        var category = await _context.Categories.FindAsync(result);
        Assert.NotNull(category);
        Assert.Equal("Network", category.Name);
    }

    [Fact]
    public async Task UpdateCategoryAsync_ExistingCategory_UpdatesSuccessfully()
    {
        // Arrange
        var category = new Category { Name = "Hardware", Description = "Old description" };
        _context.Categories.Add(category);
        await _context.SaveChangesAsync();

        var viewModel = new CategoryEditViewModel
        {
            Id = category.Id,
            Name = "Hardware Updated",
            Description = "New description"
        };

        // Act
        await _service.UpdateCategoryAsync(viewModel);

        // Assert
        var updated = await _context.Categories.FindAsync(category.Id);
        Assert.NotNull(updated);
        Assert.Equal("Hardware Updated", updated.Name);
        Assert.Equal("New description", updated.Description);
    }

    [Fact]
    public async Task DeleteCategoryAsync_ExistingCategory_DeletesSuccessfully()
    {
        // Arrange
        var category = new Category { Name = "Hardware", Description = "Hardware issues" };
        _context.Categories.Add(category);
        await _context.SaveChangesAsync();

        // Act
        await _service.DeleteCategoryAsync(category.Id);

        // Assert
        var deleted = await _context.Categories.FindAsync(category.Id);
        Assert.Null(deleted);
    }

    [Fact]
    public async Task DeleteCategoryAsync_NonExistingCategory_ThrowsException()
    {
        // Act & Assert
        await Assert.ThrowsAsync<KeyNotFoundException>(() => _service.DeleteCategoryAsync(999));
    }

    [Fact]
    public async Task CategoryExistsAsync_ExistingName_ReturnsTrue()
    {
        // Arrange
        _context.Categories.Add(new Category { Name = "Hardware" });
        await _context.SaveChangesAsync();

        // Act
        var result = await _service.CategoryExistsAsync("Hardware");

        // Assert
        Assert.True(result);
    }

    [Fact]
    public async Task CategoryExistsAsync_NonExistingName_ReturnsFalse()
    {
        // Act
        var result = await _service.CategoryExistsAsync("NonExistent");

        // Assert
        Assert.False(result);
    }

    [Fact]
    public async Task HasTicketsAsync_CategoryWithTickets_ReturnsTrue()
    {
        // Arrange
        var category = new Category { Name = "Hardware" };
        _context.Categories.Add(category);
        await _context.SaveChangesAsync();

        _context.Tickets.Add(new Ticket
        {
            TicketNo = "TKT-001",
            Title = "Test Ticket",
            Description = "Test",
            CategoryId = category.Id,
            Status = MiniHelpdesk.Models.Enums.TicketStatus.Open,
            Priority = MiniHelpdesk.Models.Enums.TicketPriority.Medium,
            CreatedBy = "user1",
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        await _context.SaveChangesAsync();

        // Act
        var result = await _service.HasTicketsAsync(category.Id);

        // Assert
        Assert.True(result);
    }

    [Fact]
    public async Task HasTicketsAsync_CategoryWithoutTickets_ReturnsFalse()
    {
        // Arrange
        var category = new Category { Name = "Hardware" };
        _context.Categories.Add(category);
        await _context.SaveChangesAsync();

        // Act
        var result = await _service.HasTicketsAsync(category.Id);

        // Assert
        Assert.False(result);
    }
}
