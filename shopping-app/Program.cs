using Microsoft.EntityFrameworkCore;
using ShoppingWeb.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

var useSqlServer =
    builder.Configuration.GetValue<bool>("UseSqlServer");

var connectionName = useSqlServer
    ? "SomeeConnection"
    : "DefaultConnection";

var connectionString =
    builder.Configuration.GetConnectionString(connectionName)
    ?? throw new InvalidOperationException(
        $"Chưa cấu hình kết nối: {connectionName}");

builder.Services.AddDbContext<ShoppingDbContext>(options =>
{
    if (useSqlServer)
    {
        options.UseSqlServer(connectionString);
    }
    else
    {
        options.UseMySql(
            connectionString,
            new MySqlServerVersion(new Version(9, 1, 0)));
    }
});

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseDefaultFiles();
app.UseStaticFiles();

app.UseRouting();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=SanPham}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Logger.LogInformation(
    "Nguồn dữ liệu: {Database}",
    useSqlServer ? "SQL Server (SOMEE)" : "MySQL (WAMP)");

app.Run();