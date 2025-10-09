using Grocery.Core.Models;

namespace Grocery.Core.Interfaces;

/// <summary>
/// Definieert de data-toegang contracten voor het beheren van Category-entiteiten.
/// Wordt geïmplementeerd door een concrete repository in de data-laag.
/// </summary>
public interface ICategoryRepository
{
    /// <summary>
    /// Haalt alle categorieën op uit de gegevensbron.
    /// </summary>
    /// <returns>Een collectie van Category-objecten.</returns>
    Task<IEnumerable<Category>> GetAllAsync();

    /// <summary>
    /// Haalt één categorie op op basis van het unieke ID.
    /// </summary>
    /// <param name="id">Het ID van de op te halen categorie.</param>
    /// <returns>De gevonden Category, of null als deze niet bestaat.</returns>
    Task<Category?> GetByIdAsync(int id);

    /// <summary>
    /// Voegt een nieuwe categorie toe aan de gegevensbron.
    /// </summary>
    /// <param name="category">De toe te voegen Category (zonder geldig Id).</param>
    /// <returns>De aangemaakte Category inclusief toegewezen Id.</returns>
    Task<Category> AddAsync(Category category);

    /// <summary>
    /// Werkt een bestaande categorie bij in de gegevensbron.
    /// </summary>
    /// <param name="category">De bij te werken Category met bestaand Id.</param>
    /// <returns>De bijgewerkte Category.</returns>
    Task<Category> UpdateAsync(Category category);

    /// <summary>
    /// Verwijdert een categorie uit de gegevensbron op basis van ID.
    /// </summary>
    /// <param name="id">Het ID van de te verwijderen categorie.</param>
    /// <returns>True als de categorie succesvol is verwijderd, anders False.</returns>
    Task<bool> DeleteAsync(int id);
}