using MiniHelpdesk.ViewModels.User;

namespace MiniHelpdesk.Interfaces;

public interface IUserService
{
    Task<IEnumerable<UserListViewModel>> GetAllUsersAsync();
    Task<UserDetailViewModel?> GetUserByIdAsync(string userId);
    Task<UserCreateViewModel> GetCreateViewModelAsync();
    Task<UserEditViewModel?> GetEditViewModelAsync(string userId);
    Task<UserResetPasswordViewModel> GetResetPasswordViewModelAsync(string userId);
    Task<UserAssignRoleViewModel?> GetAssignRoleViewModelAsync(string userId);
    Task<string> CreateUserAsync(UserCreateViewModel model);
    Task UpdateUserAsync(UserEditViewModel model);
    Task ResetPasswordAsync(UserResetPasswordViewModel model);
    Task AssignRoleAsync(UserAssignRoleViewModel model);
    Task<bool> DeleteUserAsync(string userId);
    Task<bool> IsLastAdminAsync(string userId);
    Task<bool> UserExistsAsync(string email);
    Task<bool> UserExistsAsync(string email, string excludeUserId);
}
