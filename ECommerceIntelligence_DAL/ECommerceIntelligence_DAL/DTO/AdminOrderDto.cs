using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerceIntelligence_DAL.DTO
{
    public class AdminOrderDto
    {
        public int OrderId { get; set; }

        public int UserId { get; set; }          // ✅ NEW
        public string CustomerName { get; set; }   // from Users.FullName
        public DateTime? OrderDate { get; set; }
        public string Status { get; set; }         // Pending / Approved / Rejected
        public string PaymentMethod { get; set; }  // COD / Online
        public string PaymentStatus { get; set; }  // NotPaid / Paid
        public string DeliveryAddress { get; set; }   // ⭐
        public string ContactNumber { get; set; }

        public List<string> Products { get; set; }
        public decimal TotalAmount { get; set; }
    }

}
