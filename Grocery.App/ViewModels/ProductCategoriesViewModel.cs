using CommunityToolkit.Mvvm.ComponentModel;
using Grocery.Core.Interfaces;
using Grocery.Core.Models;
using System.Collections.ObjectModel;
using Grocery.Core.Interfaces.Services;

namespace Grocery.App.ViewModels;

/// <summary>
/// ViewModel voor het tonen van producten die horen bij een specifieke categorie.
/// Ontvangt CategoryId via query parameter en laadt bijbehorende product-categorie koppelingen.
/// </summary>
public partial class ProductCategoriesViewModel : ObservableObject
{
    private readonly IProductCategoryService _productCategoryService;
    private readonly ICategoryService _categoryService;
    private readonly IProductService _productService;

    /// <summary>
    /// De categorie waarvoor producten worden getoond.
    /// </summary>
    [ObservableProperty]
    private Category? _currentCategory;

    /// <summary>
    /// Lijst van product-categorie koppelingen (gebruikt om product-IDs te krijgen).
    /// In een volledige app zou je hier ook productnamen ophalen via ProductService.
    /// </summary>
    [ObservableProperty]
    private ObservableCollection<Product> _products = new();

    /// <summary>
    /// Geeft aan of er momenteel data wordt geladen.
    /// </summary>
    [ObservableProperty]
    private bool _isBusy;

    /// <summary>
    /// Het ID van de geselecteerde categorie (wordt ingesteld via query parameter).
    /// </summary>
    public int CategoryId { get; set; }

    /// <summary>
    /// Initialiseert een nieuw exemplaar van ProductCategoriesViewModel.
    /// </summary>
    /// <param name="productCategoryService">Service voor product-categorie koppelingen.</param>
    /// <param name="categoryService">Service om categorie-informatie op te halen.</param>
    public ProductCategoriesViewModel(
        IProductCategoryService productCategoryService,
        ICategoryService categoryService,
        IProductService productService)
    {
        _productCategoryService = productCategoryService;
        _categoryService = categoryService;
        _productService = productService;
    }

    /// <summary>
    /// Laadt de categorie en bijbehorende product-koppelingen op basis van CategoryId.
    /// </summary>
   
    public async Task LoadDataAsync()
    {
        Console.WriteLine($">>> LoadDataAsync gestart voor CategoryId={CategoryId}");
        if (IsBusy || CategoryId <= 0) return;

        try
        {
            IsBusy = true;

            // Haal categorie op
            var category = await _categoryService.GetCategoryByIdAsync(CategoryId);
            if (category == null)
            {
                // navigeer terug of toon fout
                await Shell.Current.DisplayAlert("Fout", "Categorie niet gevonden", "OK");
                await Shell.Current.GoToAsync("..");
                return;
            }
            CurrentCategory = category;

            // Haal koppelingen op
            var links = await _productCategoryService.GetProductCategoriesByCategoryIdAsync(CategoryId);
            var productList = new List<Product>();

            foreach (var link in links)
            {
                var product = await _productService.GetProductByIdAsync(link.ProductId);
                if (product != null)
                    productList.Add(product);
            }

            Products = new ObservableCollection<Product>(productList);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Fout bij laden: {ex.Message}");
            await Shell.Current.DisplayAlert("Fout", "Kan producten niet laden", "OK");
        }
        finally
        {
            IsBusy = false;
        }
    }
}