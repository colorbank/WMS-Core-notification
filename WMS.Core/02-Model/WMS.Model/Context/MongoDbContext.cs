using MongoDB.Driver;
using Microsoft.Extensions.Configuration;

namespace WMS.Model.Context;

/// <summary>
/// MongoDB database context wrapper
/// </summary>
public class MongoDbContext
{
    private readonly IMongoDatabase _database;

    public MongoDbContext(IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("MongoConnection") 
            ?? "mongodb://localhost:27017";
        var databaseName = configuration["MongoDatabase"] ?? "WMSDB";

        var client = new MongoClient(connectionString);
        _database = client.GetDatabase(databaseName);
    }

    public IMongoDatabase Database => _database;

    // Collections
    public IMongoCollection<Entities.NoSql.ProductDocument> Products 
        => _database.GetCollection<Entities.NoSql.ProductDocument>("products");

    public IMongoCollection<Entities.NoSql.CategoryDocument> Categories 
        => _database.GetCollection<Entities.NoSql.CategoryDocument>("categories");
}
