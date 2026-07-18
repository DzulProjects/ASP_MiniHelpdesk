using System.ComponentModel.DataAnnotations;
using MiniHelpdesk.Models.Enums;

namespace MiniHelpdesk.Models;

public class Ticket
{
    public int Id { get; set; }

    [StringLength(20)]
    public string TicketNo { get; set; } = string.Empty;

    [Required(ErrorMessage = "Title is required")]
    [StringLength(200)]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Description is required")]
    [StringLength(2000)]
    public string Description { get; set; } = string.Empty;

    public int CategoryId { get; set; }
    public Category? Category { get; set; }

    public TicketPriority Priority { get; set; } = TicketPriority.Medium;
    public TicketStatus Status { get; set; } = TicketStatus.Open;

    public string CreatedBy { get; set; } = string.Empty;
    public ApplicationUser? Creator { get; set; }

    public string? AssignedTo { get; set; }
    public ApplicationUser? Assignee { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    // Navigation
    public List<Comment> Comments { get; set; } = new();
}
