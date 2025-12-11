using System;
using System.Collections.Generic;

namespace ECommerceIntelligence_DAL.Models;

public partial class InventoryForecast
{
    public int ForecastId { get; set; }

    public int ProductId { get; set; }

    public int ForecastPeriodDays { get; set; }

    public int ForecastedDemand { get; set; }

    public int SuggestedReorderQty { get; set; }

    public DateTime? CreatedDate { get; set; }

    public virtual Product Product { get; set; } = null!;
}
