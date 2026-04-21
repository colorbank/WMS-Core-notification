using Dapper;
using WMS.Model.Interfaces.Config;
using WMS.Model.DTOs.Config;
using WMS.Framework.Data.Interfaces;

namespace WMS.Business.Services.Config
{
    /// <summary>
    /// Service สำหรับจัดการข้อมูลการตั้งค่าระบบ WMS ผ่าน Dapper ORM
    /// </summary>
    public class WmsConfigService : IWmsConfigService
    {
        private readonly IDbConnectionFactory _connectionFactory;

        /// <summary>
        /// Constructor สำหรับ WmsConfigService
        /// </summary>
        /// <param name="connectionFactory">Database connection factory</param>
        public WmsConfigService(IDbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory ?? throw new ArgumentNullException(nameof(connectionFactory));
        }

        /// <summary>
        /// ดึงข้อมูลการตั้งค่าทั้งหมดจากฐานข้อมูล
        /// </summary>
        /// <returns>รายการข้อมูลการตั้งค่าทั้งหมด</returns>
        public async Task<IEnumerable<WmsConfigModel>> GetAllAsync()
        {
            const string sql = @"
                SELECT 
                    MAS_WMS_ConfigID, docTypeID, subDocTypeID, MgmtRemnants,
                    IsVolumeMatch, IsWideMatch, IsLongMatch, IsHeightMatch, IsWeightMatch,
                    OrderByLOC, WarehouseNotKeep, ZoneNotKeep, LocTypeNotKeep, LocationNotKeep,
                    LocAreaNotKeep, LocSectionNotKeep, LocAisleNotKeep, LocColumnNotKeep, 
                    LocLevelNotKeep, LocSegmentNotKeep, IsEnabled, IsDeleted,
                    CreateDate, CreatedBy, CreateByIP, UpdateDate, UpdateBy, UpdateByIP,
                    IsDisplayStockInCon, DefaultCycleCountStatus, IsIncludingProductDocFrom,
                    IsCheckMaxCon, IsCheckVolume, SkuTagTypeNotOut, PickingCondition,
                    FORMATE_DATE_DISPLAY, CULTUREINFO_DISPLAY, Fixed_Digits, locationElseOutID,
                    LocIDsNotOut, ZoneIDsNotOut, SkuTagTypeNotOutWarning, ZoneIDsHold,
                    IsCheckSkuSetting, IsAllowSkuSettingNotMatch, IsWarningSkuSettingNotMatch,
                    IsCheckOverBookOut, BookingSKU_subDocTypeID, BookingSKU_subDocTypeID_MTO,
                    BookingSKU_subDocTypeID_ALL, VatPercent, VatIO, Fixed_Digits_Stock,
                    SkuAvaliStockCase, DocFromTagTypeNotSale, FlowTypeID, SSE_Time1,
                    Trans_Detail_sel_DocTypeID, SubDocTypeID_CheckIn, DocTypeID_LTF,
                    DocStatusID_Pass, subDocTypeID_SKUEditPDA, subDocTypeID_MTOCancel,
                    IsAllowDispDSP, menuIDAdmin, fixedDigitCurrency, outBoundFromType,
                    ipPort, verConfig, tagConfig, printerSeries, docStatusDoing,
                    docStatusWaitApprove, docStatusWaitJob, docStatusMove, 
                    docStatusWaitClosePallet, docStatusResumeWork, subDocTypePicking,
                    subDocTypeRefill, subDocTypeKeeping, subDocTypeTransfer,
                    subDocTypeTransferPickFullPallet, subDocTypeTransferLocationPicking,
                    subDocTypeTransferToLocationLoad, subDocTypeTransferToKeeping,
                    subDocTypeTransferToLocationCheck, subDocTypeTransferToKeepingManual,
                    checkInListBindButtonSubDocTypeInboundFromPurchase,
                    checkInListBindButtonSubDocTypeInboundFromTransfer,
                    checkInListBindButtonSubDocTypeInboundFromReturn, docTypePicking,
                    docTypeCheckerOut, checkInCreateCallWebserviceIsLot,
                    locationTypeAsrsLower, locationTypeAsrsUpper, pickingInfoPrintTagKeepIsTag,
                    confirmLocationCallWebserviceLocationOut, confirmLocationCallWebserviceLocationIn,
                    checkOutListCallWebserviceList, checkOutInfoCallWebserviceInfo,
                    salesOrderInfoConCallWebserviceCon, checkInCreatedCallWebserviceImageIn,
                    salesOrderInfoConCallWebserviceImageOut, confirmPalletCallWebservicePickTag,
                    confirmPalletCallWebserviceIsReturnLocation, checkInCallWebserviceIsChkExistTag,
                    subDocTypeTransferToDeliveryManual, subDocTypeTransferManual,
                    subDocTypeTransferPack, subDocTypeTransferToManufacture,
                    checkInListBindButtonSubDocTypeInboundAfterRetort,
                    checkInListBindButtonSubDocTypeInboundInvoiceSupplier,
                    checkInListBindButtonSubDocTypeInboundFromReceiveFill,
                    checkInListBindButtonSubDocTypeInboundReceivePack,
                    subDocTypeIdTransferToLocationTransport, moduleID, IsCallHook,
                    API_Inerface_URL1, defaultMenuID, defaultSubDoc, defaultPage,
                    displayStockType, menuNotiNotInStatus, physicalImagePath,
                    serverImagePath, AllowedFileTypes
                FROM MAS_WMS_Config
                WHERE IsDeleted = 0
                ORDER BY MAS_WMS_ConfigID";

            return await _connectionFactory.QueryAsync<WmsConfigModel>(sql);
        }

