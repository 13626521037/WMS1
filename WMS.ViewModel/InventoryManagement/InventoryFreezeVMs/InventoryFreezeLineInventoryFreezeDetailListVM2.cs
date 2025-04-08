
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


namespace WMS.ViewModel.InventoryManagement.InventoryFreezeLineVMs
{
    public partial class InventoryFreezeLineInventoryFreezeDetailListVM2 : BasePagedListVM<InventoryFreezeLine, InventoryFreezeLineDetailSearcher2>
    {
        
        protected override List<GridAction> InitGridAction()
        {
            return new List<GridAction>
            {
            };
        }
 
        protected override IEnumerable<IGridColumn<InventoryFreezeLine>> InitGridHeader()
        {
            return new List<GridColumn<InventoryFreezeLine>>{
                
                this.MakeGridHeader(x => x.ID).SetEditType(EditTypeEnum.TextBox).SetTitle(@Localizer["Page.ID"].Value),
                this.MakeGridHeader(x => x.BaseInventoryId).SetEditType(EditTypeEnum.ComboBox,DC.Set<BaseInventory>().GetSelectListItems(Wtm, x => x.BatchNumber,SortByName:true)).SetTitle(@Localizer["Page.库存信息"].Value),
                this.MakeGridHeader(x => x.Qty).SetEditType(EditTypeEnum.TextBox).SetTitle(@Localizer["Page.数量"].Value),
                this.MakeGridHeader(x => x.Memo).SetEditType(EditTypeEnum.TextBox).SetTitle(@Localizer["_Admin.Remark"].Value),

            };
        }

        
        public override IOrderedQueryable<InventoryFreezeLine> GetSearchQuery()
        {
                
            var id = (Guid?)Searcher.InventoryFreezeId.ConvertValue(typeof(Guid?));
            if (id == null)
                return new List<InventoryFreezeLine>().AsQueryable().OrderBy(x => x.ID);
            var query = DC.Set<InventoryFreezeLine>()
                .Where(x => id == x.InventoryFreezeId)

                .OrderBy(x => x.ID);
            return query;
        }

    }

    public partial class InventoryFreezeLineDetailSearcher2 : BaseSearcher
    {
        
        [Display(Name = "_Model._InventoryFreezeLine._InventoryFreeze")]
        public string InventoryFreezeId { get; set; }
    }

}

