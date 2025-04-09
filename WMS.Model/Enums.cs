using System;
using System.ComponentModel.DataAnnotations;

namespace WMS.Model
{
    public enum ItemSourceTypeEnum
    {
        [Display(Name = "外购")]
        Buy = 1,

        [Display(Name = "自制")]
        Make = 3,
    }
    public enum EffectiveEnum
    {
        [Display(Name = "_Enum._EffectiveEnum._Effective")]
        Effective = 1,
        [Display(Name = "_Enum._EffectiveEnum._Ineffective")]
        Ineffective = 0
    }
    /// <summary>
    /// 存储地点发货属性。注意：发货属性在ERP中增加时，在此处也需要增加。响应的接口也需要增加。（否则新值无法正确同步）
    /// </summary>
    public enum WhShipTypeEnum
    {
        [Display(Name = "_Enum._WhShipTypeEnum._ToCustomer")]
        ToCustomer = 1,
        [Display(Name = "_Enum._WhShipTypeEnum._ToSaleCompany")]
        ToSaleCompany = 6,
        [Display(Name = "_Enum._WhShipTypeEnum._WaitToShip")]
        WaitToShip = 8,
        [Display(Name = "_Enum._WhShipTypeEnum._SpotGoods")]
        SpotGoods = 9
    }
    public enum WhAreaEnum
    {
        [Display(Name = "_Enum._WhAreaEnum._Normal")]
        Normal,
        [Display(Name = "_Enum._WhAreaEnum._WaitForInspect")]
        WaitForInspect,
        [Display(Name = "_Enum._WhAreaEnum._WaitForReceive")]
        WaitForReceive,
        [Display(Name = "_Enum._WhAreaEnum._WaitForDeliver")]
        WaitForDeliver,
        [Display(Name = "_Enum._WhAreaEnum._UnQualified")]
        UnQualified,
        [Display(Name = "_Enum._WhAreaEnum._Rejected")]
        Rejected,
        [Display(Name = "_Enum._WhAreaEnum._Reinspect")]
        Reinspect,
        [Display(Name = "_Enum._WhAreaEnum._LineEdge")]
        LineEdge,
        [Display(Name = "_Enum._WhAreaEnum._Inspected")]
        Inspected
    }
    public enum WhLocationEnum
    {
        [Display(Name = "_Enum._WhLocationEnum._Normal")]
        Normal,
        [Display(Name = "_Enum._WhLocationEnum._WaitForInspect")]
        WaitForInspect,
        [Display(Name = "_Enum._WhLocationEnum._WaitForReceive")]
        WaitForReceive,
        [Display(Name = "_Enum._WhLocationEnum._WaitForDeliver")]
        WaitForDeliver,
        [Display(Name = "_Enum._WhLocationEnum._UnQualified")]
        UnQualified,
        [Display(Name = "_Enum._WhLocationEnum._Rejected")]
        Rejected,
        [Display(Name = "_Enum._WhLocationEnum._Reinspect")]
        Reinspect,
        [Display(Name = "_Enum._WhLocationEnum._LineEdge")]
        LineEdge,
        [Display(Name = "_Enum._WhLocationEnum._Inspected")]
        Inspected
    }
    public enum ItemFormAttributeEnum
    {
        [Display(Name = "_Enum._ItemFormAttributeEnum._MakePart")]
        MakePart = 10,
        [Display(Name = "_Enum._ItemFormAttributeEnum._PurchasePart")]
        PurchasePart = 9,
        [Display(Name = "_Enum._ItemFormAttributeEnum._SubcontractPart")]
        SubcontractPart = 4
    }
    public enum FrozenStatusEnum
    {
        [Display(Name = "_Enum._FrozenStatusEnum._Normal")]
        Normal = 0,
        [Display(Name = "_Enum._FrozenStatusEnum._Freezed")]
        Freezed = 1
    }
    public enum DocTypeEnum
    {
        [Display(Name = "_Enum._DocTypeEnum._ShipPlan")]
        ShipPlan,
        [Display(Name = "_Enum._DocTypeEnum._Ship")]
        Ship,
        [Display(Name = "_Enum._DocTypeEnum._RMA")]
        RMA,
        [Display(Name = "_Enum._DocTypeEnum._ReturnReceivement")]
        ReturnReceivement,
        [Display(Name = "_Enum._DocTypeEnum._Batch")]
        Batch,
        [Display(Name = "_Enum._DocTypeEnum._PurchaseDelivery")]
        PurchaseDelivery,
        [Display(Name = "_Enum._DocTypeEnum._PurchaseReceivement")]
        PurchaseReceivement,
        [Display(Name = "_Enum._DocTypeEnum._PurchaseReturn")]
        PurchaseReturn,
        [Display(Name = "_Enum._DocTypeEnum._OutsourcingIssue")]
        OutsourcingIssue,
        [Display(Name = "_Enum._DocTypeEnum._OutsourcingReturn")]
        OutsourcingReturn,
        [Display(Name = "_Enum._DocTypeEnum._ProductionPreIssue")]
        ProductionPreIssue,
        [Display(Name = "_Enum._DocTypeEnum._ProductionIssue")]
        ProductionIssue,
        [Display(Name = "_Enum._DocTypeEnum._ProductionReturnIssue")]
        ProductionReturnIssue,
        [Display(Name = "_Enum._DocTypeEnum._ProductionRcvRpt")]
        ProductionRcvRpt,
        [Display(Name = "_Enum._DocTypeEnum._InventoryOtherShip")]
        InventoryOtherShip,
        [Display(Name = "_Enum._DocTypeEnum._InventoryOtherReceivement")]
        InventoryOtherReceivement,
        [Display(Name = "_Enum._DocTypeEnum._InventoryTransferOutDirect")]
        InventoryTransferOutDirect,
        [Display(Name = "_Enum._DocTypeEnum._InventoryTransferOutManual")]
        InventoryTransferOutManual,
        [Display(Name = "_Enum._DocTypeEnum._InventoryTransferIn")]
        InventoryTransferIn,
        [Display(Name = "_Enum._DocTypeEnum._InventoryPalletVirtual")]
        InventoryPalletVirtual,
        [Display(Name = "_Enum._DocTypeEnum._InventoryFreeze")]
        InventoryFreeze,
        [Display(Name = "_Enum._DocTypeEnum._InventoryUnfreeze")]
        InventoryUnfreeze,
        [Display(Name = "_Enum._DocTypeEnum._InventoryStockTaking")]
        InventoryStockTaking,
        [Display(Name = "_Enum._DocTypeEnum._InventoryMoveLocation")]
        InventoryMoveLocation,
        [Display(Name = "_Enum._DocTypeEnum._InventoryLendTrans")]
        InventoryLendTrans,
        [Display(Name = "_Enum._DocTypeEnum._InventoryLendBackTrans")]
        InventoryLendBackTrans,
        [Display(Name = "_Enum._DocTypeEnum._InventoryTransfer")]
        InventoryTransfer,
        [Display(Name = "_Enum._DocTypeEnum._InventorySplit")]
        InventorySplit,
        [Display(Name = "_Enum._DocTypeEnum._InventoryAdjustDirect")]
        InventoryAdjustDirect
    }
    public enum SegmentTypeEnum
    {
        [Display(Name = "_Enum._SegmentTypeEnum._Constant")]
        Constant,
        [Display(Name = "_Enum._SegmentTypeEnum._OrganizationCode")]
        OrganizationCode,
        [Display(Name = "_Enum._SegmentTypeEnum._CurrentDate")]
        CurrentDate,
        [Display(Name = "_Enum._SegmentTypeEnum._Serial")]
        Serial
    }
    public enum DateFormatEnum
    {
        [Display(Name = "_Enum._DateFormatEnum._YYMMDD")]
        YYMMDD,
        [Display(Name = "_Enum._DateFormatEnum._YYMM")]
        YYMM,
        [Display(Name = "_Enum._DateFormatEnum._YYYYMMDD")]
        YYYYMMDD,
        [Display(Name = "_Enum._DateFormatEnum._YYYYMM")]
        YYYYMM
    }
    public class RefDicNameAttribute : Attribute
    {
        public string Name { get; set; }
    }
}