        /// <summary>
        /// ดึงข้อมูลการตั้งค่าตามรหัส
        /// </summary>
        /// <param name="id">รหัสการตั้งค่า WMS</param>
        /// <returns>ข้อมูลการตั้งค่า หรือ null ถ้าไม่พบ</returns>
        public async Task<WmsConfigModel?> GetByIdAsync(int id)
        {
            const string sql = @"
                SELECT 
                    MAS_WMS_ConfigID, docTypeID, subDocTypeID, MgmtRemnants,
                    IsVolumeMatch, IsWideMatch, IsLongMatch, IsHeightMatch, IsWeightMatch,
                    OrderByLOC, WarehouseNotKeep, ZoneNotKeep, LocTypeNotKeep, LocationNotKeep,
                    LocAreaNotKeep, LocSectionNotKeep, LocAisleNotKeep, LocColumnNotKeep, 
                    LocLevelNotKeep, LocSegmentNotKeep, IsEnabled, IsDeleted,
                    CreateDate, CreatedBy, CreateByIP, UpdateDate, UpdateBy, UpdateByIP,
                    IsDisplayStockInCon, DefaultCycleCountStatus, IsIncludingProductDocFrom,
                    IsCheckMaxCon, IsCheckVolume, SkuTagTypeNotOut, PickingCondition,
                    FORMATE_DATE_DISPLAY, CULTUREINFO_DISPLAY, Fixed_Digits, locationElseOutID,
                    LocIDsNotOut, ZoneIDsNotOut, SkuTagTypeNotOutWarning, ZoneIDsHold,
                    IsCheckSkuSetting, IsAllowSkuSettingNotMatch, IsWarningSkuSettingNotMatch,
                    IsCheckOverBookOut, BookingSKU_subDocTypeID, BookingSKU_subDocTypeID_MTO,
                    BookingSKU_subDocTypeID_ALL, VatPercent, VatIO, Fixed_Digits_Stock,
                    SkuAvaliStockCase, DocFromTagTypeNotSale, FlowTypeID, SSE_Time1,
                    Trans_Detail_sel_DocTypeID, SubDocTypeID_CheckIn, DocTypeID_LTF,
                    DocStatusID_Pass, subDocTypeID_SKUEditPDA, subDocTypeID_MTOCancel,
                    IsAllowDispDSP, menuIDAdmin, fixedDigitCurrency, outBoundFromType,
                    ipPort, verConfig, tagConfig, printerSeries, docStatusDoing,
                    docStatusWaitApprove, docStatusWaitJob, docStatusMove, 
                    docStatusWaitClosePallet, docStatusResumeWork, subDocTypePicking,
                    subDocTypeRefill, subDocTypeKeeping, subDocTypeTransfer,
                    subDocTypeTransferPickFullPallet, subDocTypeTransferLocationPicking,
                    subDocTypeTransferToLocationLoad, subDocTypeTransferToKeeping,
                    subDocTypeTransferToLocationCheck, subDocTypeTransferToKeepingManual,
                    checkInListBindButtonSubDocTypeInboundFromPurchase,
                    checkInListBindButtonSubDocTypeInboundFromTransfer,
                    checkInListBindButtonSubDocTypeInboundFromReturn, docTypePicking,
                    docTypeCheckerOut, checkInCreateCallWebserviceIsLot,
                    locationTypeAsrsLower, locationTypeAsrsUpper, pickingInfoPrintTagKeepIsTag,
                    confirmLocationCallWebserviceLocationOut, confirmLocationCallWebserviceLocationIn,
                    checkOutListCallWebserviceList, checkOutInfoCallWebserviceInfo,
                    salesOrderInfoConCallWebserviceCon, checkInCreatedCallWebserviceImageIn,
                    salesOrderInfoConCallWebserviceImageOut, confirmPalletCallWebservicePickTag,
                    confirmPalletCallWebserviceIsReturnLocation, checkInCallWebserviceIsChkExistTag,
                    subDocTypeTransferToDeliveryManual, subDocTypeTransferManual,
                    subDocTypeTransferPack, subDocTypeTransferToManufacture,
                    checkInListBindButtonSubDocTypeInboundAfterRetort,
                    checkInListBindButtonSubDocTypeInboundInvoiceSupplier,
                    checkInListBindButtonSubDocTypeInboundFromReceiveFill,
                    checkInListBindButtonSubDocTypeInboundReceivePack,
                    subDocTypeIdTransferToLocationTransport, moduleID, IsCallHook,
                    API_Inerface_URL1, defaultMenuID, defaultSubDoc, defaultPage,
                    displayStockType, menuNotiNotInStatus, physicalImagePath,
                    serverImagePath, AllowedFileTypes
                FROM MAS_WMS_Config
                WHERE MAS_WMS_ConfigID = @Id AND IsDeleted = 0";

            return await _connectionFactory.QueryFirstOrDefaultAsync<WmsConfigModel>(sql, new { Id = id });
        }

