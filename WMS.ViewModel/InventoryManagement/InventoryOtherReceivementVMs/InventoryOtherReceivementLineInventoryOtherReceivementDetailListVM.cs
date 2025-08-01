
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using WalkingTec.Mvvm.Core;
using WalkingTec.Mvvm.Core.Extensions;
using WMS.Model.InventoryManagement;
using WMS.Model;

using WMS.Model.InventoryManagement;
using WMS.Model.BaseData;


namespace WMS.ViewModel.InventoryManagement.InventoryOtherReceivementLineVMs
{
    public partial class InventoryOtherReceivementLineInventoryOtherReceivementDetailListVM : BasePagedListVM<InventoryOtherReceivementLine, InventoryOtherReceivementLineDetailSearcher>
    {
        
        protected override List<GridAction> InitGridAction()
        {
            return new List<GridAction>
            {
            };
        }
 
        protected override IEnumerable<IGridColumn<InventoryOtherReceivementLine>> InitGridHeader()
        {
            return new List<GridColumn<InventoryOtherReceivementLine>>{
                
                this.MakeGridHeader(x => x.ID).SetEditType(EditTypeEnum.TextBox).SetTitle(@Localizer["Page.ID"].Value),
                this.MakeGridHeader(x => x.CreateTime).SetEditType(EditTypeEnum.Datetime).SetTitle(@Localizer["_Admin.CreateTime"].Value),
                this.MakeGridHeader(x => x.UpdateTime).SetEditType(EditTypeEnum.Datetime).SetTitle(@Localizer["_Admin.UpdateTime"].Value),
                this.MakeGridHeader(x => x.CreateBy).SetEditType(EditTypeEnum.TextBox).SetTitle(@Localizer["_Admin.CreateBy"].Value),
                this.MakeGridHeader(x => x.UpdateBy).SetEditType(EditTypeEnum.TextBox).SetTitle(@Localizer["_Admin.UpdateBy"].Value),
                this.MakeGridHeader(x => x.ErpID).SetEditType(EditTypeEnum.TextBox).SetTitle(@Localizer["Page.ERP行ID"].Value),
                this.MakeGridHeader(x => x.DocLineNo).SetEditType(EditTypeEnum.TextBox).SetTitle(@Localizer["Sys.RowIndex"].Value),
                this.MakeGridHeader(x => x.InventoryOtherShipLineId).SetEditType(EditTypeEnum.ComboBox,DC.Set<InventoryOtherShipLine>().GetSelectListItems(Wtm, x => x.ErpID,SortByName:true)).SetTitle(@Localizer["Page.其它出库单行"].Value),
                this.MakeGridHeader(x => x.ItemMasterId).SetEditType(EditTypeEnum.ComboBox,DC.Set<BaseItemMaster>().GetSelectListItems(Wtm, x => x.SourceSystemId,SortByName:true)).SetTitle(@Localizer["Page.料品"].Value),
                this.MakeGridHeader(x => x.SerialNumber).SetEditType(EditTypeEnum.TextBox).SetTitle(@Localizer["Page.序列号"].Value),
                this.MakeGridHeader(x => x.Qty).SetEditType(EditTypeEnum.TextBox).SetTitle(@Localizer["Page.数量"].Value),
                this.MakeGridHeader(x => x.Memo).SetEditType(EditTypeEnum.TextBox).SetTitle(@Localizer["_Admin.Remark"].Value),

            };
        }

        
        public override IOrderedQueryable<InventoryOtherReceivementLine> GetSearchQuery()
        {
                
            var id = (Guid?)Searcher.InventoryOtherReceivementId.ConvertValue(typeof(Guid?));
            if (id == null)
                return new List<InventoryOtherReceivementLine>().AsQueryable().OrderBy(x => x.ID);
            var query = DC.Set<InventoryOtherReceivementLine>()
                .Where(x => id == x.InventoryOtherReceivementId)

                .OrderBy(x => x.ID);
            return query;
        }

    }

    public partial class InventoryOtherReceivementLineDetailSearcher : BaseSearcher
    {
        
        [Display(Name = "_Model._InventoryOtherReceivementLine._InventoryOtherReceivement")]
        public string InventoryOtherReceivementId { get; set; }
    }

}

