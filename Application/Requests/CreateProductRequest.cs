using System.ComponentModel.DataAnnotations;
using Application.Validation;
using Core.Entities;

namespace Application.Requests;

public sealed class CreateProductRequest
{
    [Required]
    [StringLength(Product.MaxNameLength)]
    public string Name { get; init; } = null!;

    [Range(typeof(decimal), "0", "9999999999999999.99")]
    [DecimalScale(2)]
    public decimal Price { get; init; }

    [StringLength(Product.MaxDescriptionLength)]
    public string? Description { get; init; }
}
