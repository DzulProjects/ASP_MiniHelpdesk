using System.ComponentModel.DataAnnotations;

namespace MiniHelpdesk.ViewModels.User;

public class UserAssignRoleViewModel
{
    public string Id { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Role is required")]
    [Display(Name = "Role")]
    public string Role { get; set; } = string.Empty;
}
