using SOLO.Models;
using SOLO.Services;

namespace SOLO.Views;

public partial class OrderDetailPage : ContentPage
{
    private readonly IDataService _dataService;
    private readonly int _orderId;
    private Order _order;
    public OrderDetailPage(IDataService dataService, int orderId)
	{
		InitializeComponent();
        _dataService = dataService;
        _orderId = orderId;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadOrderDetails();
    }

    private async Task LoadOrderDetails()
    {
        try
        {
            _order = await _dataService.GetOrderByIdAsync(_orderId);

            if (_order == null)
            {
                await DisplayAlert("Ошибка", "Заказ не найден", "OK");
                await Navigation.PopAsync();
                return;
            }

            TitleLabel.Text = $"Заказ №{_order.Code}";
            CodeLabel.Text = _order.Code ?? "—";
            BuyerLabel.Text = _order.Buyer?.BuyerName ?? "Не указан";
            EmployeeLabel.Text = _order.Employee?.FIO ?? "Не указан";
            StatusLabel.Text = _order.Status ?? "В обработке";
            DescriptionLabel.Text = string.IsNullOrWhiteSpace(_order.Description) ? "—" : _order.Description;

            OrderItemsCollection.ItemsSource = _order.OrderItems;

            CalculateTotalCost();
        }
        catch (Exception ex)
        {
            await DisplayAlert("Ошибка", $"Не удалось загрузить детали заказа: {ex.Message}", "OK");
        }
    }

    private void CalculateTotalCost()
    {
        float totalCost = 0;

        if (_order?.OrderItems != null)
        {
            foreach (var item in _order.OrderItems)
            {
                if (item.Product?.Price != null)
                {
                    totalCost += item.Product.Price.Value * item.Quantity;
                }
            }
        }

        TotalCostLabel.Text = $"{totalCost:F2} руб.";
    }

    private async void OnBackClicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}
