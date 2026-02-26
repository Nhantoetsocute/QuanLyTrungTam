using Microsoft.EntityFrameworkCore;
using backend.Data;

var builder = WebApplication.CreateBuilder(args);

// 1. Cấu hình CORS
builder.Services.AddCors(options => {
    options.AddPolicy("AllowReactApp", policy => {
        policy.WithOrigins("http://localhost:3000") // Thay AllowAnyOrigin bằng domain cụ thể để bảo mật hơn
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

// 2. Lấy chuỗi kết nối
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

// 3. Thiết lập kết nối MySQL
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString))
);

builder.Services.AddControllers();

var app = builder.Build();

// --- THỨ TỰ MIDDLEWARE RẤT QUAN TRỌNG ---

// 4. Kích hoạt CORS (Phải nằm ở đầu để xử lý các request Pre-flight)
app.UseCors("AllowReactApp");

// Thêm cái này nếu bạn có dùng Authentication/Authorization sau này
app.UseRouting(); 
app.UseAuthorization();

// 5. Cấu hình Route
app.MapControllers();

app.Run();