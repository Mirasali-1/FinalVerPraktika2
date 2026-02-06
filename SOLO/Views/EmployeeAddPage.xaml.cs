using SOLO.Models;
using SOLO.Services;

namespace SOLO.Views;

public partial class EmployeeAddPage : ContentPage
{
    private readonly IDataService _dataService;
    public EmployeeAddPage(IDataService dataService)
	{
		InitializeComponent();
        _dataService = dataService;
    }

    private async void OnSaveClicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(FIOEntry.Text))
        {
            await DisplayAlert("Ошибка", "Введите ФИО сотрудника", "OK");
            return;
        }

        if (string.IsNullOrWhiteSpace(ExperienceEntry.Text))
        {
            await DisplayAlert("Ошибка", "Введите опыт работы", "OK");
            return;
        }

        if (string.IsNullOrWhiteSpace(PhoneEntry.Text))
        {
            await DisplayAlert("Ошибка", "Введите телефон", "OK");
            return;
        }

        try
        {
            var employee = new Employee
            {
                FIO = FIOEntry.Text.Trim(),
                Expirience = ExperienceEntry.Text.Trim(),
                NumberEmp = PhoneEntry.Text.Trim()
            };

            await _dataService.AddEmployeeAsync(employee);
            await DisplayAlert("Успех", "Сотрудник добавлен", "OK");
            await Navigation.PopAsync();
        }
        catch (Exception ex)
        {
            await DisplayAlert("Ошибка", $"Не удалось добавить сотрудника: {ex.Message}", "OK");
        }
    }

    private async void OnCancelClicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}