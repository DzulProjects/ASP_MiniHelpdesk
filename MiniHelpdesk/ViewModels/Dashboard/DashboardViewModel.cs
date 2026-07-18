namespace MiniHelpdesk.ViewModels.Dashboard;

public class DashboardViewModel
{
    public int OpenTickets { get; set; }
    public int InProgressTickets { get; set; }
    public int ResolvedTickets { get; set; }
    public int ClosedTickets { get; set; }
    public int TotalTickets { get; set; }
    public List<MiniHelpdesk.Models.Ticket> LatestTickets { get; set; } = new();
}
