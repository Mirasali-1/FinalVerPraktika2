using System.Collections.ObjectModel;
using SOLO.Models;
using SOLO.Services;

namespace SOLO.Views;
public class OrderItemDisplay
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public int Quantity { get; set; }
}

public partial class OrderAddPage : ContentPage
{
    private readonly IDataService _dataService;
    private List<Employee> _employees;
    private List<Buyer> _buyers;
    private List<Product> _products;
    private ObservableCollection<OrderItemDisplay> _orderItems;
    public OrderAddPage(IDataService dataService)
    {
        InitializeComponent();
        _dataService = dataService;
        _employees = new List<Employee>();
        _buyers = new List<Buyer>();
        _products = new List<Product>();
        _orderItems = new ObservableCollection<OrderItemDisplay>();

        OrderItemsCollection.ItemsSource = _orderItems;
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
            _employees = await _dataService.GetEmployeesAsync();
            EmployeePicker.ItemsSource = _employees.Select(e => $"{e.IdEmployees}. {e.FIO}").ToList();

            _buyers = await _dataService.GetBuyersAsync();
            BuyerPicker.ItemsSource = _buyers.Select(b => $"{b.IdBuyers}. {b.BuyerName}").ToList();

            _products = await _dataService.GetProductsAsync();
            ProductPicker.ItemsSource = _products.Select(p => $"{p.IdProduct}. {p.NameTov} ({p.Quantity} шт.)").ToList();
        }
        catch (Exception ex)
        {
            await DisplayAlert("Ошибка", $"Не удалось загрузить данные: {ex.Message}", "OK");
        }
    }

    private async void OnAddItemClicked(object sender, EventArgs e)
    {
        if (ProductPicker.SelectedIndex == -1)
        {
            await DisplayAlert("Ошибка", "Выберите товар", "OK");
            return;
        }

        if (!int.TryParse(QuantityEntry.Text, out int quantity) || quantity <= 0)
        {
            await DisplayAlert("Ошибка", "Введите корректное количество", "OK");
            return;
        }

        var selectedProduct = _products[ProductPicker.SelectedIndex];

        if (selectedProduct.Quantity < quantity)
        {
            await DisplayAlert("Ошибка", $"Недостаточно товара на складе. Доступно: {selectedProduct.Quantity} шт.", "OK");
            return;
        }

        var existingItem = _orderItems.FirstOrDefault(i => i.ProductId == selectedProduct.IdProduct);
        if (existingItem != null)
        {
            await DisplayAlert("Ошибка", "Этот товар уже добавлен в заказ", "OK");
            return;
        }

        _orderItems.Add(new OrderItemDisplay
        {
            ProductId = selectedProduct.IdProduct,
            ProductName = selectedProduct.NameTov,
            Quantity = quantity
        });

        ProductPicker.SelectedIndex = -1;
        QuantityEntry.Text = "1";
    }

    private void OnRemoveItemClicked(object sender, EventArgs e)
    {
        var button = sender as Button;
        var item = button?.CommandParameter as OrderItemDisplay;

        if (item != null)
        {
            _orderItems.Remove(item);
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

        if (_orderItems.Count == 0)
        {
            await DisplayAlert("Ошибка", "Добавьте хотя бы один товар в заказ", "OK");
            return;
        }

        try
        {
            var selectedEmployee = _employees[EmployeePicker.SelectedIndex];
            var selectedBuyer = _buyers[BuyerPicker.SelectedIndex];
            var selectedStatus = StatusPicker.SelectedItem?.ToString() ?? "В обработке";

            var order = new Order
            {
                Code = CodeEntry.Text.Trim(),
                IdEmployees = selectedEmployee.IdEmployees,
                IdBuyers = selectedBuyer.IdBuyers,
                Status = selectedStatus,
                Description = DescriptionEditor.Text?.Trim()
            };

            await _dataService.AddOrderAsync(order);

            var orders = await _dataService.GetOrdersAsync();
            var createdOrder = orders.FirstOrDefault(o => o.Code == order.Code);

            if (createdOrder != null)
            {
                foreach (var item in _orderItems)
                {
                    var orderItem = new OrderItem
                    {
                        IdOrder = createdOrder.IdOrder,
                        IdProduct = item.ProductId,
                        Quantity = item.Quantity
                    };

                    await _dataService.AddOrderItemAsync(orderItem);

                    var product = await _dataService.GetProductByIdAsync(item.ProductId);
                    if (product != null)
                    {
                        product.Quantity -= item.Quantity;
                        await _dataService.UpdateProductAsync(product);
                    }
                }
            }

            await DisplayAlert("Успех", "Заказ создан", "OK");
            await Navigation.PopAsync();
        }
        catch (Exception ex)
        {
            await DisplayAlert("Ошибка", $"Не удалось создать заказ: {ex.Message}", "OK");
        }
    }

    private async void OnCancelClicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}

