using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using WalkingTec.Mvvm.Core;
using WalkingTec.Mvvm.Core.Extensions;
using Microsoft.EntityFrameworkCore;

using WMS.ViewModel.BaseData.BaseOrganizationVMs;
using WMS.ViewModel.BaseData.BaseCustomerVMs;
using WMS.Model.SalesManagement;
using WMS.Model;
namespace WMS.ViewModel.SalesManagement.SalesRMAVMs
{
    public partial class SalesRMAVM : BaseCRUDVM<SalesRMA>
    {
        
        public List<string> SalesManagementSalesRMAFTempSelected { get; set; }

        public SalesRMAVM()
        {
            
            SetInclude(x => x.Organization);
            SetInclude(x => x.Customer);

        }

        protected override void InitVM()
        {
            

        }

        public override DuplicatedInfo<SalesRMA> SetDuplicatedCheck()
        {
            var rv = CreateFieldsInfo(SimpleField(x => x.DocNo));
            return rv;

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
