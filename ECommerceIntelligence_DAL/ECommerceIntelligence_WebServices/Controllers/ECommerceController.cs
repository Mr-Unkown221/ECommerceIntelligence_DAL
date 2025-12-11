using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using ECommerceIntelligence_DAL;
using ECommerceIntelligence_DAL.Models;
using ECommerceIntelligence_DAL.DTO;
using Microsoft.AspNetCore.Http.Connections;

namespace ECommerceIntelligence_WebServices.Controllers
{
    [Authorize]   // ✅ ALL APIs REQUIRE JWT TOKEN
    [Route("api/[controller]")]
    [ApiController]
    public class ECommerceController : ControllerBase
    {
        public ECommerceRepository repo { get; set; }

        public ECommerceController()
        {
            repo = new ECommerceRepository(new EcommerceIntelligenceDbContext());
        }

        // --------------------------------------------------
        // ✅ GET ALL PRODUCTS (CUSTOMER)
        // --------------------------------------------------
        [HttpGet]
        [Route("GetAllProducts")]
        public IActionResult GetAllProducts()
        {
            try
            {
                var products = repo.GetAllProducts();
                return Ok(products);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        // --------------------------------------------------
        // ✅ ADD USER ACTIVITY (VIEW, CART, PURCHASE, WISHLIST)
        // --------------------------------------------------
        [HttpPost]
        [Route("AddUserActivity")]
        public IActionResult AddUserActivity([FromBody] UserActivityDto dto)
        {
            bool result = false;
            try
            {
                result = repo.AddUserActivity(dto);
                if (result)
                {
                    return Ok("User activity recorded successfully");
                }
                else
                {
                    return BadRequest("Error recording user activity");
                }
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        [Authorize(Roles = "Admin,InventoryManager")]
        [HttpPost]
        [Route("GenerateForecast")]
        public IActionResult GenerateForecast(int days)
        {
            try
            {
                if (days <= 0)
                    return BadRequest("Days must be greater than 0");

                var result = repo.GenerateForecast(days);

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }


        // --------------------------------------------------
        // ✅ PLACE ORDER (CUSTOMER → PENDING)
        // --------------------------------------------------
        [HttpPost]
        [Route("PlaceOrder")]
        public IActionResult PlaceOrder([FromBody] PlaceOrderDto dto)
        {
            try
            {
                if (dto == null || dto.UserId <= 0 || dto.Items == null || dto.Items.Count == 0)
                    return BadRequest(new { success = false, message = "Invalid order data" });

                var result = repo.PlaceOrder(dto);

                if (result)
                    return Ok(new
                    {
                        success = true,
                        message = "✅ Order placed successfully. Waiting for admin approval."
                    });
                else
                    return BadRequest(new
                    {
                        success = false,
                        message = "❌ Order failed due to stock issue"
                    });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = ex.Message
                });
            }
        }


        // --------------------------------------------------
        // ✅ DYNAMIC PRICING (ADMIN ONLY)
        // --------------------------------------------------
        [Authorize(Roles = "Admin")]
        [HttpPut]
        [Route("RecalculatePrice")]
        public IActionResult RecalculatePrice(int productId)
        {
            try
            {
                if (productId > 0)
                {
                    var result = repo.RecalculatePrice(productId);
                    if (result != null)
                    {
                        return Ok(result);
                    }
                    else
                    {
                        return NotFound("Product not found");
                    }
                }
                else
                {
                    return BadRequest("ProductId should be greater than 0");
                }
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        
        // --------------------------------------------------
        // ✅ ADMIN — VIEW ONLY PENDING ORDERS
        // --------------------------------------------------
        [Authorize(Roles = "Admin")]
        [HttpGet]
        [Route("GetPendingOrders")]
        public IActionResult GetPendingOrders()
        {
            try
            {
                var orders = repo.GetPendingOrders();
                return Ok(orders);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message); // ✅ This now shows real error
            }
        }




        // --------------------------------------------------
        // ✅ CONFIRM ORDER (ADMIN)
        // --------------------------------------------------
        [Authorize(Roles = "Admin")]
        [HttpPut]
        [Route("ConfirmOrder")]
        public IActionResult ConfirmOrder(int orderId)
        {
            try
            {
                var result = repo.ConfirmOrder(orderId);
                return result ? Ok(new { message = "Order Confirmed"}) : NotFound(new { message = "Order Not Found" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }


        // --------------------------------------------------
        // ❌ REJECT ORDER (ADMIN)
        // --------------------------------------------------
        [Authorize(Roles = "Admin")]
        [HttpPut]
        [Route("RejectOrder")]
        public IActionResult RejectOrder(int orderId)
        {
            try
            {
                var result = repo.RejectOrder(orderId);

                if (result)
                    return Ok(new { message = "❌ Order rejected successfully" });
                else
                    return BadRequest(new { message = "❌ Unable to reject order" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        // --------------------------------------------------
        // ✅ CREATE ORDER (CUSTOMER)
        // --------------------------------------------------

        [HttpPost("CreateOrder")]
        public IActionResult CreateOrder([FromBody] CreateOrderDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);   // ✅ THIS WILL EXPOSE THE REAL ERROR
            }

            try
            {
                var result = repo.CreateOrder(dto);

                if (!result)
                    return BadRequest("Order creation failed");

                return Ok("Order created successfully");
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }




        // ✅ CUSTOMER — MAKE PAYMENT
        [HttpPost]
        [Route("MakePayment")]
        public IActionResult MakePayment([FromBody] PaymentDto dto)
        {
            try
            {
                var result = repo.MakePayment(dto);
                if (result)
                    return Ok("Payment successful");
                else
                    return BadRequest("Payment failed");
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [Authorize]  // customer must be logged in
        [HttpGet]
        [Route("GetMyOrders")]
        public IActionResult GetMyOrders(int userId)
        {
            try
            {
                var orders = repo.GetOrdersByUser(userId);

                if (orders.Count == 0)
                    return NotFound("No orders found for this user");

                return Ok(orders);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [Authorize(Roles = "Admin")]
        [HttpGet]
        [Route("GetAllOrders")]
        public IActionResult GetAllOrders()
        {
            try
            {
                return Ok(repo.GetAllOrders());
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [Authorize(Roles = "Admin")]
        [HttpPut]
        [Route("MarkPaymentPaid")]
        public IActionResult MarkPaymentPaid(int orderId)
        {
            try
            {
                var result = repo.MarkOrderAsPaid(orderId);
                return result ? Ok(new { message = "Payment marked as Paid" }) : NotFound(new { message = "Order not found" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }


    }
}
