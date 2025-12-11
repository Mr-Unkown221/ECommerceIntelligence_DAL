using ECommerceIntelligence_DAL;
using ECommerceIntelligence_DAL.DTO;
using ECommerceIntelligence_DAL.Models;
using ECommerceIntelligence_WebServices.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ECommerceIntelligence_WebServices.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly EcommerceIntelligenceDbContext _context;
        private readonly JwtService _jwtService;

        public AuthController(EcommerceIntelligenceDbContext context, IConfiguration config)
        {
            _context = context;
            _jwtService = new JwtService(config);
        }

        // ✅ LOGIN API — GENERATES JWT TOKEN
        [HttpPost]
        [Route("Login")]
        public IActionResult Login([FromBody] LoginDto dto)
        {
            try
            {
                if (dto == null || string.IsNullOrWhiteSpace(dto.Email) || string.IsNullOrWhiteSpace(dto.Password))
                {
                    return BadRequest("Email and Password are required");
                }

                var user = _context.Users
                                   .Include(u => u.Role)
                                   .FirstOrDefault(u => u.Email == dto.Email);

                if (user == null)
                {
                    return Unauthorized("Invalid Email");
                }

                if (user.PasswordHash != dto.Password)
                {
                    return Unauthorized("Invalid Password");
                }

                if (user.Role == null)
                {
                    return StatusCode(500, "User role is not assigned in database");
                }

                var token = _jwtService.GenerateToken(
                    user.UserId,
                    user.Role.RoleName,
                    user.Email
                );

                return Ok(new
                {
                    token = token,
                    userId = user.UserId,
                    role = user.Role.RoleName,
                    email = user.Email
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message); // ✅ will now show real reason if anything fails
            }
        }
    }
}
