namespace WMS.Model.DTOs.Config
{
    /// <summary>
    /// โมเดลสำหรับเก็บข้อมูลการตั้งค่าระบบ WMS จากตาราง MAS_WMS_Config
    /// ใช้สำหรับจัดเก็บการตั้งค่าต่างๆ ของระบบคลังสินค้า
    /// </summary>
    public class WmsConfigModel
    {
        /// <summary>
        /// รหัสการตั้งค่า WMS (Primary Key)
        /// </summary>
        public int MAS_WMS_ConfigID { get; set; }

        /// <summary>
        /// รหัสประเภทเอกสาร
        /// </summary>
        public int? DocTypeID { get; set; }

        /// <summary>
        /// รหัสประเภทเอกสารย่อย
        /// </summary>
        public int? SubDocTypeID { get; set; }

        /// <summary>
        /// การจัดการเศษสินค้า
        /// </summary>
        public int? MgmtRemnants { get; set; }

        /// <summary>
        /// ตรวจสอบความตรงกันของปริมาตร
        /// </summary>
        public bool IsVolumeMatch { get; set; }

        /// <summary>
        /// ตรวจสอบความตรงกันของความกว้าง
        /// </summary>
        public bool IsWideMatch { get; set; }

        /// <summary>
        /// ตรวจสอบความตรงกันของความยาว
        /// </summary>
        public bool IsLongMatch { get; set; }

        /// <summary>
        /// ตรวจสอบความตรงกันของความสูง
        /// </summary>
        public bool IsHeightMatch { get; set; }

        /// <summary>
        /// ตรวจสอบความตรงกันของน้ำหนัก
        /// </summary>
        public bool IsWeightMatch { get; set; }

        /// <summary>
        /// การเรียงลำดับตามตำแหน่ง
        /// </summary>
        public string? OrderByLOC { get; set; }

        /// <summary>
        /// คลังสินค้าที่ไม่เก็บ
        /// </summary>
        public string? WarehouseNotKeep { get; set; }

        /// <summary>
        /// โซนที่ไม่เก็บ
        /// </summary>
        public string? ZoneNotKeep { get; set; }

        /// <summary>
        /// ประเภทตำแหน่งที่ไม่เก็บ
        /// </summary>
        public string? LocTypeNotKeep { get; set; }

        /// <summary>
        /// ตำแหน่งที่ไม่เก็บ
        /// </summary>
        public string? LocationNotKeep { get; set; }

        /// <summary>
        /// พื้นที่ตำแหน่งที่ไม่เก็บ
        /// </summary>
        public string? LocAreaNotKeep { get; set; }

        /// <summary>
        /// ส่วนตำแหน่งที่ไม่เก็บ
        /// </summary>
        public string? LocSectionNotKeep { get; set; }

        /// <summary>
        /// ทางเดินตำแหน่งที่ไม่เก็บ
        /// </summary>
        public string? LocAisleNotKeep { get; set; }

        /// <summary>
        /// คอลัมน์ตำแหน่งที่ไม่เก็บ
        /// </summary>
        public string? LocColumnNotKeep { get; set; }

        /// <summary>
        /// ระดับตำแหน่งที่ไม่เก็บ
        /// </summary>
        public string? LocLevelNotKeep { get; set; }

        /// <summary>
        /// ส่วนแบ่งตำแหน่งที่ไม่เก็บ
        /// </summary>
        public string? LocSegmentNotKeep { get; set; }

        /// <summary>
        /// สถานะเปิดใช้งาน
        /// </summary>
        public bool IsEnabled { get; set; }

        /// <summary>
        /// สถานะถูกลบ (Soft Delete)
        /// </summary>
        public bool IsDeleted { get; set; }

        /// <summary>
        /// วันที่สร้างข้อมูล
        /// </summary>
        public DateTime CreateDate { get; set; }

        /// <summary>
        /// รหัสผู้สร้างข้อมูล
        /// </summary>
        public int CreatedBy { get; set; }

        /// <summary>
        /// IP Address ของผู้สร้างข้อมูล
        /// </summary>
        public string CreateByIP { get; set; } = string.Empty;

        /// <summary>
        /// วันที่แก้ไขข้อมูลล่าสุด
        /// </summary>
        public DateTime UpdateDate { get; set; }

        /// <summary>
        /// รหัสผู้แก้ไขข้อมูลล่าสุด
        /// </summary>
        public int UpdateBy { get; set; }

