using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using WalkingTec.Mvvm.Core;
using WalkingTec.Mvvm.Core.Extensions;
using Microsoft.EntityFrameworkCore;

using WMS.ViewModel.BaseData.BaseItemMasterVMs;
using WMS.ViewModel.BaseData.BaseWhLocationVMs;
using WMS.Model.BaseData;
using WMS.Model;
namespace WMS.ViewModel.BaseData.BaseInventoryVMs
{
    public partial class BaseInventoryVM : BaseCRUDVM<BaseInventory>
    {
        
        public List<string> BaseDataBaseInventoryFTempSelected { get; set; }

        public BaseInventoryVM()
        {
            
            SetInclude(x => x.ItemMaster);
            SetInclude(x => x.WhLocation.WhArea.WareHouse);

        }

        protected override void InitVM()
        {
            

        }

        public override DuplicatedInfo<BaseInventory> SetDuplicatedCheck()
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
