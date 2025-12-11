using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerceIntelligence_DAL.DTO
{
    public class InventoryForecastDto
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public int CurrentStock { get; set; }
        public int ForecastedDemand { get; set; }
        public int SuggestedReorderQty { get; set; }
    }
}
