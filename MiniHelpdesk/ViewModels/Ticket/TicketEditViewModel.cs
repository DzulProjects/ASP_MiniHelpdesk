using System.ComponentModel.DataAnnotations;
using MiniHelpdesk.Models.Enums;

namespace MiniHelpdesk.ViewModels.Ticket;

public class TicketEditViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Title is required")]
    [StringLength(200, ErrorMessage = "Title cannot exceed 200 characters")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Description is required")]
    [StringLength(2000, ErrorMessage = "Description cannot exceed 2000 characters")]
    public string Description { get; set; } = string.Empty;

    [Required(ErrorMessage = "Category is required")]
    public int CategoryId { get; set; }

    [Required(ErrorMessage = "Priority is required")]
    public TicketPriority Priority { get; set; }

    [Required(ErrorMessage = "Status is required")]
    public TicketStatus Status { get; set; }

    public string? AssignedTo { get; set; }

    public List<Microsoft.AspNetCore.Mvc.Rendering.SelectListItem> Categories { get; set; } = new();
    public List<Microsoft.AspNetCore.Mvc.Rendering.SelectListItem> StaffMembers { get; set; } = new();
}
