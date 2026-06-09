using InventoryAPI.Data;
using InventoryAPI.DTOs;
using InventoryAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace InventoryAPI.Services;


public interface ICategoryService
{
    Task<IEnumerable<CategoryDto>> GetAllAsync();
    Task<CategoryDto?> GetByIdAsync(int id);
    Task<CategoryDto> CreateAsync(SaveCategoryDto dto);
    Task<CategoryDto?> UpdateAsync(int id, SaveCategoryDto dto);
    Task<bool> DeleteAsync(int id);
}


public class CategoryService : ICategoryService
{
    private readonly AppDbContext _context;

    public CategoryService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<CategoryDto>> GetAllAsync()
    {

        return await _context.Categories
            .OrderBy(c => c.Name)
            .Select(c => new CategoryDto
            {
                CategoryId = c.CategoryId,
                Name = c.Name,
                Description = c.Description,
                ProductCount = c.Products.Count(p => p.IsActive)
            })
            .ToListAsync();
    }

    public async Task<CategoryDto?> GetByIdAsync(int id)
    {
        return await _context.Categories
            .Where(c => c.CategoryId == id)
            .Select(c => new CategoryDto
            {
                CategoryId = c.CategoryId,
                Name = c.Name,
                Description = c.Description,
                ProductCount = c.Products.Count(p => p.IsActive)
            })
            .FirstOrDefaultAsync();
    }

    public async Task<CategoryDto> CreateAsync(SaveCategoryDto dto)
    {
        var exists = await _context.Categories
            .AnyAsync(c => c.Name.ToLower() == dto.Name.ToLower());

        if (exists)
            throw new InvalidOperationException(
                $"Ya existe una categoría con el nombre '{dto.Name}'.");

        var category = new Category
        {
            Name = dto.Name,
            Description = dto.Description,
            CreatedAt = DateTime.UtcNow
        };

        _context.Categories.Add(category);
        await _context.SaveChangesAsync();

        return new CategoryDto
        {
            CategoryId = category.CategoryId,
            Name = category.Name,
            Description = category.Description,
            ProductCount = 0
        };
    }

    public async Task<CategoryDto?> UpdateAsync(int id, SaveCategoryDto dto)
    {
        var category = await _context.Categories.FindAsync(id);
        if (category is null) return null;

        var nameExists = await _context.Categories
            .AnyAsync(c => c.Name.ToLower() == dto.Name.ToLower()
                        && c.CategoryId != id);

        if (nameExists)
            throw new InvalidOperationException(
                $"Ya existe otra categoría con el nombre '{dto.Name}'.");

        category.Name = dto.Name;
        category.Description = dto.Description;

        await _context.SaveChangesAsync();

        var productCount = await _context.Products
            .CountAsync(p => p.CategoryId == id && p.IsActive);

        return new CategoryDto
        {
            CategoryId = category.CategoryId,
            Name = category.Name,
            Description = category.Description,
            ProductCount = productCount
        };
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var category = await _context.Categories
            .Include(c => c.Products)
            .FirstOrDefaultAsync(c => c.CategoryId == id);

        if (category is null) return false;

        if (category.Products.Any())
            throw new InvalidOperationException(
                $"No puedes eliminar la categoría '{category.Name}' porque tiene " +
                $"{category.Products.Count} producto(s) asociado(s). " +
                "Reasigna o elimina los productos primero.");

        _context.Categories.Remove(category);
        await _context.SaveChangesAsync();
        return true;
    }
}

