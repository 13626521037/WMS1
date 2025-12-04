
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using WalkingTec.Mvvm.Core;
using WalkingTec.Mvvm.Core.Extensions;
using WMS.Model.ProductionManagement;
using WMS.Model;

using WMS.Model.BaseData;


namespace WMS.ViewModel.ProductionManagement.ProductionIssueLineVMs
{
    public partial class ProductionIssueLineProductionIssueDetailListVM : BasePagedListVM<ProductionIssueLine, ProductionIssueLineDetailSearcher>
    {
        
        protected override List<GridAction> InitGridAction()
        {
            return new List<GridAction>
            {
            };
        }
 
        protected override IEnumerable<IGridColumn<ProductionIssueLine>> InitGridHeader()
        {
            return new List<GridColumn<ProductionIssueLine>>{
                
                this.MakeGridHeader(x => x.SourceSystemId).SetEditType(EditTypeEnum.TextBox).SetTitle(@Localizer["Page.来源系统主键"].Value),
                this.MakeGridHeader(x => x.LastUpdateTime).SetEditType(EditTypeEnum.Datetime).SetTitle(@Localizer["Page.最后修改时间"].Value),
                this.MakeGridHeader(x => x.ID).SetEditType(EditTypeEnum.TextBox).SetTitle(@Localizer["Page.ID"].Value),
                this.MakeGridHeader(x => x.PickListLineNo).SetEditType(EditTypeEnum.TextBox).SetTitle(@Localizer["Page.备料表行号"].Value),
                this.MakeGridHeader(x => x.DocLineNo).SetEditType(EditTypeEnum.TextBox).SetTitle(@Localizer["Sys.RowIndex"].Value),
                this.MakeGridHeader(x => x.ItemMasterId).SetEditType(EditTypeEnum.ComboBox,DC.Set<BaseItemMaster>().GetSelectListItems(Wtm, x => x.SourceSystemId,SortByName:true)).SetTitle(@Localizer["Page.料品"].Value),
                this.MakeGridHeader(x => x.Qty).SetEditType(EditTypeEnum.TextBox).SetTitle(@Localizer["Page.数量"].Value),
                this.MakeGridHeader(x => x.ToBeOffQty).SetEditType(EditTypeEnum.TextBox).SetTitle(@Localizer["Page.待下架数量"].Value),
                this.MakeGridHeader(x => x.ToBeShipQty).SetEditType(EditTypeEnum.TextBox).SetTitle(@Localizer["Page.待出货数量"].Value),
                this.MakeGridHeader(x => x.OffQty).SetEditType(EditTypeEnum.TextBox).SetTitle(@Localizer["Page.已下架数量"].Value),
                this.MakeGridHeader(x => x.ShippedQty).SetEditType(EditTypeEnum.TextBox).SetTitle(@Localizer["Page.已出货数量"].Value),
                this.MakeGridHeader(x => x.WhId).SetEditType(EditTypeEnum.ComboBox,DC.Set<BaseWareHouse>().GetSelectListItems(Wtm, x => x.SourceSystemId,SortByName:true)).SetTitle(@Localizer["Page.存储地点"].Value),
                this.MakeGridHeader(x => x.Status).SetEditType(EditTypeEnum.ComboBox,typeof(ProductionIssueLineStatusEnum).ToListItems(null,true)).SetTitle(@Localizer["Page.状态"].Value),
                this.MakeGridHeader(x => x.Memo).SetEditType(EditTypeEnum.TextBox).SetTitle(@Localizer["_Admin.Remark"].Value),

            };
        }

        
        public override IOrderedQueryable<ProductionIssueLine> GetSearchQuery()
        {
                
            var id = (Guid?)Searcher.ProductionIssueId.ConvertValue(typeof(Guid?));
            if (id == null)
                return new List<ProductionIssueLine>().AsQueryable().OrderBy(x => x.ID);
            var query = DC.Set<ProductionIssueLine>()
                .Where(x => id == x.ProductionIssueId)

                .OrderBy(x => x.ID);
            return query;
        }

    }

    public partial class ProductionIssueLineDetailSearcher : BaseSearcher
    {
        
        [Display(Name = "_Model._ProductionIssueLine._ProductionIssue")]
        public string ProductionIssueId { get; set; }
    }

}

