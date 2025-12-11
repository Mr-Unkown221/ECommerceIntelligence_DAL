using System;
using System.Collections.Generic;

namespace ECommerceIntelligence_DAL.Models;

public partial class UserActivity
{
    public int ActivityId { get; set; }

    public int UserId { get; set; }

    public int ProductId { get; set; }

    public string ActivityType { get; set; } = null!;

    public DateTime? ActivityDate { get; set; }

    public virtual Product Product { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
