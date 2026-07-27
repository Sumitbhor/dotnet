using Calculator.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddOpenApi();

// Register CalculatorService in Dependency Injection container
builder.Services.AddSingleton<CalculatorService>();

var app = builder.Build();

// Configure HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();


// Home endpoint
app.MapGet("/", () =>
{
    return "Welcome to Calculator API";
});


// Addition
app.MapGet("/api/calculator/add/{a}/{b}", 
    (int a, int b, CalculatorService calculator) =>
{
    int result = calculator.Add(a, b);
    return result;
});


// Subtraction
app.MapGet("/api/calculator/subtract/{a}/{b}", 
    (int a, int b, CalculatorService calculator) =>
{
    int result = calculator.Subtract(a, b);
    return result;
});


// Multiplication
app.MapGet("/api/calculator/multiply/{a}/{b}", 
    (int a, int b, CalculatorService calculator) =>
{
    int result = calculator.Multiply(a, b);
    return result;
});


// Division
app.MapGet("/api/calculator/divide/{a}/{b}", 
    (int a, int b, CalculatorService calculator) =>
{
    int result = calculator.Divide(a, b);
    return result;
});


app.Run();