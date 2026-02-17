using API.Entities;

namespace API.Infrastructure
{
    public static class DbSeeder
    {
        public static async Task SeedAsync(AppDbContext context)
        {
            if (context.Products.Any()) return;

            context.Products.AddRange(
                new Product { Name = "Laptop Dell", Price = 15000.00m, Stock = 50 },
                new Product { Name = "Mouse Logitech", Price = 450.00m, Stock = 200 },
                new Product { Name = "Teclado Mecánico", Price = 1200.00m, Stock = 75 },
                new Product { Name = "Monitor Samsung", Price = 4500.00m, Stock = 30 },
                new Product { Name = "Webcam HD", Price = 890.00m, Stock = 100 }
            );

            await context.SaveChangesAsync();
        }
    }
}
