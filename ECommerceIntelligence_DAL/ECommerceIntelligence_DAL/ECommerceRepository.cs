using ECommerceIntelligence_DAL.Models;
using ECommerceIntelligence_DAL.DTO;
using Microsoft.EntityFrameworkCore;

namespace ECommerceIntelligence_DAL
{
    public class ECommerceRepository : IECommerceRepository

    {
        private readonly EcommerceIntelligenceDbContext _context;

        public ECommerceRepository(EcommerceIntelligenceDbContext context)
        {
            _context = context;
        }

        // -----------------------------
        // ✅ GET ALL PRODUCTS
        // -----------------------------
        public List<ProductDto> GetAllProducts()
        {
            return _context.Products
                .Select(p => new ProductDto
                {
                    ProductId = p.ProductId,
                    Name = p.Name,
                    Category = p.Category,
                    BasePrice = p.BasePrice,
                    CurrentPrice = p.CurrentPrice,
                    Stock = p.Stock
                }).ToList();
        }

        // -----------------------------
        // ✅ SAVE USER ACTIVITY
        // -----------------------------
        public bool AddUserActivity(UserActivityDto dto)
        {
            try
            {
                var activity = new UserActivity
                {
                    UserId = dto.UserId,
                    ProductId = dto.ProductId,
                    ActivityType = dto.ActivityType,
                    ActivityDate = DateTime.Now
                };

                _context.UserActivities.Add(activity);
                _context.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }

        // -----------------------------
        // ✅ RECOMMENDATION LOGIC
        // -----------------------------
        public List<RecommendationDto> GetRecommendations(int userId)
        {
            var userCategories = _context.UserActivities
                .Where(a => a.UserId == userId)
                .Join(_context.Products,
                      a => a.ProductId,
                      p => p.ProductId,
                      (a, p) => p.Category)
                .ToList();

            var recommendations = _context.Products
                .Where(p => userCategories.Contains(p.Category))
                .Select(p => new RecommendationDto
                {
                    ProductId = p.ProductId,
                    ProductName = p.Name,
                    CurrentPrice = p.CurrentPrice,
                    Score = _context.OrderItems.Count(o => o.ProductId == p.ProductId),
                    Reason = "Based on your activity"
                })
                .OrderByDescending(r => r.Score)
                .Take(5)
                .ToList();

            return recommendations;
        }

        // -----------------------------
        // ✅ DYNAMIC PRICING LOGIC
        // -----------------------------
        public PriceUpdateDto RecalculatePrice(int productId)
        {
            var product = _context.Products.FirstOrDefault(p => p.ProductId == productId);
            if (product == null) return null;

            var recentDemand = _context.OrderItems.Count(o => o.ProductId == productId);
            var oldPrice = product.CurrentPrice;

            if (recentDemand > 5 && product.Stock < product.ReorderThreshold)
                product.CurrentPrice *= 1.1m;
            else if (recentDemand < 2)
                product.CurrentPrice *= 0.95m;

            var minPrice = product.BasePrice * 0.7m;
            var maxPrice = product.BasePrice * 1.5m;

            product.CurrentPrice = Math.Clamp(product.CurrentPrice, minPrice, maxPrice);
            _context.SaveChanges();

            return new PriceUpdateDto
            {
                ProductId = productId,
                OldPrice = oldPrice,
                NewPrice = product.CurrentPrice,
                Reason = "Auto demand-stock based pricing"
            };
        }

        // -----------------------------
        // ✅ INVENTORY FORECAST LOGIC
        // -----------------------------
        public List<InventoryForecastDto> GenerateForecast(int days)
        {
            var result = new List<InventoryForecastDto>();

            var products = _context.Products.ToList();

            foreach (var p in products)
            {
                var avgSales = _context.OrderItems
                    .Where(o => o.ProductId == p.ProductId)
                    .Average(o => (double?)o.Quantity) ?? 1;

                var forecastDemand = (int)(avgSales * days);
                var reorderQty = forecastDemand > p.Stock ? forecastDemand - p.Stock : 0;

                _context.InventoryForecasts.Add(new InventoryForecast
                {
                    ProductId = p.ProductId,
                    ForecastPeriodDays = days,
                    ForecastedDemand = forecastDemand,
                    SuggestedReorderQty = reorderQty,
                    CreatedDate = DateTime.Now
                });

                result.Add(new InventoryForecastDto
                {
                    ProductId = p.ProductId,
                    ProductName = p.Name,
                    CurrentStock = p.Stock,
                    ForecastedDemand = forecastDemand,
                    SuggestedReorderQty = reorderQty
                });
            }

            _context.SaveChanges();
            return result;
        }

        // --------------------------------------------------
        // ✅ PLACE ORDER (CUSTOMER) → STATUS = PENDING
        // --------------------------------------------------
        public bool PlaceOrder(PlaceOrderDto dto)
        {
            try
            {
                // ✅ 1. CREATE ORDER
                var order = new Order
                {
                    UserId = dto.UserId,
                    Status = "Pending",
                    PaymentStatus = "NotPaid",
                    PaymentMethod = dto.PaymentMethod,
                    OrderDate = DateTime.Now,
                    DeliveryAddress = dto.DeliveryAddress,   // ⭐ Must be here
                    ContactNumber = dto.ContactNumber
                };

                _context.Orders.Add(order);
                _context.SaveChanges(); // ✅ Generates OrderId

                // ✅ 2. ADD ORDER ITEMS
                foreach (var item in dto.Items)
                {
                    var product = _context.Products.FirstOrDefault(p => p.ProductId == item.ProductId);

                    // ✅ SAFETY CHECK: PRODUCT MUST EXIST
                    if (product == null)
                        return false;

                    // ✅ SAFETY CHECK: STOCK MUST BE AVAILABLE
                    if (product.Stock < item.Quantity)
                        return false;

                    var orderItem = new OrderItem
                    {
                        OrderId = order.OrderId,
                        ProductId = item.ProductId,
                        Quantity = item.Quantity,
                        PriceAtPurchase = product.CurrentPrice
                    };

                    _context.OrderItems.Add(orderItem);

                    // ✅ REDUCE STOCK
                    product.Stock -= item.Quantity;
                }

                _context.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine("❌ ORDER ERROR: " + ex.Message);
                return false;
            }
        }


        // --------------------------------------------------
        // ✅ ADMIN — VIEW ONLY PENDING ORDERS
        // --------------------------------------------------
        // --------------------------------------------------
        // ✅ ADMIN — VIEW ONLY PENDING ORDERS (DTO)
        // --------------------------------------------------
        // --------------------------------------------------
        // ✅ ADMIN — VIEW ONLY PENDING ORDERS (SAFE DTO)
        // --------------------------------------------------
        public List<AdminOrderDto> GetPendingOrders()
        {
            try
            {
                var data = _context.Orders
                    .Where(o => o.Status == "Pending")
                    .Include(o => o.User)
                    .Select(o => new AdminOrderDto
                    {
                        OrderId = o.OrderId,
                        UserId = o.UserId,
                        CustomerName = o.User != null ? o.User.FullName : "Unknown",
                        OrderDate = o.OrderDate,
                        Status = o.Status,
                        PaymentMethod = o.PaymentMethod == null ? "N/A" : o.PaymentMethod,
                        PaymentStatus = o.PaymentStatus == null ? "NotPaid" : o.PaymentStatus
                    })
                    .ToList();

                return data;
            }
            catch (Exception ex)
            {
                Console.WriteLine("❌ REPO ERROR: " + ex.Message);
                throw;   // ✅ This lets controller capture the REAL error
            }
        }





        // --------------------------------------------------
        // ✅ CONFIRM ORDER (ADMIN) → DEDUCT STOCK
        // --------------------------------------------------
        public bool ConfirmOrder(int orderId)
        {
            var order = _context.Orders.FirstOrDefault(o => o.OrderId == orderId);

            if (order == null)
                return false;

            order.Status = "Approved";

            // ✅ NULL SAFE CHECK
            if ((order.PaymentMethod ?? "").ToUpper() == "ONLINE")
                order.PaymentStatus = "Paid";
            else
                order.PaymentStatus = "NotPaid";

            _context.SaveChanges();
            return true;
        }




        // --------------------------------------------------
        // ❌ REJECT ORDER (ADMIN)
        // --------------------------------------------------
        public bool RejectOrder(int orderId)
        {
            var order = _context.Orders.FirstOrDefault(o => o.OrderId == orderId);

            if (order == null)
                return false;

            // ✅ NULL SAFE CHECK
            string status = order.Status ?? "Pending";

            if (status != "Pending")
                return false;

            order.Status = "Rejected";
            _context.SaveChanges();
            return true;
        }


        public bool CreateOrder(CreateOrderDto dto)
        {
            using var transaction = _context.Database.BeginTransaction();

            try
            {
                var order = new Order
                {
                    UserId = dto.UserId,
                    OrderDate = DateTime.Now,
                    Status = "Pending",
                    PaymentMethod = dto.PaymentMethod,
                    PaymentStatus = "Pending"
                };

                _context.Orders.Add(order);
                _context.SaveChanges();

                foreach (var item in dto.Items)
                {
                    var product = _context.Products.First(p => p.ProductId == item.ProductId);

                    _context.OrderItems.Add(new OrderItem
                    {
                        OrderId = order.OrderId,
                        ProductId = item.ProductId,
                        Quantity = item.Quantity,
                        PriceAtPurchase = product.CurrentPrice
                    });

                    product.Stock -= item.Quantity; // ✅ Reduce stock
                }

                _context.SaveChanges();
                transaction.Commit();
                return true;
            }
            catch
            {
                transaction.Rollback();
                return false;
            }
        }


        // ✅ CUSTOMER — PLACE ORDER
        //public bool PlaceOrder(PlaceOrderDto dto)
        //{
        //    try
        //    {
        //        var order = new Order
        //        {
        //            UserId = dto.UserId,
        //            Status = "Pending"
        //        };

        //        _context.Orders.Add(order);
        //        _context.SaveChanges();

        //        foreach (var item in dto.Items)
        //        {
        //            var product = _context.Products.First(p => p.ProductId == item.ProductId);

        //            _context.OrderItems.Add(new OrderItem
        //            {
        //                OrderId = order.OrderId,
        //                ProductId = item.ProductId,
        //                Quantity = item.Quantity,
        //                PriceAtPurchase = product.CurrentPrice
        //            });

        //            product.Stock -= item.Quantity;
        //        }

        //        _context.SaveChanges();
        //        return true;
        //    }
        //    catch
        //    {
        //        return false;
        //    }
        //}

        //// ✅ ADMIN — VIEW PENDING ORDERS
        //public List<Order> GetPendingOrders()
        //{
        //    return _context.Orders
        //        .Where(o => o.Status == "Pending")
        //        .ToList();
        //}

        //// ✅ ADMIN — CONFIRM ORDER
        //public bool ConfirmOrder(int orderId)
        //{
        //    var order = _context.Orders.FirstOrDefault(o => o.OrderId == orderId);
        //    if (order == null) return false;

        //    order.Status = "Confirmed";
        //    _context.SaveChanges();
        //    return true;
        //}

        // ✅ CUSTOMER — MAKE PAYMENT
        public bool MakePayment(PaymentDto dto)
        {
            try
            {
                _context.Payments.Add(new Payment
                {
                    OrderId = dto.OrderId,
                    UserId = dto.UserId,
                    Amount = dto.Amount,
                    PaymentMethod = dto.PaymentMethod,
                    PaymentStatus = "Paid"
                });

                _context.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }

        // --------------------------------------------------
        // ✅ CUSTOMER — VIEW ONLY THEIR ORDERS
        // --------------------------------------------------
        public List<CustomerOrderDto> GetOrdersByUser(int userId)
        {
            return _context.Orders
                .Where(o => o.UserId == userId)
                .OrderByDescending(o => o.OrderDate)
                .Select(o => new CustomerOrderDto
                {
                    OrderId = o.OrderId,
                    OrderDate = o.OrderDate,
                    Status = o.Status,
                    PaymentMethod = o.PaymentMethod ?? "N/A",
                    PaymentStatus = o.PaymentStatus ?? "NotPaid",
                    DeliveryAddress = o.DeliveryAddress ?? "",
                    ContactNumber = o.ContactNumber ?? ""

                })
                .ToList();
        }

        // --------------------------------------------------
        // ✅ ADMIN — VIEW ALL ORDERS
        // --------------------------------------------------
        public List<AdminOrderDto> GetAllOrders()
        {
            return _context.Orders
                .Include(o => o.User)
                .OrderByDescending(o => o.OrderDate)
                .Select(o => new AdminOrderDto
                {
                    OrderId = o.OrderId,
                    UserId = o.UserId,
                    CustomerName = o.User.FullName,
                    OrderDate = o.OrderDate,
                    Status = o.Status,
                    PaymentMethod = o.PaymentMethod ?? "N/A",
                    PaymentStatus = o.PaymentStatus ?? "NotPaid",
                    DeliveryAddress = o.DeliveryAddress ?? "",
                    ContactNumber = o.ContactNumber ?? ""
                })
                .ToList();
        }

        // --------------------------------------------------
        // ✅ ADMIN — UPDATE PAYMENT STATUS TO PAID
        // --------------------------------------------------
        public bool MarkOrderAsPaid(int orderId)
        {
            var order = _context.Orders.FirstOrDefault(o => o.OrderId == orderId);
            if (order == null)
                return false;

            // ✅ NULL SAFE UPDATE
            order.PaymentStatus = "Paid";

            // Optional: ensure PaymentMethod not null
            if (order.PaymentMethod == null)
                order.PaymentMethod = "Unknown";

            _context.SaveChanges();
            return true;
        }



    }
}
