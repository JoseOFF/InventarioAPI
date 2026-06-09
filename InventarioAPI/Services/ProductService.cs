using InventoryAPI.Data;
using InventoryAPI.DTOs;
using InventoryAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace InventoryAPI.Services;


public class ProductService : IProductService
{
    private readonly AppDbContext _context;

    public ProductService(AppDbContext context)
    {
        _context = context;
    }

    //  GET ALL

    public async Task<IEnumerable<ProductDto>> GetAllAsync(
        string? search, int? categoryId, bool? isActive)
    {

        IQueryable<Product> query = _context.Products
            .Include(p => p.Category);  

        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(p => p.Name.Contains(search)
                               || (p.Description != null && p.Description.Contains(search)));

        if (categoryId.HasValue)
            query = query.Where(p => p.CategoryId == categoryId.Value);

        if (isActive.HasValue)
            query = query.Where(p => p.IsActive == isActive.Value);

        var products = await query
            .OrderBy(p => p.Name)
            .ToListAsync();

        return products.Select(MapToDto);
    }

    // GET BY ID

    public async Task<ProductDto?> GetByIdAsync(int id)
    {
        var product = await _context.Products
            .Include(p => p.Category)
            .FirstOrDefaultAsync(p => p.ProductId == id);

        return product is null ? null : MapToDto(product);
    }

    // CREATE

    public async Task<ProductDto> CreateAsync(CreateProductDto dto)
    {
        var categoryExists = await _context.Categories
            .AnyAsync(c => c.CategoryId == dto.CategoryId);

        if (!categoryExists)
            throw new KeyNotFoundException($"No existe la categoría con ID {dto.CategoryId}.");

        var product = new Product
        {
            Name = dto.Name,
            Description = dto.Description,
            Price = dto.Price,
            Stock = dto.Stock,
            CategoryId = dto.CategoryId,
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _context.Products.Add(product);
        await _context.SaveChangesAsync();

        await _context.Entry(product).Reference(p => p.Category).LoadAsync();

        return MapToDto(product);
    }

    // UPDATE

    public async Task<ProductDto?> UpdateAsync(int id, UpdateProductDto dto)
    {
        var product = await _context.Products
            .Include(p => p.Category)
            .FirstOrDefaultAsync(p => p.ProductId == id);

        if (product is null) return null;

        if (dto.Name is not null) product.Name = dto.Name;
        if (dto.Description is not null) product.Description = dto.Description;
        if (dto.Price is not null) product.Price = dto.Price.Value;
        if (dto.Stock is not null) product.Stock = dto.Stock.Value;
        if (dto.IsActive is not null) product.IsActive = dto.IsActive.Value;

        if (dto.CategoryId is not null)
        {
            var categoryExists = await _context.Categories
                .AnyAsync(c => c.CategoryId == dto.CategoryId.Value);

            if (!categoryExists)
                throw new KeyNotFoundException($"No existe la categoría con ID {dto.CategoryId}.");

            product.CategoryId = dto.CategoryId.Value;
        }

        product.UpdatedAt = DateTime.UtcNow;


        await _context.SaveChangesAsync();

        await _context.Entry(product).Reference(p => p.Category).LoadAsync();

        return MapToDto(product);
    }

    // DELETE

    public async Task<bool> DeleteAsync(int id)
    {
        var product = await _context.Products.FindAsync(id);
        if (product is null) return false;

        _context.Products.Remove(product);
        await _context.SaveChangesAsync();
        return true;
    }


    private static ProductDto MapToDto(Product p) => new()
    {
        ProductId = p.ProductId,
        Name = p.Name,
        Description = p.Description,
        Price = p.Price,
        Stock = p.Stock,
        IsActive = p.IsActive,
        CreatedAt = p.CreatedAt,
        UpdatedAt = p.UpdatedAt,
        CategoryId = p.CategoryId,
        CategoryName = p.Category?.Name ?? "Sin categoría"
    };
}