        /// <summary>
        /// IP Address ของผู้แก้ไขข้อมูลล่าสุด
        /// </summary>
        public string UpdateByIP { get; set; } = string.Empty;

        /// <summary>
        /// แสดงสต็อกในตู้คอนเทนเนอร์
        /// </summary>
        public bool IsDisplayStockInCon { get; set; }

        /// <summary>
        /// สถานะเริ่มต้นการนับสต็อก
        /// </summary>
        public int DefaultCycleCountStatus { get; set; }

        /// <summary>
        /// รวมสินค้าจากเอกสารต้นทาง
        /// </summary>
        public bool IsIncludingProductDocFrom { get; set; }

        /// <summary>
        /// ตรวจสอบจำนวนสูงสุดในคอนเทนเนอร์
        /// </summary>
        public bool IsCheckMaxCon { get; set; }

        /// <summary>
        /// ตรวจสอบปริมาตร
        /// </summary>
        public bool IsCheckVolume { get; set; }

        /// <summary>
        /// ประเภทแท็ก SKU ที่ไม่อนุญาตให้นำออก
        /// </summary>
        public string SkuTagTypeNotOut { get; set; } = string.Empty;

        /// <summary>
        /// เงื่อนไขการหยิบสินค้า (Picking)
        /// </summary>
        public int PickingCondition { get; set; }

        /// <summary>
        /// รูปแบบการแสดงวันที่
        /// </summary>
        public string FORMATE_DATE_DISPLAY { get; set; } = string.Empty;

        /// <summary>
        /// การตั้งค่าวัฒนธรรม (Culture) สำหรับแสดงผล
        /// </summary>
        public string CULTUREINFO_DISPLAY { get; set; } = string.Empty;

        /// <summary>
        /// จำนวนทศนิยมคงที่
        /// </summary>
        public int Fixed_Digits { get; set; }

        /// <summary>
        /// รหัสตำแหน่งสำรองสำหรับนำออก
        /// </summary>
        public int LocationElseOutID { get; set; }

        /// <summary>
        /// รหัสตำแหน่งที่ไม่อนุญาตให้นำออก
        /// </summary>
        public string LocIDsNotOut { get; set; } = string.Empty;

        /// <summary>
        /// รหัสโซนที่ไม่อนุญาตให้นำออก
        /// </summary>
        public string ZoneIDsNotOut { get; set; } = string.Empty;

        /// <summary>
        /// ประเภทแท็ก SKU ที่เตือนเมื่อนำออก
        /// </summary>
        public string SkuTagTypeNotOutWarning { get; set; } = string.Empty;

        /// <summary>
        /// รหัสโซนที่ระงับการใช้งาน
        /// </summary>
        public string ZoneIDsHold { get; set; } = string.Empty;

        /// <summary>
        /// ตรวจสอบการตั้งค่า SKU
        /// </summary>
        public bool IsCheckSkuSetting { get; set; }

        /// <summary>
        /// อนุญาตให้ SKU ไม่ตรงกับการตั้งค่า
        /// </summary>
        public bool IsAllowSkuSettingNotMatch { get; set; }

        /// <summary>
        /// เตือนเมื่อ SKU ไม่ตรงกับการตั้งค่า
        /// </summary>
        public bool IsWarningSkuSettingNotMatch { get; set; }

        /// <summary>
        /// ตรวจสอบการจองสินค้าเกินจำนวน
        /// </summary>
        public bool IsCheckOverBookOut { get; set; }

        /// <summary>
        /// รหัสประเภทเอกสารย่อยสำหรับจอง SKU
        /// </summary>
        public string BookingSKU_subDocTypeID { get; set; } = string.Empty;

        /// <summary>
        /// รหัสประเภทเอกสารย่อยสำหรับจอง SKU (MTO - Make to Order)
        /// </summary>
        public string BookingSKU_subDocTypeID_MTO { get; set; } = string.Empty;

        /// <summary>
        /// รหัสประเภทเอกสารย่อยสำหรับจอง SKU (ทั้งหมด)
        /// </summary>
        public string BookingSKU_subDocTypeID_ALL { get; set; } = string.Empty;

        /// <summary>
        /// เปอร์เซ็นต์ VAT
        /// </summary>
        public decimal VatPercent { get; set; }

        /// <summary>
        /// การคำนวณ VAT (รวม/แยก)
        /// </summary>
        public int VatIO { get; set; }

        /// <summary>
        /// จำนวนทศนิยมคงที่สำหรับสต็อก
        /// </summary>
        public int Fixed_Digits_Stock { get; set; }

