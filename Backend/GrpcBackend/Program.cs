using GrpcBackend.Services;
using Microsoft.AspNetCore.Server.Kestrel.Core; // BẮT BUỘC THÊM THƯ VIỆN NÀY

var builder = WebApplication.CreateBuilder(args);

// =====================================================================
// CHÌA KHÓA Ở ĐÂY: ÉP SERVER CHẤP NHẬN CẢ HTTP/1.1 (CHO CORS) VÀ HTTP/2
// =====================================================================
builder.WebHost.ConfigureKestrel(options =>
{
    options.ListenLocalhost(5000, o => o.Protocols = HttpProtocols.Http1AndHttp2);
});

// Add services to the container.
builder.Services.AddGrpc();

// CẤU HÌNH CORS
builder.Services.AddCors(o => o.AddPolicy("AllowAll", policy =>
{
    policy.WithOrigins("http://localhost:3000") // Cổng của React
          .AllowAnyMethod()
          .AllowAnyHeader()
          .WithExposedHeaders("Grpc-Status", "Grpc-Message", "Grpc-Encoding", "Grpc-Accept-Encoding", "X-Grpc-Web");
}));

var app = builder.Build();

// CUSTOM MIDDLEWARE: Xử lý OPTIONS (Giữ lại cho chắc chắn)
app.Use(async (context, next) =>
{
    if (context.Request.Method == "OPTIONS")
    {
        context.Response.Headers.Append("Access-Control-Allow-Origin", "http://localhost:3000");
        context.Response.Headers.Append("Access-Control-Allow-Headers", "*");
        context.Response.Headers.Append("Access-Control-Allow-Methods", "POST, OPTIONS");
        context.Response.StatusCode = 204;
        return;
    }
    await next();
});

app.UseRouting();
app.UseCors("AllowAll");
app.UseGrpcWeb();

app.MapGrpcService<GreeterService>()
   .EnableGrpcWeb()
   .RequireCors("AllowAll");

// Lưu ý: Chỉ gọi app.Run() vì cổng 5000 đã được cấu hình ở phần ListenLocalhost bên trên
app.Run();