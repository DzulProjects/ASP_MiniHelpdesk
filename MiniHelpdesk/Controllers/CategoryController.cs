using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniHelpdesk.Interfaces;
using MiniHelpdesk.ViewModels.Category;

namespace MiniHelpdesk.Controllers;

[Authorize]
public class CategoryController : Controller
{
    private readonly ICategoryService _categoryService;
    private readonly ILogger<CategoryController> _logger;

    public CategoryController(ICategoryService categoryService, ILogger<CategoryController> logger)
    {
        _categoryService = categoryService;
        _logger = logger;
    }

    // GET: Category
    public async Task<IActionResult> Index()
    {
        try
        {
            var categories = await _categoryService.GetAllCategoriesAsync();
            return View(categories);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading categories");
            TempData["ErrorMessage"] = "Failed to load categories. Please try again.";
            return View(new List<CategoryListViewModel>());
        }
    }

    // GET: Category/Details/5
    public async Task<IActionResult> Details(int id)
    {
        try
        {
            var category = await _categoryService.GetCategoryByIdAsync(id);
            if (category == null)
            {
                return NotFound();
            }
            return View(category);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading category details for ID {CategoryId}", id);
            TempData["ErrorMessage"] = "Failed to load category details.";
            return RedirectToAction(nameof(Index));
        }
    }

    // GET: Category/Create
    public async Task<IActionResult> Create()
    {
        var model = await _categoryService.GetCreateViewModelAsync();
        return View(model);
    }

    // POST: Category/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CategoryCreateViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        try
        {
            // Check if category name already exists
            if (await _categoryService.CategoryExistsAsync(model.Name))
            {
                ModelState.AddModelError("Name", "A category with this name already exists.");
                return View(model);
            }

            var categoryId = await _categoryService.CreateCategoryAsync(model);
            TempData["SuccessMessage"] = "Category created successfully!";
            _logger.LogInformation("Category created: {CategoryName}", model.Name);
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating category");
            ModelState.AddModelError(string.Empty, "An error occurred while creating the category. Please try again.");
            return View(model);
        }
    }

    // GET: Category/Edit/5
    public async Task<IActionResult> Edit(int id)
    {
        try
        {
            var model = await _categoryService.GetEditViewModelAsync(id);
            if (model == null)
            {
                return NotFound();
            }
            return View(model);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading category edit form for ID {CategoryId}", id);
            TempData["ErrorMessage"] = "Failed to load category for editing.";
            return RedirectToAction(nameof(Index));
        }
    }

    // POST: Category/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, CategoryEditViewModel model)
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
            // Check if category exists
            if (!await _categoryService.CategoryExistsAsync(id))
            {
                return NotFound();
            }

            // Check if name is changed and already exists
            var currentCategory = await _categoryService.GetCategoryByIdAsync(id);
            if (currentCategory != null && currentCategory.Name != model.Name)
            {
                if (await _categoryService.CategoryExistsAsync(model.Name))
                {
                    ModelState.AddModelError("Name", "A category with this name already exists.");
                    return View(model);
                }
            }

            await _categoryService.UpdateCategoryAsync(model);
            TempData["SuccessMessage"] = "Category updated successfully!";
            _logger.LogInformation("Category updated: {CategoryId}", id);
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating category with ID {CategoryId}", id);
            ModelState.AddModelError(string.Empty, "An error occurred while updating the category. Please try again.");
            return View(model);
        }
    }

    // GET: Category/Delete/5
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            var category = await _categoryService.GetCategoryByIdAsync(id);
            if (category == null)
            {
                return NotFound();
            }

            // Check if category has tickets
            var hasTickets = await _categoryService.HasTicketsAsync(id);
            ViewBag.HasTickets = hasTickets;

            return View(category);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading category delete confirmation for ID {CategoryId}", id);
            TempData["ErrorMessage"] = "Failed to load category for deletion.";
            return RedirectToAction(nameof(Index));
        }
    }

    // POST: Category/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        try
        {
            // Check if category has tickets
            if (await _categoryService.HasTicketsAsync(id))
            {
                TempData["ErrorMessage"] = "Cannot delete this category because it has associated tickets. Please reassign or delete the tickets first.";
                return RedirectToAction(nameof(Delete), new { id });
            }

            await _categoryService.DeleteCategoryAsync(id);
            TempData["SuccessMessage"] = "Category deleted successfully!";
            _logger.LogInformation("Category deleted: {CategoryId}", id);
            return RedirectToAction(nameof(Index));
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting category with ID {CategoryId}", id);
            TempData["ErrorMessage"] = "An error occurred while deleting the category. Please try again.";
            return RedirectToAction(nameof(Delete), new { id });
        }
    }
}
