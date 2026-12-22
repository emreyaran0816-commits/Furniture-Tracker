using FurnitureTracker.ViewModels;

namespace FurnitureTracker.Views;

public partial class OrdersPage : ContentPage
{
    private readonly OrdersViewModel viewModel;

    public OrdersPage(OrdersViewModel viewModel)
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