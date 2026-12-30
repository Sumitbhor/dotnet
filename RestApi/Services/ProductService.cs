using ProductAPI.DTOs;
using ProductAPI.Interfaces;
using ProductAPI.Models;

namespace ProductAPI.Services;

public class ProductService : IProductService
{
    private readonly IProductRepository _repository;

    public ProductService(IProductRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<ProductResponseDto>> GetAllAsync()
    {
        var products = await _repository.GetAllAsync();

        return products.Select(p => new ProductResponseDto
        {
            Id = p.Id,
            Name = p.Name,
            Price = p.Price,
            Quantity = p.Quantity
        }).ToList();
    }

    public async Task<ProductResponseDto?> GetByIdAsync(int id)
    {
        var product = await _repository.GetByIdAsync(id);

        if (product == null)
            return null;

        return new ProductResponseDto
        {
            Id = product.Id,
            Name = product.Name,
            Price = product.Price,
            Quantity = product.Quantity
        };
    }

    public async Task<int> CreateAsync(CreateProductDto dto)
    {
        var product = new Product
        {
            Name = dto.Name,
            Price = dto.Price,
            Quantity = dto.Quantity
        };

        return await _repository.CreateAsync(product);
    }

    public async Task<bool> UpdateAsync(int id, UpdateProductDto dto)
    {
        var existingProduct = await _repository.GetByIdAsync(id);

        if (existingProduct == null)
            return false;

        existingProduct.Name = dto.Name;
        existingProduct.Price = dto.Price;
        existingProduct.Quantity = dto.Quantity;

        return await _repository.UpdateAsync(existingProduct);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var existingProduct = await _repository.GetByIdAsync(id);

        if (existingProduct == null)
            return false;

        return await _repository.DeleteAsync(id);
    }
}