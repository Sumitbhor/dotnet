
using System.Text.Json;
using Transflower.Models;
using Transflower.Utility;
;

var builder = WebApplication.CreateBuilder(args);

var app = builder.Build();


// JSON file location
string filePath = Path.Combine(app.Environment.ContentRootPath,"flowers.json");

// JSON serialization settings
var options = new JsonSerializerOptions{ WriteIndented = true};

// ----------------------------------
// GET: Retrieve all products
// ----------------------------------
app.MapGet("/api/products", async () =>
{
    var products = await JsonManager.ReadProducts(filePath);
    return Results.Ok(products);
});


app.MapGet("/api/products/{id:int}", async (int id) =>
{
    var products = await JsonManager.ReadProducts(filePath);

    var product = products.FirstOrDefault(p => p.Id == id);

    if (product == null)
        return Results.NotFound();

    return Results.Ok(product);
});

// ----------------------------------
// POST: Add a new product
// ----------------------------------
app.MapPost("/api/products", async (Product product) =>
{
    var products = await JsonManager.ReadProducts(filePath);

    if (string.IsNullOrWhiteSpace(product.Name))
        return Results.BadRequest("Product name is required.");

    if (product.Price < 0)
        return Results.BadRequest("Price cannot be negative.");

    product.Id = products.Count == 0  ? 1: products.Max(p => p.Id) + 1;

    products.Add(product);

    await JsonManager.SaveProducts(filePath,products);

    return Results.Created($"/api/products/{product.Id}", product );
});

// ----------------------------------
// PUT: Update an existing product
// ----------------------------------
app.MapPut("/api/products/{id:int}", async (int id, Product updatedProduct) =>
{
    var products = await JsonManager.ReadProducts(filePath);

    var product = products.FirstOrDefault( p => p.Id == id);

    if (product == null)
        return Results.NotFound();

    if (string.IsNullOrWhiteSpace(updatedProduct.Name))
        return Results.BadRequest("Product name is required.");

    if (updatedProduct.Price < 0)
        return Results.BadRequest("Price cannot be negative.");

    product.Name = updatedProduct.Name;
    product.Price = updatedProduct.Price;
    product.Category = updatedProduct.Category;

    await JsonManager.SaveProducts(filePath,products);

    return Results.Ok(product);
});

// ----------------------------------
// DELETE: Remove a product
// ----------------------------------
app.MapDelete("/api/products/{id:int}", async (int id) =>
{
    var products = await JsonManager.ReadProducts(filePath);
    var product = products.FirstOrDefault(p => p.Id == id);
    if (product == null)
        return Results.NotFound();
    products.Remove(product);
    await JsonManager.SaveProducts(filePath,products);

    return Results.Ok("Product deleted successfully.");
});

app.Run();

// ----------------------------------
// Product Model
