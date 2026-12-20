using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using SloganSAP.API.Data;
using SloganSAP.API.Repositories;
using SloganSAP.API.Services;
using System.Text;

namespace SloganSAP.API
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            //Add Authentication

            var jwtSettings = builder.Configuration.GetSection("Jwt");

            builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(
                options =>
                {
                    options.TokenValidationParameters =
                    new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidateAudience = true,
                        ValidateLifetime = true,
                        ValidateIssuerSigningKey = true,

                        ValidIssuer = jwtSettings["Issuer"],
                        ValidAudience = jwtSettings["Audience"],
                        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings["Key"]))
                    };
                }
            );

            builder.Services.AddAuthorization();

            // Add services to the container.

            builder.Services.AddControllers();
            // AutoMapper
            builder.Services.AddAutoMapper(typeof(Program).Assembly);

            // Repositories
            builder.Services.AddScoped<IProductRepository, ProductRepository>();

            builder.Services.AddScoped<IProductService, ProductService>();

            builder.Services.AddScoped<IAuthenticationnRepository,AuthenticationRepository>();
            builder.Services.AddScoped<IAuthenticationnService, AuthenticationnService>();
            builder.Services.AddScoped<ITokenService, TokenService>();

            // Register ApplicationDbContext (use DefaultConnection from appsettings.json)
            builder.Services.AddDbContext<SloganSAPDbContext>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("SloganSAPConnection")));

            var app = builder.Build();
            // Apply any pending migrations and create the database (and related tables / relationships)
            // This will ensure the schema created by your migrations exists when the app starts.
            using (var scope = app.Services.CreateScope())
            {
                var services = scope.ServiceProvider;
                try
                {
                    var context = services.GetRequiredService<SloganSAPDbContext>();
                    // Will create the database and apply all pending migrations
                    context.Database.Migrate();
                }
                catch (Exception ex)
                {
                    var logger = services.GetRequiredService<ILogger<Program>>();
                    logger.LogError(ex, "An error occurred while migrating or initializing the database.");
                    throw;
                }
            }

            // Configure the HTTP request pipeline.

            app.UseHttpsRedirection();
            app.UseAuthentication();
            app.UseAuthorization();
            app.MapControllers();
            app.Run();
        }
    }
}
