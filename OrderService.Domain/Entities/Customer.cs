using OrderService.Domain.Exceptions;

namespace OrderService.Domain.Entities
{
    public class Customer
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }

        public Customer(string name, string email, string phone)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new DomainException("Customer name is required.");

            if (string.IsNullOrWhiteSpace(email))
                throw new DomainException("Customer email is required.");

            if (string.IsNullOrWhiteSpace(phone))
                throw new DomainException("Customer phone is required.");

            Name = name;
            Email = email;
            Phone = phone;
        }
    }
}
