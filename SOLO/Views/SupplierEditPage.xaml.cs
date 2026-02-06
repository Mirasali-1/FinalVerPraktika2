using SOLO.Models;
using SOLO.Services;
namespace SOLO.Views;

public partial class SupplierEditPage : ContentPage
{
    private readonly IDataService _dataService;
    private readonly Supplier _supplier;
    public SupplierEditPage(IDataService dataService, Supplier supplier)
	{
		InitializeComponent();
        _dataService = dataService;
        _supplier = supplier;

        NameEntry.Text = supplier.NameSup;
        AddressEntry.Text = supplier.AdressSup;
        PhoneEntry.Text = supplier.NumberSup;
    }

    private async void OnSaveClicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(NameEntry.Text))
        {
            await DisplayAlert("Ошибка", "Введите название поставщика", "OK");
            return;
        }

        if (string.IsNullOrWhiteSpace(AddressEntry.Text))
        {
            await DisplayAlert("Ошибка", "Введите адрес", "OK");
            return;
        }

        if (string.IsNullOrWhiteSpace(PhoneEntry.Text))
        {
            await DisplayAlert("Ошибка", "Введите телефон", "OK");
            return;
        }

        try
        {
            _supplier.NameSup = NameEntry.Text.Trim();
            _supplier.AdressSup = AddressEntry.Text.Trim();
            _supplier.NumberSup = PhoneEntry.Text.Trim();

            await _dataService.UpdateSupplierAsync(_supplier);
            await DisplayAlert("Успех", "Поставщик обновлен", "OK");
            await Navigation.PopAsync();
        }
        catch (Exception ex)
        {
            await DisplayAlert("Ошибка", $"Не удалось обновить поставщика: {ex.Message}", "OK");
        }
    }

    private async void OnCancelClicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}
