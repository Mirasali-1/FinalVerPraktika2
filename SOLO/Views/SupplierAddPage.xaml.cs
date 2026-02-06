using SOLO.Models;
using SOLO.Services;
namespace SOLO.Views;

public partial class SupplierAddPage : ContentPage
{
    private readonly IDataService _dataService;
    public SupplierAddPage(IDataService dataService)
	{
		InitializeComponent();
        _dataService = dataService;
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
            var supplier = new Supplier
            {
                NameSup = NameEntry.Text.Trim(),
                AdressSup = AddressEntry.Text.Trim(),
                NumberSup = PhoneEntry.Text.Trim()
            };

            await _dataService.AddSupplierAsync(supplier);
            await DisplayAlert("Успех", "Поставщик добавлен", "OK");
            await Navigation.PopAsync();
        }
        catch (Exception ex)
        {
            await DisplayAlert("Ошибка", $"Не удалось добавить поставщика: {ex.Message}", "OK");
        }
    }

    private async void OnCancelClicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}