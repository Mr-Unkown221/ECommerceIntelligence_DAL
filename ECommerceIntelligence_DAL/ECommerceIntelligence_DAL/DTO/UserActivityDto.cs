using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerceIntelligence_DAL.DTO
{
    public class UserActivityDto
    {
        public int UserId { get; set; }
        public int ProductId { get; set; }
        public string ActivityType { get; set; } // View, AddToCart, Purchase, Wishlist
    }
}
