using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MiniHelpdesk.Data;
using MiniHelpdesk.Models;
using MiniHelpdesk.Models.Enums;
using MiniHelpdesk.Services;
using MiniHelpdesk.ViewModels.Ticket;
using Moq;

namespace MiniHelpdesk.Tests.Services;

public class TicketServiceTests
{
    private readonly ApplicationDbContext _context;
    private readonly TicketService _service;
    private readonly Mock<UserManager<ApplicationUser>> _userManagerMock;

    public TicketServiceTests()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new ApplicationDbContext(options);
        
        var userStore = new Mock<IUserStore<ApplicationUser>>();
        _userManagerMock = new Mock<UserManager<ApplicationUser>>(
            userStore.Object, null, null, null, null, null, null, null, null);
        
        _service = new TicketService(_context, _userManagerMock.Object);
    }

    [Fact]
    public async Task CreateTicketAsync_ValidTicket_CreatesSuccessfully()
    {
        // Arrange
        var category = new Category { Name = "Hardware" };
        _context.Categories.Add(category);
        await _context.SaveChangesAsync();

        var viewModel = new TicketCreateViewModel
        {
            Title = "Test Ticket",
            Description = "Test Description",
            CategoryId = category.Id,
            Priority = TicketPriority.High
        };

        // Act
        var ticketNo = await _service.CreateTicketAsync(viewModel, "user1");

        // Assert
        Assert.NotNull(ticketNo);
        Assert.StartsWith("TKT-", ticketNo);
        
        var ticket = await _context.Tickets.FirstOrDefaultAsync(t => t.TicketNo == ticketNo);
        Assert.NotNull(ticket);
        Assert.Equal("Test Ticket", ticket.Title);
        Assert.Equal(TicketStatus.Open, ticket.Status);
        Assert.Equal(TicketPriority.High, ticket.Priority);
    }

    [Fact]
    public async Task GetTicketDetailAsync_NonExistingTicket_ReturnsNull()
    {
        // Act
        var result = await _service.GetTicketDetailAsync(999);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task ChangeStatusAsync_ValidStatus_UpdatesSuccessfully()
    {
        // Arrange
        var category = new Category { Name = "Hardware" };
        var ticket = new Ticket
        {
            TicketNo = "TKT-20260101-0001",
            Title = "Test Ticket",
            Description = "Test",
            CategoryId = category.Id,
            Status = TicketStatus.Open,
            Priority = TicketPriority.Medium,
            CreatedBy = "user1",
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _context.Categories.Add(category);
        _context.Tickets.Add(ticket);
        await _context.SaveChangesAsync();

        // Act
        await _service.ChangeStatusAsync(ticket.Id, "InProgress", "user1");

        // Assert
        var updated = await _context.Tickets.FindAsync(ticket.Id);
        Assert.NotNull(updated);
        Assert.Equal(TicketStatus.InProgress, updated.Status);
    }

    [Fact]
    public async Task ChangeStatusAsync_NonExistingTicket_ThrowsException()
    {
        // Act & Assert
        await Assert.ThrowsAsync<Exception>(
            () => _service.ChangeStatusAsync(999, "InProgress", "user1"));
    }

    [Fact]
    public async Task AssignTicketAsync_ValidAssignment_AssignsSuccessfully()
    {
        // Arrange
        var category = new Category { Name = "Hardware" };
        var ticket = new Ticket
        {
            TicketNo = "TKT-20260101-0001",
            Title = "Test Ticket",
            Description = "Test",
            CategoryId = category.Id,
            Status = TicketStatus.Open,
            Priority = TicketPriority.Medium,
            CreatedBy = "user1",
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _context.Categories.Add(category);
        _context.Tickets.Add(ticket);
        await _context.SaveChangesAsync();

        // Act
        await _service.AssignTicketAsync(ticket.Id, "user2");

        // Assert
        var updated = await _context.Tickets.FindAsync(ticket.Id);
        Assert.NotNull(updated);
        Assert.Equal("user2", updated.AssignedTo);
    }

    [Fact]
    public async Task AssignTicketAsync_NonExistingTicket_ThrowsException()
    {
        // Act & Assert
        await Assert.ThrowsAsync<Exception>(
            () => _service.AssignTicketAsync(999, "user2"));
    }

    [Fact]
    public async Task DeleteTicketAsync_ExistingTicket_DeletesSuccessfully()
    {
        // Arrange
        var category = new Category { Name = "Hardware" };
        var ticket = new Ticket
        {
            TicketNo = "TKT-20260101-0001",
            Title = "Test Ticket",
            Description = "Test",
            CategoryId = category.Id,
            Status = TicketStatus.Open,
            Priority = TicketPriority.Medium,
            CreatedBy = "user1",
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _context.Categories.Add(category);
        _context.Tickets.Add(ticket);
        await _context.SaveChangesAsync();

        // Act
        await _service.DeleteTicketAsync(ticket.Id);

        // Assert
        var deleted = await _context.Tickets.FindAsync(ticket.Id);
        Assert.Null(deleted);
    }

    [Fact]
    public async Task DeleteTicketAsync_NonExistingTicket_ThrowsException()
    {
        // Act & Assert
        await Assert.ThrowsAsync<Exception>(() => _service.DeleteTicketAsync(999));
    }

    [Fact]
    public async Task GetTicketsAsync_WithStatusFilter_ReturnsFilteredTickets()
    {
        // Arrange
        var user = new ApplicationUser { Id = "user1", FirstName = "Test", LastName = "User", Email = "test@example.com" };
        var category = new Category { Name = "Hardware" };
        _context.Users.Add(user);
        _context.Categories.Add(category);
        
        _context.Tickets.AddRange(
            new Ticket
            {
                TicketNo = "TKT-20260101-0001",
                Title = "Open Ticket",
                Description = "Test",
                CategoryId = category.Id,
                Status = TicketStatus.Open,
                Priority = TicketPriority.Medium,
                CreatedBy = "user1",
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new Ticket
            {
                TicketNo = "TKT-20260101-0002",
                Title = "Closed Ticket",
                Description = "Test",
                CategoryId = category.Id,
                Status = TicketStatus.Closed,
                Priority = TicketPriority.Medium,
                CreatedBy = "user1",
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            }
        );
        await _context.SaveChangesAsync();

        // Act
        var filter = new TicketFilterViewModel { Status = TicketStatus.Open };
        var result = await _service.GetTicketsAsync(filter);

        // Assert
        Assert.NotNull(result);
        Assert.Single(result.Tickets);
        Assert.Equal("Open Ticket", result.Tickets.First().Title);
    }

    [Fact]
    public async Task GetTicketsAsync_WithSearchTerm_ReturnsFilteredTickets()
    {
        // Arrange
        var user = new ApplicationUser { Id = "user1", FirstName = "Test", LastName = "User", Email = "test@example.com" };
        var category = new Category { Name = "Hardware" };
        _context.Users.Add(user);
        _context.Categories.Add(category);
        
        _context.Tickets.AddRange(
            new Ticket
            {
                TicketNo = "TKT-20260101-0001",
                Title = "Hardware Issue",
                Description = "Test",
                CategoryId = category.Id,
                Status = TicketStatus.Open,
                Priority = TicketPriority.Medium,
                CreatedBy = "user1",
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            },
            new Ticket
            {
                TicketNo = "TKT-20260101-0002",
                Title = "Software Issue",
                Description = "Test",
                CategoryId = category.Id,
                Status = TicketStatus.Open,
                Priority = TicketPriority.Medium,
                CreatedBy = "user1",
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            }
        );
        await _context.SaveChangesAsync();

        // Act
        var filter = new TicketFilterViewModel { SearchTerm = "Hardware" };
        var result = await _service.GetTicketsAsync(filter);

        // Assert
        Assert.NotNull(result);
        Assert.Single(result.Tickets);
        Assert.Equal("Hardware Issue", result.Tickets.First().Title);
    }

    [Fact]
    public async Task UpdateTicketAsync_ExistingTicket_UpdatesSuccessfully()
    {
        // Arrange
        var category = new Category { Name = "Hardware" };
        var ticket = new Ticket
        {
            TicketNo = "TKT-20260101-0001",
            Title = "Original Title",
            Description = "Original Description",
            CategoryId = category.Id,
            Status = TicketStatus.Open,
            Priority = TicketPriority.Medium,
            CreatedBy = "user1",
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _context.Categories.Add(category);
        _context.Tickets.Add(ticket);
        await _context.SaveChangesAsync();

        var viewModel = new TicketEditViewModel
        {
            Id = ticket.Id,
            Title = "Updated Title",
            Description = "Updated Description",
            CategoryId = category.Id,
            Priority = TicketPriority.High,
            Status = TicketStatus.InProgress
        };

        // Act
        await _service.UpdateTicketAsync(viewModel, "user1");

        // Assert
        var updated = await _context.Tickets.FindAsync(ticket.Id);
        Assert.NotNull(updated);
        Assert.Equal("Updated Title", updated.Title);
        Assert.Equal(TicketPriority.High, updated.Priority);
        Assert.Equal(TicketStatus.InProgress, updated.Status);
    }

    [Fact]
    public async Task UpdateTicketAsync_NonExistingTicket_ThrowsException()
    {
        // Arrange
        var viewModel = new TicketEditViewModel
        {
            Id = 999,
            Title = "Test",
            Description = "Test",
            CategoryId = 1,
            Priority = TicketPriority.Medium,
            Status = TicketStatus.Open
        };

        // Act & Assert
        await Assert.ThrowsAsync<Exception>(() => _service.UpdateTicketAsync(viewModel, "user1"));
    }
}
