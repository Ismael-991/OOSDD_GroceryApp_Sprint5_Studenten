using Grocery.Core.Interfaces;
using Grocery.Core.Models;

namespace Grocery.Core.Data.Repositories;

/// <summary>
/// In-memory implementatie van ICategoryRepository.
/// Gebruikt een statische lijst als tijdelijke opslag — ideaal voor demonstratie of prototyping.
/// Vervang dit later door een echte database zoals SQLite of Entity Framework.
/// </summary>
public class CategoryRepository : ICategoryRepository
{
    private static readonly List<Category> _categories = new()
    {
        new Category(1, "Groenten"),
        new Category(2, "Fruit"),
        new Category(3, "Zuivel"),
        new Category(4, "Vlees"),
        new Category(5, "Brood & Banket")
    };

    private int _nextId = 6;

    /// <summary>
    /// Haalt alle categorieën op uit de in-memory lijst.
    /// </summary>
    /// <returns>Een collectie van Category-objecten.</returns>
    public async Task<IEnumerable<Category>> GetAllAsync()
    {
        await Task.CompletedTask;
        return _categories;
    }

    /// <summary>
    /// Zoekt een categorie op basis van ID in de in-memory lijst.
    /// </summary>
    /// <param name="id">Het ID van de categorie.</param>
    /// <returns>De gevonden Category of null.</returns>
    public async Task<Category?> GetByIdAsync(int id)
    {
        await Task.CompletedTask;
        return _categories.FirstOrDefault(c => c.Id == id);
    }

    /// <summary>
    /// Voegt een nieuwe categorie toe aan de in-memory lijst.
    /// Genereert automatisch een nieuw ID.
    /// </summary>
    /// <param name="category">De categorie om toe te voegen (Name wordt gebruikt).</param>
    /// <returns>De aangemaakte Category met nieuw Id.</returns>
    public async Task<Category> AddAsync(Category category)
    {
        await Task.CompletedTask;
        var newCategory = new Category(_nextId++, category.Name);
        _categories.Add(newCategory);
        return newCategory;
    }

    /// <summary>
    /// Werkt een bestaande categorie bij in de lijst.
    /// Vervangt de oude entry volledig.
    /// </summary>
    /// <param name="category">De bijgewerkte Category.</param>
    /// <returns>De bijgewerkte Category.</returns>
    public async Task<Category> UpdateAsync(Category category)
    {
        await Task.CompletedTask;
        var index = _categories.FindIndex(c => c.Id == category.Id);
        if (index >= 0)
        {
            _categories[index] = category;
        }
        return category;
    }

    /// <summary>
    /// Verwijdert een categorie uit de lijst op basis van ID.
    /// </summary>
    /// <param name="id">Het ID van de te verwijderen categorie.</param>
    /// <returns>True als verwijderd, anders False.</returns>
    public async Task<bool> DeleteAsync(int id)
    {
        await Task.CompletedTask;
        return _categories.RemoveAll(c => c.Id == id) > 0;
    }
}