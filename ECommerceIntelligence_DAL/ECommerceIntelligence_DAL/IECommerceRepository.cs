using ECommerceIntelligence_DAL.DTO;
using ECommerceIntelligence_DAL.Models;

namespace ECommerceIntelligence_DAL
{
    public interface IECommerceRepository
    {
        // -----------------------------
        // ✅ GET ALL PRODUCTS
        // -----------------------------
        List<ProductDto> GetAllProducts();

        // -----------------------------
        // ✅ SAVE USER ACTIVITY
        // -----------------------------
        bool AddUserActivity(UserActivityDto dto);

        // -----------------------------
        // ✅ RECOMMENDATION LOGIC
        // -----------------------------
        List<RecommendationDto> GetRecommendations(int userId);

        // -----------------------------
        // ✅ DYNAMIC PRICING LOGIC
        // -----------------------------
        PriceUpdateDto RecalculatePrice(int productId);

        // -----------------------------
        // ✅ INVENTORY FORECAST LOGIC
        // -----------------------------
        List<InventoryForecastDto> GenerateForecast(int days);

        bool PlaceOrder(PlaceOrderDto dto);

        List<AdminOrderDto> GetPendingOrders();

        bool ConfirmOrder(int orderId);

        bool RejectOrder(int orderId);

        bool CreateOrder(CreateOrderDto dto);

        bool MakePayment(PaymentDto dto);

        List<CustomerOrderDto> GetOrdersByUser(int userId);

        List<AdminOrderDto> GetAllOrders();

        bool MarkOrderAsPaid(int orderId);


    }
}
