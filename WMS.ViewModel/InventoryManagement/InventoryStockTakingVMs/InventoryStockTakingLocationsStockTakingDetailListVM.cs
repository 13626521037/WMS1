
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


namespace WMS.ViewModel.InventoryManagement.InventoryStockTakingLocationsVMs
{
    public partial class InventoryStockTakingLocationsStockTakingDetailListVM : BasePagedListVM<InventoryStockTakingLocations, InventoryStockTakingLocationsDetailSearcher>
    {
        
        protected override List<GridAction> InitGridAction()
        {
            return new List<GridAction>
            {
            };
        }
 
        protected override IEnumerable<IGridColumn<InventoryStockTakingLocations>> InitGridHeader()
        {
            return new List<GridColumn<InventoryStockTakingLocations>>{
                
                this.MakeGridHeader(x => x.ID).SetEditType(EditTypeEnum.TextBox).SetTitle(@Localizer["Page.ID"].Value),
                this.MakeGridHeader(x => x.LocationId).SetEditType(EditTypeEnum.ComboBox,DC.Set<BaseWhLocation>().GetSelectListItems(Wtm, x => x.Code,SortByName:true)).SetTitle(@Localizer["Page.库位"].Value),

            };
        }

        
        public override IOrderedQueryable<InventoryStockTakingLocations> GetSearchQuery()
        {
                
            var id = (Guid?)Searcher.StockTakingId.ConvertValue(typeof(Guid?));
            if (id == null)
                return new List<InventoryStockTakingLocations>().AsQueryable().OrderBy(x => x.ID);
            var query = DC.Set<InventoryStockTakingLocations>()
                .Where(x => id == x.StockTakingId)

                .OrderBy(x => x.ID);
            return query;
        }

    }

    public partial class InventoryStockTakingLocationsDetailSearcher : BaseSearcher
    {
        
        [Display(Name = "_Model._InventoryStockTakingLocations._StockTaking")]
        public string StockTakingId { get; set; }
    }

}