        /// <summary>
        /// กรณีคำนวณสต็อกพร้อมใช้
        /// </summary>
        public int SkuAvaliStockCase { get; set; }

        /// <summary>
        /// ประเภทแท็กเอกสารต้นทางที่ไม่อนุญาตให้ขาย
        /// </summary>
        public string? DocFromTagTypeNotSale { get; set; }

        /// <summary>
        /// รหัสประเภทกระบวนการ (Flow)
        /// </summary>
        public int FlowTypeID { get; set; }

        /// <summary>
        /// เวลาสำหรับ Server-Sent Events
        /// </summary>
        public int SSE_Time1 { get; set; }

        /// <summary>
        /// รหัสประเภทเอกสารสำหรับเลือกรายละเอียดการโอน
        /// </summary>
        public string Trans_Detail_sel_DocTypeID { get; set; } = string.Empty;

        /// <summary>
        /// รหัสประเภทเอกสารย่อยสำหรับ Check In
        /// </summary>
        public int SubDocTypeID_CheckIn { get; set; }

        /// <summary>
        /// รหัสประเภทเอกสารสำหรับ LTF (Less Than Full)
        /// </summary>
        public int DocTypeID_LTF { get; set; }

        /// <summary>
        /// รหัสสถานะเอกสารที่ผ่าน
        /// </summary>
        public int DocStatusID_Pass { get; set; }

        /// <summary>
        /// รหัสประเภทเอกสารย่อยสำหรับแก้ไข SKU ผ่าน PDA
        /// </summary>
        public int SubDocTypeID_SKUEditPDA { get; set; }

        /// <summary>
        /// รหัสประเภทเอกสารย่อยสำหรับยกเลิก MTO
        /// </summary>
        public int SubDocTypeID_MTOCancel { get; set; }

        /// <summary>
        /// อนุญาตให้แสดง DSP (Distribution)
        /// </summary>
        public bool IsAllowDispDSP { get; set; }

        /// <summary>
        /// รหัสเมนูสำหรับผู้ดูแลระบบ
        /// </summary>
        public string MenuIDAdmin { get; set; } = string.Empty;

        /// <summary>
        /// จำนวนทศนิยมคงที่สำหรับสกุลเงิน
        /// </summary>
        public int FixedDigitCurrency { get; set; }

        /// <summary>
        /// ประเภทการนำออก (Outbound)
        /// </summary>
        public int OutBoundFromType { get; set; }

        /// <summary>
        /// IP และ Port สำหรับการเชื่อมต่อ
        /// </summary>
        public string? IpPort { get; set; }

        /// <summary>
        /// เวอร์ชันการตั้งค่า
        /// </summary>
        public string? VerConfig { get; set; }

        /// <summary>
        /// การตั้งค่าแท็ก
        /// </summary>
        public string? TagConfig { get; set; }

        /// <summary>
        /// ซีรีส์เครื่องพิมพ์
        /// </summary>
        public string? PrinterSeries { get; set; }

        /// <summary>
        /// รหัสสถานะเอกสารที่กำลังดำเนินการ
        /// </summary>
        public int? DocStatusDoing { get; set; }

        /// <summary>
        /// รหัสสถานะเอกสารรออนุมัติ
        /// </summary>
        public int? DocStatusWaitApprove { get; set; }

        /// <summary>
        /// รหัสสถานะเอกสารรองาน
        /// </summary>
        public int? DocStatusWaitJob { get; set; }

        /// <summary>
        /// รหัสสถานะเอกสารย้าย
        /// </summary>
        public int? DocStatusMove { get; set; }

        /// <summary>
        /// รหัสสถานะเอกสารรอปิดพาเลท
        /// </summary>
        public int? DocStatusWaitClosePallet { get; set; }

        /// <summary>
        /// รหัสสถานะเอกสารกลับมาทำงานต่อ
        /// </summary>
        public int? DocStatusResumeWork { get; set; }

        /// <summary>
        /// รหัสประเภทเอกสารย่อยสำหรับหยิบสินค้า (Picking)
        /// </summary>
        public int? SubDocTypePicking { get; set; }

        /// <summary>
        /// รหัสประเภทเอกสารย่อยสำหรับเติมสินค้า (Refill)
        /// </summary>
        public int? SubDocTypeRefill { get; set; }

        /// <summary>
        /// รหัสประเภทเอกสารย่อยสำหรับเก็บสินค้า (Keeping)
        /// </summary>
        public int? SubDocTypeKeeping { get; set; }

