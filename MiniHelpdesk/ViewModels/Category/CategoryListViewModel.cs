namespace MiniHelpdesk.ViewModels.Category;

public class CategoryListViewModel
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int TicketCount { get; set; }
    public DateTime CreatedAt { get; set; }
}
