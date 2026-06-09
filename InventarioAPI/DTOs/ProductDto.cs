using System.ComponentModel.DataAnnotations;

namespace InventoryAPI.DTOs;

//  DTO de RESPUESTA

public class ProductDto
{
    public int ProductId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public int Stock { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public int CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
}


//  DTO de CREACIÓN
public class CreateProductDto
{

    [Required(ErrorMessage = "El nombre es obligatorio.")]

    [StringLength(100, MinimumLength = 2,
        ErrorMessage = "El nombre debe tener entre 2 y 100 caracteres.")]
    public string Name { get; set; } = string.Empty;

    [StringLength(500, ErrorMessage = "La descripcion no puede superar 500 caracteres.")]
    public string? Description { get; set; }

    [Range(0.01, 999999.99, ErrorMessage = "El precio debe ser mayor a 0.")]
    public decimal Price { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "El stock no puede ser negativo.")]
    public int Stock { get; set; }

    [Required(ErrorMessage = "La categoria es obligatoria.")]
    [Range(1, int.MaxValue, ErrorMessage = "Selecciona una categoría valida.")]
    public int CategoryId { get; set; }
}


//  DTO de ACTUALIZACIÓN
public class UpdateProductDto
{
    [StringLength(100, MinimumLength = 2,
        ErrorMessage = "El nombre debe tener entre 2 y 100 caracteres.")]
    public string? Name { get; set; }

    [StringLength(500)]
    public string? Description { get; set; }

    [Range(0.01, 999999.99, ErrorMessage = "El precio debe ser mayor a 0.")]
    public decimal? Price { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "El stock no puede ser negativo.")]
    public int? Stock { get; set; }

    public bool? IsActive { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Selecciona una categoria valida.")]
    public int? CategoryId { get; set; }
}

