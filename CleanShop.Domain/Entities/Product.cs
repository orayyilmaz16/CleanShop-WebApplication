namespace CleanShop.Domain.Entities
{
    public sealed class Product
    {
        public Guid Id { get; private set; } = Guid.NewGuid();
        public string Name { get; private set; } = default!;
        
        public decimal Price { get; private set; }

        private Product() { }
        public Product(string name, decimal price)
        {
            if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Name is required");
            if (price < 0) throw new ArgumentException("Price cannot be negative");
            Price = price;
            Name = name;
        }
        public void UpdatePrice(decimal price)
        {
            if (price < 0) throw new ArgumentException("Price cannot be negative");
            Price = price;
        }

    }
}
