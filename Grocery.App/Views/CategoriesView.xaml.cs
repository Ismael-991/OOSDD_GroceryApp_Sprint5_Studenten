using Grocery.App.ViewModels;

namespace Grocery.App.Views;

/// <summary>
/// View voor het tonen van een lijst met categorieën.
/// Laadt de bijbehorende ViewModel en start het laden van data bij het verschijnen.
/// </summary>
public partial class CategoriesView : ContentPage
{
    private readonly CategoriesViewModel _viewModel;

    /// <summary>
    /// Initialiseert een nieuw exemplaar van CategoriesView.
    /// </summary>
    public CategoriesView(CategoriesViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = _viewModel;
    }

    /// <summary>
    /// Wordt aangeroepen wanneer de pagina verschijnt.
    /// Start het laden van categorieën.
    /// </summary>
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        Console.WriteLine(">>> OnAppearing called");
        await _viewModel.LoadCategoriesAsync();
    }
}