        /// <summary>
        /// สร้างข้อมูลการตั้งค่าใหม่ในฐานข้อมูล
        /// </summary>
        /// <param name="model">ข้อมูลการตั้งค่าที่ต้องการสร้าง</param>
        /// <returns>รหัสการตั้งค่าที่สร้างใหม่</returns>
        public async Task<int> CreateAsync(WmsConfigModel model)
        {
            model.CreateDate = DateTime.Now;
            model.UpdateDate = DateTime.Now;

            const string sql = @"
                INSERT INTO MAS_WMS_Config (
                    docTypeID, subDocTypeID, MgmtRemnants,
                    IsVolumeMatch, IsWideMatch, IsLongMatch, IsHeightMatch, IsWeightMatch,
                    OrderByLOC, WarehouseNotKeep, ZoneNotKeep, LocTypeNotKeep, LocationNotKeep,
                    LocAreaNotKeep, LocSectionNotKeep, LocAisleNotKeep, LocColumnNotKeep,
                    LocLevelNotKeep, LocSegmentNotKeep, IsEnabled, IsDeleted,
                    CreateDate, CreatedBy, CreateByIP, UpdateDate, UpdateBy, UpdateByIP,
                    IsDisplayStockInCon, DefaultCycleCountStatus, IsIncludingProductDocFrom,
                    IsCheckMaxCon, IsCheckVolume, SkuTagTypeNotOut, PickingCondition,
                    FORMATE_DATE_DISPLAY, CULTUREINFO_DISPLAY, Fixed_Digits, locationElseOutID,
                    LocIDsNotOut, ZoneIDsNotOut, SkuTagTypeNotOutWarning, ZoneIDsHold,
                    IsCheckSkuSetting, IsAllowSkuSettingNotMatch, IsWarningSkuSettingNotMatch,
                    IsCheckOverBookOut, BookingSKU_subDocTypeID, BookingSKU_subDocTypeID_MTO,
                    BookingSKU_subDocTypeID_ALL, VatPercent, VatIO, Fixed_Digits_Stock,
                    SkuAvaliStockCase, DocFromTagTypeNotSale, FlowTypeID, SSE_Time1,
                    Trans_Detail_sel_DocTypeID, SubDocTypeID_CheckIn, DocTypeID_LTF,
                    DocStatusID_Pass, subDocTypeID_SKUEditPDA, subDocTypeID_MTOCancel,
                    IsAllowDispDSP, menuIDAdmin, fixedDigitCurrency, outBoundFromType,
                    ipPort, verConfig, tagConfig, printerSeries, docStatusDoing,
                    docStatusWaitApprove, docStatusWaitJob, docStatusMove,
                    docStatusWaitClosePallet, docStatusResumeWork, subDocTypePicking,
                    subDocTypeRefill, subDocTypeKeeping, subDocTypeTransfer,
                    subDocTypeTransferPickFullPallet, subDocTypeTransferLocationPicking,
                    subDocTypeTransferToLocationLoad, subDocTypeTransferToKeeping,
                    subDocTypeTransferToLocationCheck, subDocTypeTransferToKeepingManual,
                    checkInListBindButtonSubDocTypeInboundFromPurchase,
                    checkInListBindButtonSubDocTypeInboundFromTransfer,
                    checkInListBindButtonSubDocTypeInboundFromReturn, docTypePicking,
                    docTypeCheckerOut, checkInCreateCallWebserviceIsLot,
                    locationTypeAsrsLower, locationTypeAsrsUpper, pickingInfoPrintTagKeepIsTag,
                    confirmLocationCallWebserviceLocationOut, confirmLocationCallWebserviceLocationIn,
                    checkOutListCallWebserviceList, checkOutInfoCallWebserviceInfo,
                    salesOrderInfoConCallWebserviceCon, checkInCreatedCallWebserviceImageIn,
                    salesOrderInfoConCallWebserviceImageOut, confirmPalletCallWebservicePickTag,
                    confirmPalletCallWebserviceIsReturnLocation, checkInCallWebserviceIsChkExistTag,
                    subDocTypeTransferToDeliveryManual, subDocTypeTransferManual,
                    subDocTypeTransferPack, subDocTypeTransferToManufacture,
                    checkInListBindButtonSubDocTypeInboundAfterRetort,
                    checkInListBindButtonSubDocTypeInboundInvoiceSupplier,
                    checkInListBindButtonSubDocTypeInboundFromReceiveFill,
                    checkInListBindButtonSubDocTypeInboundReceivePack,
                    subDocTypeIdTransferToLocationTransport, moduleID, IsCallHook,
                    API_Inerface_URL1, defaultMenuID, defaultSubDoc, defaultPage,
                    displayStockType, menuNotiNotInStatus, physicalImagePath,
                    serverImagePath, AllowedFileTypes
                ) VALUES (
                    @DocTypeID, @SubDocTypeID, @MgmtRemnants,
                    @IsVolumeMatch, @IsWideMatch, @IsLongMatch, @IsHeightMatch, @IsWeightMatch,
                    @OrderByLOC, @WarehouseNotKeep, @ZoneNotKeep, @LocTypeNotKeep, @LocationNotKeep,
                    @LocAreaNotKeep, @LocSectionNotKeep, @LocAisleNotKeep, @LocColumnNotKeep,
                    @LocLevelNotKeep, @LocSegmentNotKeep, @IsEnabled, @IsDeleted,
                    @CreateDate, @CreatedBy, @CreateByIP, @UpdateDate, @UpdateBy, @UpdateByIP,
                    @IsDisplayStockInCon, @DefaultCycleCountStatus, @IsIncludingProductDocFrom,
                    @IsCheckMaxCon, @IsCheckVolume, @SkuTagTypeNotOut, @PickingCondition,
                    @FORMATE_DATE_DISPLAY, @CULTUREINFO_DISPLAY, @Fixed_Digits, @LocationElseOutID,
                    @LocIDsNotOut, @ZoneIDsNotOut, @SkuTagTypeNotOutWarning, @ZoneIDsHold,
                    @IsCheckSkuSetting, @IsAllowSkuSettingNotMatch, @IsWarningSkuSettingNotMatch,
                    @IsCheckOverBookOut, @BookingSKU_subDocTypeID, @BookingSKU_subDocTypeID_MTO,
                    @BookingSKU_subDocTypeID_ALL, @VatPercent, @VatIO, @Fixed_Digits_Stock,
                    @SkuAvaliStockCase, @DocFromTagTypeNotSale, @FlowTypeID, @SSE_Time1,
                    @Trans_Detail_sel_DocTypeID, @SubDocTypeID_CheckIn, @DocTypeID_LTF,
                    @DocStatusID_Pass, @SubDocTypeID_SKUEditPDA, @SubDocTypeID_MTOCancel,
                    @IsAllowDispDSP, @MenuIDAdmin, @FixedDigitCurrency, @OutBoundFromType,
                    @IpPort, @VerConfig, @TagConfig, @PrinterSeries, @DocStatusDoing,
                    @DocStatusWaitApprove, @DocStatusWaitJob, @DocStatusMove,
                    @DocStatusWaitClosePallet, @DocStatusResumeWork, @SubDocTypePicking,
                    @SubDocTypeRefill, @SubDocTypeKeeping, @SubDocTypeTransfer,
                    @SubDocTypeTransferPickFullPallet, @SubDocTypeTransferLocationPicking,
                    @SubDocTypeTransferToLocationLoad, @SubDocTypeTransferToKeeping,
                    @SubDocTypeTransferToLocationCheck, @SubDocTypeTransferToKeepingManual,
                    @CheckInListBindButtonSubDocTypeInboundFromPurchase,
                    @CheckInListBindButtonSubDocTypeInboundFromTransfer,
                    @CheckInListBindButtonSubDocTypeInboundFromReturn, @DocTypePicking,
                    @DocTypeCheckerOut, @CheckInCreateCallWebserviceIsLot,
                    @LocationTypeAsrsLower, @LocationTypeAsrsUpper, @PickingInfoPrintTagKeepIsTag,
                    @ConfirmLocationCallWebserviceLocationOut, @ConfirmLocationCallWebserviceLocationIn,
                    @CheckOutListCallWebserviceList, @CheckOutInfoCallWebserviceInfo,
                    @SalesOrderInfoConCallWebserviceCon, @CheckInCreatedCallWebserviceImageIn,
                    @SalesOrderInfoConCallWebserviceImageOut, @ConfirmPalletCallWebservicePickTag,
                    @ConfirmPalletCallWebserviceIsReturnLocation, @CheckInCallWebserviceIsChkExistTag,
                    @SubDocTypeTransferToDeliveryManual, @SubDocTypeTransferManual,
                    @SubDocTypeTransferPack, @SubDocTypeTransferToManufacture,
                    @CheckInListBindButtonSubDocTypeInboundAfterRetort,
                    @CheckInListBindButtonSubDocTypeInboundInvoiceSupplier,
                    @CheckInListBindButtonSubDocTypeInboundFromReceiveFill,
                    @CheckInListBindButtonSubDocTypeInboundReceivePack,
                    @SubDocTypeIdTransferToLocationTransport, @ModuleID, @IsCallHook,
                    @API_Inerface_URL1, @DefaultMenuID, @DefaultSubDoc, @DefaultPage,
                    @DisplayStockType, @MenuNotiNotInStatus, @PhysicalImagePath,
                    @ServerImagePath, @AllowedFileTypes
                );
                SELECT CAST(SCOPE_IDENTITY() AS INT);";

            var result = await _connectionFactory.ExecuteScalarAsync<int?>(sql, model);
            return result ?? 0;
        }

