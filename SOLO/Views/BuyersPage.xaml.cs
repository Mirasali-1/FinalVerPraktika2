using SOLO.Models;
using SOLO.Services;
using System.Collections.ObjectModel;

namespace SOLO.Views;

public partial class BuyersPage : ContentPage
{
    private readonly IDataService _dataService;
    private ObservableCollection<Buyer> _allBuyers;
    private ObservableCollection<Buyer> _filteredBuyers;
    public BuyersPage(IDataService dataService)
	{
		InitializeComponent();
        _dataService = dataService;
        _allBuyers = new ObservableCollection<Buyer>();
        _filteredBuyers = new ObservableCollection<Buyer>();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadBuyers();
    }

    private async Task LoadBuyers()
    {
        try
        {
            var buyers = await _dataService.GetBuyersAsync();
            _allBuyers.Clear();
            _filteredBuyers.Clear();

            foreach (var buyer in buyers)
            {
                _allBuyers.Add(buyer);
                _filteredBuyers.Add(buyer);
            }

            BuyersCollection.ItemsSource = _filteredBuyers;
        }
        catch (Exception ex)
        {
            await DisplayAlert("Ошибка", $"Не удалось загрузить покупателей: {ex.Message}", "OK");
        }
    }

    private void OnSearchTextChanged(object sender, TextChangedEventArgs e)
    {
        var searchText = e.NewTextValue?.ToLower() ?? "";

        _filteredBuyers.Clear();

        var filtered = _allBuyers.Where(b =>
            b.BuyerName.ToLower().Contains(searchText) ||
            (b.AdressBuy?.ToLower().Contains(searchText) ?? false) ||
            (b.NumberBuy?.Contains(searchText) ?? false));

        foreach (var buyer in filtered)
        {
            _filteredBuyers.Add(buyer);
        }
    }

    private async void OnAddClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new BuyerAddPage(_dataService));
    }

    private async void OnEditClicked(object sender, EventArgs e)
    {
        var button = sender as Button;
        var buyer = button?.CommandParameter as Buyer;

        if (buyer != null)
        {
            await Navigation.PushAsync(new BuyerEditPage(_dataService, buyer));
        }
    }

    private async void OnDeleteClicked(object sender, EventArgs e)
    {
        var button = sender as Button;
        var buyer = button?.CommandParameter as Buyer;

        if (buyer != null)
        {
            bool answer = await DisplayAlert(
                "Подтверждение",
                $"Вы уверены, что хотите удалить покупателя '{buyer.BuyerName}'?",
                "Да",
                "Нет");

            if (answer)
            {
                try
                {
                    await _dataService.DeleteBuyerAsync(buyer.IdBuyers);
                    await LoadBuyers();
                    await DisplayAlert("Успех", "Покупатель удален", "OK");
                }
                catch (Exception ex)
                {
                    await DisplayAlert("Ошибка", $"Не удалось удалить: {ex.Message}", "OK");
                }
            }
        }
    }
}
