using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using WalkingTec.Mvvm.Core;
using WalkingTec.Mvvm.Core.Extensions;
using Microsoft.EntityFrameworkCore;

using WMS.ViewModel.BaseData.BaseOrganizationVMs;
using WMS.ViewModel.BaseData.BaseAnalysisTypeVMs;
using WMS.ViewModel.BaseData.BaseDepartmentVMs;
using WMS.Model.BaseData;
using WMS.Model;
namespace WMS.ViewModel.BaseData.BaseItemCategoryVMs
{
    public partial class BaseItemCategoryVM : BaseCRUDVM<BaseItemCategory>
    {
        
        public List<string> BaseDataBaseItemCategoryFTempSelected { get; set; }

        public BaseItemCategoryVM()
        {
            
            SetInclude(x => x.Organization);
            SetInclude(x => x.AnalysisType);
            SetInclude(x => x.Department);

        }

        protected override void InitVM()
        {
            

        }

        public override DuplicatedInfo<BaseItemCategory> SetDuplicatedCheck()
        {
            var rv = CreateFieldsInfo(SimpleField(x => x.OrganizationId), SimpleField(x => x.Code));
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
