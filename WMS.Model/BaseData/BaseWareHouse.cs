using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using WalkingTec.Mvvm.Core;
using System.Text.Json.Serialization;
using WMS.Model;
using WMS.Model._Admin;
using WMS.Model.BaseData;
using WMS.Model.PurchaseManagement;
using WMS.Model.InventoryManagement;

namespace WMS.Model.BaseData
{
    /// <summary>
    /// 存储地点
    /// </summary>
	[Table("BaseWareHouse")]

    [Display(Name = "_Model.BaseWareHouse")]
    public class BaseWareHouse : BaseExternal
    {
        //[Display(Name = "_Model._BaseWareHouse._Code")]
        //[StringLength(50, ErrorMessage = "Validate.{0}stringmax{1}")]
        //[Comment("编码")]
        //[Required(ErrorMessage = "Validate.{0}required")]
        //public string Code { get; set; }
        //[Display(Name = "_Model._BaseWareHouse._Name")]
        //[StringLength(50, ErrorMessage = "Validate.{0}stringmax{1}")]
        //[Comment("名称")]
        //[Required(ErrorMessage = "Validate.{0}required")]
        //public string Name { get; set; }
        [Display(Name = "_Model._BaseWareHouse._Organization")]
        [Comment("组织")]
        public BaseOrganization Organization { get; set; }
        [Display(Name = "_Model._BaseWareHouse._Organization")]
        [Required(ErrorMessage = "Validate.{0}required")]
        [Comment("组织")]
        public Guid? OrganizationId { get; set; }
        [Display(Name = "_Model._BaseWareHouse._IsProduct")]
        [Comment("是否成品仓库")]
        [Required(ErrorMessage = "Validate.{0}required")]
        public bool? IsProduct { get; set; }
        [Display(Name = "_Model._BaseWareHouse._ShipType")]
        [Comment("发货属性")]
        public WhShipTypeEnum? ShipType { get; set; }
        [Display(Name = "_Model._BaseWareHouse._IsStacking")]
        [Comment("是否上架")]
        [Required(ErrorMessage = "Validate.{0}required")]
        public bool? IsStacking { get; set; }
        [Display(Name = "_Model._BaseWareHouse._IsEffective")]
        [Comment("是否生效")]
        [Required(ErrorMessage = "Validate.{0}required")]
        public EffectiveEnum? IsEffective { get; set; }
        [Display(Name = "_Model._BaseWareHouse._Memo")]
        [StringLength(500, ErrorMessage = "Validate.{0}stringmax{1}")]
        [Comment("备注")]
        public string Memo { get; set; }
        [Display(Name = "_Model._BaseWhArea._WareHouse")]
        [InverseProperty("WareHouse")]
        public List<BaseWhArea> BaseWhArea_WareHouse { get; set; }
        [Display(Name = "_Model._BaseItemMaster._Wh")]
        [InverseProperty("Wh")]
        public List<BaseItemMaster> BaseItemMaster_Wh { get; set; }
        [Display(Name = "_Model._BaseUserWhRelation._Wh")]
        [InverseProperty("Wh")]
        public List<BaseUserWhRelation> BaseUserWhRelation_Wh { get; set; }
        [Display(Name = "_Model._PurchaseReceivementLine._WareHouse")]
        [InverseProperty("WareHouse")]
        public List<PurchaseReceivementLine> PurchaseReceivementLine_WareHouse { get; set; }
        [Display(Name = "_Model._PurchaseReturnLine._WareHouse")]
        [InverseProperty("WareHouse")]
        public List<PurchaseReturnLine> PurchaseReturnLine_WareHouse { get; set; }
        [Display(Name = "_Model._InventoryTransferOutDirect._TransInWh")]
        [InverseProperty("TransInWh")]
        public List<InventoryTransferOutDirect> InventoryTransferOutDirect_TransInWh { get; set; }
        [Display(Name = "_Model._InventoryTransferOutDirect._TransOutWh")]
        [InverseProperty("TransOutWh")]
        public List<InventoryTransferOutDirect> InventoryTransferOutDirect_TransOutWh { get; set; }
        [Display(Name = "_Model._InventoryTransferOutManual._TransInWh")]
        [InverseProperty("TransInWh")]
        public List<InventoryTransferOutManual> InventoryTransferOutManual_TransInWh { get; set; }
        [Display(Name = "_Model._InventoryTransferOutManual._TransOutWh")]
        [InverseProperty("TransOutWh")]
        public List<InventoryTransferOutManual> InventoryTransferOutManual_TransOutWh { get; set; }
        [Display(Name = "_Model._InventoryTransferIn._TransInWh")]
        [InverseProperty("TransInWh")]
        public List<InventoryTransferIn> InventoryTransferIn_TransInWh { get; set; }
        /// <summary>
        /// U9同步时传递的组织ID
        /// </summary>
        [NotMapped]
        public string Org { get; set; }
    }

}
