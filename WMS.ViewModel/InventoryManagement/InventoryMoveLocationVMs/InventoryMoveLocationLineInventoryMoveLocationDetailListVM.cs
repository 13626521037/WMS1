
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


namespace WMS.ViewModel.InventoryManagement.InventoryMoveLocationLineVMs
{
    public partial class InventoryMoveLocationLineInventoryMoveLocationDetailListVM : BasePagedListVM<InventoryMoveLocationLine, InventoryMoveLocationLineDetailSearcher>
    {
        
        protected override List<GridAction> InitGridAction()
        {
            return new List<GridAction>
            {
            };
        }
 
        protected override IEnumerable<IGridColumn<InventoryMoveLocationLine>> InitGridHeader()
        {
            return new List<GridColumn<InventoryMoveLocationLine>>{
                
                this.MakeGridHeader(x => x.ID).SetEditType(EditTypeEnum.TextBox).SetTitle(@Localizer["Page.ID"].Value),
                this.MakeGridHeader(x => x.BaseInventoryId).SetEditType(EditTypeEnum.ComboBox,DC.Set<BaseInventory>().GetSelectListItems(Wtm, x => x.BatchNumber,SortByName:true)).SetTitle(@Localizer["Page.库存信息"].Value),
                this.MakeGridHeader(x => x.OutWhLocationId).SetEditType(EditTypeEnum.ComboBox,DC.Set<BaseWhLocation>().GetSelectListItems(Wtm, x => x.Code,SortByName:true)).SetTitle(@Localizer["Page.出库库位"].Value),
                this.MakeGridHeader(x => x.InWhLocationId).SetEditType(EditTypeEnum.ComboBox,DC.Set<BaseWhLocation>().GetSelectListItems(Wtm, x => x.Code,SortByName:true)).SetTitle(@Localizer["Page.入库库位"].Value),
                this.MakeGridHeader(x => x.Qty).SetEditType(EditTypeEnum.TextBox).SetTitle(@Localizer["Page.数量"].Value),
                this.MakeGridHeader(x => x.Memo).SetEditType(EditTypeEnum.TextBox).SetTitle(@Localizer["_Admin.Remark"].Value),

            };
        }

        
        public override IOrderedQueryable<InventoryMoveLocationLine> GetSearchQuery()
        {
                
            var id = (Guid?)Searcher.InventoryMoveLocationId.ConvertValue(typeof(Guid?));
            if (id == null)
                return new List<InventoryMoveLocationLine>().AsQueryable().OrderBy(x => x.ID);
            var query = DC.Set<InventoryMoveLocationLine>()
                .Where(x => id == x.InventoryMoveLocationId)

                .OrderBy(x => x.ID);
            return query;
        }

    }

    public partial class InventoryMoveLocationLineDetailSearcher : BaseSearcher
    {
        
        [Display(Name = "_Model._InventoryMoveLocationLine._InventoryMoveLocation")]
        public string InventoryMoveLocationId { get; set; }
    }

}

