namespace Grocery.Core.Models;

/// <summary>
/// Vertegenwoordigt een productcategorie zoals 'Groenten' of 'Zuivel'.
/// Erfenis van Model, dus heeft Id en Name en ondersteunt observability via MVVM.
/// </summary>
public partial class Category : Model
{
    /// <summary>
    /// Initialiseert een nieuwe instantie van Category.
    /// </summary>
    /// <param name="id">Het unieke ID van de categorie.</param>
    /// <param name="name">De naam van de categorie (bijv. "Fruit").</param>
    public Category(int id, string name) : base(id, name)
    {
    }
}