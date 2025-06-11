
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using WalkingTec.Mvvm.Core;
using WalkingTec.Mvvm.Core.Extensions;
using WMS.Model.InventoryManagement;
using WMS.Model;

using WMS.Model.BaseData;


namespace WMS.ViewModel.InventoryManagement.InventoryTransferOutManualLineVMs
{
    public partial class InventoryTransferOutManualLineInventoryTransferOutManualDetailListVM : BasePagedListVM<InventoryTransferOutManualLine, InventoryTransferOutManualLineDetailSearcher>
    {
        
        protected override List<GridAction> InitGridAction()
        {
            return new List<GridAction>
            {
            };
        }
 
        protected override IEnumerable<IGridColumn<InventoryTransferOutManualLine>> InitGridHeader()
        {
            return new List<GridColumn<InventoryTransferOutManualLine>>{
                
                this.MakeGridHeader(x => x.SourceSystemId).SetEditType(EditTypeEnum.TextBox).SetTitle(@Localizer["Page.来源系统主键"].Value),
                this.MakeGridHeader(x => x.LastUpdateTime).SetEditType(EditTypeEnum.Datetime).SetTitle(@Localizer["Page.最后修改时间"].Value),
                this.MakeGridHeader(x => x.ID).SetEditType(EditTypeEnum.TextBox).SetTitle(@Localizer["Page.ID"].Value),
                this.MakeGridHeader(x => x.CreateTime).SetEditType(EditTypeEnum.Datetime).SetTitle(@Localizer["_Admin.CreateTime"].Value),
                this.MakeGridHeader(x => x.UpdateTime).SetEditType(EditTypeEnum.Datetime).SetTitle(@Localizer["_Admin.UpdateTime"].Value),
                this.MakeGridHeader(x => x.CreateBy).SetEditType(EditTypeEnum.TextBox).SetTitle(@Localizer["_Admin.CreateBy"].Value),
                this.MakeGridHeader(x => x.UpdateBy).SetEditType(EditTypeEnum.TextBox).SetTitle(@Localizer["_Admin.UpdateBy"].Value),
                this.MakeGridHeader(x => x.DocLineNo).SetEditType(EditTypeEnum.TextBox).SetTitle(@Localizer["Sys.RowIndex"].Value),
                this.MakeGridHeader(x => x.NewDocLineNo).SetEditType(EditTypeEnum.TextBox).SetTitle(@Localizer["Page.新行号"].Value),
                this.MakeGridHeader(x => x.ItemMasterId).SetEditType(EditTypeEnum.ComboBox,DC.Set<BaseItemMaster>().GetSelectListItems(Wtm, x => x.SourceSystemId,SortByName:true)).SetTitle(@Localizer["Page.料品"].Value),
                this.MakeGridHeader(x => x.Seiban).SetEditType(EditTypeEnum.TextBox).SetTitle(@Localizer["Page.番号"].Value),
                this.MakeGridHeader(x => x.Qty).SetEditType(EditTypeEnum.TextBox).SetTitle(@Localizer["Page.数量"].Value),
                this.MakeGridHeader(x => x.ToBeOffQty).SetEditType(EditTypeEnum.TextBox).SetTitle(@Localizer["Page.待下架数量"].Value),
                this.MakeGridHeader(x => x.ToBeShipQty).SetEditType(EditTypeEnum.TextBox).SetTitle(@Localizer["Page.待出货数量"].Value),
                this.MakeGridHeader(x => x.OffQty).SetEditType(EditTypeEnum.TextBox).SetTitle(@Localizer["Page.已下架数量"].Value),
                this.MakeGridHeader(x => x.ShippedQty).SetEditType(EditTypeEnum.TextBox).SetTitle(@Localizer["Page.已出货数量"].Value),
                this.MakeGridHeader(x => x.TransInQty).SetEditType(EditTypeEnum.TextBox).SetTitle(@Localizer["Page.调入数量"].Value),
                this.MakeGridHeader(x => x.Status).SetEditType(EditTypeEnum.ComboBox,typeof(InventoryTransferOutManualLineStatusEnum).ToListItems(null,true)).SetTitle(@Localizer["Page.状态"].Value),

            };
        }

        
        public override IOrderedQueryable<InventoryTransferOutManualLine> GetSearchQuery()
        {
                
            var id = (Guid?)Searcher.InventoryTransferOutManualId.ConvertValue(typeof(Guid?));
            if (id == null)
                return new List<InventoryTransferOutManualLine>().AsQueryable().OrderBy(x => x.ID);
            var query = DC.Set<InventoryTransferOutManualLine>()
                .Where(x => id == x.InventoryTransferOutManualId)

                .OrderBy(x => x.ID);
            return query;
        }

    }

    public partial class InventoryTransferOutManualLineDetailSearcher : BaseSearcher
    {
        
        [Display(Name = "_Model._InventoryTransferOutManualLine._InventoryTransferOutManual")]
        public string InventoryTransferOutManualId { get; set; }
    }

}

