using FluentAssertions;
using Microsoft.Extensions.Configuration;
using WMS.Business.Services.Config;
using WMS.Framework.Data.Extensions; // ? เพิ่ม using สำหรับ Extension Methods
using WMS.Framework.Data.Interfaces;
using WMS.Model.DTOs.Config;

namespace WMS.UnitTests.Services.Config
{
    /// <summary>
    /// Integration Tests สำหรับ WmsConfigService - ทดสอบการเชื่อมต่อฐานข้อมูลจริง
    /// ทดสอบเฉพาะ GET operations (GetAllAsync, GetByIdAsync)
    /// 
    /// คลาสนี้เป็น Integration Test ไม่ใช่ Unit Test เพราะ:
    /// - เชื่อมต่อกับฐานข้อมูลจริง (ไม่ใช้ Mock)
    /// - อ่านข้อมูลจริงจากตาราง MAS_WMS_Config
    /// - ต้องการ Database Server ทำงานอยู่
    /// </summary>
    public class WmsConfigServiceTests : IDisposable
    {
        // ตัวแปรสำหรับเก็บ Dependencies ที่ใช้ในการทดสอบ
        private readonly IDbConnectionFactory _connectionFactory;  // Factory สำหรับสร้าง Database Connection
        private readonly WmsConfigService _service;                 // Service ที่จะทดสอบ
        private readonly IConfiguration _configuration;             // Configuration สำหรับอ่าน appsettings.json

        /// <summary>
        /// Constructor - ถูกเรียกทุกครั้งก่อนรัน test แต่ละ method
        /// ใช้สำหรับเตรียมข้อมูลและ dependencies ที่จำเป็นสำหรับการทดสอบ
        /// 
        /// การเปลี่ยนแปลง:
        /// - ใช้ WmsServiceExtensions.LoadConfiguration() แทน ConfigurationBuilder
        /// - ใช้ WmsServiceExtensions.CreateConnectionFactory() แทน DbConnectionFactory
        /// - ลด boilerplate code จาก 10+ บรรทัด เหลือ 3 บรรทัด
        /// </summary>
        public WmsConfigServiceTests()
        {
            // ? ใช้ Extension Method: LoadConfiguration()
            // - โหลด appsettings.json จาก directory ปัจจุบัน
            // - รองรับ environment-specific configs (appsettings.Development.json)
            // - รองรับ environment variables
            _configuration = WmsServiceExtensions.LoadConfiguration();

            // ? ใช้ Extension Method: CreateConnectionFactory()
            // - อ่าน DbConnectionOptions จาก configuration
            // - สร้าง DbConnectionFactory พร้อมใช้งาน
            // - จัดการ connection pooling, retry logic, และ timeout อัตโนมัติ
            _connectionFactory = WmsServiceExtensions.CreateConnectionFactory(_configuration);

            // สร้าง WmsConfigService ที่จะทดสอบ
            // - ส่ง connectionFactory ให้กับ service
            _service = new WmsConfigService(_connectionFactory);
        }

        /// <summary>
        /// Dispose - ถูกเรียกหลังรัน test แต่ละ method เสร็จ
        /// ใช้สำหรับทำความสะอาด resources (ถ้ามี)
        /// </summary>
        public void Dispose()
        {
            // ในกรณีนี้ไม่มีอะไรต้องทำความสะอาด
            // - Connection pooling จัดการโดย ADO.NET อัตโนมัติ
            // - DbConnectionFactory ไม่ถือ unmanaged resources
        }

        #region Constructor Tests

        /// <summary>
        /// ทดสอบ: Constructor ของ WmsConfigService ต้อง throw ArgumentNullException 
        /// เมื่อส่ง null เป็น parameter
        /// 
        /// วัตถุประสงค์: ป้องกันไม่ให้สร้าง service โดยไม่มี connection factory
        /// </summary>
        [Fact]
        public void Constructor_WithNullConnectionFactory_ShouldThrowArgumentNullException()
        {
            // Act - พยายามสร้าง service โดยส่ง null
            Action act = () => new WmsConfigService(null!);

            // Assert - ตรวจสอบว่าต้อง throw ArgumentNullException
            // และ parameter name ต้องเป็น "connectionFactory"
            act.Should().Throw<ArgumentNullException>()
                .WithParameterName("connectionFactory");
        }

