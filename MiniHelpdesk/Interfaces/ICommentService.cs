namespace MiniHelpdesk.Interfaces;

public interface ICommentService
{
    Task AddCommentAsync(int ticketId, string content, string userId);
}
