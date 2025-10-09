using Grocery.Core.Models;

namespace Grocery.Core.Interfaces;

/// <summary>
/// Definieert de business-logica contracten voor het beheren van categorieën.
/// Functie als tussenlaag tussen UI (ViewModel) en data (Repository).
/// </summary>
public interface ICategoryService
{
    /// <summary>
    /// Haalt alle categorieën op.
    /// </summary>
    /// <returns>Een collectie van Category-objecten.</returns>
    Task<IEnumerable<Category>> GetAllCategoriesAsync();

    /// <summary>
    /// Haalt één categorie op op basis van ID.
    /// </summary>
    /// <param name="id">Het unieke ID van de categorie.</param>
    /// <returns>De gevonden Category of null.</returns>
    Task<Category?> GetCategoryByIdAsync(int id);

    /// <summary>
    /// Voegt een nieuwe categorie toe.
    /// </summary>
    /// <param name="category">De categorie om toe te voegen (zonder Id).</param>
    /// <returns>De aangemaakte Category met nieuw Id.</returns>
    Task<Category> AddCategoryAsync(Category category);

    /// <summary>
    /// Werkt een bestaande categorie bij.
    /// </summary>
    /// <param name="category">De bij te werken Category (met bestaand Id).</param>
    /// <returns>De bijgewerkte Category.</returns>
    Task<Category> UpdateCategoryAsync(Category category);

    /// <summary>
    /// Verwijdert een categorie op basis van ID.
    /// </summary>
    /// <param name="id">Het ID van de te verwijderen categorie.</param>
    /// <returns>True als succesvol verwijderd, anders False.</returns>
    Task<bool> DeleteCategoryAsync(int id);
}