namespace VeloDrive.Models;

public enum AppRole { Guest, Customer, Manager, Administrator }

public static class RoleNames
{
    public static string Get(AppRole role) => role switch
    {
        AppRole.Guest => "Гость",
        AppRole.Customer => "Авторизированный клиент",
        AppRole.Manager => "Менеджер",
        AppRole.Administrator => "Администратор",
        _ => "Пользователь"
    };
}

public sealed class UserAccount
{
    public int UserId { get; set; }
    public string FullName { get; set; } = "";
    public AppRole Role { get; set; }
}

public sealed class Product
{
    public int ProductId { get; set; }
    public string Article { get; set; } = "";
    public string Name { get; set; } = "";
    public string Category { get; set; } = "";
    public string Manufacturer { get; set; } = "";
    public string Supplier { get; set; } = "";
    public string Unit { get; set; } = "шт.";
    public decimal Price { get; set; }
    public decimal Discount { get; set; }
    public int Quantity { get; set; }
    public string Description { get; set; } = "";
    public string? ImagePath { get; set; }
}

public sealed class OrderRecord
{
    public int OrderId { get; set; }
    public int CustomerId { get; set; }
    public string Customer { get; set; } = "";
    public DateTime OrderedAt { get; set; }
    public DateTime DeliveryAt { get; set; }
    public int PickupPointId { get; set; }
    public string PickupPoint { get; set; } = "";
    public string PickupCode { get; set; } = "";
    public int OrderStatusId { get; set; }
    public string Status { get; set; } = "";
    public string ItemsText { get; set; } = "";
}
