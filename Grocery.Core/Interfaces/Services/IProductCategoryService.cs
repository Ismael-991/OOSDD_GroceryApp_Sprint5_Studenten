using Grocery.Core.Models;

namespace Grocery.Core.Interfaces;

/// <summary>
/// Definieert de business-logica contracten voor het beheren van product-categorie koppelingen.
/// Wordt gebruikt om relaties tussen producten en categorieën te beheren.
/// </summary>
public interface IProductCategoryService
{
    /// <summary>
    /// Haalt alle product-categorie koppelingen op.
    /// </summary>
    /// <returns>Een collectie van ProductCategory-objecten.</returns>
    Task<IEnumerable<ProductCategory>> GetAllProductCategoriesAsync();

    /// <summary>
    /// Haalt alle koppelingen op voor een specifiek product.
    /// </summary>
    /// <param name="productId">Het ID van het product.</param>
    /// <returns>Een collectie van ProductCategory-objecten.</returns>
    Task<IEnumerable<ProductCategory>> GetProductCategoriesByProductIdAsync(int productId);

    /// <summary>
    /// Haalt alle koppelingen op voor een specifieke categorie.
    /// </summary>
    /// <param name="categoryId">Het ID van de categorie.</param>
    /// <returns>Een collectie van ProductCategory-objecten.</returns>
    Task<IEnumerable<ProductCategory>> GetProductCategoriesByCategoryIdAsync(int categoryId);

    /// <summary>
    /// Voegt een nieuwe koppeling toe tussen een product en een categorie.
    /// </summary>
    /// <param name="productCategory">De koppeling om toe te voegen (ProductId en CategoryId verplicht).</param>
    /// <returns>De aangemaakte ProductCategory met nieuw Id.</returns>
    Task<ProductCategory> AddProductCategoryAsync(ProductCategory productCategory);

    /// <summary>
    /// Verwijdert een koppeling op basis van het unieke ID van de koppeling zelf.
    /// </summary>
    /// <param name="id">Het ID van de ProductCategory-koppeling.</param>
    /// <returns>True als verwijderd, anders False.</returns>
    Task<bool> DeleteProductCategoryAsync(int id);
}