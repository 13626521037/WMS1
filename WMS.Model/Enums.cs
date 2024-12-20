using System;
using System.ComponentModel.DataAnnotations;

namespace WMS.Model
{
    public enum EffectiveEnum
    {
        [Display(Name = "_Enum._EffectiveEnum._Effective")]
        Effective = 1,
        [Display(Name = "_Enum._EffectiveEnum._Ineffective")]
        Ineffective = 0
    }
    public enum WhShipTypeEnum
    {
        [Display(Name = "_Enum._WhShipTypeEnum._ToCustomer")]
        ToCustomer,
        [Display(Name = "_Enum._WhShipTypeEnum._ToSaleCompany")]
        ToSaleCompany,
        [Display(Name = "_Enum._WhShipTypeEnum._WaitToShip")]
        WaitToShip,
        [Display(Name = "_Enum._WhShipTypeEnum._SpotGoods")]
        SpotGoods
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
        MakePart,
        [Display(Name = "_Enum._ItemFormAttributeEnum._PurchasePart")]
        PurchasePart,
        [Display(Name = "_Enum._ItemFormAttributeEnum._SubcontractPart")]
        SubcontractPart
    }
    public enum FrozenStatusEnum
    {
        [Display(Name = "_Enum._FrozenStatusEnum._Normal")]
        Normal,
        [Display(Name = "_Enum._FrozenStatusEnum._Freezed")]
        Freezed
    }

    public class RefDicNameAttribute : Attribute
    {
        public string Name { get; set; }
    }
}