using FurnitureTracker.ViewModels;

namespace FurnitureTracker.Views;

public partial class CustomersPage : ContentPage
{
    private readonly CustomersViewModel viewModel;

    public CustomersPage(CustomersViewModel viewModel)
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