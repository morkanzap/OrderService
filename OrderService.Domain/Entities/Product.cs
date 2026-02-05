using OrderService.Domain.Exceptions;

namespace OrderService.Domain.Entities
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }

        private Product() { }

        public Product(string name, decimal price)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new DomainException("Product name is required.");

            if (price <= 0)
                throw new DomainException("Product price must be greater than zero.");

            Name = name;
            Price = price;
        }
    }
}
