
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


namespace WMS.ViewModel.PurchaseManagement.PurchaseOutsourcingReturnLineVMs
{
    public partial class PurchaseOutsourcingReturnLineOutsourcingReturnDetailListVM : BasePagedListVM<PurchaseOutsourcingReturnLine, PurchaseOutsourcingReturnLineDetailSearcher>
    {
        
        protected override List<GridAction> InitGridAction()
        {
            return new List<GridAction>
            {
            };
        }
 
        protected override IEnumerable<IGridColumn<PurchaseOutsourcingReturnLine>> InitGridHeader()
        {
            return new List<GridColumn<PurchaseOutsourcingReturnLine>>{
                
                this.MakeGridHeader(x => x.SourceSystemId).SetEditType(EditTypeEnum.TextBox).SetTitle(@Localizer["Page.来源系统主键"].Value),
                this.MakeGridHeader(x => x.LastUpdateTime).SetEditType(EditTypeEnum.Datetime).SetTitle(@Localizer["Page.最后修改时间"].Value),
                this.MakeGridHeader(x => x.ID).SetEditType(EditTypeEnum.TextBox).SetTitle(@Localizer["Page.ID"].Value),
                this.MakeGridHeader(x => x.DocLineNo).SetEditType(EditTypeEnum.TextBox).SetTitle(@Localizer["Sys.RowIndex"].Value),
                this.MakeGridHeader(x => x.ItemMasterId).SetEditType(EditTypeEnum.ComboBox,DC.Set<BaseItemMaster>().GetSelectListItems(Wtm, x => x.SourceSystemId,SortByName:true)).SetTitle(@Localizer["Page.料品"].Value),
                this.MakeGridHeader(x => x.Qty).SetEditType(EditTypeEnum.TextBox).SetTitle(@Localizer["Page.数量"].Value),
                this.MakeGridHeader(x => x.ToBeReceiveQty).SetEditType(EditTypeEnum.TextBox).SetTitle(@Localizer["Page.待收货数量"].Value),
                this.MakeGridHeader(x => x.ToBeInWhQty).SetEditType(EditTypeEnum.TextBox).SetTitle(@Localizer["Page.待入库数量"].Value),
                this.MakeGridHeader(x => x.ReceiveQty).SetEditType(EditTypeEnum.TextBox).SetTitle(@Localizer["Page.已收货数量"].Value),
                this.MakeGridHeader(x => x.InWhQty).SetEditType(EditTypeEnum.TextBox).SetTitle(@Localizer["Page.已入库数量"].Value),
                this.MakeGridHeader(x => x.WareHouseId).SetEditType(EditTypeEnum.ComboBox,DC.Set<BaseWareHouse>().GetSelectListItems(Wtm, x => x.SourceSystemId,SortByName:true)).SetTitle(@Localizer["Page.存储地点"].Value),
                this.MakeGridHeader(x => x.Status).SetEditType(EditTypeEnum.ComboBox,typeof(PurchaseOutsourcingReturnLineStatusEnum).ToListItems(null,true)).SetTitle(@Localizer["Page.状态"].Value),

            };
        }

        
        public override IOrderedQueryable<PurchaseOutsourcingReturnLine> GetSearchQuery()
        {
                
            var id = (Guid?)Searcher.OutsourcingReturnId.ConvertValue(typeof(Guid?));
            if (id == null)
                return new List<PurchaseOutsourcingReturnLine>().AsQueryable().OrderBy(x => x.ID);
            var query = DC.Set<PurchaseOutsourcingReturnLine>()
                .Where(x => id == x.OutsourcingReturnId)

                .OrderBy(x => x.ID);
            return query;
        }

    }

    public partial class PurchaseOutsourcingReturnLineDetailSearcher : BaseSearcher
    {
        
        [Display(Name = "_Model._PurchaseOutsourcingReturnLine._OutsourcingReturn")]
        public string OutsourcingReturnId { get; set; }
    }

}

