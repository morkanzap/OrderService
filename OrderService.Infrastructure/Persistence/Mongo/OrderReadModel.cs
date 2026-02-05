using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace OrderService.Infrastructure.Persistence.Mongo;

public class OrderReadModel
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public int Id { get; set; } = default!;
    public int OrderId { get; set; }
    public string CustomerName { get; set; } = default!;
    public decimal TotalAmount { get; set; }
    public string Status { get; set; } = default!;
    public DateTime OrderDate { get; set; }
    public List<OrderItemReadModel> Items { get; set; } = new();
}