        /// <summary>
        /// ทดสอบ: Constructor ของ WmsConfigService ต้องสร้าง instance ได้สำเร็จ
        /// เมื่อส่ง connection factory ที่ถูกต้อง
        /// 
        /// วัตถุประสงค์: ยืนยันว่า service สามารถสร้างได้ปกติ
        /// </summary>
        [Fact]
        public void Constructor_WithValidConnectionFactory_ShouldCreateInstance()
        {
            // Arrange & Act - สร้าง service ใหม่
            var service = new WmsConfigService(_connectionFactory);

            // Assert - ตรวจสอบว่า service ไม่เป็น null
            service.Should().NotBeNull();
        }

        #endregion

        #region Database Connection Tests

        /// <summary>
        /// ทดสอบ: การเชื่อมต่อฐานข้อมูลต้องทำงานได้
        /// 
        /// วัตถุประสงค์: ยืนยันว่า connection string ถูกต้องและ database server พร้อมใช้งาน
        /// หาก test นี้ fail แสดงว่า:
        /// - Connection string ผิด
        /// - Database server ไม่ทำงาน
        /// - Network มีปัญหา
        /// </summary>
        [Fact]
        public async Task DatabaseConnection_ShouldBeAvailable()
        {
            // Act - ทดสอบเชื่อมต่อฐานข้อมูล
            var isConnected = await _connectionFactory.TestConnectionAsync();

            // Assert - ต้องเชื่อมต่อสำเร็จ
            isConnected.Should().BeTrue("Database connection should be available");
        }

        #endregion

        #region GetAllAsync Tests - Integration

        /// <summary>
        /// ทดสอบ: GetAllAsync ต้องดึงข้อมูลจริงจากฐานข้อมูลได้
        /// 
        /// วัตถุประสงค์: ยืนยันว่า method ทำงานได้และ return ข้อมูลที่ถูกต้อง
        /// </summary>
        [Fact]
        public async Task GetAllAsync_ShouldReturnRealDataFromDatabase()
        {
            // Act - เรียก GetAllAsync เพื่อดึงข้อมูลทั้งหมด
            var result = await _service.GetAllAsync();

            // Assert - ตรวจสอบผลลัพธ์
            result.Should().NotBeNull("Result should not be null");
            result.Should().BeAssignableTo<IEnumerable<WmsConfigModel>>();
        }

        /// <summary>
        /// ทดสอบ: GetAllAsync ต้อง return เฉพาะ records ที่ IsDeleted = false
        /// 
        /// วัตถุประสงค์: ยืนยันว่า soft delete ทำงานถูกต้อง
        /// (records ที่ถูกลบจะมี IsDeleted = true และจะไม่แสดงใน GetAllAsync)
        /// </summary>
        [Fact]
        public async Task GetAllAsync_ShouldReturnOnlyNonDeletedRecords()
        {
            // Act - ดึงข้อมูลทั้งหมด
            var result = await _service.GetAllAsync();

            // Assert - ถ้ามีข้อมูล ต้องเป็น IsDeleted = false ทั้งหมด
            result.Should().NotBeNull();
            if (result.Any())
            {
                result.Should().OnlyContain(c => c.IsDeleted == false, 
                    "GetAllAsync should only return records where IsDeleted = false");
            }
        }

        /// <summary>
        /// ทดสอบ: GetAllAsync ต้อง return records เรียงลำดับตาม MAS_WMS_ConfigID
        /// 
        /// วัตถุประสงค์: ยืนยันว่า ORDER BY clause ใน SQL query ทำงานถูกต้อง
        /// </summary>
        [Fact]
        public async Task GetAllAsync_ShouldReturnRecordsOrderedByConfigID()
        {
            // Act - ดึงข้อมูลทั้งหมด
            var result = await _service.GetAllAsync();

            // Assert - ถ้ามีมากกว่า 1 record ต้องเรียงลำดับตาม ID
            result.Should().NotBeNull();
            if (result.Count() > 1)
            {
                var configIds = result.Select(c => c.MAS_WMS_ConfigID).ToList();
                configIds.Should().BeInAscendingOrder("Records should be ordered by MAS_WMS_ConfigID");
            }
        }

