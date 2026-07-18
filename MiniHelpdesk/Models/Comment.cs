using System.ComponentModel.DataAnnotations;

namespace MiniHelpdesk.Models;

public class Comment
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Comment content is required")]
    [StringLength(2000)]
    public string Content { get; set; } = string.Empty;

    public int TicketId { get; set; }
    public Ticket? Ticket { get; set; }

    public string CreatedBy { get; set; } = string.Empty;
    public ApplicationUser? Creator { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
