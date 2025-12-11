using ECommerceIntelligence_DAL;
using ECommerceIntelligence_DAL.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace ECommerceIntelligence_WebServices
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // ===========================
            // ✅ ADD SERVICES TO CONTAINER
            // ===========================

            builder.Services.AddControllers();
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            // ===========================
            // ✅ DB CONTEXT WITH CONNECTION STRING ✅✅✅ FIXED
            // ===========================

            builder.Services.AddDbContext<EcommerceIntelligenceDbContext>(options =>
                options.UseSqlServer(
                    builder.Configuration.GetConnectionString("ECommerceIntelligenceDBConnection")
                )
            );

            // ===========================
            // ✅ REPOSITORY DI (OPTIONAL BUT CORRECT)
            // ===========================

            builder.Services.AddScoped<IECommerceRepository, ECommerceRepository>();

            // -------------------------------------------------
            // ✅ CORS (for Angular 4200)
            // -------------------------------------------------
            builder.Services.AddCors(options =>
            {
                options.AddPolicy("AllowAngular",
                    policy =>
                    {
                        policy.WithOrigins("http://localhost:4200")
                              .AllowAnyHeader()
                              .AllowAnyMethod()
                              .AllowCredentials();
                    });
            });

            // ===========================
            // ✅ JWT AUTHENTICATION CONFIG
            // ===========================

            var jwtSettings = builder.Configuration.GetSection("JwtSettings");
            var key = Encoding.UTF8.GetBytes(jwtSettings["Key"]!);

            builder.Services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = jwtSettings["Issuer"],
                    ValidAudience = jwtSettings["Audience"],
                    IssuerSigningKey = new SymmetricSecurityKey(key)
                };
            });

            builder.Services.AddAuthorization();

            var app = builder.Build();

            // ===========================
            // ✅ CONFIGURE HTTP PIPELINE
            // ===========================

            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();
            app.UseCors("AllowAngular");

            // ✅ ORDER IS CRITICAL
            app.UseAuthentication();
            app.UseAuthorization();

            app.MapControllers();

            app.Run();
        }
    }
}
