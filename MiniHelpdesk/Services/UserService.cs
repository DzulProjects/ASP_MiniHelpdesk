using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MiniHelpdesk.Data;
using MiniHelpdesk.Interfaces;
using MiniHelpdesk.Models;
using MiniHelpdesk.ViewModels.User;

namespace MiniHelpdesk.Services;

public class UserService : IUserService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;
    private readonly ApplicationDbContext _context;
    private readonly ILogger<UserService> _logger;

    public UserService(
        UserManager<ApplicationUser> userManager,
        RoleManager<IdentityRole> roleManager,
        ApplicationDbContext context,
        ILogger<UserService> logger)
    {
        _userManager = userManager;
        _roleManager = roleManager;
        _context = context;
        _logger = logger;
    }

    public async Task<IEnumerable<UserListViewModel>> GetAllUsersAsync()
    {
        try
        {
            var users = await _userManager.Users.ToListAsync();
            var userList = new List<UserListViewModel>();

            foreach (var user in users)
            {
                var roles = await _userManager.GetRolesAsync(user);
                userList.Add(new UserListViewModel
                {
                    Id = user.Id,
                    FirstName = user.FirstName,
                    LastName = user.LastName,
                    Email = user.Email ?? string.Empty,
                    PhoneNumber = user.PhoneNumber,
                    Role = roles.FirstOrDefault() ?? "No Role",
                    CreatedAt = user.CreatedAt,
                    UpdatedAt = user.UpdatedAt
                });
            }

            return userList.OrderBy(u => u.FirstName).ThenBy(u => u.LastName);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving all users");
            throw;
        }
    }

    public async Task<UserDetailViewModel?> GetUserByIdAsync(string userId)
    {
        try
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
                return null;

            var roles = await _userManager.GetRolesAsync(user);
            var ticketsCreated = await _context.Tickets.CountAsync(t => t.CreatedBy == userId);
            var ticketsAssigned = await _context.Tickets.CountAsync(t => t.AssignedTo == userId);

            return new UserDetailViewModel
            {
                Id = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email ?? string.Empty,
                PhoneNumber = user.PhoneNumber,
                Role = roles.FirstOrDefault() ?? "No Role",
                CreatedAt = user.CreatedAt,
                UpdatedAt = user.UpdatedAt,
                TotalTicketsCreated = ticketsCreated,
                TotalTicketsAssigned = ticketsAssigned
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving user with ID {UserId}", userId);
            throw;
        }
    }

    public Task<UserCreateViewModel> GetCreateViewModelAsync()
    {
        return Task.FromResult(new UserCreateViewModel());
    }

    public async Task<UserEditViewModel?> GetEditViewModelAsync(string userId)
    {
        try
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
                return null;

            return new UserEditViewModel
            {
                Id = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email ?? string.Empty,
                PhoneNumber = user.PhoneNumber
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving user edit view model with ID {UserId}", userId);
            throw;
        }
    }

    public Task<UserResetPasswordViewModel> GetResetPasswordViewModelAsync(string userId)
    {
        return Task.FromResult(new UserResetPasswordViewModel { Id = userId });
    }

    public async Task<UserAssignRoleViewModel?> GetAssignRoleViewModelAsync(string userId)
    {
        try
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
                return null;

            var roles = await _userManager.GetRolesAsync(user);

            return new UserAssignRoleViewModel
            {
                Id = user.Id,
                FullName = $"{user.FirstName} {user.LastName}",
                Email = user.Email ?? string.Empty,
                Role = roles.FirstOrDefault() ?? string.Empty
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving user assign role view model with ID {UserId}", userId);
            throw;
        }
    }

    public async Task<string> CreateUserAsync(UserCreateViewModel model)
    {
        try
        {
            var user = new ApplicationUser
            {
                FirstName = model.FirstName,
                LastName = model.LastName,
                Email = model.Email,
                UserName = model.Email,
                PhoneNumber = model.PhoneNumber,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            var result = await _userManager.CreateAsync(user, model.Password);
            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                throw new Exception($"Failed to create user: {errors}");
            }

            if (!string.IsNullOrEmpty(model.Role))
            {
                await _userManager.AddToRoleAsync(user, model.Role);
            }

            _logger.LogInformation("User created with ID {UserId}", user.Id);
            return user.Id;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating user");
            throw;
        }
    }

    public async Task UpdateUserAsync(UserEditViewModel model)
    {
        try
        {
            var user = await _userManager.FindByIdAsync(model.Id);
            if (user == null)
            {
                throw new KeyNotFoundException($"User with ID {model.Id} not found");
            }

            user.FirstName = model.FirstName;
            user.LastName = model.LastName;
            user.Email = model.Email;
            user.UserName = model.Email;
            user.PhoneNumber = model.PhoneNumber;
            user.UpdatedAt = DateTime.UtcNow;

            var result = await _userManager.UpdateAsync(user);
            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                throw new Exception($"Failed to update user: {errors}");
            }

            _logger.LogInformation("User updated with ID {UserId}", user.Id);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating user with ID {UserId}", model.Id);
            throw;
        }
    }

    public async Task ResetPasswordAsync(UserResetPasswordViewModel model)
    {
        try
        {
            var user = await _userManager.FindByIdAsync(model.Id);
            if (user == null)
            {
                throw new KeyNotFoundException($"User with ID {model.Id} not found");
            }

            var token = await _userManager.GeneratePasswordResetTokenAsync(user);
            var result = await _userManager.ResetPasswordAsync(user, token, model.NewPassword);

            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                throw new Exception($"Failed to reset password: {errors}");
            }

            _logger.LogInformation("Password reset for user with ID {UserId}", user.Id);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error resetting password for user with ID {UserId}", model.Id);
            throw;
        }
    }

    public async Task AssignRoleAsync(UserAssignRoleViewModel model)
    {
        try
        {
            var user = await _userManager.FindByIdAsync(model.Id);
            if (user == null)
            {
                throw new KeyNotFoundException($"User with ID {model.Id} not found");
            }

            var currentRoles = await _userManager.GetRolesAsync(user);
            if (currentRoles.Any())
            {
                await _userManager.RemoveFromRolesAsync(user, currentRoles);
            }

            if (!string.IsNullOrEmpty(model.Role))
            {
                await _userManager.AddToRoleAsync(user, model.Role);
            }

            _logger.LogInformation("Role assigned to user with ID {UserId}: {Role}", user.Id, model.Role);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error assigning role to user with ID {UserId}", model.Id);
            throw;
        }
    }

    public async Task<bool> DeleteUserAsync(string userId)
    {
        try
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                return false;
            }

            var result = await _userManager.DeleteAsync(user);
            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                throw new Exception($"Failed to delete user: {errors}");
            }

            _logger.LogInformation("User deleted with ID {UserId}", userId);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting user with ID {UserId}", userId);
            throw;
        }
    }

    public async Task<bool> IsLastAdminAsync(string userId)
    {
        try
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
                return false;

            var isInAdminRole = await _userManager.IsInRoleAsync(user, Roles.Admin);
            if (!isInAdminRole)
                return false;

            var adminUsers = await _userManager.GetUsersInRoleAsync(Roles.Admin);
            return adminUsers.Count == 1;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error checking if user is last admin with ID {UserId}", userId);
            throw;
        }
    }

    public async Task<bool> UserExistsAsync(string email)
    {
        try
        {
            var user = await _userManager.FindByEmailAsync(email);
            return user != null;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error checking if user exists with email {Email}", email);
            throw;
        }
    }

    public async Task<bool> UserExistsAsync(string email, string excludeUserId)
    {
        try
        {
            var user = await _userManager.FindByEmailAsync(email);
            return user != null && user.Id != excludeUserId;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error checking if user exists with email {Email}", email);
            throw;
        }
    }
}
