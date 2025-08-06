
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


namespace WMS.ViewModel.InventoryManagement.InventoryStockTakingLineVMs
{
    public partial class InventoryStockTakingLineStockTakingDetailListVM : BasePagedListVM<InventoryStockTakingLine, InventoryStockTakingLineDetailSearcher>
    {
        
        protected override List<GridAction> InitGridAction()
        {
            return new List<GridAction>
            {
            };
        }
 
        protected override IEnumerable<IGridColumn<InventoryStockTakingLine>> InitGridHeader()
        {
            return new List<GridColumn<InventoryStockTakingLine>>{
                
                this.MakeGridHeader(x => x.ID).SetEditType(EditTypeEnum.TextBox).SetTitle(@Localizer["Page.ID"].Value),
                this.MakeGridHeader(x => x.DocLineNo).SetEditType(EditTypeEnum.TextBox).SetTitle(@Localizer["Sys.RowIndex"].Value),
                this.MakeGridHeader(x => x.InventoryId).SetEditType(EditTypeEnum.ComboBox,DC.Set<BaseInventory>().GetSelectListItems(Wtm, x => x.BatchNumber,SortByName:true)).SetTitle(@Localizer["Page.库存信息"].Value),
                this.MakeGridHeader(x => x.ItemMasterId).SetEditType(EditTypeEnum.ComboBox,DC.Set<BaseItemMaster>().GetSelectListItems(Wtm, x => x.SourceSystemId,SortByName:true)).SetTitle(@Localizer["Page.料品"].Value),
                this.MakeGridHeader(x => x.SerialNumber).SetEditType(EditTypeEnum.TextBox).SetTitle(@Localizer["Page.序列号"].Value),
                this.MakeGridHeader(x => x.ScanBarCode).SetEditType(EditTypeEnum.TextBox).SetTitle(@Localizer["Page.扫描条码"].Value),
                this.MakeGridHeader(x => x.Qty).SetEditType(EditTypeEnum.TextBox).SetTitle(@Localizer["Page.库存数量"].Value),
                this.MakeGridHeader(x => x.LocationId).SetEditType(EditTypeEnum.ComboBox,DC.Set<BaseWhLocation>().GetSelectListItems(Wtm, x => x.Code,SortByName:true)).SetTitle(@Localizer["Page.实盘库位"].Value),
                this.MakeGridHeader(x => x.StockTakingQty).SetEditType(EditTypeEnum.TextBox).SetTitle(@Localizer["Page.已盘数量"].Value),
                this.MakeGridHeader(x => x.DiffQty).SetEditType(EditTypeEnum.TextBox).SetTitle(@Localizer["Page.盈亏数量"].Value),
                this.MakeGridHeader(x => x.GainLossStatus).SetEditType(EditTypeEnum.ComboBox,typeof(GainLossStatusEnum).ToListItems(null,true)).SetTitle(@Localizer["Page.盈亏状态"].Value),
                this.MakeGridHeader(x => x.IsNew).SetEditType(EditTypeEnum.ComboBox,Utils.GetBoolCombo(BoolComboTypes.YesNo, selectText:Wtm.Localizer?["Sys.PleaseSelect"])).SetTitle(@Localizer["Page.是否新条码"].Value),
                this.MakeGridHeader(x => x.IsKnifeLedger).SetEditType(EditTypeEnum.ComboBox,Utils.GetBoolCombo(BoolComboTypes.YesNo, selectText:Wtm.Localizer?["Sys.PleaseSelect"])).SetTitle(@Localizer["Page.是否刀具台账"].Value),
                this.MakeGridHeader(x => x.OperatingUser).SetEditType(EditTypeEnum.TextBox).SetTitle(@Localizer["Page.盘点人"].Value),
                this.MakeGridHeader(x => x.Memo).SetEditType(EditTypeEnum.TextBox).SetTitle(@Localizer["_Admin.Remark"].Value),

            };
        }

        
        public override IOrderedQueryable<InventoryStockTakingLine> GetSearchQuery()
        {
                
            var id = (Guid?)Searcher.StockTakingId.ConvertValue(typeof(Guid?));
            if (id == null)
                return new List<InventoryStockTakingLine>().AsQueryable().OrderBy(x => x.ID);
            var query = DC.Set<InventoryStockTakingLine>()
                .Where(x => id == x.StockTakingId)

                .OrderBy(x => x.ID);
            return query;
        }

    }

    public partial class InventoryStockTakingLineDetailSearcher : BaseSearcher
    {
        
        [Display(Name = "_Model._InventoryStockTakingLine._StockTaking")]
        public string StockTakingId { get; set; }
    }

}