        /// <summary>
        /// ทดสอบ: GetAllAsync ต้อง return configs ที่มี properties ครบถ้วน
        /// 
        /// วัตถุประสงค์: ยืนยันว่า SELECT query ดึงข้อมูลได้ครบ
        /// และ Dapper mapping ทำงานถูกต้อง
        /// </summary>
        [Fact]
        public async Task GetAllAsync_ShouldReturnConfigsWithRequiredProperties()
        {
            // Act - ดึงข้อมูลทั้งหมด
            var result = await _service.GetAllAsync();

            // Assert - ตรวจสอบ properties ของ record แรก
            result.Should().NotBeNull();
            if (result.Any())
            {
                var firstConfig = result.First();
                firstConfig.MAS_WMS_ConfigID.Should().BeGreaterThan(0);
                firstConfig.Should().NotBeNull();
            }
        }

        /// <summary>
        /// ทดสอบ: GetAllAsync เรียกหลายครั้งต้องได้ผลลัพธ์เหมือนกัน
        /// 
        /// วัตถุประสงค์: ยืนยันว่า method มีความ stable 
        /// และไม่มี side effects ที่ทำให้ผลลัพธ์เปลี่ยน
        /// </summary>
        [Fact]
        public async Task GetAllAsync_CalledMultipleTimes_ShouldReturnConsistentResults()
        {
            // Act - เรียก GetAllAsync 2 ครั้ง
            var result1 = await _service.GetAllAsync();
            var result2 = await _service.GetAllAsync();

            // Assert - จำนวน records ต้องเท่ากัน
            result1.Should().NotBeNull();
            result2.Should().NotBeNull();
            result1.Count().Should().Be(result2.Count(), 
                "Multiple calls should return the same number of records");
        }

        #endregion

        #region GetByIdAsync Tests - Integration

        /// <summary>
        /// ทดสอบ: GetByIdAsync ต้องหา config ได้เมื่อส่ง ID ที่มีอยู่จริง
        /// 
        /// วัตถุประสงค์: ยืนยันว่าการค้นหาด้วย ID ทำงานถูกต้อง
        /// </summary>
        [Fact]
        public async Task GetByIdAsync_WithExistingId_ShouldReturnConfig()
        {
            // Arrange - หา ID ที่มีอยู่จริงจาก GetAllAsync
            var allConfigs = await _service.GetAllAsync();
            
            // ถ้าไม่มีข้อมูลเลย ให้ skip test นี้
            if (!allConfigs.Any())
            {
                return;
            }

            var firstConfig = allConfigs.First();
            var testId = firstConfig.MAS_WMS_ConfigID;

            // Act - ค้นหาด้วย ID ที่รู้ว่ามีอยู่
            var result = await _service.GetByIdAsync(testId);

            // Assert - ต้องหาเจอและข้อมูลถูกต้อง
            result.Should().NotBeNull("Config with existing ID should be found");
            result!.MAS_WMS_ConfigID.Should().Be(testId);
            result.IsDeleted.Should().BeFalse();
        }

        /// <summary>
        /// ทดสอบ: GetByIdAsync ต้อง return null เมื่อส่ง ID ที่ไม่มีอยู่
        /// 
        /// วัตถุประสงค์: ยืนยันว่า method handle กรณีหาไม่เจอได้ถูกต้อง
        /// </summary>
        [Fact]
        public async Task GetByIdAsync_WithNonExistingId_ShouldReturnNull()
        {
            // Arrange - ใช้ ID ที่มั่นใจว่าไม่มีในฐานข้อมูล
            var nonExistingId = 999999;

            // Act - ค้นหาด้วย ID ที่ไม่มี
            var result = await _service.GetByIdAsync(nonExistingId);

            // Assert - ต้อง return null
            result.Should().BeNull("Config with non-existing ID should not be found");
        }

