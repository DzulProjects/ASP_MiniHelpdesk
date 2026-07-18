using MiniHelpdesk.ViewModels.Category;

namespace MiniHelpdesk.Interfaces;

public interface ICategoryService
{
    Task<IEnumerable<CategoryListViewModel>> GetAllCategoriesAsync();
    Task<CategoryDetailViewModel?> GetCategoryByIdAsync(int id);
    Task<CategoryCreateViewModel> GetCreateViewModelAsync();
    Task<CategoryEditViewModel?> GetEditViewModelAsync(int id);
    Task<bool> CategoryExistsAsync(string name);
    Task<bool> CategoryExistsAsync(int id);
    Task<bool> HasTicketsAsync(int categoryId);
    Task<int> CreateCategoryAsync(CategoryCreateViewModel model);
    Task UpdateCategoryAsync(CategoryEditViewModel model);
    Task DeleteCategoryAsync(int id);
}