        /// <summary>
        /// รหัสประเภทเอกสารย่อยสำหรับโอนสินค้า (Transfer)
        /// </summary>
        public int? SubDocTypeTransfer { get; set; }

        /// <summary>
        /// รหัสประเภทเอกสารย่อยสำหรับโอนแบบหยิบพาเลทเต็ม
        /// </summary>
        public int? SubDocTypeTransferPickFullPallet { get; set; }

        /// <summary>
        /// รหัสประเภทเอกสารย่อยสำหรับโอนตำแหน่งหยิบสินค้า
        /// </summary>
        public int? SubDocTypeTransferLocationPicking { get; set; }

        /// <summary>
        /// รหัสประเภทเอกสารย่อยสำหรับโอนไปตำแหน่งโหลด
        /// </summary>
        public int? SubDocTypeTransferToLocationLoad { get; set; }

        /// <summary>
        /// รหัสประเภทเอกสารย่อยสำหรับโอนไปเก็บ
        /// </summary>
        public int? SubDocTypeTransferToKeeping { get; set; }

        /// <summary>
        /// รหัสประเภทเอกสารย่อยสำหรับโอนไปตำแหน่งตรวจสอบ
        /// </summary>
        public int? SubDocTypeTransferToLocationCheck { get; set; }

        /// <summary>
        /// รหัสประเภทเอกสารย่อยสำหรับโอนไปเก็บแบบ Manual
        /// </summary>
        public int? SubDocTypeTransferToKeepingManual { get; set; }

        /// <summary>
        /// รหัสประเภทเอกสารย่อยสำหรับปุ่ม Check In จากการสั่งซื้อ
        /// </summary>
        public int? CheckInListBindButtonSubDocTypeInboundFromPurchase { get; set; }

        /// <summary>
        /// รหัสประเภทเอกสารย่อยสำหรับปุ่ม Check In จากการโอน
        /// </summary>
        public int? CheckInListBindButtonSubDocTypeInboundFromTransfer { get; set; }

        /// <summary>
        /// รหัสประเภทเอกสารย่อยสำหรับปุ่ม Check In จากการคืนสินค้า
        /// </summary>
        public int? CheckInListBindButtonSubDocTypeInboundFromReturn { get; set; }

        /// <summary>
        /// รหัสประเภทเอกสารสำหรับหยิบสินค้า
        /// </summary>
        public int? DocTypePicking { get; set; }

        /// <summary>
        /// รหัสประเภทเอกสารสำหรับผู้ตรวจสอบการนำออก
        /// </summary>
        public int? DocTypeCheckerOut { get; set; }

        /// <summary>
        /// เรียก Webservice เมื่อสร้าง Check In (ตาม Lot)
        /// </summary>
        public int? CheckInCreateCallWebserviceIsLot { get; set; }

        /// <summary>
        /// รหัสประเภทตำแหน่ง ASRS ชั้นล่าง
        /// </summary>
        public int? LocationTypeAsrsLower { get; set; }

        /// <summary>
        /// รหัสประเภทตำแหน่ง ASRS ชั้นบน
        /// </summary>
        public int? LocationTypeAsrsUpper { get; set; }

        /// <summary>
        /// พิมพ์แท็กเก็บเป็นแท็ก
        /// </summary>
        public int? PickingInfoPrintTagKeepIsTag { get; set; }

        /// <summary>
        /// เรียก Webservice เมื่อยืนยันตำแหน่ง (นำออก)
        /// </summary>
        public int? ConfirmLocationCallWebserviceLocationOut { get; set; }

        /// <summary>
        /// เรียก Webservice เมื่อยืนยันตำแหน่ง (นำเข้า)
        /// </summary>
        public int? ConfirmLocationCallWebserviceLocationIn { get; set; }

        /// <summary>
        /// เรียก Webservice ในรายการ Check Out
        /// </summary>
        public int? CheckOutListCallWebserviceList { get; set; }

        /// <summary>
        /// เรียก Webservice ในข้อมูล Check Out
        /// </summary>
        public int? CheckOutInfoCallWebserviceInfo { get; set; }

        /// <summary>
        /// เรียก Webservice ในข้อมูล Sales Order Container
        /// </summary>
        public int? SalesOrderInfoConCallWebserviceCon { get; set; }

        /// <summary>
        /// เรียก Webservice เมื่อสร้าง Check In (รูปภาพนำเข้า)
        /// </summary>
        public int? CheckInCreatedCallWebserviceImageIn { get; set; }

