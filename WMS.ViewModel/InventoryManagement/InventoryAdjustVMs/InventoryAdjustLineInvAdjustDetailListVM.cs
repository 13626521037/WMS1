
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


namespace WMS.ViewModel.InventoryManagement.InventoryAdjustLineVMs
{
    public partial class InventoryAdjustLineInvAdjustDetailListVM : BasePagedListVM<InventoryAdjustLine, InventoryAdjustLineDetailSearcher>
    {
        
        protected override List<GridAction> InitGridAction()
        {
            return new List<GridAction>
            {
            };
        }
 
        protected override IEnumerable<IGridColumn<InventoryAdjustLine>> InitGridHeader()
        {
            return new List<GridColumn<InventoryAdjustLine>>{
                
                this.MakeGridHeader(x => x.ID).SetEditType(EditTypeEnum.TextBox).SetTitle(@Localizer["Page.ID"].Value),
                this.MakeGridHeader(x => x.StockTakingLineId).SetEditType(EditTypeEnum.ComboBox,DC.Set<InventoryStockTakingLine>().GetSelectListItems(Wtm, x => x.SerialNumber,SortByName:true)).SetTitle(@Localizer["Page.盘点单行"].Value),
                this.MakeGridHeader(x => x.InventoryId).SetEditType(EditTypeEnum.ComboBox,DC.Set<BaseInventory>().GetSelectListItems(Wtm, x => x.BatchNumber,SortByName:true)).SetTitle(@Localizer["Page.库存信息"].Value),
                this.MakeGridHeader(x => x.LocationId).SetEditType(EditTypeEnum.ComboBox,DC.Set<BaseWhLocation>().GetSelectListItems(Wtm, x => x.Code,SortByName:true)).SetTitle(@Localizer["Page.库位"].Value),
                this.MakeGridHeader(x => x.Qty).SetEditType(EditTypeEnum.TextBox).SetTitle(@Localizer["Page.原库存数量"].Value),
                this.MakeGridHeader(x => x.StockTakingQty).SetEditType(EditTypeEnum.TextBox).SetTitle(@Localizer["Page.盘点数量"].Value),
                this.MakeGridHeader(x => x.DiffQty).SetEditType(EditTypeEnum.TextBox).SetTitle(@Localizer["Page.盈亏数量"].Value),
                this.MakeGridHeader(x => x.GainLossStatus).SetEditType(EditTypeEnum.ComboBox,typeof(GainLossStatusEnum).ToListItems(null,true)).SetTitle(@Localizer["Page.盈亏状态"].Value),
                this.MakeGridHeader(x => x.Memo).SetEditType(EditTypeEnum.TextBox).SetTitle(@Localizer["_Admin.Remark"].Value),

            };
        }

        
        public override IOrderedQueryable<InventoryAdjustLine> GetSearchQuery()
        {
                
            var id = (Guid?)Searcher.InvAdjustId.ConvertValue(typeof(Guid?));
            if (id == null)
                return new List<InventoryAdjustLine>().AsQueryable().OrderBy(x => x.ID);
            var query = DC.Set<InventoryAdjustLine>()
                .Where(x => id == x.InvAdjustId)

                .OrderBy(x => x.ID);
            return query;
        }

    }

    public partial class InventoryAdjustLineDetailSearcher : BaseSearcher
    {
        
        [Display(Name = "_Model._InventoryAdjustLine._InvAdjust")]
        public string InvAdjustId { get; set; }
    }

}

