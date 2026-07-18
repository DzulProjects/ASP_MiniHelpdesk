using Microsoft.EntityFrameworkCore;
using MiniHelpdesk.Data;
using MiniHelpdesk.Interfaces;
using MiniHelpdesk.Models;
using MiniHelpdesk.ViewModels.Category;

namespace MiniHelpdesk.Services;

public class CategoryService : ICategoryService
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<CategoryService> _logger;

    public CategoryService(ApplicationDbContext context, ILogger<CategoryService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<IEnumerable<CategoryListViewModel>> GetAllCategoriesAsync()
    {
        try
        {
            return await _context.Categories
                .Include(c => c.Tickets)
                .Select(c => new CategoryListViewModel
                {
                    Id = c.Id,
                    Name = c.Name,
                    Description = c.Description,
                    TicketCount = c.Tickets.Count,
                    CreatedAt = c.CreatedAt
                })
                .OrderBy(c => c.Name)
                .ToListAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving all categories");
            throw;
        }
    }

    public async Task<CategoryDetailViewModel?> GetCategoryByIdAsync(int id)
    {
        try
        {
            var category = await _context.Categories
                .Include(c => c.Tickets)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (category == null)
                return null;

            return new CategoryDetailViewModel
            {
                Id = category.Id,
                Name = category.Name,
                Description = category.Description,
                CreatedAt = category.CreatedAt,
                UpdatedAt = category.UpdatedAt,
                TicketCount = category.Tickets.Count
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving category with ID {CategoryId}", id);
            throw;
        }
    }

    public Task<CategoryCreateViewModel> GetCreateViewModelAsync()
    {
        return Task.FromResult(new CategoryCreateViewModel());
    }

    public async Task<CategoryEditViewModel?> GetEditViewModelAsync(int id)
    {
        try
        {
            var category = await _context.Categories.FindAsync(id);
            if (category == null)
                return null;

            return new CategoryEditViewModel
            {
                Id = category.Id,
                Name = category.Name,
                Description = category.Description
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving category edit view model with ID {CategoryId}", id);
            throw;
        }
    }

    public async Task<bool> CategoryExistsAsync(string name)
    {
        try
        {
            return await _context.Categories
                .AnyAsync(c => c.Name.ToLower() == name.ToLower());
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error checking if category exists with name {CategoryName}", name);
            throw;
        }
    }

    public async Task<bool> CategoryExistsAsync(int id)
    {
        try
        {
            return await _context.Categories.AnyAsync(c => c.Id == id);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error checking if category exists with ID {CategoryId}", id);
            throw;
        }
    }

    public async Task<bool> HasTicketsAsync(int categoryId)
    {
        try
        {
            return await _context.Tickets.AnyAsync(t => t.CategoryId == categoryId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error checking if category has tickets with ID {CategoryId}", categoryId);
            throw;
        }
    }

    public async Task<int> CreateCategoryAsync(CategoryCreateViewModel model)
    {
        try
        {
            var category = new Category
            {
                Name = model.Name,
                Description = model.Description,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _context.Categories.Add(category);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Category created with ID {CategoryId}", category.Id);
            return category.Id;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating category");
            throw;
        }
    }

    public async Task UpdateCategoryAsync(CategoryEditViewModel model)
    {
        try
        {
            var category = await _context.Categories.FindAsync(model.Id);
            if (category == null)
            {
                throw new KeyNotFoundException($"Category with ID {model.Id} not found");
            }

            category.Name = model.Name;
            category.Description = model.Description;
            category.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            _logger.LogInformation("Category updated with ID {CategoryId}", category.Id);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating category with ID {CategoryId}", model.Id);
            throw;
        }
    }

    public async Task DeleteCategoryAsync(int id)
    {
        try
        {
            var category = await _context.Categories.FindAsync(id);
            if (category == null)
            {
                throw new KeyNotFoundException($"Category with ID {id} not found");
            }

            _context.Categories.Remove(category);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Category deleted with ID {CategoryId}", id);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting category with ID {CategoryId}", id);
            throw;
        }
    }
}
