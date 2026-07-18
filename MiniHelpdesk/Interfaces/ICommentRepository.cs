using MiniHelpdesk.Models;

namespace MiniHelpdesk.Interfaces;

public interface ICommentRepository
{
    Task<IEnumerable<Comment>> GetByTicketIdAsync(int ticketId);
    Task AddAsync(Comment comment);
    void Delete(Comment comment);
    Task SaveChangesAsync();
}
