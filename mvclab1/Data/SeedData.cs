using MvcLab1.Models;

namespace MvcLab1.Data
{
    public static class SeedData
    {
        public static async Task InitializeAsync(AppDbContext context)
        {
            // ================= PRODUCTS =================

            if (!context.Products.Any())
            {
                var products = new Product[]
                {
                    new Product
                    {
                        Name = "Ноутбук ASUS",
                        Price = 75000m,
                        Category = "Электроника",
                        Description = "Игровой ноутбук RTX",
                        CreatedDate = DateTime.Now,
                        InStock = true
                    },

                    new Product
                    {
                        Name = "Samsung Galaxy",
                        Price = 45000m,
                        Category = "Телефоны",
                        Description = "Смартфон Samsung",
                        CreatedDate = DateTime.Now,
                        InStock = true
                    },

                    new Product
                    {
                        Name = "Книга C#",
                        Price = 1200m,
                        Category = "Книги",
                        Description = "Изучение C#",
                        CreatedDate = DateTime.Now,
                        InStock = false
                    }
                };

                await context.Products.AddRangeAsync(products);
            }

            // ================= CARS =================

            if (!context.Cars.Any())
            {
                var cars = new Car[]
                {
                    new Car
                    {
                        Brand = "Toyota",
                        Model = "Camry",
                        Year = 2020,
                        Price = 2500000m,
                        EngineVolume = 2.5m,
                        Color = "Черный",
                        IsAvailable = true
                    },

                    new Car
                    {
                        Brand = "BMW",
                        Model = "X5",
                        Year = 2022,
                        Price = 6200000m,
                        EngineVolume = 3.0m,
                        Color = "Белый",
                        IsAvailable = true
                    },

                    new Car
                    {
                        Brand = "Lada",
                        Model = "Vesta",
                        Year = 2019,
                        Price = 1100000m,
                        EngineVolume = 1.6m,
                        Color = "Серый",
                        IsAvailable = false
                    }
                };

                await context.Cars.AddRangeAsync(cars);
            }

            await context.SaveChangesAsync();
        }
    }
}