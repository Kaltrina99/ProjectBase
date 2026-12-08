namespace Core.Entities;

public sealed class Product
{
    public const int MaxNameLength = 200;
    public const int MaxDescriptionLength = 1000;
    public const decimal MaxPrice = 9999999999999999.99m;

    private Product() { }

    public Product(string name, decimal price, string? description = null)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Product name is required.", nameof(name));
        }

        if (name.Length > MaxNameLength)
        {
            throw new ArgumentException($"Product name cannot exceed {MaxNameLength} characters.", nameof(name));
        }

        if (price < 0 || price > MaxPrice || decimal.Round(price, 2) != price)
        {
            throw new ArgumentOutOfRangeException(nameof(price), $"Price must be between zero and {MaxPrice:0.00} with no more than two decimal places.");
        }

        if (description?.Length > MaxDescriptionLength)
        {
            throw new ArgumentException($"Product description cannot exceed {MaxDescriptionLength} characters.", nameof(description));
        }

        Id = Guid.NewGuid();
        Name = name;
        Price = price;
        Description = description;
        CreatedAt = DateTime.UtcNow;
    }

    public Guid Id { get; private set; }
    public string Name { get; private set; } = null!;
    public decimal Price { get; private set; }
    public string? Description { get; private set; }
    public DateTime CreatedAt { get; private set; }

    public void Rename(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Product name is required.", nameof(name));
        }

        if (name.Length > MaxNameLength)
        {
            throw new ArgumentException($"Product name cannot exceed {MaxNameLength} characters.", nameof(name));
        }

        Name = name;
    }

    public void ChangePrice(decimal price)
    {
        if (price < 0 || price > MaxPrice || decimal.Round(price, 2) != price)
        {
            throw new ArgumentOutOfRangeException(nameof(price), $"Price must be between zero and {MaxPrice:0.00} with no more than two decimal places.");
        }

        Price = price;
    }

    public void ChangeDescription(string? description)
    {
        if (description?.Length > MaxDescriptionLength)
        {
            throw new ArgumentException($"Product description cannot exceed {MaxDescriptionLength} characters.", nameof(description));
        }

        Description = description;
    }
}
