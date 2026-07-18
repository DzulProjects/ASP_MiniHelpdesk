using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using MiniHelpdesk.Data;
using MiniHelpdesk.Models;
using MiniHelpdesk.Services;
using MiniHelpdesk.ViewModels.User;
using Moq;

namespace MiniHelpdesk.Tests.Services;

public class UserServiceTests
{
    private readonly ApplicationDbContext _context;
    private readonly UserService _service;
    private readonly Mock<UserManager<ApplicationUser>> _userManagerMock;
    private readonly Mock<RoleManager<IdentityRole>> _roleManagerMock;
    private readonly Mock<ILogger<UserService>> _loggerMock;

    public UserServiceTests()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new ApplicationDbContext(options);
        
        var userStore = new Mock<IUserStore<ApplicationUser>>();
        _userManagerMock = new Mock<UserManager<ApplicationUser>>(
            userStore.Object, null, null, null, null, null, null, null, null);
        
        var roleStore = new Mock<IRoleStore<IdentityRole>>();
        _roleManagerMock = new Mock<RoleManager<IdentityRole>>(
            roleStore.Object, null, null, null, null);
        
        _loggerMock = new Mock<ILogger<UserService>>();
        _service = new UserService(
            _userManagerMock.Object, 
            _roleManagerMock.Object, 
            _context, 
            _loggerMock.Object);
    }

    [Fact]
    public async Task GetUserByIdAsync_ExistingUser_ReturnsUser()
    {
        // Arrange
        var user = new ApplicationUser
        {
            Id = "user1",
            FirstName = "John",
            LastName = "Doe",
            Email = "john@example.com",
            UserName = "john@example.com",
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _userManagerMock.Setup(x => x.FindByIdAsync("user1"))
            .ReturnsAsync(user);
        _userManagerMock.Setup(x => x.GetRolesAsync(user))
            .ReturnsAsync(new List<string> { "Admin" });

        // Act
        var result = await _service.GetUserByIdAsync("user1");

        // Assert
        Assert.NotNull(result);
        Assert.Equal("John", result.FirstName);
        Assert.Equal("Doe", result.LastName);
        Assert.Equal("john@example.com", result.Email);
        Assert.Equal("Admin", result.Role);
    }

    [Fact]
    public async Task GetUserByIdAsync_NonExistingUser_ReturnsNull()
    {
        // Arrange
        _userManagerMock.Setup(x => x.FindByIdAsync("nonexistent"))
            .ReturnsAsync((ApplicationUser?)null);

        // Act
        var result = await _service.GetUserByIdAsync("nonexistent");

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task CreateUserAsync_ValidUser_CreatesSuccessfully()
    {
        // Arrange
        var model = new UserCreateViewModel
        {
            FirstName = "Jane",
            LastName = "Smith",
            Email = "jane@example.com",
            Password = "Password123!",
            Role = "Staff"
        };

        _userManagerMock.Setup(x => x.CreateAsync(It.IsAny<ApplicationUser>(), "Password123!"))
            .ReturnsAsync(IdentityResult.Success);
        _userManagerMock.Setup(x => x.AddToRoleAsync(It.IsAny<ApplicationUser>(), "Staff"))
            .ReturnsAsync(IdentityResult.Success);

        // Act
        var userId = await _service.CreateUserAsync(model);

        // Assert
        Assert.NotNull(userId);
        _userManagerMock.Verify(x => x.CreateAsync(It.IsAny<ApplicationUser>(), "Password123!"), Times.Once);
        _userManagerMock.Verify(x => x.AddToRoleAsync(It.IsAny<ApplicationUser>(), "Staff"), Times.Once);
    }

    [Fact]
    public async Task CreateUserAsync_FailedCreation_ThrowsException()
    {
        // Arrange
        var model = new UserCreateViewModel
        {
            FirstName = "Jane",
            LastName = "Smith",
            Email = "jane@example.com",
            Password = "weak",
            Role = "Staff"
        };

        _userManagerMock.Setup(x => x.CreateAsync(It.IsAny<ApplicationUser>(), "weak"))
            .ReturnsAsync(IdentityResult.Failed(new IdentityError { Description = "Password too weak" }));

        // Act & Assert
        await Assert.ThrowsAsync<Exception>(() => _service.CreateUserAsync(model));
    }

    [Fact]
    public async Task UpdateUserAsync_ExistingUser_UpdatesSuccessfully()
    {
        // Arrange
        var user = new ApplicationUser
        {
            Id = "user1",
            FirstName = "John",
            LastName = "Doe",
            Email = "john@example.com",
            UserName = "john@example.com"
        };

        var model = new UserEditViewModel
        {
            Id = "user1",
            FirstName = "John",
            LastName = "Updated",
            Email = "john.updated@example.com",
            PhoneNumber = "1234567890"
        };

        _userManagerMock.Setup(x => x.FindByIdAsync("user1"))
            .ReturnsAsync(user);
        _userManagerMock.Setup(x => x.UpdateAsync(It.IsAny<ApplicationUser>()))
            .ReturnsAsync(IdentityResult.Success);

        // Act
        await _service.UpdateUserAsync(model);

        // Assert
        _userManagerMock.Verify(x => x.UpdateAsync(It.Is<ApplicationUser>(
            u => u.FirstName == "John" && 
                 u.LastName == "Updated" && 
                 u.Email == "john.updated@example.com")), Times.Once);
    }

    [Fact]
    public async Task UpdateUserAsync_NonExistingUser_ThrowsException()
    {
        // Arrange
        var model = new UserEditViewModel
        {
            Id = "nonexistent",
            FirstName = "John",
            LastName = "Doe",
            Email = "john@example.com"
        };

        _userManagerMock.Setup(x => x.FindByIdAsync("nonexistent"))
            .ReturnsAsync((ApplicationUser?)null);

        // Act & Assert
        await Assert.ThrowsAsync<KeyNotFoundException>(() => _service.UpdateUserAsync(model));
    }

    [Fact]
    public async Task DeleteUserAsync_ExistingUser_DeletesSuccessfully()
    {
        // Arrange
        var user = new ApplicationUser { Id = "user1" };

        _userManagerMock.Setup(x => x.FindByIdAsync("user1"))
            .ReturnsAsync(user);
        _userManagerMock.Setup(x => x.DeleteAsync(user))
            .ReturnsAsync(IdentityResult.Success);

        // Act
        var result = await _service.DeleteUserAsync("user1");

        // Assert
        Assert.True(result);
        _userManagerMock.Verify(x => x.DeleteAsync(user), Times.Once);
    }

    [Fact]
    public async Task DeleteUserAsync_NonExistingUser_ReturnsFalse()
    {
        // Arrange
        _userManagerMock.Setup(x => x.FindByIdAsync("nonexistent"))
            .ReturnsAsync((ApplicationUser?)null);

        // Act
        var result = await _service.DeleteUserAsync("nonexistent");

        // Assert
        Assert.False(result);
    }

    [Fact]
    public async Task AssignRoleAsync_ValidAssignment_AssignsSuccessfully()
    {
        // Arrange
        var user = new ApplicationUser { Id = "user1" };
        var model = new UserAssignRoleViewModel
        {
            Id = "user1",
            Role = "Admin"
        };

        _userManagerMock.Setup(x => x.FindByIdAsync("user1"))
            .ReturnsAsync(user);
        _userManagerMock.Setup(x => x.GetRolesAsync(user))
            .ReturnsAsync(new List<string> { "Staff" });
        _userManagerMock.Setup(x => x.RemoveFromRolesAsync(user, It.IsAny<IEnumerable<string>>()))
            .ReturnsAsync(IdentityResult.Success);
        _userManagerMock.Setup(x => x.AddToRoleAsync(user, "Admin"))
            .ReturnsAsync(IdentityResult.Success);

        // Act
        await _service.AssignRoleAsync(model);

        // Assert
        _userManagerMock.Verify(x => x.RemoveFromRolesAsync(user, It.IsAny<IEnumerable<string>>()), Times.Once);
        _userManagerMock.Verify(x => x.AddToRoleAsync(user, "Admin"), Times.Once);
    }

    [Fact]
    public async Task AssignRoleAsync_NonExistingUser_ThrowsException()
    {
        // Arrange
        var model = new UserAssignRoleViewModel
        {
            Id = "nonexistent",
            Role = "Admin"
        };

        _userManagerMock.Setup(x => x.FindByIdAsync("nonexistent"))
            .ReturnsAsync((ApplicationUser?)null);

        // Act & Assert
        await Assert.ThrowsAsync<KeyNotFoundException>(() => _service.AssignRoleAsync(model));
    }

    [Fact]
    public async Task ResetPasswordAsync_ValidReset_ResetsSuccessfully()
    {
        // Arrange
        var user = new ApplicationUser { Id = "user1" };
        var model = new UserResetPasswordViewModel
        {
            Id = "user1",
            NewPassword = "NewPassword123!"
        };

        _userManagerMock.Setup(x => x.FindByIdAsync("user1"))
            .ReturnsAsync(user);
        _userManagerMock.Setup(x => x.GeneratePasswordResetTokenAsync(user))
            .ReturnsAsync("reset-token");
        _userManagerMock.Setup(x => x.ResetPasswordAsync(user, "reset-token", "NewPassword123!"))
            .ReturnsAsync(IdentityResult.Success);

        // Act
        await _service.ResetPasswordAsync(model);

        // Assert
        _userManagerMock.Verify(x => x.ResetPasswordAsync(user, "reset-token", "NewPassword123!"), Times.Once);
    }

    [Fact]
    public async Task ResetPasswordAsync_NonExistingUser_ThrowsException()
    {
        // Arrange
        var model = new UserResetPasswordViewModel
        {
            Id = "nonexistent",
            NewPassword = "NewPassword123!"
        };

        _userManagerMock.Setup(x => x.FindByIdAsync("nonexistent"))
            .ReturnsAsync((ApplicationUser?)null);

        // Act & Assert
        await Assert.ThrowsAsync<KeyNotFoundException>(() => _service.ResetPasswordAsync(model));
    }

    [Fact]
    public async Task IsLastAdminAsync_SingleAdmin_ReturnsTrue()
    {
        // Arrange
        var user = new ApplicationUser { Id = "user1" };
        var adminUsers = new List<ApplicationUser> { user };

        _userManagerMock.Setup(x => x.FindByIdAsync("user1"))
            .ReturnsAsync(user);
        _userManagerMock.Setup(x => x.IsInRoleAsync(user, Roles.Admin))
            .ReturnsAsync(true);
        _userManagerMock.Setup(x => x.GetUsersInRoleAsync(Roles.Admin))
            .ReturnsAsync(adminUsers);

        // Act
        var result = await _service.IsLastAdminAsync("user1");

        // Assert
        Assert.True(result);
    }

    [Fact]
    public async Task IsLastAdminAsync_MultipleAdmins_ReturnsFalse()
    {
        // Arrange
        var user = new ApplicationUser { Id = "user1" };
        var adminUsers = new List<ApplicationUser> 
        { 
            user, 
            new ApplicationUser { Id = "user2" } 
        };

        _userManagerMock.Setup(x => x.FindByIdAsync("user1"))
            .ReturnsAsync(user);
        _userManagerMock.Setup(x => x.IsInRoleAsync(user, Roles.Admin))
            .ReturnsAsync(true);
        _userManagerMock.Setup(x => x.GetUsersInRoleAsync(Roles.Admin))
            .ReturnsAsync(adminUsers);

        // Act
        var result = await _service.IsLastAdminAsync("user1");

        // Assert
        Assert.False(result);
    }

    [Fact]
    public async Task IsLastAdminAsync_NonAdminUser_ReturnsFalse()
    {
        // Arrange
        var user = new ApplicationUser { Id = "user1" };

        _userManagerMock.Setup(x => x.FindByIdAsync("user1"))
            .ReturnsAsync(user);
        _userManagerMock.Setup(x => x.IsInRoleAsync(user, Roles.Admin))
            .ReturnsAsync(false);

        // Act
        var result = await _service.IsLastAdminAsync("user1");

        // Assert
        Assert.False(result);
    }

    [Fact]
    public async Task UserExistsAsync_ExistingEmail_ReturnsTrue()
    {
        // Arrange
        var user = new ApplicationUser { Id = "user1", Email = "existing@example.com" };

        _userManagerMock.Setup(x => x.FindByEmailAsync("existing@example.com"))
            .ReturnsAsync(user);

        // Act
        var result = await _service.UserExistsAsync("existing@example.com");

        // Assert
        Assert.True(result);
    }

    [Fact]
    public async Task UserExistsAsync_NonExistingEmail_ReturnsFalse()
    {
        // Arrange
        _userManagerMock.Setup(x => x.FindByEmailAsync("nonexistent@example.com"))
            .ReturnsAsync((ApplicationUser?)null);

        // Act
        var result = await _service.UserExistsAsync("nonexistent@example.com");

        // Assert
        Assert.False(result);
    }

    [Fact]
    public async Task UserExistsAsync_WithExcludeId_ReturnsFalseForSameUser()
    {
        // Arrange
        var user = new ApplicationUser { Id = "user1", Email = "existing@example.com" };

        _userManagerMock.Setup(x => x.FindByEmailAsync("existing@example.com"))
            .ReturnsAsync(user);

        // Act
        var result = await _service.UserExistsAsync("existing@example.com", "user1");

        // Assert
        Assert.False(result);
    }

    [Fact]
    public async Task UserExistsAsync_WithExcludeId_ReturnsTrueForDifferentUser()
    {
        // Arrange
        var user = new ApplicationUser { Id = "user1", Email = "existing@example.com" };

        _userManagerMock.Setup(x => x.FindByEmailAsync("existing@example.com"))
            .ReturnsAsync(user);

        // Act
        var result = await _service.UserExistsAsync("existing@example.com", "user2");

        // Assert
        Assert.True(result);
    }
}
