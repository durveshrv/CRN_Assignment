namespace Domain.Entities;

public sealed class Product
{
    public int Id { get; private set; }
    public string ProductName { get; private set; } = string.Empty;
    public string CreatedBy { get; private set; } = string.Empty;
    public DateTime CreatedOn { get; private set; }
    public string? ModifiedBy { get; private set; }
    public DateTime? ModifiedOn { get; private set; }
    public ICollection<Item> Items { get; private set; } = new List<Item>();

    private Product() { }
    public Product(string productName, string createdBy)
    { ProductName = productName.Trim(); CreatedBy = createdBy; CreatedOn = DateTime.UtcNow; }
    public void Update(string productName, string modifiedBy)
    { ProductName = productName.Trim(); ModifiedBy = modifiedBy; ModifiedOn = DateTime.UtcNow; }
}
