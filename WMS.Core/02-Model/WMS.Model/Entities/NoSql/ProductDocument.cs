using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using WMS.Framework.Base;
using WMS.Model.Enums;

namespace WMS.Model.Entities.NoSql;

/// <summary>
/// Product document for NoSQL databases (MongoDB/CosmosDB)
/// </summary>
[BsonIgnoreExtraElements]
public class ProductDocument : NoSqlEntityBase
{
    /// <summary>
    /// Product name
    /// </summary>
    [BsonElement("name")]
    [BsonRequired]
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Product description
    /// </summary>
    [BsonElement("description")]
    public string? Description { get; set; }

    /// <summary>
    /// Product SKU (Stock Keeping Unit)
    /// </summary>
    [BsonElement("sku")]
    [BsonRequired]
    public string SKU { get; set; } = string.Empty;

    /// <summary>
    /// Product price
    /// </summary>
    [BsonElement("price")]
    [BsonRepresentation(BsonType.Decimal128)]
    public decimal Price { get; set; }

    /// <summary>
    /// Stock quantity
    /// </summary>
    [BsonElement("stockQuantity")]
    public int StockQuantity { get; set; }

    /// <summary>
    /// Product status
    /// </summary>
    [BsonElement("status")]
    [BsonRepresentation(BsonType.String)]
    public ProductStatus Status { get; set; } = ProductStatus.Active;

    /// <summary>
    /// Category information (embedded document)
    /// </summary>
    [BsonElement("category")]
    public CategoryInfo? Category { get; set; }

    /// <summary>
    /// Embedded category information
    /// </summary>
    public class CategoryInfo
    {
        [BsonElement("id")]
        public string Id { get; set; } = string.Empty;

        [BsonElement("name")]
        public string Name { get; set; } = string.Empty;
    }
}
