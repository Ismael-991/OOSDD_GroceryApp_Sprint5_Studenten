using Grocery.Core.Models;

namespace Grocery.Core.Interfaces;

/// <summary>
/// Definieert de data-toegang contracten voor het beheren van ProductCategory-koppelingen.
/// Gebruikt om relaties tussen producten en categorieën te beheren.
/// </summary>
public interface IProductCategoryRepository
{
    /// <summary>
    /// Haalt alle product-categorie koppelingen op.
    /// </summary>
    /// <returns>Een collectie van ProductCategory-objecten.</returns>
    Task<IEnumerable<ProductCategory>> GetAllAsync();

    /// <summary>
    /// Haalt alle koppelingen op voor een specifiek product.
    /// </summary>
    /// <param name="productId">Het ID van het product.</param>
    /// <returns>Een collectie van ProductCategory-objecten.</returns>
    Task<IEnumerable<ProductCategory>> GetByProductIdAsync(int productId);

    /// <summary>
    /// Haalt alle koppelingen op voor een specifieke categorie.
    /// </summary>
    /// <param name="categoryId">Het ID van de categorie.</param>
    /// <returns>Een collectie van ProductCategory-objecten.</returns>
    Task<IEnumerable<ProductCategory>> GetByCategoryIdAsync(int categoryId);

    /// <summary>
    /// Voegt een nieuwe koppeling toe tussen een product en een categorie.
    /// </summary>
    /// <param name="productCategory">De toe te voegen ProductCategory.</param>
    /// <returns>De aangemaakte koppeling met toegewezen Id.</returns>
    Task<ProductCategory> AddAsync(ProductCategory productCategory);

    /// <summary>
    /// Verwijdert een koppeling op basis van het unieke ID van de koppeling zelf.
    /// </summary>
    /// <param name="id">Het ID van de ProductCategory-koppeling.</param>
    /// <returns>True als verwijderd, anders False.</returns>
    Task<bool> DeleteAsync(int id);
}