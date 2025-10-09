using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Grocery.Core.Interfaces;
using Grocery.Core.Models;
using System.Collections.ObjectModel;
using Grocery.App.Views;

namespace Grocery.App.ViewModels;

/// <summary>
/// ViewModel voor het tonen van een lijst met categorieën.
/// Laadt categorieën bij initialisatie en ondersteunt navigatie naar ProductCategoriesView.
/// </summary>
public partial class CategoriesViewModel : ObservableObject
{
    private readonly ICategoryService _categoryService;
    private readonly IProductCategoryService _productCategoryService;

    /// <summary>
    /// Lijst van categorieën die in de UI wordt getoond.
    /// </summary>
    [ObservableProperty]
    private ObservableCollection<Category> _categories = new();

    /// <summary>
    /// Geeft aan of er momenteel data wordt geladen.
    /// </summary>
    [ObservableProperty]
    private bool _isBusy;

    /// <summary>
    /// Initialiseert een nieuw exemplaar van CategoriesViewModel.
    /// </summary>
    /// <param name="categoryService">Service voor categorie-gerelateerde operaties.</param>
    /// <param name="productCategoryService">Service voor product-categorie koppelingen (voor later navigatie).</param>
    public CategoriesViewModel(ICategoryService categoryService, IProductCategoryService productCategoryService)
    {
        _categoryService = categoryService;
        _productCategoryService = productCategoryService;
    }

    /// <summary>
    /// Laadt alle categorieën bij het starten van de view.
    /// Wordt typisch aangeroepen via OnAppearing in de View of via een initialisatie-commando.
    /// </summary>
    public async Task LoadCategoriesAsync()
    {
        if (IsBusy) return;

        try
        {
            IsBusy = true;
            Console.WriteLine(">>> Loading categories...");
            var categories = await _categoryService.GetAllCategoriesAsync();
            Categories = new ObservableCollection<Category>(categories);
            Console.WriteLine($">>> Found {categories?.Count() ?? 0} categories");
        }
        finally
        {
            IsBusy = false;
            Console.WriteLine(">>> Load complete");
        }
    }

    /// <summary>
    /// Commando dat wordt uitgevoerd wanneer de gebruiker op een categorie klikt.
    /// Navigeert naar de ProductCategoriesView voor die categorie.
    /// </summary>
    /// <param name="category">De geselecteerde categorie.</param>
    [RelayCommand]
    private async Task SelectCategory(Category category)
    {
        if (category == null) return;

        // Navigatie wordt afgehandeld in de View via Shell.Current.GoToAsync
        await Shell.Current.GoToAsync($"{nameof(ProductCategoriesView)}?CategoryId={category.Id}");
    }
}