        /// <summary>
        /// ทดสอบ: GetByIdAsync ต้อง return ข้อมูลเดียวกับที่ได้จาก GetAllAsync
        /// 
        /// วัตถุประสงค์: ยืนยันว่าทั้งสอง methods query จาก table เดียวกัน
        /// และได้ข้อมูลสอดคล้องกัน
        /// </summary>
        [Fact]
        public async Task GetByIdAsync_ShouldReturnSameDataAsGetAll()
        {
            // Arrange - หาข้อมูลจาก GetAllAsync
            var allConfigs = await _service.GetAllAsync();
            
            if (!allConfigs.Any())
            {
                return;
            }

            var firstConfig = allConfigs.First();
            var testId = firstConfig.MAS_WMS_ConfigID;

            // Act - หาข้อมูล record เดียวกันด้วย GetByIdAsync
            var result = await _service.GetByIdAsync(testId);

            // Assert - ข้อมูลต้องตรงกัน
            result.Should().NotBeNull();
            result!.MAS_WMS_ConfigID.Should().Be(firstConfig.MAS_WMS_ConfigID);
            result.DocTypeID.Should().Be(firstConfig.DocTypeID);
            result.SubDocTypeID.Should().Be(firstConfig.SubDocTypeID);
            result.IsEnabled.Should().Be(firstConfig.IsEnabled);
        }

        /// <summary>
        /// ทดสอบ: GetByIdAsync ต้อง return null เมื่อส่ง ID = 0
        /// 
        /// วัตถุประสงค์: ยืนยันว่า method handle edge case ได้ถูกต้อง
        /// (ปกติ ID จะเริ่มจาก 1)
        /// </summary>
        [Fact]
        public async Task GetByIdAsync_WithZeroId_ShouldReturnNull()
        {
            // Act - ค้นหาด้วย ID = 0
            var result = await _service.GetByIdAsync(0);

            // Assert - ต้อง return null เพราะไม่มี ID = 0
            result.Should().BeNull("Config with ID = 0 should not exist");
        }

        /// <summary>
        /// ทดสอบ: GetByIdAsync ต้อง return null เมื่อส่ง ID ติดลบ
        /// 
        /// วัตถุประสงค์: ยืนยันว่า method handle invalid input ได้ถูกต้อง
        /// </summary>
        [Fact]
        public async Task GetByIdAsync_WithNegativeId_ShouldReturnNull()
        {
            // Act - ค้นหาด้วย ID ติดลบ
            var result = await _service.GetByIdAsync(-1);

            // Assert - ต้อง return null
            result.Should().BeNull("Config with negative ID should not exist");
        }

        /// <summary>
        /// ทดสอบ: GetByIdAsync ทำงานถูกต้องกับหลาย IDs
        /// 
        /// วัตถุประสงค์: ทดสอบหลาย cases พร้อมกัน (Theory test)
        /// InlineData = ค่า parameter ที่จะทดสอบ (1, 2, 3)
        /// </summary>
        [Theory]
        [InlineData(1)]
        [InlineData(2)]
        [InlineData(3)]
        public async Task GetByIdAsync_WithDifferentIds_ShouldWorkCorrectly(int configId)
        {
            // Act - ค้นหาด้วย ID ที่ส่งเข้ามา
            var result = await _service.GetByIdAsync(configId);

            // Assert - ถ้าหาเจอ ข้อมูลต้องถูกต้อง
            if (result != null)
            {
                result.MAS_WMS_ConfigID.Should().Be(configId);
                result.IsDeleted.Should().BeFalse();
            }
            // ถ้าหาไม่เจอ (null) ก็ถือว่าผ่าน (อาจจะยังไม่มี ID นั้นในฐานข้อมูล)
        }

        #endregion

        #region Data Integrity Tests

        /// <summary>
        /// ทดสอบ: GetAllAsync และ GetByIdAsync ต้องให้ข้อมูลสอดคล้องกัน
        /// 
        /// วัตถุประสงค์: ยืนยัน data integrity ระหว่างสอง methods
        /// เอา IDs จาก GetAllAsync มาค้นหาด้วย GetByIdAsync ต้องเจอทั้งหมด
        /// </summary>
        [Fact]
        public async Task GetAllAsync_ThenGetByIdAsync_ShouldReturnConsistentData()
        {
            // Arrange - ดึงข้อมูลทั้งหมด
            var allConfigs = await _service.GetAllAsync();
            
            if (!allConfigs.Any())
            {
                return;
            }

            // Act - เอา 3 records แรกมาค้นหาด้วย GetByIdAsync แบบ parallel
            var tasks = allConfigs.Take(3).Select(config => 
                _service.GetByIdAsync(config.MAS_WMS_ConfigID));
            var individualResults = await Task.WhenAll(tasks);

            // Assert - ต้องหาเจอทั้งหมด (ไม่มี null)
            individualResults.Should().NotBeNull();
            individualResults.Should().OnlyContain(r => r != null, 
                "All individual queries should return data for IDs from GetAllAsync");
        }