        /// <summary>
        /// เรียก Webservice ในข้อมูล Sales Order (รูปภาพนำออก)
        /// </summary>
        public int? SalesOrderInfoConCallWebserviceImageOut { get; set; }

        /// <summary>
        /// เรียก Webservice เมื่อยืนยันพาเลท (แท็กหยิบ)
        /// </summary>
        public int? ConfirmPalletCallWebservicePickTag { get; set; }

        /// <summary>
        /// เรียก Webservice เมื่อยืนยันพาเลท (คืนตำแหน่ง)
        /// </summary>
        public int? ConfirmPalletCallWebserviceIsReturnLocation { get; set; }

        /// <summary>
        /// เรียก Webservice เมื่อ Check In (ตรวจสอบแท็กซ้ำ)
        /// </summary>
        public int? CheckInCallWebserviceIsChkExistTag { get; set; }

        /// <summary>
        /// รหัสประเภทเอกสารย่อยสำหรับโอนไปส่งแบบ Manual
        /// </summary>
        public int? SubDocTypeTransferToDeliveryManual { get; set; }

        /// <summary>
        /// รหัสประเภทเอกสารย่อยสำหรับโอนแบบ Manual
        /// </summary>
        public int? SubDocTypeTransferManual { get; set; }

        /// <summary>
        /// รหัสประเภทเอกสารย่อยสำหรับโอนแพ็ค
        /// </summary>
        public int? SubDocTypeTransferPack { get; set; }

        /// <summary>
        /// รหัสประเภทเอกสารย่อยสำหรับโอนไปผลิต
        /// </summary>
        public int? SubDocTypeTransferToManufacture { get; set; }

        /// <summary>
        /// รหัสประเภทเอกสารย่อยสำหรับปุ่ม Check In หลัง Retort
        /// </summary>
        public int? CheckInListBindButtonSubDocTypeInboundAfterRetort { get; set; }

        /// <summary>
        /// รหัสประเภทเอกสารย่อยสำหรับปุ่ม Check In จากใบแจ้งหนี้ซัพพลายเออร์
        /// </summary>
        public int? CheckInListBindButtonSubDocTypeInboundInvoiceSupplier { get; set; }

        /// <summary>
        /// รหัสประเภทเอกสารย่อยสำหรับปุ่ม Check In จากรับเติม
        /// </summary>
        public int? CheckInListBindButtonSubDocTypeInboundFromReceiveFill { get; set; }

        /// <summary>
        /// รหัสประเภทเอกสารย่อยสำหรับปุ่ม Check In รับแพ็ค
        /// </summary>
        public int? CheckInListBindButtonSubDocTypeInboundReceivePack { get; set; }

        /// <summary>
        /// รหัสประเภทเอกสารย่อยสำหรับโอนไปตำแหน่งขนส่ง
        /// </summary>
        public int? SubDocTypeIdTransferToLocationTransport { get; set; }

        /// <summary>
        /// รหัสโมดูล
        /// </summary>
        public int? ModuleID { get; set; }

        /// <summary>
        /// เรียก Hook API
        /// </summary>
        public bool IsCallHook { get; set; }

        /// <summary>
        /// URL สำหรับ API Interface
        /// </summary>
        public string? API_Inerface_URL1 { get; set; }

        /// <summary>
        /// รหัสเมนูเริ่มต้น
        /// </summary>
        public int DefaultMenuID { get; set; }

        /// <summary>
        /// รหัสเอกสารย่อยเริ่มต้น
        /// </summary>
        public int DefaultSubDoc { get; set; }

        /// <summary>
        /// หน้าเริ่มต้น
        /// </summary>
        public string? DefaultPage { get; set; }

        /// <summary>
        /// ประเภทการแสดงสต็อก
        /// </summary>
        public int DisplayStockType { get; set; }

        /// <summary>
        /// เมนูที่ไม่แสดงการแจ้งเตือนตามสถานะ
        /// </summary>
        public string? MenuNotiNotInStatus { get; set; }

        /// <summary>
        /// พาธจริงของรูปภาพในเครื่อง
        /// </summary>
        public string? PhysicalImagePath { get; set; }

        /// <summary>
        /// พาธของรูปภาพบนเซิร์ฟเวอร์
        /// </summary>
        public string? ServerImagePath { get; set; }

        /// <summary>
        /// ประเภทไฟล์ที่อนุญาตให้อัปโหลด
        /// </summary>
        public string AllowedFileTypes { get; set; } = string.Empty;
    }
}