        /// <summary>
        /// แก้ไขข้อมูลการตั้งค่าในฐานข้อมูล
        /// </summary>
        /// <param name="model">ข้อมูลการตั้งค่าที่ต้องการแก้ไข</param>
        /// <returns>true ถ้าแก้ไขสำเร็จ, false ถ้าไม่สำเร็จ</returns>
        public async Task<bool> UpdateAsync(WmsConfigModel model)
        {
            model.UpdateDate = DateTime.Now;

            const string sql = @"
                UPDATE MAS_WMS_Config SET
                    docTypeID = @DocTypeID,
                    subDocTypeID = @SubDocTypeID,
                    MgmtRemnants = @MgmtRemnants,
                    IsVolumeMatch = @IsVolumeMatch,
                    IsWideMatch = @IsWideMatch,
                    IsLongMatch = @IsLongMatch,
                    IsHeightMatch = @IsHeightMatch,
                    IsWeightMatch = @IsWeightMatch,
                    OrderByLOC = @OrderByLOC,
                    WarehouseNotKeep = @WarehouseNotKeep,
                    ZoneNotKeep = @ZoneNotKeep,
                    LocTypeNotKeep = @LocTypeNotKeep,
                    LocationNotKeep = @LocationNotKeep,
                    LocAreaNotKeep = @LocAreaNotKeep,
                    LocSectionNotKeep = @LocSectionNotKeep,
                    LocAisleNotKeep = @LocAisleNotKeep,
                    LocColumnNotKeep = @LocColumnNotKeep,
                    LocLevelNotKeep = @LocLevelNotKeep,
                    LocSegmentNotKeep = @LocSegmentNotKeep,
                    IsEnabled = @IsEnabled,
                    UpdateDate = @UpdateDate,
                    UpdateBy = @UpdateBy,
                    UpdateByIP = @UpdateByIP,
                    IsDisplayStockInCon = @IsDisplayStockInCon,
                    DefaultCycleCountStatus = @DefaultCycleCountStatus,
                    IsIncludingProductDocFrom = @IsIncludingProductDocFrom,
                    IsCheckMaxCon = @IsCheckMaxCon,
                    IsCheckVolume = @IsCheckVolume,
                    SkuTagTypeNotOut = @SkuTagTypeNotOut,
                    PickingCondition = @PickingCondition,
                    FORMATE_DATE_DISPLAY = @FORMATE_DATE_DISPLAY,
                    CULTUREINFO_DISPLAY = @CULTUREINFO_DISPLAY,
                    Fixed_Digits = @Fixed_Digits,
                    locationElseOutID = @LocationElseOutID,
                    LocIDsNotOut = @LocIDsNotOut,
                    ZoneIDsNotOut = @ZoneIDsNotOut,
                    SkuTagTypeNotOutWarning = @SkuTagTypeNotOutWarning,
                    ZoneIDsHold = @ZoneIDsHold,
                    IsCheckSkuSetting = @IsCheckSkuSetting,
                    IsAllowSkuSettingNotMatch = @IsAllowSkuSettingNotMatch,
                    IsWarningSkuSettingNotMatch = @IsWarningSkuSettingNotMatch,
                    IsCheckOverBookOut = @IsCheckOverBookOut,
                    BookingSKU_subDocTypeID = @BookingSKU_subDocTypeID,
                    BookingSKU_subDocTypeID_MTO = @BookingSKU_subDocTypeID_MTO,
                    BookingSKU_subDocTypeID_ALL = @BookingSKU_subDocTypeID_ALL,
                    VatPercent = @VatPercent,
                    VatIO = @VatIO,
                    Fixed_Digits_Stock = @Fixed_Digits_Stock,
                    SkuAvaliStockCase = @SkuAvaliStockCase,
                    DocFromTagTypeNotSale = @DocFromTagTypeNotSale,
                    FlowTypeID = @FlowTypeID,
                    SSE_Time1 = @SSE_Time1,
                    Trans_Detail_sel_DocTypeID = @Trans_Detail_sel_DocTypeID,
                    SubDocTypeID_CheckIn = @SubDocTypeID_CheckIn,
                    DocTypeID_LTF = @DocTypeID_LTF,
                    DocStatusID_Pass = @DocStatusID_Pass,
                    subDocTypeID_SKUEditPDA = @SubDocTypeID_SKUEditPDA,
                    subDocTypeID_MTOCancel = @SubDocTypeID_MTOCancel,
                    IsAllowDispDSP = @IsAllowDispDSP,
                    menuIDAdmin = @MenuIDAdmin,
                    fixedDigitCurrency = @FixedDigitCurrency,
                    outBoundFromType = @OutBoundFromType,
                    ipPort = @IpPort,
                    verConfig = @VerConfig,
                    tagConfig = @TagConfig,
                    printerSeries = @PrinterSeries,
                    docStatusDoing = @DocStatusDoing,
                    docStatusWaitApprove = @DocStatusWaitApprove,
                    docStatusWaitJob = @DocStatusWaitJob,
                    docStatusMove = @DocStatusMove,
                    docStatusWaitClosePallet = @DocStatusWaitClosePallet,
                    docStatusResumeWork = @DocStatusResumeWork,
                    subDocTypePicking = @SubDocTypePicking,
                    subDocTypeRefill = @SubDocTypeRefill,
                    subDocTypeKeeping = @SubDocTypeKeeping,
                    subDocTypeTransfer = @SubDocTypeTransfer,
                    subDocTypeTransferPickFullPallet = @SubDocTypeTransferPickFullPallet,
                    subDocTypeTransferLocationPicking = @SubDocTypeTransferLocationPicking,
                    subDocTypeTransferToLocationLoad = @SubDocTypeTransferToLocationLoad,
                    subDocTypeTransferToKeeping = @SubDocTypeTransferToKeeping,
                    subDocTypeTransferToLocationCheck = @SubDocTypeTransferToLocationCheck,
                    subDocTypeTransferToKeepingManual = @SubDocTypeTransferToKeepingManual,
                    checkInListBindButtonSubDocTypeInboundFromPurchase = @CheckInListBindButtonSubDocTypeInboundFromPurchase,
                    checkInListBindButtonSubDocTypeInboundFromTransfer = @CheckInListBindButtonSubDocTypeInboundFromTransfer,
                    checkInListBindButtonSubDocTypeInboundFromReturn = @CheckInListBindButtonSubDocTypeInboundFromReturn,
                    docTypePicking = @DocTypePicking,
                    docTypeCheckerOut = @DocTypeCheckerOut,
                    checkInCreateCallWebserviceIsLot = @CheckInCreateCallWebserviceIsLot,
                    locationTypeAsrsLower = @LocationTypeAsrsLower,
                    locationTypeAsrsUpper = @LocationTypeAsrsUpper,
                    pickingInfoPrintTagKeepIsTag = @PickingInfoPrintTagKeepIsTag,
                    confirmLocationCallWebserviceLocationOut = @ConfirmLocationCallWebserviceLocationOut,
                    confirmLocationCallWebserviceLocationIn = @ConfirmLocationCallWebserviceLocationIn,
                    checkOutListCallWebserviceList = @CheckOutListCallWebserviceList,
                    checkOutInfoCallWebserviceInfo = @CheckOutInfoCallWebserviceInfo,
                    salesOrderInfoConCallWebserviceCon = @SalesOrderInfoConCallWebserviceCon,
                    checkInCreatedCallWebserviceImageIn = @CheckInCreatedCallWebserviceImageIn,
                    salesOrderInfoConCallWebserviceImageOut = @SalesOrderInfoConCallWebserviceImageOut,
                    confirmPalletCallWebservicePickTag = @ConfirmPalletCallWebservicePickTag,
                    confirmPalletCallWebserviceIsReturnLocation = @ConfirmPalletCallWebserviceIsReturnLocation,
                    checkInCallWebserviceIsChkExistTag = @CheckInCallWebserviceIsChkExistTag,
                    subDocTypeTransferToDeliveryManual = @SubDocTypeTransferToDeliveryManual,
                    subDocTypeTransferManual = @SubDocTypeTransferManual,
                    subDocTypeTransferPack = @SubDocTypeTransferPack,
                    subDocTypeTransferToManufacture = @SubDocTypeTransferToManufacture,
                    checkInListBindButtonSubDocTypeInboundAfterRetort = @CheckInListBindButtonSubDocTypeInboundAfterRetort,
                    checkInListBindButtonSubDocTypeInboundInvoiceSupplier = @CheckInListBindButtonSubDocTypeInboundInvoiceSupplier,
                    checkInListBindButtonSubDocTypeInboundFromReceiveFill = @CheckInListBindButtonSubDocTypeInboundFromReceiveFill,
                    checkInListBindButtonSubDocTypeInboundReceivePack = @CheckInListBindButtonSubDocTypeInboundReceivePack,
                    subDocTypeIdTransferToLocationTransport = @SubDocTypeIdTransferToLocationTransport,
                    moduleID = @ModuleID,
                    IsCallHook = @IsCallHook,
                    API_Inerface_URL1 = @API_Inerface_URL1,
                    defaultMenuID = @DefaultMenuID,
                    defaultSubDoc = @DefaultSubDoc,
                    defaultPage = @DefaultPage,
                    displayStockType = @DisplayStockType,
                    menuNotiNotInStatus = @MenuNotiNotInStatus,
                    physicalImagePath = @PhysicalImagePath,
                    serverImagePath = @ServerImagePath,
                    AllowedFileTypes = @AllowedFileTypes
                WHERE MAS_WMS_ConfigID = @MAS_WMS_ConfigID";

            var rowsAffected = await _connectionFactory.ExecuteAsync(sql, model);
            return rowsAffected > 0;
        }

        /// <summary>
        /// ลบข้อมูลการตั้งค่า (Soft Delete - ตั้งค่า IsDeleted = true)
        /// </summary>
        /// <param name="id">รหัสการตั้งค่าที่ต้องการลบ</param>
        /// <returns>true ถ้าลบสำเร็จ, false ถ้าไม่สำเร็จ</returns>
        public async Task<bool> DeleteAsync(int id)
        {
            const string sql = @"
                UPDATE MAS_WMS_Config 
                SET IsDeleted = 1, 
                    UpdateDate = @UpdateDate
                WHERE MAS_WMS_ConfigID = @Id";

            var rowsAffected = await _connectionFactory.ExecuteAsync(sql, new { Id = id, UpdateDate = DateTime.Now });
            return rowsAffected > 0;
        }
    }
}
