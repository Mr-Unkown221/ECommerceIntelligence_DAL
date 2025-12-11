using System;
using System.Collections.Generic;

namespace ECommerceIntelligence_DAL.Models;

public partial class Order
{
    public int OrderId { get; set; }

    public int UserId { get; set; }

    public DateTime? OrderDate { get; set; }

    public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();

    public virtual User User { get; set; } = null!;

    // ✅ NEW FIELDS FOR ADMIN APPROVAL + PAYMENT
    // ✅ NEW FIELDS
    public string Status { get; set; } 
    public string PaymentMethod { get; set; }
    public string PaymentStatus { get; set; } // NotPaid / Paid

    public string DeliveryAddress { get; set; }
    public string ContactNumber { get; set; }

}
