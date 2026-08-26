namespace Domain.Entities;

public sealed class Item
{
    public int Id { get; private set; }
    public int ProductId { get; private set; }
    public int Quantity { get; private set; }
    public Product Product { get; private set; } = null!;
    private Item() { }
    public Item(int productId, int quantity) { ProductId = productId; Quantity = quantity; }
}
