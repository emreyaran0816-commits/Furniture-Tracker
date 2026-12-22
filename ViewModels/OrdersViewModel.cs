using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FurnitureTracker.Models;
using FurnitureTracker.Services;

namespace FurnitureTracker.ViewModels;

public partial class OrdersViewModel : ObservableObject
{
    private readonly IOrderRepository orderRepository;
    private readonly ICustomerRepository customerRepository;
    private readonly IProductRepository productRepository;

    public ObservableCollection<Order> Orders { get; } = new ObservableCollection<Order>();
    public ObservableCollection<Customer> Customers { get; } = new ObservableCollection<Customer>();
    public ObservableCollection<Product> Products { get; } = new ObservableCollection<Product>();

    [ObservableProperty]
    private bool _isBusy;

    [ObservableProperty]
    private string _statusMessage = "";

    [ObservableProperty]
    private string _formMessage = "";

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(SaveCommand))]
    private Customer? _selectedCustomer;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(SaveCommand))]
    private Product? _selectedProduct;

    [ObservableProperty]
    private string _quantity = "";

    [ObservableProperty]
    private string _totalText = "";

    public OrdersViewModel(IOrderRepository orderRepository, ICustomerRepository customerRepository, IProductRepository productRepository)
    {
        this.orderRepository = orderRepository;
        this.customerRepository = customerRepository;
        this.productRepository = productRepository;
        UpdateTotal();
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
            Orders.Clear();
            foreach (Order order in await orderRepository.GetAllAsync())
            {
                Orders.Add(order);
            }

            Customers.Clear();
            foreach (Customer customer in await customerRepository.GetAllAsync())
            {
                Customers.Add(customer);
            }

            Products.Clear();
            foreach (Product product in await productRepository.GetAllAsync())
            {
                Products.Add(product);
            }

            StatusMessage = $"{Orders.Count} orders";
        }
        finally
        {
            IsBusy = false;
        }
    }

    partial void OnSelectedProductChanged(Product? value)
    {
        UpdateTotal();
    }

    partial void OnQuantityChanged(string value)
    {
        UpdateTotal();
    }

    private void UpdateTotal()
    {
        decimal total = 0;

        if (SelectedProduct != null && int.TryParse(Quantity, out int quantity) && quantity > 0)
        {
            total = SelectedProduct.Price * quantity;
        }

        TotalText = $"Total: {total:F2} EUR";
    }

    [RelayCommand]
    private void New()
    {
        SelectedCustomer = null;
        SelectedProduct = null;
        Quantity = "";
        FormMessage = "";
    }

    private bool CanSave()
    {
        return SelectedCustomer != null && SelectedProduct != null;
    }

    [RelayCommand(CanExecute = nameof(CanSave))]
    private async Task SaveAsync()
    {
        if (SelectedCustomer == null || SelectedProduct == null)
        {
            return;
        }

        if (!int.TryParse(Quantity, out int quantity) || quantity <= 0)
        {
            FormMessage = "Please write a valid quantity.";
            return;
        }

        if (quantity > SelectedProduct.Stock)
        {
            FormMessage = $"Not enough stock. Only {SelectedProduct.Stock} left.";
            return;
        }

        Order order = new Order
        {
            CustomerId = SelectedCustomer.Id,
            CustomerName = SelectedCustomer.Name,
            ProductId = SelectedProduct.Id,
            ProductName = SelectedProduct.Name,
            Quantity = quantity,
            TotalPrice = SelectedProduct.Price * quantity,
            Date = DateTime.Now,
            Status = OrderStatus.Pending,
            IsPaid = false
        };

        await orderRepository.SaveAsync(order);

        SelectedProduct.Stock = SelectedProduct.Stock - quantity;
        await productRepository.SaveAsync(SelectedProduct);

        New();
        await LoadAsync();
    }
}