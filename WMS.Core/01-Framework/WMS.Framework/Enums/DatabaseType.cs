namespace WMS.Framework.Enums;

/// <summary>
/// Specifies the type of database being used for data persistence.
/// ระบุชนิดของฐานข้อมูลที่ใช้สำหรับจัดเก็บข้อมูล
/// </summary>
/// <remarks>
/// This enum is used by the Repository Factory to determine which
/// repository implementation to instantiate at runtime.
/// 
/// Enum นี้ถูกใช้โดย Repository Factory เพื่อกำหนดว่าจะสร้าง
/// Repository แบบไหนตอน Runtime
/// </remarks>
public enum DatabaseType
{
    /// <summary>
    /// Microsoft SQL Server database.
    /// Uses Entity Framework Core with SQL Server provider.
    /// 
    /// ฐานข้อมูล Microsoft SQL Server
    /// ใช้ Entity Framework Core กับ SQL Server provider
    /// </summary>
    SqlServer = 1,

    /// <summary>
    /// PostgreSQL database.
    /// Uses Entity Framework Core with Npgsql provider.
    /// 
    /// ฐานข้อมูล PostgreSQL
    /// ใช้ Entity Framework Core กับ Npgsql provider
    /// </summary>
    PostgreSQL = 2,

    /// <summary>
    /// MongoDB NoSQL database.
    /// Uses MongoDB .NET Driver.
    /// 
    /// ฐานข้อมูล NoSQL MongoDB
    /// ใช้ MongoDB .NET Driver
    /// </summary>
    MongoDB = 3,

    /// <summary>
    /// Azure Cosmos DB.
    /// Uses Microsoft.Azure.Cosmos SDK.
    /// 
    /// ฐานข้อมูล Azure Cosmos DB
    /// ใช้ Microsoft.Azure.Cosmos SDK
    /// </summary>
    CosmosDB = 4
}
