using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using WalkingTec.Mvvm.Core;
using WalkingTec.Mvvm.Core.Extensions;
using Microsoft.EntityFrameworkCore;

using WMS.ViewModel.BaseData.BaseOrganizationVMs;
using WMS.Model.InventoryManagement;
using WMS.Model;
namespace WMS.ViewModel.InventoryManagement.InventoryOtherShipDocTypeVMs
{
    public partial class InventoryOtherShipDocTypeVM : BaseCRUDVM<InventoryOtherShipDocType>
    {
        
        public List<string> InventoryManagementInventoryOtherShipDocTypeFTempSelected { get; set; }

        public InventoryOtherShipDocTypeVM()
        {
            
            SetInclude(x => x.Organization);

        }

        protected override void InitVM()
        {
            

        }

        public override DuplicatedInfo<InventoryOtherShipDocType> SetDuplicatedCheck()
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
