using Grocery.App.ViewModels;

namespace Grocery.App.Views;

/// <summary>
/// View voor het tonen van producten binnen een categorie.
/// Ontvangt CategoryId via query parameter en laadt data via de ViewModel.
/// </summary>
[QueryProperty(nameof(CategoryId), "CategoryId")]
public partial class ProductCategoriesView : ContentPage
{
    private readonly ProductCategoriesViewModel _viewModel;

    /// <summary>
    /// Het ID van de categorie dat via de route wordt doorgegeven.
    /// Wordt automatisch ingesteld door .NET MAUI via QueryProperty.
    /// </summary>
    public int CategoryId
    {
        get => _viewModel.CategoryId;
        set => _viewModel.CategoryId = value;
    }

    /// <summary>
    /// Initialiseert een nieuw exemplaar van ProductCategoriesView.
    /// </summary>
    public ProductCategoriesView(ProductCategoriesViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = _viewModel;
    }

    /// <summary>
    /// Wordt aangeroepen wanneer de pagina verschijnt.
    /// Start het laden van data.
    /// </summary>
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        Console.WriteLine($">>> Loading products for CategoryId = {_viewModel.CategoryId}");
        await _viewModel.LoadDataAsync();
    }
}