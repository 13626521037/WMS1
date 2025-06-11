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
namespace WMS.ViewModel.InventoryManagement.InventoryTransferOutDirectDocTypeVMs
{
    public partial class InventoryTransferOutDirectDocTypeVM : BaseCRUDVM<InventoryTransferOutDirectDocType>
    {
        
        public List<string> InventoryManagementInventoryTransferOutDirectDocTypeFTempSelected { get; set; }

        public InventoryTransferOutDirectDocTypeVM()
        {
            
            SetInclude(x => x.Organization);

        }

        protected override void InitVM()
        {
            

        }

        public override DuplicatedInfo<InventoryTransferOutDirectDocType> SetDuplicatedCheck()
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
