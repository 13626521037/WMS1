using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using WalkingTec.Mvvm.Core;
using WalkingTec.Mvvm.Core.Extensions;
using Microsoft.EntityFrameworkCore;

using WMS.ViewModel.BaseData.BaseWareHouseVMs;
using WMS.ViewModel.InventoryManagement.InventoryStockTakingLineVMs;
using WMS.ViewModel.InventoryManagement.InventoryStockTakingLocationsVMs;
using WMS.Model.InventoryManagement;
using WMS.Model;
namespace WMS.ViewModel.InventoryManagement.InventoryStockTakingVMs
{
    public partial class InventoryStockTakingVM : BaseCRUDVM<InventoryStockTaking>
    {
        
        public List<string> InventoryManagementInventoryStockTakingFTempSelected { get; set; }
        public InventoryStockTakingLineStockTakingDetailListVM InventoryStockTakingLineStockTakingList { get; set; }
        public InventoryStockTakingLocationsStockTakingDetailListVM InventoryStockTakingLocationsStockTakingList { get; set; }

        public InventoryStockTakingVM()
        {
            
            SetInclude(x => x.Wh);
            InventoryStockTakingLineStockTakingList = new InventoryStockTakingLineStockTakingDetailListVM();
            InventoryStockTakingLineStockTakingList.DetailGridPrix = "Entity.InventoryStockTakingLine_StockTaking";
            InventoryStockTakingLocationsStockTakingList = new InventoryStockTakingLocationsStockTakingDetailListVM();
            InventoryStockTakingLocationsStockTakingList.DetailGridPrix = "Entity.InventoryStockTakingLocations_StockTaking";

        }

        protected override void InitVM()
        {
            
            InventoryStockTakingLineStockTakingList.CopyContext(this);
            InventoryStockTakingLocationsStockTakingList.CopyContext(this);

        }

        public override DuplicatedInfo<InventoryStockTaking> SetDuplicatedCheck()
        {
            return null;

        }

        public override async Task DoAddAsync()        
        {
            
            await base.DoAddAsync();

        }

        public override async Task DoEditAsync(bool updateAllFields = false)
        {
            
            await base.DoEditAsync();

        }

        public override async Task DoDeleteAsync()
        {
            await base.DoDeleteAsync();

        }
    }
}
