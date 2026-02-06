using System.Collections.ObjectModel;
using SOLO.Models;
using SOLO.Services;

namespace SOLO.Views;

public partial class EmployeesPage : ContentPage
{
    private readonly IDataService _dataService;
    private ObservableCollection<Employee> _allEmployees;
    private ObservableCollection<Employee> _filteredEmployees;
    public EmployeesPage(IDataService dataService)
	{
		InitializeComponent();
        _dataService = dataService;
        _allEmployees = new ObservableCollection<Employee>();
        _filteredEmployees = new ObservableCollection<Employee>();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadEmployees();
    }

    private async Task LoadEmployees()
    {
        try
        {
            var employees = await _dataService.GetEmployeesAsync();
            _allEmployees.Clear();
            _filteredEmployees.Clear();

            foreach (var employee in employees)
            {
                _allEmployees.Add(employee);
                _filteredEmployees.Add(employee);
            }

            EmployeesCollection.ItemsSource = _filteredEmployees;
        }
        catch (Exception ex)
        {
            await DisplayAlert("Ошибка", $"Не удалось загрузить сотрудников: {ex.Message}", "OK");
        }
    }

    private void OnSearchTextChanged(object sender, TextChangedEventArgs e)
    {
        var searchText = e.NewTextValue?.ToLower() ?? "";

        _filteredEmployees.Clear();

        var filtered = _allEmployees.Where(emp =>
            emp.FIO.ToLower().Contains(searchText) ||
            (emp.Expirience?.ToLower().Contains(searchText) ?? false) ||
            (emp.NumberEmp?.Contains(searchText) ?? false));

        foreach (var employee in filtered)
        {
            _filteredEmployees.Add(employee);
        }
    }

    private async void OnAddClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new EmployeeAddPage(_dataService));
    }

    private async void OnEditClicked(object sender, EventArgs e)
    {
        var button = sender as Button;
        var employee = button?.CommandParameter as Employee;

        if (employee != null)
        {
            await Navigation.PushAsync(new EmployeeEditPage(_dataService, employee));
        }
    }

    private async void OnDeleteClicked(object sender, EventArgs e)
    {
        var button = sender as Button;
        var employee = button?.CommandParameter as Employee;

        if (employee != null)
        {
            bool answer = await DisplayAlert(
                "Подтверждение",
                $"Вы уверены, что хотите удалить сотрудника '{employee.FIO}'?",
                "Да",
                "Нет");

            if (answer)
            {
                try
                {
                    await _dataService.DeleteEmployeeAsync(employee.IdEmployees);
                    await LoadEmployees();
                    await DisplayAlert("Успех", "Сотрудник удален", "OK");
                }
                catch (Exception ex)
                {
                    await DisplayAlert("Ошибка", $"Не удалось удалить: {ex.Message}", "OK");
                }
            }
        }
    }
}