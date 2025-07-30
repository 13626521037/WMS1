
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


namespace WMS.ViewModel.InventoryManagement.InventoryOtherShipLineVMs
{
    public partial class InventoryOtherShipLineInventoryOtherShipDetailListVM : BasePagedListVM<InventoryOtherShipLine, InventoryOtherShipLineDetailSearcher>
    {
        
        protected override List<GridAction> InitGridAction()
        {
            return new List<GridAction>
            {
            };
        }
 
        protected override IEnumerable<IGridColumn<InventoryOtherShipLine>> InitGridHeader()
        {
            return new List<GridColumn<InventoryOtherShipLine>>{
                
                this.MakeGridHeader(x => x.ID).SetEditType(EditTypeEnum.TextBox).SetTitle(@Localizer["Page.ID"].Value),
                this.MakeGridHeader(x => x.ErpID).SetEditType(EditTypeEnum.TextBox).SetTitle(@Localizer["Page.ERP行ID"].Value),
                this.MakeGridHeader(x => x.DocLineNo).SetEditType(EditTypeEnum.TextBox).SetTitle(@Localizer["Sys.RowIndex"].Value),
                this.MakeGridHeader(x => x.InventoryId).SetEditType(EditTypeEnum.ComboBox,DC.Set<BaseInventory>().GetSelectListItems(Wtm, x => x.BatchNumber,SortByName:true)).SetTitle(@Localizer["Page.库存信息"].Value),
                this.MakeGridHeader(x => x.Qty).SetEditType(EditTypeEnum.TextBox).SetTitle(@Localizer["Page.数量"].Value),
                this.MakeGridHeader(x => x.RcvQty).SetEditType(EditTypeEnum.TextBox).SetTitle(@Localizer["Page.已入库数量"].Value),
                this.MakeGridHeader(x => x.Memo).SetEditType(EditTypeEnum.TextBox).SetTitle(@Localizer["_Admin.Remark"].Value),

            };
        }

        
        public override IOrderedQueryable<InventoryOtherShipLine> GetSearchQuery()
        {
                
            var id = (Guid?)Searcher.InventoryOtherShipId.ConvertValue(typeof(Guid?));
            if (id == null)
                return new List<InventoryOtherShipLine>().AsQueryable().OrderBy(x => x.ID);
            var query = DC.Set<InventoryOtherShipLine>()
                .Where(x => id == x.InventoryOtherShipId)

                .OrderBy(x => x.ID);
            return query;
        }

    }

    public partial class InventoryOtherShipLineDetailSearcher : BaseSearcher
    {
        
        [Display(Name = "_Model._InventoryOtherShipLine._InventoryOtherShip")]
        public string InventoryOtherShipId { get; set; }
    }

}

