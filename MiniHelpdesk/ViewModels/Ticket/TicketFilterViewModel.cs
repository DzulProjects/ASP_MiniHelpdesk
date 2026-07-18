using MiniHelpdesk.Models.Enums;

namespace MiniHelpdesk.ViewModels.Ticket;

public class TicketFilterViewModel
{
    public string? SearchTerm { get; set; }
    public TicketStatus? Status { get; set; }
    public TicketPriority? Priority { get; set; }
    public int? CategoryId { get; set; }
}
