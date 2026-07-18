using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniHelpdesk.Data;
using MiniHelpdesk.Interfaces;
using MiniHelpdesk.ViewModels.User;

namespace MiniHelpdesk.Controllers;

[Authorize(Roles = Roles.Admin)]
public class UserController : Controller
{
    private readonly IUserService _userService;
    private readonly ILogger<UserController> _logger;

    public UserController(IUserService userService, ILogger<UserController> logger)
    {
        _userService = userService;
        _logger = logger;
    }

    // GET: User
    public async Task<IActionResult> Index()
    {
        try
        {
            var users = await _userService.GetAllUsersAsync();
            return View(users);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading users");
            TempData["ErrorMessage"] = "Failed to load users. Please try again.";
            return View(new List<UserListViewModel>());
        }
    }

    // GET: User/Details/5
    public async Task<IActionResult> Details(string id)
    {
        try
        {
            var user = await _userService.GetUserByIdAsync(id);
            if (user == null)
            {
                return NotFound();
            }
            return View(user);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading user details for ID {UserId}", id);
            TempData["ErrorMessage"] = "Failed to load user details.";
            return RedirectToAction(nameof(Index));
        }
    }

    // GET: User/Create
    public async Task<IActionResult> Create()
    {
        var model = await _userService.GetCreateViewModelAsync();
        return View(model);
    }

    // POST: User/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(UserCreateViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        try
        {
            // Check if email already exists
            if (await _userService.UserExistsAsync(model.Email))
            {
                ModelState.AddModelError("Email", "A user with this email already exists.");
                return View(model);
            }

            var userId = await _userService.CreateUserAsync(model);
            TempData["SuccessMessage"] = "User created successfully!";
            _logger.LogInformation("User created: {UserId}", userId);
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating user");
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(model);
        }
    }

    // GET: User/Edit/5
    public async Task<IActionResult> Edit(string id)
    {
        try
        {
            var model = await _userService.GetEditViewModelAsync(id);
            if (model == null)
            {
                return NotFound();
            }
            return View(model);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading user edit form for ID {UserId}", id);
            TempData["ErrorMessage"] = "Failed to load user for editing.";
            return RedirectToAction(nameof(Index));
        }
    }

    // POST: User/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(string id, UserEditViewModel model)
    {
        if (id != model.Id)
        {
            return BadRequest();
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        try
        {
            // Check if email is changed and already exists
            if (await _userService.UserExistsAsync(model.Email, id))
            {
                ModelState.AddModelError("Email", "A user with this email already exists.");
                return View(model);
            }

            await _userService.UpdateUserAsync(model);
            TempData["SuccessMessage"] = "User updated successfully!";
            _logger.LogInformation("User updated: {UserId}", id);
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating user with ID {UserId}", id);
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(model);
        }
    }

    // GET: User/ResetPassword/5
    public async Task<IActionResult> ResetPassword(string id)
    {
        try
        {
            var model = await _userService.GetResetPasswordViewModelAsync(id);
            return View(model);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading reset password form for ID {UserId}", id);
            TempData["ErrorMessage"] = "Failed to load user for password reset.";
            return RedirectToAction(nameof(Index));
        }
    }

    // POST: User/ResetPassword/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ResetPassword(string id, UserResetPasswordViewModel model)
    {
        if (id != model.Id)
        {
            return BadRequest();
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        try
        {
            await _userService.ResetPasswordAsync(model);
            TempData["SuccessMessage"] = "Password reset successfully!";
            _logger.LogInformation("Password reset for user: {UserId}", id);
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error resetting password for user with ID {UserId}", id);
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(model);
        }
    }

    // GET: User/AssignRole/5
    public async Task<IActionResult> AssignRole(string id)
    {
        try
        {
            var model = await _userService.GetAssignRoleViewModelAsync(id);
            if (model == null)
            {
                return NotFound();
            }
            return View(model);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading assign role form for ID {UserId}", id);
            TempData["ErrorMessage"] = "Failed to load user for role assignment.";
            return RedirectToAction(nameof(Index));
        }
    }

    // POST: User/AssignRole/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AssignRole(string id, UserAssignRoleViewModel model)
    {
        if (id != model.Id)
        {
            return BadRequest();
        }

        if (!ModelState.IsValid)
        {
            // Reload user info
            var currentModel = await _userService.GetAssignRoleViewModelAsync(id);
            if (currentModel != null)
            {
                model.FullName = currentModel.FullName;
                model.Email = currentModel.Email;
            }
            return View(model);
        }

        try
        {
            await _userService.AssignRoleAsync(model);
            TempData["SuccessMessage"] = "Role assigned successfully!";
            _logger.LogInformation("Role assigned to user {UserId}: {Role}", id, model.Role);
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error assigning role to user with ID {UserId}", id);
            ModelState.AddModelError(string.Empty, ex.Message);

            // Reload user info
            var currentModel = await _userService.GetAssignRoleViewModelAsync(id);
            if (currentModel != null)
            {
                model.FullName = currentModel.FullName;
                model.Email = currentModel.Email;
            }
            return View(model);
        }
    }

    // GET: User/Delete/5
    public async Task<IActionResult> Delete(string id)
    {
        try
        {
            var user = await _userService.GetUserByIdAsync(id);
            if (user == null)
            {
                return NotFound();
            }

            // Check if this is the last admin
            var isLastAdmin = await _userService.IsLastAdminAsync(id);
            ViewBag.IsLastAdmin = isLastAdmin;

            return View(user);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading user delete confirmation for ID {UserId}", id);
            TempData["ErrorMessage"] = "Failed to load user for deletion.";
            return RedirectToAction(nameof(Index));
        }
    }

    // POST: User/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(string id)
    {
        try
        {
            // Check if this is the last admin
            if (await _userService.IsLastAdminAsync(id))
            {
                TempData["ErrorMessage"] = "Cannot delete the last administrator. Please assign another user as admin first.";
                return RedirectToAction(nameof(Delete), new { id });
            }

            var result = await _userService.DeleteUserAsync(id);
            if (!result)
            {
                return NotFound();
            }

            TempData["SuccessMessage"] = "User deleted successfully!";
            _logger.LogInformation("User deleted: {UserId}", id);
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting user with ID {UserId}", id);
            TempData["ErrorMessage"] = ex.Message;
            return RedirectToAction(nameof(Delete), new { id });
        }
    }
}
