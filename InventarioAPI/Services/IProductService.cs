using InventoryAPI.DTOs;

namespace InventoryAPI.Services;


public interface IProductService
{
    // Retorna lista de todos los productos
    Task<IEnumerable<ProductDto>> GetAllAsync(string? search, int? categoryId, bool? isActive);

    // Retorna un producto por ID
    Task<ProductDto?> GetByIdAsync(int id);

    // Crea un nuevo producto y retorna el DTO
    Task<ProductDto> CreateAsync(CreateProductDto dto);

    // Actualiza un producto existente
    Task<ProductDto?> UpdateAsync(int id, UpdateProductDto dto);

    // Elimina un producto.
    Task<bool> DeleteAsync(int id);
}
