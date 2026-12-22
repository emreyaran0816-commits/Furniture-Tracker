using System.Collections.ObjectModel;
using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FurnitureTracker.Models;
using FurnitureTracker.Services;

namespace FurnitureTracker.ViewModels;

public partial class ProductsViewModel : ObservableObject
{
    private readonly IProductRepository repository;
    private int editingId = 0;

    public ObservableCollection<Product> Products { get; } = new ObservableCollection<Product>();

    [ObservableProperty]
    private bool _isBusy;

    [ObservableProperty]
    private string _statusMessage = "";

    [ObservableProperty]
    private Product? _selectedProduct;

    [ObservableProperty]
    private string _formTitle = "New product";

    [ObservableProperty]
    private string _formMessage = "";

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(SaveCommand))]
    private string _name = "";

    [ObservableProperty]
    private string _price = "";

    [ObservableProperty]
    private string _volume = "";

    [ObservableProperty]
    private string _stock = "";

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

    partial void OnSelectedProductChanged(Product? value)
    {
        if (value == null)
        {
            return;
        }

        editingId = value.Id;
        FormTitle = "Edit product";
        FormMessage = "";
        Name = value.Name;
        Price = value.Price.ToString(CultureInfo.InvariantCulture);
        Volume = value.Volume.ToString(CultureInfo.InvariantCulture);
        Stock = value.Stock.ToString();
    }

    [RelayCommand]
    private void New()
    {
        editingId = 0;
        SelectedProduct = null;
        FormTitle = "New product";
        FormMessage = "";
        Name = "";
        Price = "";
        Volume = "";
        Stock = "";
    }

    private bool CanSave()
    {
        return !string.IsNullOrWhiteSpace(Name);
    }

    [RelayCommand(CanExecute = nameof(CanSave))]
    private async Task SaveAsync()
    {
        string priceText = Price.Replace(',', '.');
        string volumeText = Volume.Replace(',', '.');

        if (!decimal.TryParse(priceText, CultureInfo.InvariantCulture, out decimal price) || price <= 0)
        {
            FormMessage = "Please write a valid price.";
            return;
        }

        if (!double.TryParse(volumeText, CultureInfo.InvariantCulture, out double volume) || volume <= 0)
        {
            FormMessage = "Please write a valid volume.";
            return;
        }

        if (!int.TryParse(Stock, out int stock) || stock < 0)
        {
            FormMessage = "Please write a valid stock number.";
            return;
        }

        Product product = new Product
        {
            Id = editingId,
            Name = Name.Trim(),
            Price = price,
            Volume = volume,
            Stock = stock
        };

        await repository.SaveAsync(product);
        New();
        await LoadAsync();
    }

    [RelayCommand]
    private async Task DeleteAsync(Product? product)
    {
        if (product == null)
        {
            return;
        }

        await repository.DeleteAsync(product.Id);

        if (editingId == product.Id)
        {
            New();
        }

        await LoadAsync();
    }
}