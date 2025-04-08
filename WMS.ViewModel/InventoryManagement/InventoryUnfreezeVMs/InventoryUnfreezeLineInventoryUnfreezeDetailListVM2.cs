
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


namespace WMS.ViewModel.InventoryManagement.InventoryUnfreezeLineVMs
{
    public partial class InventoryUnfreezeLineInventoryUnfreezeDetailListVM2 : BasePagedListVM<InventoryUnfreezeLine, InventoryUnfreezeLineDetailSearcher2>
    {
        
        protected override List<GridAction> InitGridAction()
        {
            return new List<GridAction>
            {
            };
        }
 
        protected override IEnumerable<IGridColumn<InventoryUnfreezeLine>> InitGridHeader()
        {
            return new List<GridColumn<InventoryUnfreezeLine>>{
                
                this.MakeGridHeader(x => x.ID).SetEditType(EditTypeEnum.TextBox).SetTitle(@Localizer["Page.ID"].Value),
                this.MakeGridHeader(x => x.BaseInventoryId).SetEditType(EditTypeEnum.ComboBox,DC.Set<BaseInventory>().GetSelectListItems(Wtm, x => x.BatchNumber,SortByName:true)).SetTitle(@Localizer["Page.库存信息"].Value),
                this.MakeGridHeader(x => x.Qty).SetEditType(EditTypeEnum.TextBox).SetTitle(@Localizer["Page.数量"].Value),
                this.MakeGridHeader(x => x.Memo).SetEditType(EditTypeEnum.TextBox).SetTitle(@Localizer["_Admin.Remark"].Value),

            };
        }

        
        public override IOrderedQueryable<InventoryUnfreezeLine> GetSearchQuery()
        {
                
            var id = (Guid?)Searcher.InventoryUnfreezeId.ConvertValue(typeof(Guid?));
            if (id == null)
                return new List<InventoryUnfreezeLine>().AsQueryable().OrderBy(x => x.ID);
            var query = DC.Set<InventoryUnfreezeLine>()
                .Where(x => id == x.InventoryUnfreezeId)

                .OrderBy(x => x.ID);
            return query;
        }

    }

    public partial class InventoryUnfreezeLineDetailSearcher2 : BaseSearcher
    {
        
        [Display(Name = "_Model._InventoryUnfreezeLine._InventoryUnfreeze")]
        public string InventoryUnfreezeId { get; set; }
    }

}

