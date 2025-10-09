using Grocery.Core.Interfaces;
using Grocery.Core.Models;

namespace Grocery.Core.Services;

/// <summary>
/// Implementatie van ICategoryService.
/// Bevat de business-logica voor categorieën en gebruikt ICategoryRepository voor data-toegang.
/// </summary>
public class CategoryService : ICategoryService
{
    private readonly ICategoryRepository _categoryRepository;

    /// <summary>
    /// Initialiseert een nieuw exemplaar van CategoryService.
    /// </summary>
    /// <param name="categoryRepository">De repository voor data-operaties.</param>
    public CategoryService(ICategoryRepository categoryRepository)
    {
        _categoryRepository = categoryRepository;
    }

    /// <summary>
    /// Haalt alle categorieën op via de repository.
    /// </summary>
    /// <returns>Een collectie van Category-objecten.</returns>
    public async Task<IEnumerable<Category>> GetAllCategoriesAsync()
    {
        return await _categoryRepository.GetAllAsync();
    }

    /// <summary>
    /// Haalt één categorie op via de repository.
    /// </summary>
    /// <param name="id">Het ID van de categorie.</param>
    /// <returns>De gevonden Category of null.</returns>
    public async Task<Category?> GetCategoryByIdAsync(int id)
    {
        return await _categoryRepository.GetByIdAsync(id);
    }

    /// <summary>
    /// Voegt een nieuwe categorie toe via de repository.
    /// </summary>
    /// <param name="category">De categorie om toe te voegen.</param>
    /// <returns>De aangemaakte Category met nieuw Id.</returns>
    public async Task<Category> AddCategoryAsync(Category category)
    {
        return await _categoryRepository.AddAsync(category);
    }

    /// <summary>
    /// Werkt een bestaande categorie bij via de repository.
    /// </summary>
    /// <param name="category">De bij te werken Category.</param>
    /// <returns>De bijgewerkte Category.</returns>
    public async Task<Category> UpdateCategoryAsync(Category category)
    {
        return await _categoryRepository.UpdateAsync(category);
    }

    /// <summary>
    /// Verwijdert een categorie via de repository.
    /// </summary>
    /// <param name="id">Het ID van de te verwijderen categorie.</param>
    /// <returns>True als verwijderd, anders False.</returns>
    public async Task<bool> DeleteCategoryAsync(int id)
    {
        return await _categoryRepository.DeleteAsync(id);
    }
}