using SOLO.Models;
using SOLO.Services;

namespace SOLO.Views;

public partial class OrderEditPage : ContentPage
{
    private readonly IDataService _dataService;
    private readonly int _orderId;
    private Order _order;
    private List<Employee> _employees;
    private List<Buyer> _buyers;
    public OrderEditPage(IDataService dataService, int orderId)
	{
		InitializeComponent();
        _dataService = dataService;
        _orderId = orderId;
        _employees = new List<Employee>();
        _buyers = new List<Buyer>();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadData();
    }

    private async Task LoadData()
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

            _employees = await _dataService.GetEmployeesAsync();
            EmployeePicker.ItemsSource = _employees.Select(e => $"{e.IdEmployees}. {e.FIO}").ToList();

            _buyers = await _dataService.GetBuyersAsync();
            BuyerPicker.ItemsSource = _buyers.Select(b => $"{b.IdBuyers}. {b.BuyerName}").ToList();

            CodeEntry.Text = _order.Code;
            DescriptionEditor.Text = _order.Description;

            if (_order.IdEmployees.HasValue)
            {
                var empIndex = _employees.FindIndex(e => e.IdEmployees == _order.IdEmployees.Value);
                if (empIndex >= 0)
                    EmployeePicker.SelectedIndex = empIndex;
            }

            if (_order.IdBuyers.HasValue)
            {
                var buyerIndex = _buyers.FindIndex(b => b.IdBuyers == _order.IdBuyers.Value);
                if (buyerIndex >= 0)
                    BuyerPicker.SelectedIndex = buyerIndex;
            }

            var statuses = new[] { "В обработке", "Подтвержден", "В сборке", "Готов к отгрузке", "Отгружен", "Доставлен", "Отменен" };
            var statusIndex = Array.IndexOf(statuses, _order.Status);
            if (statusIndex >= 0)
                StatusPicker.SelectedIndex = statusIndex;
        }
        catch (Exception ex)
        {
            await DisplayAlert("Ошибка", $"Не удалось загрузить данные: {ex.Message}", "OK");
        }
    }

    private async void OnSaveClicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(CodeEntry.Text))
        {
            await DisplayAlert("Ошибка", "Введите код заказа", "OK");
            return;
        }

        if (EmployeePicker.SelectedIndex == -1)
        {
            await DisplayAlert("Ошибка", "Выберите сотрудника", "OK");
            return;
        }

        if (BuyerPicker.SelectedIndex == -1)
        {
            await DisplayAlert("Ошибка", "Выберите покупателя", "OK");
            return;
        }

        try
        {
            var selectedEmployee = _employees[EmployeePicker.SelectedIndex];
            var selectedBuyer = _buyers[BuyerPicker.SelectedIndex];
            var selectedStatus = StatusPicker.SelectedItem?.ToString() ?? "В обработке";

            _order.Code = CodeEntry.Text.Trim();
            _order.IdEmployees = selectedEmployee.IdEmployees;
            _order.IdBuyers = selectedBuyer.IdBuyers;
            _order.Status = selectedStatus;
            _order.Description = DescriptionEditor.Text?.Trim();
            await _dataService.UpdateOrderAsync(_order);
            await DisplayAlert("Успех", "Заказ обновлен", "OK");
            await Navigation.PopAsync();
        }
        catch (Exception ex)
        {
            await DisplayAlert("Ошибка", $"Не удалось обновить заказ: {ex.Message}", "OK");
        }
    }

    private async void OnCancelClicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}

       