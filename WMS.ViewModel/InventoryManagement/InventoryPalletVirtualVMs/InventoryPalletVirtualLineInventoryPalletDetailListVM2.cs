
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
using Microsoft.EntityFrameworkCore;


namespace WMS.ViewModel.InventoryManagement.InventoryPalletVirtualLineVMs
{
    public partial class InventoryPalletVirtualLineInventoryPalletDetailListVM2 : BasePagedListVM<InventoryPalletVirtualLine, InventoryPalletVirtualLineDetailSearcher2>
    {
        
        protected override List<GridAction> InitGridAction()
        {
            return new List<GridAction>
            {
            };
        }
 
        protected override IEnumerable<IGridColumn<InventoryPalletVirtualLine>> InitGridHeader()
        {
            return new List<GridColumn<InventoryPalletVirtualLine>>{
                
                this.MakeGridHeader(x => x.ID,width: 100).SetTitle(@Localizer["Page.ID"].Value),   //.SetEditType(EditTypeEnum.TextBox)
                this.MakeGridHeader(x => x.DocLineNo, width: 80).SetTitle(@Localizer["Sys.RowIndex"].Value),   // .SetEditType(EditTypeEnum.TextBox)
                this.MakeGridHeader(x => x.BaseInventory.ItemMaster.Code, width:90).SetTitle("料号"),    // .SetEditType(EditTypeEnum.ComboBox,DC.Set<BaseInventory>().GetSelectListItems(Wtm, x => x.BatchNumber,SortByName:true))
                this.MakeGridHeader(x => x.BaseInventory.SerialNumber, width:150).SetTitle("序列号"),    // .SetEditType(EditTypeEnum.ComboBox,DC.Set<BaseInventory>().GetSelectListItems(Wtm, x => x.BatchNumber,SortByName:true))
                this.MakeGridHeader(x => x.BaseInventory.BatchNumber, width:150).SetTitle("批号"),
                this.MakeGridHeader(x => x.BaseInventory.Seiban, width:120).SetTitle("番号"),
                this.MakeGridHeader(x => x.Memo).SetTitle(@Localizer["_Admin.Remark"].Value),   // .SetEditType(EditTypeEnum.TextBox)

            };
        }

        
        public override IOrderedQueryable<InventoryPalletVirtualLine> GetSearchQuery()
        {
                
            var id = (Guid?)Searcher.InventoryPalletId.ConvertValue(typeof(Guid?));
            if (id == null)
                return new List<InventoryPalletVirtualLine>().AsQueryable().OrderBy(x => x.ID);
            var query = DC.Set<InventoryPalletVirtualLine>()
                .Where(x => id == x.InventoryPalletId)
                .Include(x => x.BaseInventory.ItemMaster)
                .OrderBy(x=>x.DocLineNo);
            return query;
        }

    }

    public partial class InventoryPalletVirtualLineDetailSearcher2 : BaseSearcher
    {
        
        [Display(Name = "_Model._InventoryPalletVirtualLine._InventoryPallet")]
        public string InventoryPalletId { get; set; }
    }

}

