using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FurnitureTracker.Models;
using FurnitureTracker.Services;

namespace FurnitureTracker.ViewModels;

public partial class ProductsViewModel : ObservableObject
{
    private readonly IProductRepository repository;

    public ObservableCollection<Product> Products { get; } = new ObservableCollection<Product>();

    [ObservableProperty]
    private bool _isBusy;

    [ObservableProperty]
    private string _statusMessage = "";

    public ProductsViewModel(IProductRepository repository)
    {
        this.repository = repository;
    }

    [RelayCommand]
    private async Task LoadAsync()
    {
        if (IsBusy)
        {
            return;
        }

        IsBusy = true;

        try
        {
            List<Product> all = await repository.GetAllAsync();

            Products.Clear();
            foreach (Product product in all)
            {
                Products.Add(product);
            }

            StatusMessage = $"{Products.Count} products";
        }
        finally
        {
            IsBusy = false;
        }
    }
}