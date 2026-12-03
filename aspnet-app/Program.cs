var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.UseDefaultFiles();
app.UseStaticFiles();

app.MapGet("/", () => Results.Content($"""
<!DOCTYPE html>
<html lang="vi">
<head>
    <meta charset="UTF-8">
    <title>Website ASP.NET của Kiệt</title>
</head>
<body>
    <h1>Xin chào, mình là Võ Gia Kiệt!</h1>
    <p>Đây là ứng dụng ASP.NET Core cho Bài 2.</p>
    <p>Thời gian máy chủ: {DateTime.Now:dd/MM/yyyy HH:mm:ss}</p>
</body>
</html>
""", "text/html; charset=utf-8"));

app.Run();