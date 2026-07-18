namespace MiniHelpdesk.ViewModels.Ticket;

public class TicketDetailViewModel
{
    public MiniHelpdesk.Models.Ticket Ticket { get; set; } = null!;
    public List<MiniHelpdesk.Models.Comment> Comments { get; set; } = new();
    public string NewComment { get; set; } = string.Empty;
}
