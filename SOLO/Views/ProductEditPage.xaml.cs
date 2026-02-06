using SOLO.Models;
using SOLO.Services;

namespace SOLO.Views;

public partial class ProductEditPage : ContentPage
{
    private readonly IDataService _dataService;
    private readonly Product _product;
    private List<Supplier> _suppliers;
    public ProductEditPage(IDataService dataService, Product product)
	{
		InitializeComponent();
        _dataService = dataService;
        _product = product;
        _suppliers = new List<Supplier>();
        NameEntry.Text = product.NameTov;
        PriceEntry.Text = product.Price?.ToString();
        QuantityEntry.Text = product.Quantity.ToString();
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

            if (_product.IdSupplier.HasValue)
            {
                var index = _suppliers.FindIndex(s => s.IdSupplier == _product.IdSupplier.Value);
                if (index >= 0)
                {
                    SupplierPicker.SelectedIndex = index;
                }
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

            _product.NameTov = NameEntry.Text.Trim();
            _product.Price = price;
            _product.Quantity = quantity;
            _product.IdSupplier = selectedSupplier.IdSupplier;

            await _dataService.UpdateProductAsync(_product);
            await DisplayAlert("Успех", "Товар обновлен", "OK");
            await Navigation.PopAsync();
        }
        catch (Exception ex)
        {
            await DisplayAlert("Ошибка", $"Не удалось обновить товар: {ex.Message}", "OK");
        }
    }

    private async void OnCancelClicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}