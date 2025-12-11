using System;
using System.Collections.Generic;

namespace ECommerceIntelligence_DAL.Models;

public partial class Product
{
    public int ProductId { get; set; }

    public string Name { get; set; } = null!;

    public string Category { get; set; } = null!;

    public decimal BasePrice { get; set; }

    public decimal CurrentPrice { get; set; }

    public int Stock { get; set; }

    public int ReorderThreshold { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual ICollection<InventoryForecast> InventoryForecasts { get; set; } = new List<InventoryForecast>();

    public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();

    public virtual ICollection<UserActivity> UserActivities { get; set; } = new List<UserActivity>();
}
