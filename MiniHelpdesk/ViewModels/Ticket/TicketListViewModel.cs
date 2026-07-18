namespace MiniHelpdesk.ViewModels.Ticket;

public class TicketListViewModel
{
    public List<MiniHelpdesk.Models.Ticket> Tickets { get; set; } = new();
    public TicketFilterViewModel Filter { get; set; } = new();
}
