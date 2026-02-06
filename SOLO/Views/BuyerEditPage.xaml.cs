using SOLO.Models;
using SOLO.Services;

namespace SOLO.Views;

public partial class BuyerEditPage : ContentPage
{
    private readonly IDataService _dataService;
    private readonly Buyer _buyer;
    public BuyerEditPage(IDataService dataService, Buyer buyer)
	{
		InitializeComponent();
        _dataService = dataService;
        _buyer = buyer;

        NameEntry.Text = buyer.BuyerName;
        PhoneEntry.Text = buyer.NumberBuy;
        AddressEntry.Text = buyer.AdressBuy;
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
            _buyer.BuyerName = NameEntry.Text.Trim();
            _buyer.NumberBuy = PhoneEntry.Text.Trim();
            _buyer.AdressBuy = AddressEntry.Text.Trim();

            await _dataService.UpdateBuyerAsync(_buyer);
            await DisplayAlert("Успех", "Покупатель обновлен", "OK");
            await Navigation.PopAsync();
        }
        catch (Exception ex)
        {
            await DisplayAlert("Ошибка", $"Не удалось обновить покупателя: {ex.Message}", "OK");
        }
    }

    private async void OnCancelClicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}
