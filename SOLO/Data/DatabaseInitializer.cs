using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace SOLO.Data
{
     public static class DatabaseInitializer
        {
            public static void Initialize(WarehouseDbContext context)
            {
                try
                {
                    // Проверяем подключение к БД
                    if (context.Database.CanConnect())
                    {
                        Console.WriteLine("✅ Подключение к PostgreSQL успешно!");

                        // Применяем миграции (если есть)
                        // context.Database.Migrate();
                    }
                    else
                    {
                        Console.WriteLine("❌ Не удалось подключиться к PostgreSQL");
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"❌ Ошибка подключения к БД: {ex.Message}");
                }
            }
        }
    }

