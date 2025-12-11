using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerceIntelligence_DAL.DTO
{
    public class PlaceOrderDto
    {
        public int UserId { get; set; }

        public string PaymentMethod { get; set; }
        public List<OrderItemDto> Items { get; set; }

        public string DeliveryAddress { get; set; }
        public string ContactNumber { get; set; }

    }
}