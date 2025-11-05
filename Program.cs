using Microsoft.EntityFrameworkCore;
using MovieBackend.Data;

var builder = WebApplication.CreateBuilder(args);

// --- Add services to the container ---

// 1. Add Database Context
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(connectionString));

// 2. Add Controllers
builder.Services.AddControllers();

// 3. Add CORS (Cross-Origin Resource Sharing)
// This is critical for Subproject 3 (React) to work
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        policy =>
        {
            policy.AllowAnyOrigin()
                  .AllowAnyMethod()
                  .AllowAnyHeader();
        });
});

// --- Configure the HTTP request pipeline ---
var app = builder.Build();


// Use CORS
app.UseCors("AllowAll");

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();