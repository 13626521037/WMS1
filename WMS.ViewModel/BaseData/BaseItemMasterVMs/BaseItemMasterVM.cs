using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using WalkingTec.Mvvm.Core;
using WalkingTec.Mvvm.Core.Extensions;
using Microsoft.EntityFrameworkCore;

using WMS.ViewModel.BaseData.BaseOrganizationVMs;
using WMS.ViewModel.BaseData.BaseItemCategoryVMs;
using WMS.ViewModel.BaseData.BaseUnitVMs;
using WMS.ViewModel.BaseData.BaseDepartmentVMs;
using WMS.ViewModel.BaseData.BaseWareHouseVMs;
using WMS.ViewModel.BaseData.BaseAnalysisTypeVMs;
using WMS.Model.BaseData;
using WMS.Model;
namespace WMS.ViewModel.BaseData.BaseItemMasterVMs
{
    public partial class BaseItemMasterVM : BaseCRUDVM<BaseItemMaster>
    {
        
        public List<string> BaseDataBaseItemMasterFTempSelected { get; set; }

        public BaseItemMasterVM()
        {
            
            SetInclude(x => x.Organization);
            SetInclude(x => x.ItemCategory);
            SetInclude(x => x.StockUnit);
            SetInclude(x => x.ProductionOrg);
            SetInclude(x => x.ProductionDept);
            SetInclude(x => x.Wh);
            SetInclude(x => x.AnalysisType);

        }

        protected override void InitVM()
        {
            

        }

        public override DuplicatedInfo<BaseItemMaster> SetDuplicatedCheck()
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
