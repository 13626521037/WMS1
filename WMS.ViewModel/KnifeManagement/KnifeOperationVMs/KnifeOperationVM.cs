using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using WalkingTec.Mvvm.Core;
using WalkingTec.Mvvm.Core.Extensions;
using Microsoft.EntityFrameworkCore;

using WMS.Model.KnifeManagement;
using WMS.Model;
namespace WMS.ViewModel.KnifeManagement.KnifeOperationVMs
{
    public partial class KnifeOperationVM : BaseCRUDVM<KnifeOperation>
    {
        
        public List<string> KnifeManagementKnifeOperationFTempSelected { get; set; }

        public KnifeOperationVM()
        {

            SetInclude(x => x.Knife);
            SetInclude(x => x.OperationBy);
            SetInclude(x => x.HandledBy);
            SetInclude(x => x.WhLocation);

        }


        protected override void InitVM()
        {
            
        }

        public override DuplicatedInfo<KnifeOperation> SetDuplicatedCheck()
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
