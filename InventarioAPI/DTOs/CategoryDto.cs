using System.ComponentModel.DataAnnotations;

namespace InventoryAPI.DTOs;

public class CategoryDto
{
    public int CategoryId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int ProductCount { get; set; }
}

public class SaveCategoryDto
{
    [Required(ErrorMessage = "El nombre de la categoria es obligatorio.")]
    [StringLength(50, MinimumLength = 2,
        ErrorMessage = "El nombre debe tener entre 2 y 50 caracteres.")]
    public string Name { get; set; } = string.Empty;

    [StringLength(200)]
    public string? Description { get; set; }
}
