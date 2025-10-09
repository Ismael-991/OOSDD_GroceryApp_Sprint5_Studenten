using Grocery.Core.Interfaces;
using Grocery.Core.Models;

namespace Grocery.Core.Data.Repositories;

/// <summary>
/// In-memory implementatie van IProductCategoryRepository.
/// Beheert de relaties tussen producten en categorieën.
/// Gebruikt een statische lijst als tijdelijke opslag.
/// </summary>
public class ProductCategoryRepository : IProductCategoryRepository
{
    private static readonly List<ProductCategory> _productCategories = new()
    {
        new ProductCategory(1, 1, 1), // Product 1 → Groenten
        new ProductCategory(2, 2, 2), // Product 2 → Fruit
        new ProductCategory(3, 3, 1), // Product 3 → Groenten
        new ProductCategory(4, 4, 3), // Product 4 → Zuivel
        new ProductCategory(5, 5, 2), // Product 5 → Fruit
    };

    private int _nextId = 6;

    /// <summary>
    /// Haalt alle product-categorie koppelingen op uit de in-memory lijst.
    /// </summary>
    /// <returns>Een collectie van ProductCategory-objecten.</returns>
    public async Task<IEnumerable<ProductCategory>> GetAllAsync()
    {
        await Task.CompletedTask;
        return _productCategories;
    }

    /// <summary>
    /// Haalt alle koppelingen op die horen bij een bepaald product.
    /// </summary>
    /// <param name="productId">Het ID van het product.</param>
    /// <returns>Een collectie van ProductCategory-objecten.</returns>
    public async Task<IEnumerable<ProductCategory>> GetByProductIdAsync(int productId)
    {
        await Task.CompletedTask;
        return _productCategories.Where(pc => pc.ProductId == productId);
    }

    /// <summary>
    /// Haalt alle koppelingen op die horen bij een bepaalde categorie.
    /// </summary>
    /// <param name="categoryId">Het ID van de categorie.</param>
    /// <returns>Een collectie van ProductCategory-objecten.</returns>
    public async Task<IEnumerable<ProductCategory>> GetByCategoryIdAsync(int categoryId)
    {
        await Task.CompletedTask;
        return _productCategories.Where(pc => pc.CategoryId == categoryId);
    }

    /// <summary>
    /// Voegt een nieuwe product-categorie koppeling toe.
    /// Genereert automatisch een nieuw ID voor de koppeling zelf.
    /// </summary>
    /// <param name="productCategory">De koppeling om toe te voegen (ProductId en CategoryId moeten ingesteld zijn).</param>
    /// <returns>De aangemaakte ProductCategory met nieuw Id.</returns>
    public async Task<ProductCategory> AddAsync(ProductCategory productCategory)
    {
        await Task.CompletedTask;
        var newLink = new ProductCategory(_nextId++, productCategory.ProductId, productCategory.CategoryId);
        _productCategories.Add(newLink);
        return newLink;
    }

    /// <summary>
    /// Verwijdert een koppeling op basis van het unieke ID van de koppeling.
    /// </summary>
    /// <param name="id">Het ID van de ProductCategory-koppeling.</param>
    /// <returns>True als verwijderd, anders False.</returns>
    public async Task<bool> DeleteAsync(int id)
    {
        await Task.CompletedTask;
        return _productCategories.RemoveAll(pc => pc.Id == id) > 0;
    }
}