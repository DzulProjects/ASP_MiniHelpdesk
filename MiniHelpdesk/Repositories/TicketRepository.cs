using Microsoft.EntityFrameworkCore;
using MiniHelpdesk.Data;
using MiniHelpdesk.Interfaces;
using MiniHelpdesk.Models;
using MiniHelpdesk.Models.Enums;

namespace MiniHelpdesk.Repositories;

public class TicketRepository : ITicketRepository
{
    private readonly ApplicationDbContext _context;

    public TicketRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Ticket>> GetAllAsync()
    {
        return await _context.Tickets
            .Include(t => t.Category)
            .Include(t => t.Creator)
            .Include(t => t.Assignee)
            .OrderByDescending(t => t.CreatedAt)
            .ToListAsync();
    }

    public async Task<Ticket?> GetByIdAsync(int id)
    {
        return await _context.Tickets
            .Include(t => t.Category)
            .Include(t => t.Creator)
            .Include(t => t.Assignee)
            .Include(t => t.Comments)
                .ThenInclude(c => c.Creator)
            .FirstOrDefaultAsync(t => t.Id == id);
    }

    public async Task<Ticket?> GetByTicketNoAsync(string ticketNo)
    {
        return await _context.Tickets
            .Include(t => t.Category)
            .Include(t => t.Creator)
            .Include(t => t.Assignee)
            .FirstOrDefaultAsync(t => t.TicketNo == ticketNo);
    }

    public async Task<IEnumerable<Ticket>> GetLatestTicketsAsync(int count)
    {
        return await _context.Tickets
            .Include(t => t.Category)
            .Include(t => t.Creator)
            .Include(t => t.Assignee)
            .OrderByDescending(t => t.CreatedAt)
            .Take(count)
            .ToListAsync();
    }

    public async Task<int> CountByStatusAsync(TicketStatus status)
    {
        return await _context.Tickets
            .CountAsync(t => t.Status == status);
    }

    public async Task AddAsync(Ticket ticket)
    {
        await _context.Tickets.AddAsync(ticket);
    }

    public void Update(Ticket ticket)
    {
        _context.Tickets.Update(ticket);
    }

    public void Delete(Ticket ticket)
    {
        _context.Tickets.Remove(ticket);
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }
}
