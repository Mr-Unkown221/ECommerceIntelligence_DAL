using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerceIntelligence_DAL.DTO
{
    public class CreateOrderDto
    {
        public int UserId { get; set; }
        public string PaymentMethod { get; set; }  // "COD" or "ONLINE"

        public List<OrderItemDto> Items { get; set; }

        public decimal TotalAmount { get; set; }

        public List<CreateOrderItemDto> OrderItems { get; set; }

        public string DeliveryAddress { get; set; }
        public string ContactNumber { get; set; }

    }

}
