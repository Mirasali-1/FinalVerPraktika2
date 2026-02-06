using SOLO.Services;
using SOLO.Views;
namespace SOLO
{
    public partial class App : Application
    {
        public App(IDataService dataService)
        {
            InitializeComponent();
            MainPage = new NavigationPage(new MainPage(dataService))
            {
                BarBackgroundColor = Colors.LightBlue,
                BarTextColor = Colors.White
            };
        }
    }
}