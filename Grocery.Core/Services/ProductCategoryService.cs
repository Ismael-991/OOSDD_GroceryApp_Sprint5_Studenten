using Grocery.Core.Interfaces;
using Grocery.Core.Models;

namespace Grocery.Core.Services;

/// <summary>
/// Implementatie van IProductCategoryService.
/// Beheert de relaties tussen producten en categorieën via de repository.
/// </summary>
public class ProductCategoryService : IProductCategoryService
{
    private readonly IProductCategoryRepository _productCategoryRepository;

    /// <summary>
    /// Initialiseert een nieuw exemplaar van ProductCategoryService.
    /// </summary>
    /// <param name="productCategoryRepository">De repository voor data-operaties.</param>
    public ProductCategoryService(IProductCategoryRepository productCategoryRepository)
    {
        _productCategoryRepository = productCategoryRepository;
    }

    /// <summary>
    /// Haalt alle product-categorie koppelingen op via de repository.
    /// </summary>
    /// <returns>Een collectie van ProductCategory-objecten.</returns>
    public async Task<IEnumerable<ProductCategory>> GetAllProductCategoriesAsync()
    {
        return await _productCategoryRepository.GetAllAsync();
    }

    /// <summary>
    /// Haalt alle koppelingen op voor een specifiek product via de repository.
    /// </summary>
    /// <param name="productId">Het ID van het product.</param>
    /// <returns>Een collectie van ProductCategory-objecten.</returns>
    public async Task<IEnumerable<ProductCategory>> GetProductCategoriesByProductIdAsync(int productId)
    {
        return await _productCategoryRepository.GetByProductIdAsync(productId);
    }

    /// <summary>
    /// Haalt alle koppelingen op voor een specifieke categorie via de repository.
    /// </summary>
    /// <param name="categoryId">Het ID van de categorie.</param>
    /// <returns>Een collectie van ProductCategory-objecten.</returns>
    public async Task<IEnumerable<ProductCategory>> GetProductCategoriesByCategoryIdAsync(int categoryId)
    {
        return await _productCategoryRepository.GetByCategoryIdAsync(categoryId);
    }

    /// <summary>
    /// Voegt een nieuwe koppeling toe via de repository.
    /// </summary>
    /// <param name="productCategory">De koppeling om toe te voegen.</param>
    /// <returns>De aangemaakte ProductCategory met nieuw Id.</returns>
    public async Task<ProductCategory> AddProductCategoryAsync(ProductCategory productCategory)
    {
        return await _productCategoryRepository.AddAsync(productCategory);
    }

    /// <summary>
    /// Verwijdert een koppeling op basis van ID via de repository.
    /// </summary>
    /// <param name="id">Het ID van de koppeling.</param>
    /// <returns>True als verwijderd, anders False.</returns>
    public async Task<bool> DeleteProductCategoryAsync(int id)
    {
        return await _productCategoryRepository.DeleteAsync(id);
    }
}