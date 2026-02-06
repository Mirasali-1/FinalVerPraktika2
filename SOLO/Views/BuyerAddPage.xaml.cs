using SOLO.Models;
using SOLO.Services;

namespace SOLO.Views;

public partial class BuyerAddPage : ContentPage
{
    private readonly IDataService _dataService;
    public BuyerAddPage(IDataService dataService)
	{
		InitializeComponent();
        _dataService = dataService;
    }

    private async void OnSaveClicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(NameEntry.Text))
        {
            await DisplayAlert("Ошибка", "Введите ФИО покупателя", "OK");
            return;
        }

        if (string.IsNullOrWhiteSpace(PhoneEntry.Text))
        {
            await DisplayAlert("Ошибка", "Введите телефон", "OK");
            return;
        }

        if (string.IsNullOrWhiteSpace(AddressEntry.Text))
        {
            await DisplayAlert("Ошибка", "Введите адрес", "OK");
            return;
        }

        try
        {
            var buyer = new Buyer
            {
                BuyerName = NameEntry.Text.Trim(),
                NumberBuy = PhoneEntry.Text.Trim(),
                AdressBuy = AddressEntry.Text.Trim()
            };

            await _dataService.AddBuyerAsync(buyer);
            await DisplayAlert("Успех", "Покупатель добавлен", "OK");
            await Navigation.PopAsync();
        }
        catch (Exception ex)
        {
            await DisplayAlert("Ошибка", $"Не удалось добавить покупателя: {ex.Message}", "OK");
        }
    }

    private async void OnCancelClicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}
