using DryFruitStore.Data;
using DryFruitStore.Repositories.Implementations;
using DryFruitStore.Repositories.Interface;
using DryFruitStore.Services.Implementations;
using DryFruitStore.Services.Interface;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// ---------------------------
// 1️⃣ ADD MVC + API SUPPORT
// ---------------------------
builder.Services.AddControllersWithViews();

// ---------------------------
// 2️⃣ DATABASE CONFIGURATION
// ---------------------------
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));

// ---------------------------
// 3️⃣ DEPENDENCY INJECTION
// ---------------------------
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IJwtService, JwtService>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngularApp",
        policy =>
        {
            policy.WithOrigins("http://localhost:4200") // Angular URL
                  .AllowAnyHeader()
                  .AllowAnyMethod();
        });
});

// ---------------------------
// 4️⃣ JWT AUTHENTICATION SETUP
// ---------------------------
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

        ValidIssuer = builder.Configuration["Jwt:Issuer"],
        ValidAudience = builder.Configuration["Jwt:Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"])),

        RoleClaimType = ClaimTypes.Role
    };

    // 👇 CUSTOM MESSAGES
    options.Events = new JwtBearerEvents
    {
        OnChallenge = context =>
        {
            context.HandleResponse();
            context.Response.StatusCode = 401;
            context.Response.ContentType = "application/json";
            return context.Response.WriteAsync(
                "{ \"message\": \"You must be logged in to access this resource\" }");
        },
        OnForbidden = context =>
        {
            context.Response.StatusCode = 403;
            context.Response.ContentType = "application/json";
            return context.Response.WriteAsync(
                "{ \"message\": \"You do not have permission to access this resource\" }");
        }
    };
});

// ---------------------------
// 5️⃣ AUTHORIZATION (ROLES)
// ---------------------------
builder.Services.AddAuthorization();

var app = builder.Build();

// ---------------------------
// 6️⃣ HTTP PIPELINE
// ---------------------------
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(
        @"D:\DryFruitStoreImages"),
    RequestPath = "/product-images"
});


app.UseRouting();
app.UseCors("AllowAngularApp"); // 👈 After Routing, Before Auth

// ⚠️ ORDER MATTERS
app.UseAuthentication(); // 👈 MUST COME FIRST
app.UseAuthorization();

// ---------------------------
// 7️⃣ ROUTING
// ---------------------------
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
