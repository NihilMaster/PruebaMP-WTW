using System.Net.Http.Json;
using System.Text;
using System.Text.Json;

namespace Client;

class Program
{
    private static readonly string BaseUrl = "http://localhost:5037";
    // private static readonly string BaseUrl = "http://localhost:5037";
    // Microsoft.Hosting.Lifetime: Information: Now listening on: http://localhost:5037

    private static readonly HttpClient _client = new()
    {
        BaseAddress = new Uri(BaseUrl)
    };

    static async Task Main(string[] args)
    {
        Console.WriteLine(" Cliente Consumidor - Prueba API Productos y Pedidos");
        Console.WriteLine("========================================================\n");

        try
        {
            await ListProductsAsync();
            var orderId = await CreateOrderAsync();
            await GetOrderAsync(orderId);

            Console.WriteLine("\n Todas las operaciones completadas exitosamente!");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\n Error: {ex.Message}");
        }

        Console.WriteLine("\nPresione cualquier tecla para salir...");
        Console.ReadKey();
    }

    /// <summary>
    /// 1.a. Consulte GET /api/products
    /// </summary>
    private static async Task ListProductsAsync()
    {
        Console.WriteLine(" 1. Consultando productos...");

        var response = await _client.GetAsync("/products");
        response.EnsureSuccessStatusCode();

        var products = await response.Content.ReadFromJsonAsync<List<ProductDto>>();

        Console.WriteLine($"   Se encontraron {products?.Count ?? 0} productos\n");

        if (products != null)
        {
            foreach (var p in products.Take(3)) // Mostrar solo 3 para no saturar
            {
                Console.WriteLine($"   - ID: {p.Id}, Nombre: {p.Name}, Precio: ${p.Price}, Stock: {p.Stock}");
            }
        }
        Console.WriteLine();
    }

    /// <summary>
    /// 1.b. Cree un pedido POST /api/orders
    /// </summary>
    private static async Task<int> CreateOrderAsync()
    {
        Console.WriteLine(" 2. Creando pedido...");

        var orderData = new
        {
            customerName = "Cliente Test Console",
            items = new[]
            {
                new { productId = 1, quantity = 2 },
                new { productId = 2, quantity = 5 }
            }
        };

        var json = JsonSerializer.Serialize(orderData);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        var response = await _client.PostAsync("/orders", content);
        response.EnsureSuccessStatusCode();

        var order = await response.Content.ReadFromJsonAsync<OrderResponseDto>();

        Console.WriteLine($"    Pedido creado con ID: {order?.Id}\n");

        return order?.Id ?? 0;
    }

    /// <summary>
    /// 1.c. Obtenga el pedido creado GET /api/orders/{id}
    /// </summary>
    private static async Task GetOrderAsync(int orderId)
    {
        Console.WriteLine($" 3. Obteniendo pedido #{orderId}...");

        var response = await _client.GetAsync($"/orders/{orderId}");
        response.EnsureSuccessStatusCode();

        var order = await response.Content.ReadFromJsonAsync<OrderDetailDto>();

        Console.WriteLine($"     Pedido recuperado:");
        Console.WriteLine($"     Cliente: {order?.CustomerName}");
        Console.WriteLine($"     Fecha: {order?.CreatedAt:yyyy-MM-dd HH:mm:ss}");
        Console.WriteLine($"     Items: {order?.Items?.Count ?? 0}");

        if (order?.Items != null)
        {
            foreach (var item in order.Items)
            {
                Console.WriteLine($"       - Producto {item.ProductId}: {item.Quantity} x ${item.UnitPrice}");
            }
        }
        Console.WriteLine();
    }
}

// DTOs locales para el cliente (no dependen del proyecto Api)
public class ProductDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int Stock { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class OrderResponseDto
{
    public int Id { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}

public class OrderDetailDto
{
    public int Id { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public List<OrderItemDto> Items { get; set; } = new();
}

public class OrderItemDto
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
}