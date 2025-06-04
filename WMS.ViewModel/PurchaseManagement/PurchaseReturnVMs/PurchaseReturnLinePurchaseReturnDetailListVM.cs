
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using WalkingTec.Mvvm.Core;
using WalkingTec.Mvvm.Core.Extensions;
using WMS.Model.PurchaseManagement;
using WMS.Model;

using WMS.Model.BaseData;


namespace WMS.ViewModel.PurchaseManagement.PurchaseReturnLineVMs
{
    public partial class PurchaseReturnLinePurchaseReturnDetailListVM : BasePagedListVM<PurchaseReturnLine, PurchaseReturnLineDetailSearcher>
    {
        
        protected override List<GridAction> InitGridAction()
        {
            return new List<GridAction>
            {
            };
        }
 
        protected override IEnumerable<IGridColumn<PurchaseReturnLine>> InitGridHeader()
        {
            return new List<GridColumn<PurchaseReturnLine>>{
                
                this.MakeGridHeader(x => x.ID).SetEditType(EditTypeEnum.TextBox).SetTitle(@Localizer["Page.ID"].Value),
                this.MakeGridHeader(x => x.DocLineNo).SetEditType(EditTypeEnum.TextBox).SetTitle(@Localizer["Sys.RowIndex"].Value),
                this.MakeGridHeader(x => x.ItemMasterId).SetEditType(EditTypeEnum.ComboBox,DC.Set<BaseItemMaster>().GetSelectListItems(Wtm, x => x.SourceSystemId,SortByName:true)).SetTitle(@Localizer["Page.料品"].Value),
                this.MakeGridHeader(x => x.Qty).SetEditType(EditTypeEnum.TextBox).SetTitle(@Localizer["Page.数量"].Value),
                this.MakeGridHeader(x => x.ToBeOffQty).SetEditType(EditTypeEnum.TextBox).SetTitle(@Localizer["Page.待下架数量"].Value),
                this.MakeGridHeader(x => x.ToBeShipQty).SetEditType(EditTypeEnum.TextBox).SetTitle(@Localizer["Page.待出货数量"].Value),
                this.MakeGridHeader(x => x.OffQty).SetEditType(EditTypeEnum.TextBox).SetTitle(@Localizer["Page.已下架数量"].Value),
                this.MakeGridHeader(x => x.ShippedQty).SetEditType(EditTypeEnum.TextBox).SetTitle(@Localizer["Page.已出货数量"].Value),
                this.MakeGridHeader(x => x.WareHouseId).SetEditType(EditTypeEnum.ComboBox,DC.Set<BaseWareHouse>().GetSelectListItems(Wtm, x => x.SourceSystemId,SortByName:true)).SetTitle(@Localizer["Page.存储地点"].Value),
                this.MakeGridHeader(x => x.Status).SetEditType(EditTypeEnum.ComboBox,typeof(PurchaseReturnLineStatusEnum).ToListItems(null,true)).SetTitle(@Localizer["Page.状态"].Value),

            };
        }

        
        public override IOrderedQueryable<PurchaseReturnLine> GetSearchQuery()
        {
                
            var id = (Guid?)Searcher.PurchaseReturnId.ConvertValue(typeof(Guid?));
            if (id == null)
                return new List<PurchaseReturnLine>().AsQueryable().OrderBy(x => x.ID);
            var query = DC.Set<PurchaseReturnLine>()
                .Where(x => id == x.PurchaseReturnId)

                .OrderBy(x => x.ID);
            return query;
        }

    }

    public partial class PurchaseReturnLineDetailSearcher : BaseSearcher
    {
        
        [Display(Name = "_Model._PurchaseReturnLine._PurchaseReturn")]
        public string PurchaseReturnId { get; set; }
    }

}

