using SOLO.Models;
using SOLO.Services;

namespace SOLO.Views;

public partial class ProductAddPage : ContentPage
{
    private readonly IDataService _dataService;
    private List<Supplier> _suppliers;
    public ProductAddPage(IDataService dataService)
	{
		InitializeComponent();
        _dataService = dataService;
        _suppliers = new List<Supplier>();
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
            _suppliers = await _dataService.GetSuppliersAsync();

            SupplierPicker.ItemsSource = _suppliers.Select(s => $"{s.IdSupplier}. {s.NameSup}").ToList();

            if (_suppliers.Count > 0)
            {
                SupplierPicker.SelectedIndex = 0;
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Ошибка", $"Не удалось загрузить поставщиков: {ex.Message}", "OK");
        }
    }

    private async void OnSaveClicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(NameEntry.Text))
        {
            await DisplayAlert("Ошибка", "Введите название товара", "OK");
            return;
        }

        if (string.IsNullOrWhiteSpace(PriceEntry.Text) || !float.TryParse(PriceEntry.Text, out float price))
        {
            await DisplayAlert("Ошибка", "Введите корректную цену", "OK");
            return;
        }

        if (string.IsNullOrWhiteSpace(QuantityEntry.Text) || !int.TryParse(QuantityEntry.Text, out int quantity))
        {
            await DisplayAlert("Ошибка", "Введите корректное количество", "OK");
            return;
        }

        if (SupplierPicker.SelectedIndex == -1)
        {
            await DisplayAlert("Ошибка", "Выберите поставщика", "OK");
            return;
        }

        try
        {
            var selectedSupplier = _suppliers[SupplierPicker.SelectedIndex];

            var product = new Product
            {
                NameTov = NameEntry.Text.Trim(),
                Price = price,
                Quantity = quantity,
                IdSupplier = selectedSupplier.IdSupplier
            };

            await _dataService.AddProductAsync(product);
            await DisplayAlert("Успех", "Товар добавлен", "OK");
            await Navigation.PopAsync();
        }
        catch (Exception ex)
        {
            await DisplayAlert("Ошибка", $"Не удалось добавить товар: {ex.Message}", "OK");
        }
    }

    private async void OnCancelClicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}