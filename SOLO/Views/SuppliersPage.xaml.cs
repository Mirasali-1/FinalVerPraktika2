using System.Collections.ObjectModel;
using SOLO.Models;
using SOLO.Services;


namespace SOLO.Views;

public partial class SuppliersPage : ContentPage
{
    private readonly IDataService _dataService;
    private ObservableCollection<Supplier> _allSuppliers;
    private ObservableCollection<Supplier> _filteredSuppliers;
    public SuppliersPage(IDataService dataService)
	{
		InitializeComponent();
        _dataService = dataService;
        _allSuppliers = new ObservableCollection<Supplier>();
        _filteredSuppliers = new ObservableCollection<Supplier>();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadSuppliers();
    }

    private async Task LoadSuppliers()
    {
        try
        {
            var suppliers = await _dataService.GetSuppliersAsync();
            _allSuppliers.Clear();
            _filteredSuppliers.Clear();

            foreach (var supplier in suppliers)
            {
                _allSuppliers.Add(supplier);
                _filteredSuppliers.Add(supplier);
            }

            SuppliersCollection.ItemsSource = _filteredSuppliers;
        }
        catch (Exception ex)
        {
            await DisplayAlert("Ошибка", $"Не удалось загрузить поставщиков: {ex.Message}", "OK");
        }
    }

    private void OnSearchTextChanged(object sender, TextChangedEventArgs e)
    {
        var searchText = e.NewTextValue?.ToLower() ?? "";

        _filteredSuppliers.Clear();

        var filtered = _allSuppliers.Where(s =>
            s.NameSup.ToLower().Contains(searchText) ||
            (s.AdressSup?.ToLower().Contains(searchText) ?? false) ||
            (s.NumberSup?.Contains(searchText) ?? false));

        foreach (var supplier in filtered)
        {
            _filteredSuppliers.Add(supplier);
        }
    }

    private async void OnAddClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new SupplierAddPage(_dataService));
    }

    private async void OnEditClicked(object sender, EventArgs e)
    {
        var button = sender as Button;
        var supplier = button?.CommandParameter as Supplier;

        if (supplier != null)
        {
            await Navigation.PushAsync(new SupplierEditPage(_dataService, supplier));
        }
    }

    private async void OnDeleteClicked(object sender, EventArgs e)
    {
        var button = sender as Button;
        var supplier = button?.CommandParameter as Supplier;

        if (supplier != null)
        {
            bool answer = await DisplayAlert(
                "Подтверждение",
                $"Вы уверены, что хотите удалить поставщика '{supplier.NameSup}'?",
                "Да",
                "Нет");

            if (answer)
            {
                try
                {
                    await _dataService.DeleteSupplierAsync(supplier.IdSupplier);
                    await LoadSuppliers();
                    await DisplayAlert("Успех", "Поставщик удален", "OK");
                }
                catch (Exception ex)
                {
                    await DisplayAlert("Ошибка", $"Не удалось удалить: {ex.Message}", "OK");
                }
            }
        }
    }
}