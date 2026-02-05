using OrderService.Domain.Exceptions;

namespace OrderService.Domain.Entities
{
    public class OrderItem
    {
        public int Id { get; set; }
        public int OrderId { get; set; }
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal TotalPrice { get; set; }

        private OrderItem() { }

        public OrderItem(int productId, string productName, int quantity, decimal unitPrice)
        {
            if (quantity <= 0)
                throw new DomainException("Item quantity must be greater than zero.");

            if (unitPrice <= 0)
                throw new DomainException("Unit price must be greater than zero.");

            ProductId = productId;
            ProductName = productName;
            Quantity = quantity;
            UnitPrice = unitPrice;
            TotalPrice = quantity * unitPrice;
        }

        public void IncreaseQuantity(int quantity)
        {
            if (quantity <= 0)
                throw new DomainException("Quantity must be greater than zero.");

            Quantity += quantity;
            TotalPrice = Quantity * UnitPrice;
        }
    }
}
