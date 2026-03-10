using Core.Application.Abstractions;
using Core.Domain;

namespace Core.Application.Services;

/// <summary>
/// Service for managing categories
/// </summary>
public interface ICategoryService
{
    Task<IEnumerable<Category>> GetAllCategoriesAsync();
    Task<Category?> GetCategoryByIdAsync(string id);
    Task<(bool Success, string? Error)> AddCategoryAsync(Category category);
    Task<(bool Success, string? Error)> UpdateCategoryAsync(Category category);
    Task<bool> DeleteCategoryAsync(string id);
    Task<bool> CategoryExistsAsync(string id);
}

/// <summary>
/// Category service implementation
/// </summary>
public class CategoryService : ICategoryService
{
    private readonly IStore _store;

    public CategoryService(IStore store)
    {
        _store = store;
    }

    public Task<IEnumerable<Category>> GetAllCategoriesAsync()
    {
        return Task.FromResult<IEnumerable<Category>>(_store.Categories.Values.ToList());
    }

    public Task<Category?> GetCategoryByIdAsync(string id)
    {
        _store.Categories.TryGetValue(id, out var category);
        return Task.FromResult<Category?>(category);
    }

    public Task<(bool Success, string? Error)> AddCategoryAsync(Category category)
    {
        // Validate
        if (string.IsNullOrWhiteSpace(category.Name))
        {
            return Task.FromResult<(bool Success, string? Error)>((false, "Category name is required."));
        }

        // Check for duplicate name
        if (_store.Categories.Values.Any(c => c.Name.Equals(category.Name, StringComparison.OrdinalIgnoreCase)))
        {
            return Task.FromResult<(bool Success, string? Error)>((false, "A category with this name already exists."));
        }

        _store.Categories[category.Id] = category;
        return Task.FromResult<(bool Success, string? Error)>((true, null));
    }

    public Task<(bool Success, string? Error)> UpdateCategoryAsync(Category category)
    {
        // Validate
        if (string.IsNullOrWhiteSpace(category.Name))
        {
            return Task.FromResult<(bool Success, string? Error)>((false, "Category name is required."));
        }

        // Check if category exists
        if (!_store.Categories.ContainsKey(category.Id))
        {
            return Task.FromResult<(bool Success, string? Error)>((false, "Category not found."));
        }

        // Check for duplicate name (excluding current category)
        if (_store.Categories.Values.Any(c => c.Id != category.Id && c.Name.Equals(category.Name, StringComparison.OrdinalIgnoreCase)))
        {
            return Task.FromResult<(bool Success, string? Error)>((false, "A category with this name already exists."));
        }

        _store.Categories[category.Id] = category;
        return Task.FromResult<(bool Success, string? Error)>((true, null));
    }

    public Task<bool> DeleteCategoryAsync(string id)
    {
        return Task.FromResult(_store.Categories.TryRemove(id, out _));
    }

    public Task<bool> CategoryExistsAsync(string id)
    {
        return Task.FromResult(_store.Categories.ContainsKey(id));
    }
}

