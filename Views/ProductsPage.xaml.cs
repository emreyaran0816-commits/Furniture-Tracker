using FurnitureTracker.ViewModels;

namespace FurnitureTracker.Views;

public partial class ProductsPage : ContentPage
{
    private readonly ProductsViewModel viewModel;

    public ProductsPage(ProductsViewModel viewModel)
    {
        InitializeComponent();
        this.viewModel = viewModel;
        BindingContext = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await viewModel.LoadCommand.ExecuteAsync(null);
    }
}