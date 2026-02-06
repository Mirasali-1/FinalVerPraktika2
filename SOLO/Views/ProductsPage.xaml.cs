using System.Collections.ObjectModel;
using SOLO.Models;
using SOLO.Services;

namespace SOLO.Views;

public partial class ProductsPage : ContentPage
{
    private readonly IDataService _dataService;
    private ObservableCollection<Product> _allProducts;
    private ObservableCollection<Product> _filteredProducts;
    public ProductsPage(IDataService dataService)
	{
		InitializeComponent();
        _dataService = dataService;
        _allProducts = new ObservableCollection<Product>();
        _filteredProducts = new ObservableCollection<Product>();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadProducts();
    }

    private async Task LoadProducts()
    {
        try
        {
            var products = await _dataService.GetProductsAsync();
            _allProducts.Clear();
            _filteredProducts.Clear();

            foreach (var product in products)
            {
                _allProducts.Add(product);
                _filteredProducts.Add(product);
            }

            ProductsCollection.ItemsSource = _filteredProducts;
        }
        catch (Exception ex)
        {
            await DisplayAlert("Ошибка", $"Не удалось загрузить товары: {ex.Message}", "OK");
        }
    }

    private void OnSearchTextChanged(object sender, TextChangedEventArgs e)
    {
        var searchText = e.NewTextValue?.ToLower() ?? "";

        _filteredProducts.Clear();

        var filtered = _allProducts.Where(p =>
            p.NameTov.ToLower().Contains(searchText) ||
            (p.Supplier?.NameSup.ToLower().Contains(searchText) ?? false));

        foreach (var product in filtered)
        {
            _filteredProducts.Add(product);
        }
    }

    private async void OnAddClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new ProductAddPage(_dataService));
    }

    private async void OnEditClicked(object sender, EventArgs e)
    {
        var button = sender as Button;
        var product = button?.CommandParameter as Product;

        if (product != null)
        {
            await Navigation.PushAsync(new ProductEditPage(_dataService, product));
        }
    }

    private async void OnDeleteClicked(object sender, EventArgs e)
    {
        var button = sender as Button;
        var product = button?.CommandParameter as Product;

        if (product != null)
        {
            bool answer = await DisplayAlert(
                "Подтверждение",
                $"Вы уверены, что хотите удалить товар '{product.NameTov}'?",
                "Да",
                "Нет");

            if (answer)
            {
                try
                {
                    await _dataService.DeleteProductAsync(product.IdProduct);
                    await LoadProducts();
                    await DisplayAlert("Успех", "Товар удален", "OK");
                }
                catch (Exception ex)
                {
                    await DisplayAlert("Ошибка", $"Не удалось удалить: {ex.Message}", "OK");
                }
            }
        }
    }
}