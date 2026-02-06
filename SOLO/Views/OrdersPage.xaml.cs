using SOLO.Models;
using SOLO.Services;
using System.Collections.ObjectModel;

namespace SOLO.Views;

public partial class OrdersPage : ContentPage
{
    private readonly IDataService _dataService;
    private ObservableCollection<Order> _allOrders;
    private ObservableCollection<Order> _filteredOrders;
    public OrdersPage(IDataService dataService)
	{
		InitializeComponent();
        _dataService = dataService;
        _allOrders = new ObservableCollection<Order>();
        _filteredOrders = new ObservableCollection<Order>();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadOrders();
    }

    private async Task LoadOrders()
    {
        try
        {
            var orders = await _dataService.GetOrdersAsync();
            _allOrders.Clear();
            _filteredOrders.Clear();

            foreach (var order in orders)
            {
                _allOrders.Add(order);
                _filteredOrders.Add(order);
            }

            OrdersCollection.ItemsSource = _filteredOrders;
        }
        catch (Exception ex)
        {
            await DisplayAlert("Ошибка", $"Не удалось загрузить заказы: {ex.Message}", "OK");
        }
    }

    private void OnSearchTextChanged(object sender, TextChangedEventArgs e)
    {
        var searchText = e.NewTextValue?.ToLower() ?? "";

        _filteredOrders.Clear();

        var filtered = _allOrders.Where(o =>
            (o.Code?.ToLower().Contains(searchText) ?? false) ||
            (o.Buyer?.BuyerName.ToLower().Contains(searchText) ?? false) ||
            (o.Employee?.FIO.ToLower().Contains(searchText) ?? false));

        foreach (var order in filtered)
        {
            _filteredOrders.Add(order);
        }
    }

    private async void OnAddClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new OrderAddPage(_dataService));
    }

    private async void OnViewClicked(object sender, EventArgs e)
    {
        var button = sender as Button;
        var order = button?.CommandParameter as Order;

        if (order != null)
        {
            await Navigation.PushAsync(new OrderDetailPage(_dataService, order.IdOrder));
        }
    }

    private async void OnEditClicked(object sender, EventArgs e)
    {
        var button = sender as Button;
        var order = button?.CommandParameter as Order;

        if (order != null)
        {
            await Navigation.PushAsync(new OrderEditPage(_dataService, order.IdOrder));
        }
    }

    private async void OnDeleteClicked(object sender, EventArgs e)
    {
        var button = sender as Button;
        var order = button?.CommandParameter as Order;

        if (order != null)
        {
            bool answer = await DisplayAlert(
                "Подтверждение",
                $"Вы уверены, что хотите удалить заказ '{order.Code}'?",
                "Да",
                "Нет");

            if (answer)
            {
                try
                {
                    await _dataService.DeleteOrderAsync(order.IdOrder);
                    await LoadOrders();
                    await DisplayAlert("Успех", "Заказ удален", "OK");
                }
                catch (Exception ex)
                {
                    await DisplayAlert("Ошибка", $"Не удалось удалить: {ex.Message}", "OK");
                }
            }
        }
    }
}