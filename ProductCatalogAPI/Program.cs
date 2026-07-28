using  Catalog;
using Entities;
var builder = WebApplication.CreateBuilder(args); //instance of WebApplication Builder
var app = builder.Build(); //instance of WebApplication
//api endpoint url(action) -----------callback function (handler)
app.MapGet("/api/products", () =>{return ProdutService.GetAll();});
app.MapPost("/api/product",(Product product )=>{ return ProdutService.InsertProduct(product);});
app.MapPut("/api/product",(Product product)=>{return ProdutService.updateProduct(product);});
app.MapDelete("/api/product",(int id)=>{return ProdutService.deleteProduct(id);});
app.Run();