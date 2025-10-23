
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using WalkingTec.Mvvm.Core;
using WalkingTec.Mvvm.Core.Extensions;
using WMS.Model.SalesManagement;
using WMS.Model;

using WMS.Model.BaseData;


namespace WMS.ViewModel.SalesManagement.SalesShipLineVMs
{
    public partial class SalesShipLineShipDetailListVM : BasePagedListVM<SalesShipLine, SalesShipLineDetailSearcher>
    {
        
        protected override List<GridAction> InitGridAction()
        {
            return new List<GridAction>
            {
            };
        }
 
        protected override IEnumerable<IGridColumn<SalesShipLine>> InitGridHeader()
        {
            return new List<GridColumn<SalesShipLine>>{
                
                this.MakeGridHeader(x => x.SourceSystemId).SetEditType(EditTypeEnum.TextBox).SetTitle(@Localizer["Page.来源系统主键"].Value),
                this.MakeGridHeader(x => x.LastUpdateTime).SetEditType(EditTypeEnum.Datetime).SetTitle(@Localizer["Page.最后修改时间"].Value),
                this.MakeGridHeader(x => x.ID).SetEditType(EditTypeEnum.TextBox).SetTitle(@Localizer["Page.ID"].Value),
                this.MakeGridHeader(x => x.DocLineNo).SetEditType(EditTypeEnum.TextBox).SetTitle(@Localizer["Sys.RowIndex"].Value),
                this.MakeGridHeader(x => x.ItemMasterId).SetEditType(EditTypeEnum.ComboBox,DC.Set<BaseItemMaster>().GetSelectListItems(Wtm, x => x.SourceSystemId,SortByName:true)).SetTitle(@Localizer["Page.料品"].Value),
                this.MakeGridHeader(x => x.Seiban).SetEditType(EditTypeEnum.TextBox).SetTitle(@Localizer["Page.番号"].Value),
                this.MakeGridHeader(x => x.Qty).SetEditType(EditTypeEnum.TextBox).SetTitle(@Localizer["Page.数量"].Value),
                this.MakeGridHeader(x => x.ToBeOffQty).SetEditType(EditTypeEnum.TextBox).SetTitle(@Localizer["Page.待下架数量"].Value),
                this.MakeGridHeader(x => x.ToBeShipQty).SetEditType(EditTypeEnum.TextBox).SetTitle(@Localizer["Page.待出货数量"].Value),
                this.MakeGridHeader(x => x.OffQty).SetEditType(EditTypeEnum.TextBox).SetTitle(@Localizer["Page.已下架数量"].Value),
                this.MakeGridHeader(x => x.ShippedQty).SetEditType(EditTypeEnum.TextBox).SetTitle(@Localizer["Page.已出货数量"].Value),
                this.MakeGridHeader(x => x.WareHouseId).SetEditType(EditTypeEnum.ComboBox,DC.Set<BaseWareHouse>().GetSelectListItems(Wtm, x => x.SourceSystemId,SortByName:true)).SetTitle(@Localizer["Page.存储地点"].Value),
                this.MakeGridHeader(x => x.Status).SetEditType(EditTypeEnum.ComboBox,typeof(SalesShipLineStatusEnum).ToListItems(null,true)).SetTitle(@Localizer["Page.状态"].Value),

            };
        }

        
        public override IOrderedQueryable<SalesShipLine> GetSearchQuery()
        {
                
            var id = (Guid?)Searcher.ShipId.ConvertValue(typeof(Guid?));
            if (id == null)
                return new List<SalesShipLine>().AsQueryable().OrderBy(x => x.ID);
            var query = DC.Set<SalesShipLine>()
                .Where(x => id == x.ShipId)

                .OrderBy(x => x.ID);
            return query;
        }

    }

    public partial class SalesShipLineDetailSearcher : BaseSearcher
    {
        
        [Display(Name = "_Model._SalesShipLine._Ship")]
        public string ShipId { get; set; }
    }

}

