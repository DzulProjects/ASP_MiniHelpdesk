using MiniHelpdesk.Models;

namespace MiniHelpdesk.Interfaces;

public interface ITicketRepository
{
    Task<IEnumerable<Ticket>> GetAllAsync();
    Task<Ticket?> GetByIdAsync(int id);
    Task<Ticket?> GetByTicketNoAsync(string ticketNo);
    Task<IEnumerable<Ticket>> GetLatestTicketsAsync(int count);
    Task<int> CountByStatusAsync(Models.Enums.TicketStatus status);
    Task AddAsync(Ticket ticket);
    void Update(Ticket ticket);
    void Delete(Ticket ticket);
    Task SaveChangesAsync();
}
