using KampusDuyuruSistemi.Application;
using KampusDuyuruSistemi.Domain;
using KampusDuyuruSistemi.Infrastructure;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddSingleton<AnnouncementPublisher>();
builder.Services.AddScoped<AnnouncementService>();

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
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
                Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!))
        };
    });

builder.Services.AddAuthorization();

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();

    var publisher = scope.ServiceProvider.GetRequiredService<AnnouncementPublisher>();

    var users = db.Users.ToList();
    foreach (var user in users)
    {
        if (user.Role == "student")
        {
            var student = new Student(user.Name, user.Email);
            publisher.Subscribe(student);
        }
        else if (user.Role == "teacher")
        {
            var teacher = new Teacher(user.Name, user.Email);
            publisher.Subscribe(teacher);
        }
    }

    Logger.Instance.Log($"[{ApplicationSettings.Instance.AppName}] {users.Count} kullanıcı observer olarak yüklendi.");
}

app.UseCors();
app.UseStaticFiles();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

Logger.Instance.Log($"[{ApplicationSettings.Instance.AppName}] v{ApplicationSettings.Instance.Version} başlatıldı.");

app.Run();