var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

//API Endpoints for different dishes

app.MapGet("/api/andabhurji", () =>
{ 
    return "two eggs fried with onions!";
});

app.MapGet("/api/chickenbiryani", () =>
{ 
    return "chicken biryani is a flavorful rice dish with aromatic spices and tender chicken!";
});

app.MapGet("/api/muttonbiryani", () =>
{ 
    return "mutton biryani is a flavorful rice dish with aromatic spices and tender mutton!";
});

app.MapGet("/api/biryani", () =>
{ 
    return "biryani is a flavorful rice dish with aromatic spices and tender meat or vegetables!";
});

app.MapGet("/api/panipuri", () =>
{ 
    return "panipuri is a popular street food in India with a spicy twist!";
});
app.Run();