        /// <summary>
        /// ทดสอบ: Service ต้องรองรับ concurrent requests ได้
        /// 
        /// วัตถุประสงค์: ยืนยันว่า service thread-safe และ handle concurrent ได้
        /// เรียก GetAllAsync 5 ครั้งพร้อมกัน ต้องได้ผลเหมือนกัน
        /// </summary>
        [Fact]
        public async Task Service_ShouldHandleConcurrentRequests()
        {
            // Arrange - สร้าง list สำหรับเก็บ tasks
            var tasks = new List<Task<IEnumerable<WmsConfigModel>>>();

            // Act - เรียกใช้ GetAllAsync 5 ครั้งพร้อมกัน
            for (int i = 0; i < 5; i++)
            {
                tasks.Add(_service.GetAllAsync());
            }

            // รอให้ทุก tasks เสร็จ
            var results = await Task.WhenAll(tasks);

            // Assert - ทุก request ต้องได้ผลลัพธ์เหมือนกัน
            results.Should().NotBeNull();
            results.Should().HaveCount(5);
            results.Should().OnlyContain(r => r != null);
            
            // จำนวน records ต้องเท่ากันทุก request
            var firstCount = results[0].Count();
            results.Should().OnlyContain(r => r.Count() == firstCount, 
                "All concurrent requests should return the same number of records");
        }

        #endregion

        #region Performance Tests

        /// <summary>
        /// ทดสอบ: GetAllAsync ต้องทำงานเสร็จภายใน 10 วินาที
        /// 
        /// วัตถุประสงค์: ยืนยันว่า query performance อยู่ในเกณฑ์ที่ยอมรับได้
        /// หาก test นี้ fail แสดงว่า:
        /// - Database มีข้อมูลมากเกินไป
        /// - Query ไม่มี index
        /// - Network ช้า
        /// </summary>
        [Fact]
        public async Task GetAllAsync_ShouldCompleteWithinReasonableTime()
        {
            // Arrange - บันทึกเวลาเริ่มต้น
            var startTime = DateTime.UtcNow;

            // Act - เรียก GetAllAsync
            var result = await _service.GetAllAsync();

            // Assert - คำนวณเวลาที่ใช้ และต้องไม่เกิน 10 วินาที
            var duration = DateTime.UtcNow - startTime;
            result.Should().NotBeNull();
            duration.TotalSeconds.Should().BeLessThan(10, 
                "Query should complete within 10 seconds");
        }

        /// <summary>
        /// ทดสอบ: GetByIdAsync ต้องทำงานเสร็จภายใน 5 วินาที
        /// 
        /// วัตถุประสงค์: ยืนยันว่า query by primary key มี performance ดี
        /// (query by ID ควรเร็วกว่า GetAllAsync เพราะมี primary key index)
        /// </summary>
        [Fact]
        public async Task GetByIdAsync_ShouldCompleteWithinReasonableTime()
        {
            // Arrange - หา ID สำหรับทดสอบ
            var allConfigs = await _service.GetAllAsync();
            if (!allConfigs.Any()) return;

            var testId = allConfigs.First().MAS_WMS_ConfigID;
            var startTime = DateTime.UtcNow;

            // Act - เรียก GetByIdAsync
            var result = await _service.GetByIdAsync(testId);

            // Assert - คำนวณเวลาที่ใช้ และต้องไม่เกิน 5 วินาที
            var duration = DateTime.UtcNow - startTime;
            result.Should().NotBeNull();
            duration.TotalSeconds.Should().BeLessThan(5, 
                "Query by ID should complete within 5 seconds");
        }

        #endregion
    }
}
