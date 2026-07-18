using MiniHelpdesk.Data;
using MiniHelpdesk.Interfaces;
using MiniHelpdesk.Models;

namespace MiniHelpdesk.Services;

public class CommentService : ICommentService
{
    private readonly ApplicationDbContext _context;

    public CommentService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task AddCommentAsync(int ticketId, string content, string userId)
    {
        var comment = new Comment
        {
            TicketId = ticketId,
            Content = content,
            CreatedBy = userId,
            CreatedAt = DateTime.UtcNow
        };

        _context.Comments.Add(comment);
        await _context.SaveChangesAsync();
    }
}
