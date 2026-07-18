using Microsoft.EntityFrameworkCore;
using MiniHelpdesk.Data;
using MiniHelpdesk.Models;
using MiniHelpdesk.Models.Enums;
using MiniHelpdesk.Services;

namespace MiniHelpdesk.Tests.Services;

public class CommentServiceTests
{
    private readonly ApplicationDbContext _context;
    private readonly CommentService _service;

    public CommentServiceTests()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new ApplicationDbContext(options);
        _service = new CommentService(_context);
    }

    [Fact]
    public async Task AddCommentAsync_ValidComment_CreatesSuccessfully()
    {
        // Arrange
        var ticket = new Ticket
        {
            TicketNo = "TKT-20260101-0001",
            Title = "Test Ticket",
            Description = "Test",
            CategoryId = 1,
            Status = TicketStatus.Open,
            Priority = TicketPriority.Medium,
            CreatedBy = "user1",
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };
        _context.Tickets.Add(ticket);
        await _context.SaveChangesAsync();

        // Act
        await _service.AddCommentAsync(ticket.Id, "Test comment", "user1");

        // Assert
        var comment = await _context.Comments.FirstOrDefaultAsync();
        Assert.NotNull(comment);
        Assert.Equal("Test comment", comment.Content);
        Assert.Equal(ticket.Id, comment.TicketId);
        Assert.Equal("user1", comment.CreatedBy);
    }

    [Fact]
    public async Task AddCommentAsync_SavesToDatabase()
    {
        // Arrange
        var ticket = new Ticket
        {
            TicketNo = "TKT-20260101-0001",
            Title = "Test Ticket",
            Description = "Test",
            CategoryId = 1,
            Status = TicketStatus.Open,
            Priority = TicketPriority.Medium,
            CreatedBy = "user1",
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };
        _context.Tickets.Add(ticket);
        await _context.SaveChangesAsync();

        // Act
        await _service.AddCommentAsync(ticket.Id, "Another comment", "user2");

        // Assert
        var count = await _context.Comments.CountAsync();
        Assert.Equal(1, count);
    }

    [Fact]
    public async Task AddCommentAsync_MultipleComments_AllSaved()
    {
        // Arrange
        var ticket = new Ticket
        {
            TicketNo = "TKT-20260101-0001",
            Title = "Test Ticket",
            Description = "Test",
            CategoryId = 1,
            Status = TicketStatus.Open,
            Priority = TicketPriority.Medium,
            CreatedBy = "user1",
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };
        _context.Tickets.Add(ticket);
        await _context.SaveChangesAsync();

        // Act
        await _service.AddCommentAsync(ticket.Id, "First comment", "user1");
        await _service.AddCommentAsync(ticket.Id, "Second comment", "user2");
        await _service.AddCommentAsync(ticket.Id, "Third comment", "user1");

        // Assert
        var comments = await _context.Comments
            .Where(c => c.TicketId == ticket.Id)
            .ToListAsync();
        Assert.Equal(3, comments.Count);
    }

    [Fact]
    public async Task AddCommentAsync_SetsCorrectTimestamp()
    {
        // Arrange
        var ticket = new Ticket
        {
            TicketNo = "TKT-20260101-0001",
            Title = "Test Ticket",
            Description = "Test",
            CategoryId = 1,
            Status = TicketStatus.Open,
            Priority = TicketPriority.Medium,
            CreatedBy = "user1",
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };
        _context.Tickets.Add(ticket);
        await _context.SaveChangesAsync();

        var beforeAdd = DateTime.UtcNow;

        // Act
        await _service.AddCommentAsync(ticket.Id, "Test comment", "user1");

        var afterAdd = DateTime.UtcNow;

        // Assert
        var comment = await _context.Comments.FirstOrDefaultAsync();
        Assert.NotNull(comment);
        Assert.True(comment.CreatedAt >= beforeAdd && comment.CreatedAt <= afterAdd);
    }

    [Fact]
    public async Task AddCommentAsync_PreservesContent()
    {
        // Arrange
        var ticket = new Ticket
        {
            TicketNo = "TKT-20260101-0001",
            Title = "Test Ticket",
            Description = "Test",
            CategoryId = 1,
            Status = TicketStatus.Open,
            Priority = TicketPriority.Medium,
            CreatedBy = "user1",
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };
        _context.Tickets.Add(ticket);
        await _context.SaveChangesAsync();

        var longContent = "This is a long comment with special characters: !@#$%^&*() and unicode: café";

        // Act
        await _service.AddCommentAsync(ticket.Id, longContent, "user1");

        // Assert
        var comment = await _context.Comments.FirstOrDefaultAsync();
        Assert.NotNull(comment);
        Assert.Equal(longContent, comment.Content);
    }
}
