using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using MongoDB.Driver;
using WMS.Framework.Base;
using WMS.Framework.Data.NoSql;
using WMS.Framework.Data.Sql;
using WMS.Framework.Enums;
using WMS.Framework.Interfaces;

namespace WMS.Framework.Data.Factory;

/// <summary>
/// Factory for creating repository instances based on the configured database type.
/// Factory สำหรับสร้าง Repository ตามชนิดของฐานข้อมูลที่ตั้งค่าไว้
/// </summary>
public class RepositoryFactory : IRepositoryFactory
{
    private readonly DatabaseType _databaseType;
    private readonly DbContext? _sqlContext;
    private readonly IMongoDatabase? _mongoDatabase;

    /// <summary>
    /// Initializes a new instance of RepositoryFactory.
    /// สร้าง RepositoryFactory ใหม่
    /// </summary>
    /// <param name="configuration">Application configuration / การตั้งค่าแอปพลิเคชัน</param>
    /// <param name="sqlContext">SQL database context (required for SQL databases) / Context ฐานข้อมูล SQL</param>
    /// <param name="mongoDatabase">MongoDB database (required for MongoDB) / ฐานข้อมูล MongoDB</param>
    public RepositoryFactory(
        IConfiguration configuration,
        DbContext? sqlContext = null,
        IMongoDatabase? mongoDatabase = null)
    {
        if (configuration == null)
            throw new ArgumentNullException(nameof(configuration));

        // อ่านค่า DatabaseType จาก Configuration
        var dbTypeString = configuration["DatabaseType"];
        if (string.IsNullOrWhiteSpace(dbTypeString))
        {
            throw new InvalidOperationException(
                "DatabaseType not found in configuration. " +
                "Please specify the database type in appsettings.json");
        }

        // แปลง String เป็น DatabaseType Enum
        if (!Enum.TryParse<DatabaseType>(dbTypeString, true, out _databaseType))
        {
            throw new InvalidOperationException(
                $"Invalid DatabaseType '{dbTypeString}'. " +
                "Valid values are: SqlServer, PostgreSQL, MongoDB, CosmosDB");
        }

        // ตรวจสอบว่ามี Dependencies ที่จำเป็นหรือไม่
        switch (_databaseType)
        {
            case DatabaseType.SqlServer:
            case DatabaseType.PostgreSQL:
                // สำหรับ SQL ต้องมี DbContext
                _sqlContext = sqlContext ?? throw new ArgumentNullException(
                    nameof(sqlContext),
                    $"DbContext is required when using {_databaseType}");
                break;

            case DatabaseType.MongoDB:
            case DatabaseType.CosmosDB:
                // สำหรับ NoSQL ต้องมี IMongoDatabase
                _mongoDatabase = mongoDatabase ?? throw new ArgumentNullException(
                    nameof(mongoDatabase),
                    $"IMongoDatabase is required when using {_databaseType}");
                break;

            default:
                throw new NotSupportedException($"Database type {_databaseType} is not supported");
        }
    }

    /// <summary>
    /// Creates a repository for the specified entity type.
    /// สร้าง Repository สำหรับ Entity ชนิดที่ระบุ
    /// </summary>
    /// <typeparam name="T">Entity type / ชนิดของ Entity</typeparam>
    /// <returns>Repository instance / Repository ที่สร้างขึ้น</returns>
    public IGenericRepository<T> CreateRepository<T>() where T : class, IEntity
    {
        // สร้าง Repository ตามชนิดของฐานข้อมูล
        return _databaseType switch
        {
            // สำหรับ SQL Database (SQL Server, PostgreSQL)
            DatabaseType.SqlServer or DatabaseType.PostgreSQL => 
                new SqlRepository<T>(_sqlContext!),

            // สำหรับ NoSQL Database (MongoDB, CosmosDB)
            DatabaseType.MongoDB or DatabaseType.CosmosDB => 
                new MongoRepository<T>(_mongoDatabase!, GetCollectionName<T>()),

            _ => throw new NotSupportedException($"Database type {_databaseType} is not supported")
        };
    }

    /// <summary>
    /// Gets the configured database type.
    /// ดึงชนิดของฐานข้อมูลที่ตั้งค่าไว้
    /// </summary>
    /// <returns>Database type / ชนิดของฐานข้อมูล</returns>
    public DatabaseType GetDatabaseType()
    {
        return _databaseType;
    }

    /// <summary>
    /// Gets the MongoDB collection name for the entity type.
    /// ดึงชื่อ Collection ของ MongoDB สำหรับ Entity
    /// </summary>
    private string GetCollectionName<T>()
    {
        // ใช้ชื่อ Type พหูพจน์เป็นค่าเริ่มต้น (เช่น Product -> products)
        return typeof(T).Name.ToLower() + "s";
    }
}
