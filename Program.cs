using Iryna501.A1Data.B1Context;
using Iryna501.A1Data.B4Repositories.R1Dapper;
using Iryna501.A1Data.B4Repositories.R2Interfaces;
using Iryna501.A1Data.B4Repositories.R3EfCore;
using Iryna501.A1Data.B5Services.S1Interfaces;
using Iryna501.A1Data.B5Services.S2Services;
using Iryna501.A5Services.Kdf;
using Iryna501.A5Services.Random;
using Iryna501.A7Middleware;
using Iryna501.A7Middleware.Extensions;
using Iryna501.A7Middleware.Options;
using Iryna501.A7Middleware.UserClaims;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Data;

// Алиасы для выбора реализации TimestampRepository
using DapperTimestampRepository = Iryna501.A1Data.B4Repositories.R1Dapper.D4TimestampRepository;
using EfTimestampRepository = Iryna501.A1Data.B4Repositories.R3EfCore.C4TimestampRepository;

var builder = WebApplication.CreateBuilder(args);

// ✅ Razor Views (если используешь абсолютные пути — можно убрать RazorOptions)
builder.Services.AddControllersWithViews();

// ✅ EF Core + Dapper
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddScoped<IDbConnection>(sp =>
    new SqlConnection(builder.Configuration.GetConnectionString("DefaultConnection")));

// ✅ Репозитории
builder.Services.AddScoped<I4TimestampRepository, EfTimestampRepository>();
// builder.Services.AddScoped<I4TimestampRepository, DapperTimestampRepository>(); // ← можно переключить
builder.Services.AddScoped<I1UserRepository, D1UserRepository>();
builder.Services.AddScoped<I2UserRoleRepository, D2UserRoleRepository>();
builder.Services.AddScoped<I3UserAccessRepository, D3UserAccessRepository>();

// ✅ Сервисы
builder.Services.AddScoped<I4TimestampService, S4TimestampService>();
builder.Services.AddScoped<I1UserService, S1UserService>();
builder.Services.AddScoped<I2UserRoleService, S2UserRoleService>();
builder.Services.AddScoped<I3UserAccessService, S3UserAccessService>();
builder.Services.AddScoped<Iryna501.A1Data.B5Services.S1Interfaces.I5RequestLogService, S5RequestLogService>();


// ✅ Криптография
builder.Services.AddScoped<IKdfService, PbKdf2Service>();
builder.Services.AddScoped<IRandomService, DefaultRandomService>();

// ✅ Авторизация через куки
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.AccessDeniedPath = "/Account/AccessDenied";
    });

// ✅ Middleware + Options
builder.Services.AddScoped<SecurityMiddleware>();
builder.Services.Configure<SecurityLoggingOptions>(options =>
{
    options.SkipStaticFiles = true;
    options.RequireAuthentication = false;
});

// ✅ Сессия
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

var app = builder.Build();

// ✅ Middleware pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles(); // ← если MapStaticAssets просто вызывает UseStaticFiles

app.UseRouting();


app.UseAuthentication(); // ← до Authorization
app.UseAuthorization();
app.UseSession(); // ← до UserClaimsMiddleware
app.UseMiddleware<UserClaimsMiddleware>();


app.UseSecurityLogging(); // ← после авторизации, если хочешь логировать авторизованных

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
