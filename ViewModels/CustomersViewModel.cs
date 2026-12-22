using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FurnitureTracker.Models;
using FurnitureTracker.Services;

namespace FurnitureTracker.ViewModels;

public partial class CustomersViewModel : ObservableObject
{
    private readonly ICustomerRepository repository;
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
            List<Customer> all = await repository.GetAllAsync();

            Customers.Clear();
            foreach (Customer customer in all)
            {
                Customers.Add(customer);
            }

            StatusMessage = $"{Customers.Count} customers";
        }
        finally
        {
            IsBusy = false;
        }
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