using SOLO.Services;
namespace SOLO.Views;

public partial class MainPage : ContentPage
{
    private readonly IDataService _dataService;
    public MainPage(IDataService dataService)
	{
		InitializeComponent();
        _dataService = dataService;
    }
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadStatistics();
    }

    private async Task LoadStatistics()
    {
        try
        {
            var products = await _dataService.GetProductsAsync();
            var suppliers = await _dataService.GetSuppliersAsync();
            var orders = await _dataService.GetOrdersAsync();

            ProductCountLabel.Text = products.Count.ToString();
            SupplierCountLabel.Text = suppliers.Count.ToString();
            OrderCountLabel.Text = orders.Count.ToString();
        }
        catch (Exception ex)
        {
            await DisplayAlert("Ошибка", $"Не удалось загрузить статистику: {ex.Message}", "OK");
        }
    }

    private async void OnProductsClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new ProductsPage(_dataService));
    }

    private async void OnSuppliersClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new SuppliersPage(_dataService));
    }

    private async void OnOrdersClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new OrdersPage(_dataService));
    }

    private async void OnEmployeesClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new EmployeesPage(_dataService));
    }

    private async void OnBuyersClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new BuyersPage(_dataService));
    }
}
