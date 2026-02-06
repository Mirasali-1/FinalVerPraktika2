using Microsoft.Extensions.Logging;
using SOLO.Services;
using SOLO.Views;
using SOLO.Data;
using Microsoft.EntityFrameworkCore;

namespace SOLO
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });
            string connectionString = "Host=localhost;Port=5432;Database=Warehouse;Username=postgres;Password=1234";
            
            builder.Services.AddDbContext<WarehouseDbContext>(options =>
            options.UseNpgsql(connectionString));
            builder.Services.AddSingleton<IDataService, PostgresDataService>();
            builder.Services.AddTransient<MainPage>();
            builder.Services.AddTransient<SuppliersPage>();
            builder.Services.AddTransient<SupplierAddPage>();
            builder.Services.AddTransient<SupplierEditPage>();
            builder.Services.AddTransient<ProductsPage>();
            builder.Services.AddTransient<ProductAddPage>();
            builder.Services.AddTransient<ProductEditPage>();
            builder.Services.AddTransient<BuyersPage>();
            builder.Services.AddTransient<BuyerAddPage>();
            builder.Services.AddTransient<BuyerEditPage>();
            builder.Services.AddTransient<EmployeesPage>();
            builder.Services.AddTransient<EmployeeAddPage>();
            builder.Services.AddTransient<EmployeeEditPage>();
            builder.Services.AddTransient<OrdersPage>();
            builder.Services.AddTransient<OrderAddPage>();
            builder.Services.AddTransient<OrderEditPage>();
            builder.Services.AddTransient<OrderDetailPage>();

#if DEBUG
            builder.Logging.AddDebug();
#endif

            var app = builder.Build();
            using(var scope = app.Services.CreateScope()) 
            {
                var dbContext = scope.ServiceProvider.GetRequiredService<WarehouseDbContext>();
                DatabaseInitializer.Initialize(dbContext);
            }
            return app;
        }
    }
}
