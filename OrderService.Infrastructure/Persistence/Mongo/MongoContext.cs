using MongoDB.Driver;
using OrderService.Infrastructure.Persistence.Mongo;

public class MongoContext
{
    private readonly IMongoDatabase _database;

    public MongoContext(IMongoClient client)
    {
        _database = client.GetDatabase("OrderReadDb");
    }

    public IMongoCollection<OrderReadModel> Orders =>
        _database.GetCollection<OrderReadModel>("Orders");
}
