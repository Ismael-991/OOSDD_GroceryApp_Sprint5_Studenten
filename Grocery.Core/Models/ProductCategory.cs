namespace Grocery.Core.Models;

/// <summary>
/// Koppeltabel die aangeeft welk product in welke categorie valt.
/// Erfenis van Model, dus heeft een eigen Id (bijv. voor logging of audit).
/// De daadwerkelijke relatie wordt gedefinieerd door ProductId en CategoryId.
/// </summary>
public partial class ProductCategory : Model
{
    /// <summary>
    /// Het ID van het product dat tot deze koppeling behoort.
    /// </summary>
    public int ProductId { get; set; }

    /// <summary>
    /// Het ID van de categorie waaraan het product is gekoppeld.
    /// </summary>
    public int CategoryId { get; set; }

    /// <summary>
    /// Initialiseert een nieuwe instantie van ProductCategory.
    /// </summary>
    /// <param name="id">Uniek ID van de koppeling zelf (bijv. voor database).</param>
    /// <param name="productId">ID van het product.</param>
    /// <param name="categoryId">ID van de categorie.</param>
    public ProductCategory(int id, int productId, int categoryId) : base(id, "")
    {
        ProductId = productId;
        CategoryId = categoryId;
    }
}