using CommunityToolkit.Mvvm.ComponentModel;

namespace Grocery.Core.Models;

/// <summary>
/// Vertegenwoordigt een product met naam, voorraad, houdbaarheidsdatum en prijs.
/// Prijs wordt opgeslagen in centen (bijv. 299 = €2,99).
/// </summary>
public partial class Product : Model
{
    /// <summary>
    /// Aantal items op voorraad.
    /// </summary>
    [ObservableProperty]
    public int stock;

    /// <summary>
    /// Houdbaarheidsdatum (THT).
    /// </summary>
    public DateOnly ShelfLife { get; set; }

    /// <summary>
    /// Prijs in centen (bijv. 299 = €2,99).
    /// </summary>
    [ObservableProperty]
    public int price;
    

    /// <summary>
    /// Initialiseert een Product zonder houdbaarheidsdatum en zonder prijs (niet aanbevolen voor nieuwe code).
    /// </summary>
    public Product(int id, string name, int stock) 
        : this(id, name, stock, default, 0) { }

    /// <summary>
    /// Initialiseert een Product met houdbaarheidsdatum maar zonder prijs (niet aanbevolen voor nieuwe code).
    /// </summary>
    public Product(int id, string name, int stock, DateOnly shelfLife) 
        : this(id, name, stock, shelfLife, 0) { }

    /// <summary>
    /// Initialiseert een Product met alle eigenschappen.
    /// </summary>
    public Product(int id, string name, int stock, DateOnly shelfLife, int price) 
        : base(id, name)
    {
        Stock = stock;
        ShelfLife = shelfLife;
        Price = price;
    }

    public override string? ToString()
    {
        return $"{Name} - {Stock} op voorraad";
    }
}