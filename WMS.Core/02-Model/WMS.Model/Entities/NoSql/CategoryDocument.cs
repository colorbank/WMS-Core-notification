using MongoDB.Bson.Serialization.Attributes;
using WMS.Framework.Base;

namespace WMS.Model.Entities.NoSql;

/// <summary>
/// Category document for NoSQL databases (MongoDB/CosmosDB)
/// </summary>
[BsonIgnoreExtraElements]
public class CategoryDocument : NoSqlEntityBase
{
    /// <summary>
    /// Category name
    /// </summary>
    [BsonElement("name")]
    [BsonRequired]
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Category description
    /// </summary>
    [BsonElement("description")]
    public string? Description { get; set; }

    /// <summary>
    /// Is category active
    /// </summary>
    [BsonElement("isActive")]
    public bool IsActive { get; set; } = true;

    /// <summary>
    /// Product count in this category
    /// </summary>
    [BsonElement("productCount")]
    public int ProductCount { get; set; }
}
