using ProductAPI.Interfaces;
using ProductAPI.Repositories;
using ProductAPI.Services;
using ProductAPI.Data;
 

var builder = WebApplication.CreateBuilder(args);



// Register Controllers
builder.Services.AddControllers();

// Register Database Connection Factory
builder.Services.AddSingleton<DbConnectionFactory>();

// Register Repository
builder.Services.AddScoped<IProductRepository, ProductRepository>();

// Register Service
builder.Services.AddScoped<IProductService, ProductService>();

var app = builder.Build();

app.UseHttpsRedirection();

app.MapControllers();

app.Run();