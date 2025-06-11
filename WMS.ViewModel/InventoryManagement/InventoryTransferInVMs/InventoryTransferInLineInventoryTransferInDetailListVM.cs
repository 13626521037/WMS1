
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


namespace WMS.ViewModel.InventoryManagement.InventoryTransferInLineVMs
{
    public partial class InventoryTransferInLineInventoryTransferInDetailListVM : BasePagedListVM<InventoryTransferInLine, InventoryTransferInLineDetailSearcher>
    {
        
        protected override List<GridAction> InitGridAction()
        {
            return new List<GridAction>
            {
            };
        }
 
        protected override IEnumerable<IGridColumn<InventoryTransferInLine>> InitGridHeader()
        {
            return new List<GridColumn<InventoryTransferInLine>>{
                
                this.MakeGridHeader(x => x.ID).SetEditType(EditTypeEnum.TextBox).SetTitle(@Localizer["Page.ID"].Value),
                this.MakeGridHeader(x => x.CreateTime).SetEditType(EditTypeEnum.Datetime).SetTitle(@Localizer["_Admin.CreateTime"].Value),
                this.MakeGridHeader(x => x.UpdateTime).SetEditType(EditTypeEnum.Datetime).SetTitle(@Localizer["_Admin.UpdateTime"].Value),
                this.MakeGridHeader(x => x.CreateBy).SetEditType(EditTypeEnum.TextBox).SetTitle(@Localizer["_Admin.CreateBy"].Value),
                this.MakeGridHeader(x => x.UpdateBy).SetEditType(EditTypeEnum.TextBox).SetTitle(@Localizer["_Admin.UpdateBy"].Value),
                this.MakeGridHeader(x => x.ErpID).SetEditType(EditTypeEnum.TextBox).SetTitle(@Localizer["Page.ERP行ID"].Value),
                this.MakeGridHeader(x => x.DocLineNo).SetEditType(EditTypeEnum.TextBox).SetTitle(@Localizer["Sys.RowIndex"].Value),
                this.MakeGridHeader(x => x.ItemMasterId).SetEditType(EditTypeEnum.ComboBox,DC.Set<BaseItemMaster>().GetSelectListItems(Wtm, x => x.SourceSystemId,SortByName:true)).SetTitle(@Localizer["Page.料品"].Value),
                this.MakeGridHeader(x => x.SerialNumber).SetEditType(EditTypeEnum.TextBox).SetTitle(@Localizer["Page.序列号"].Value),
                this.MakeGridHeader(x => x.Qty).SetEditType(EditTypeEnum.TextBox).SetTitle(@Localizer["Page.数量"].Value),
                this.MakeGridHeader(x => x.TransferOutLine).SetEditType(EditTypeEnum.TextBox).SetTitle(@Localizer["Page.调出单行"].Value),
                this.MakeGridHeader(x => x.Status).SetEditType(EditTypeEnum.ComboBox,typeof(InventoryTransferInLineStatusEnum).ToListItems(null,true)).SetTitle(@Localizer["Page.状态"].Value),
                this.MakeGridHeader(x => x.Memo).SetEditType(EditTypeEnum.TextBox).SetTitle(@Localizer["_Admin.Remark"].Value),

            };
        }

        
        public override IOrderedQueryable<InventoryTransferInLine> GetSearchQuery()
        {
                
            var id = (Guid?)Searcher.InventoryTransferInId.ConvertValue(typeof(Guid?));
            if (id == null)
                return new List<InventoryTransferInLine>().AsQueryable().OrderBy(x => x.ID);
            var query = DC.Set<InventoryTransferInLine>()
                .Where(x => id == x.InventoryTransferInId)

                .OrderBy(x => x.ID);
            return query;
        }

    }

    public partial class InventoryTransferInLineDetailSearcher : BaseSearcher
    {
        
        [Display(Name = "_Model._InventoryTransferInLine._InventoryTransferIn")]
        public string InventoryTransferInId { get; set; }
    }

}

