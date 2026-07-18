using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MiniHelpdesk.Data;
using MiniHelpdesk.Interfaces;
using MiniHelpdesk.Models;
using MiniHelpdesk.Models.Enums;
using MiniHelpdesk.ViewModels.Ticket;

namespace MiniHelpdesk.Services;

public class TicketService : ITicketService
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public TicketService(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    public async Task<TicketListViewModel> GetTicketsAsync(TicketFilterViewModel filter)
    {
        var query = _context.Tickets
            .Include(t => t.Category)
            .Include(t => t.Creator)
            .Include(t => t.Assignee)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(filter.SearchTerm))
        {
            query = query.Where(t =>
                t.Title.Contains(filter.SearchTerm) ||
                t.Description.Contains(filter.SearchTerm) ||
                t.TicketNo.Contains(filter.SearchTerm));
        }

        if (filter.Status.HasValue)
        {
            query = query.Where(t => t.Status == filter.Status.Value);
        }

        if (filter.Priority.HasValue)
        {
            query = query.Where(t => t.Priority == filter.Priority.Value);
        }

        if (filter.CategoryId.HasValue)
        {
            query = query.Where(t => t.CategoryId == filter.CategoryId.Value);
        }

        var tickets = await query.OrderByDescending(t => t.CreatedAt).ToListAsync();

        return new TicketListViewModel
        {
            Tickets = tickets,
            Filter = filter
        };
    }

    public async Task<TicketDetailViewModel?> GetTicketDetailAsync(int id)
    {
        var ticket = await _context.Tickets
            .Include(t => t.Category)
            .Include(t => t.Creator)
            .Include(t => t.Assignee)
            .Include(t => t.Comments)
                .ThenInclude(c => c.Creator)
            .FirstOrDefaultAsync(t => t.Id == id);

        if (ticket == null) return null;

        return new TicketDetailViewModel
        {
            Ticket = ticket,
            Comments = ticket.Comments.OrderBy(c => c.CreatedAt).ToList()
        };
    }

    public async Task<TicketCreateViewModel> GetCreateViewModelAsync()
    {
        var categories = await _context.Categories
            .OrderBy(c => c.Name)
            .Select(c => new SelectListItem
            {
                Value = c.Id.ToString(),
                Text = c.Name
            })
            .ToListAsync();

        return new TicketCreateViewModel
        {
            Categories = categories
        };
    }

    public async Task<TicketEditViewModel?> GetEditViewModelAsync(int id)
    {
        var ticket = await _context.Tickets.FindAsync(id);
        if (ticket == null) return null;

        var categories = await _context.Categories
            .OrderBy(c => c.Name)
            .Select(c => new SelectListItem
            {
                Value = c.Id.ToString(),
                Text = c.Name
            })
            .ToListAsync();

        var staffMembers = await _userManager.GetUsersInRoleAsync("Staff");
        var staffList = staffMembers
            .Select(s => new SelectListItem
            {
                Value = s.Id,
                Text = $"{s.FirstName} {s.LastName} ({s.Email})"
            })
            .ToList();

        staffList.Insert(0, new SelectListItem { Value = "", Text = "-- Unassigned --" });

        return new TicketEditViewModel
        {
            Id = ticket.Id,
            Title = ticket.Title,
            Description = ticket.Description,
            CategoryId = ticket.CategoryId,
            Priority = ticket.Priority,
            Status = ticket.Status,
            AssignedTo = ticket.AssignedTo,
            Categories = categories,
            StaffMembers = staffList
        };
    }

    public async Task<string> CreateTicketAsync(TicketCreateViewModel model, string userId)
    {
        var ticketNo = await GenerateTicketNumberAsync();

        var ticket = new Ticket
        {
            TicketNo = ticketNo,
            Title = model.Title,
            Description = model.Description,
            CategoryId = model.CategoryId,
            Priority = model.Priority,
            Status = TicketStatus.Open,
            CreatedBy = userId,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _context.Tickets.Add(ticket);
        await _context.SaveChangesAsync();

        return ticketNo;
    }

    public async Task UpdateTicketAsync(TicketEditViewModel model, string userId)
    {
        var ticket = await _context.Tickets.FindAsync(model.Id);
        if (ticket == null) throw new Exception("Ticket not found");

        ticket.Title = model.Title;
        ticket.Description = model.Description;
        ticket.CategoryId = model.CategoryId;
        ticket.Priority = model.Priority;
        ticket.Status = model.Status;
        ticket.AssignedTo = model.AssignedTo;
        ticket.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
    }

    public async Task DeleteTicketAsync(int id)
    {
        var ticket = await _context.Tickets.FindAsync(id);
        if (ticket == null) throw new Exception("Ticket not found");

        _context.Tickets.Remove(ticket);
        await _context.SaveChangesAsync();
    }

    public async Task ChangeStatusAsync(int id, string status, string userId)
    {
        var ticket = await _context.Tickets.FindAsync(id);
        if (ticket == null) throw new Exception("Ticket not found");

        if (Enum.TryParse<TicketStatus>(status, out var newStatus))
        {
            ticket.Status = newStatus;
            ticket.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
        }
    }

    public async Task AssignTicketAsync(int id, string? assignedToUserId)
    {
        var ticket = await _context.Tickets.FindAsync(id);
        if (ticket == null) throw new Exception("Ticket not found");

        ticket.AssignedTo = assignedToUserId;
        ticket.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();
    }

    private async Task<string> GenerateTicketNumberAsync()
    {
        var date = DateTime.UtcNow;
        var datePrefix = $"TKT-{date:yyyyMMdd}";

        var lastTicket = await _context.Tickets
            .Where(t => t.TicketNo.StartsWith(datePrefix))
            .OrderByDescending(t => t.TicketNo)
            .FirstOrDefaultAsync();

        var sequence = 1;
        if (lastTicket != null)
        {
            var lastSequence = lastTicket.TicketNo.Split('-').LastOrDefault();
            if (int.TryParse(lastSequence, out var parsed))
            {
                sequence = parsed + 1;
            }
        }

        return $"{datePrefix}-{sequence:D4}";
    }
}
