using MiniHelpdesk.ViewModels.Ticket;

namespace MiniHelpdesk.Interfaces;

public interface ITicketService
{
    Task<TicketListViewModel> GetTicketsAsync(TicketFilterViewModel filter);
    Task<TicketDetailViewModel?> GetTicketDetailAsync(int id);
    Task<TicketCreateViewModel> GetCreateViewModelAsync();
    Task<TicketEditViewModel?> GetEditViewModelAsync(int id);
    Task<string> CreateTicketAsync(TicketCreateViewModel model, string userId);
    Task UpdateTicketAsync(TicketEditViewModel model, string userId);
    Task DeleteTicketAsync(int id);
    Task ChangeStatusAsync(int id, string status, string userId);
    Task AssignTicketAsync(int id, string? assignedToUserId);
}
