using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FurnitureTracker.Models;
using FurnitureTracker.Services;

namespace FurnitureTracker.ViewModels;

public partial class CustomersViewModel : ObservableObject
{
    private readonly ICustomerRepository repository;
    private List<Customer> allCustomers = new List<Customer>();
    private int editingId = 0;

    public ObservableCollection<Customer> Customers { get; } = new ObservableCollection<Customer>();

    public List<string> Countries { get; } = new List<string>
    {
        "Austria", "Belgium", "France", "Germany", "Italy",
        "Netherlands", "Spain", "Switzerland", "Turkey", "United Kingdom"
    };

    [ObservableProperty]
    private bool _isBusy;

    [ObservableProperty]
    private string _statusMessage = "";
    
    [ObservableProperty]
    private string _searchText = "";

    [ObservableProperty]
    private Customer? _selectedCustomer;

    [ObservableProperty]
    private string _formTitle = "New customer";

    [ObservableProperty]
    private string _formMessage = "";

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(SaveCommand))]
    private string _name = "";

    [ObservableProperty]
    private string _email = "";

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(SaveCommand))]
    private string? _country;

    public CustomersViewModel(ICustomerRepository repository)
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
            allCustomers = await repository.GetAllAsync();
            ShowCustomers();
        }
        finally
        {
            IsBusy = false;
        }
    }

        private void ShowCustomers()
    {
        string search = SearchText.Trim();
        List<Customer> found = allCustomers
            .Where(c => c.Name.Contains(search, StringComparison.OrdinalIgnoreCase)
                     || c.Country.Contains(search, StringComparison.OrdinalIgnoreCase))
            .ToList();

        Customers.Clear();
        foreach (Customer customer in found)
        {
            Customers.Add(customer);
        }

        StatusMessage = $"{Customers.Count} customers";
    }

    partial void OnSearchTextChanged(string value)
    {
        ShowCustomers();
    }


    partial void OnSelectedCustomerChanged(Customer? value)
    {
        if (value == null)
        {
            return;
        }

        editingId = value.Id;
        FormTitle = "Edit customer";
        FormMessage = "";
        Name = value.Name;
        Email = value.Email;
        Country = value.Country;
    }

    [RelayCommand]
    private void Edit(Customer? customer)
    {
        SelectedCustomer = customer;
    }


    [RelayCommand]
    private void New()
    {
        editingId = 0;
        SelectedCustomer = null;
        FormTitle = "New customer";
        FormMessage = "";
        Name = "";
        Email = "";
        Country = null;
    }

    private bool CanSave()
    {
        return !string.IsNullOrWhiteSpace(Name) && Country != null;
    }

    [RelayCommand(CanExecute = nameof(CanSave))]
    private async Task SaveAsync()
    {
        string email = Email.Trim();

        if (email != "" && !email.Contains('@'))
        {
            FormMessage = "Please write a valid email.";
            return;
        }

        Customer customer = new Customer
        {
            Id = editingId,
            Name = Name.Trim(),
            Email = email,
            Country = Country ?? ""
        };

        await repository.SaveAsync(customer);
        New();
        await LoadAsync();
    }

    [RelayCommand]
    private async Task DeleteAsync(Customer? customer)
    {
        if (customer == null)
        {
            return;
        }

        await repository.DeleteAsync(customer.Id);

        if (editingId == customer.Id)
        {
            New();
        }

        await LoadAsync();
    }
}