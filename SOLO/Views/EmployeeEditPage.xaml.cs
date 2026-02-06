using SOLO.Models;
using SOLO.Services;

namespace SOLO.Views;

public partial class EmployeeEditPage : ContentPage
{
    private readonly IDataService _dataService;
    private readonly Employee _employee;
    public EmployeeEditPage(IDataService dataService, Employee employee)
	{
		InitializeComponent();
        _dataService = dataService;
        _employee = employee;

        FIOEntry.Text = employee.FIO;
        ExperienceEntry.Text = employee.Expirience;
        PhoneEntry.Text = employee.NumberEmp;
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
            _employee.FIO = FIOEntry.Text.Trim();
            _employee.Expirience = ExperienceEntry.Text.Trim();
            _employee.NumberEmp = PhoneEntry.Text.Trim();

            await _dataService.UpdateEmployeeAsync(_employee);
            await DisplayAlert("Успех", "Сотрудник обновлен", "OK");
            await Navigation.PopAsync();
        }
        catch (Exception ex)
        {
            await DisplayAlert("Ошибка", $"Не удалось обновить сотрудника: {ex.Message}", "OK");
        }
    }

    private async void OnCancelClicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}
