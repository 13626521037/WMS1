
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using WalkingTec.Mvvm.Core;
using WalkingTec.Mvvm.Core.Extensions;
using Microsoft.EntityFrameworkCore;
using WMS.Model.KnifeManagement;
using WMS.Model;

namespace WMS.ViewModel.KnifeManagement.KnifeCheckInVMs
{
    public partial class KnifeCheckInBatchVM : BaseBatchVM<KnifeCheckIn, KnifeCheckIn_BatchEdit>
    {
        public KnifeCheckInBatchVM()
        {
            ListVM = new KnifeCheckInListVM();
            LinkedVM = new KnifeCheckIn_BatchEdit();
        }

        public override bool DoBatchEdit()
        {
            
            return base.DoBatchEdit();
        }
    }

	/// <summary>
    /// Class to define batch edit fields
    /// </summary>
    public class KnifeCheckIn_BatchEdit : BaseVM
    {

        
        public List<string> KnifeManagementKnifeCheckInBTempSelected { get; set; }

        protected override void InitVM()
        {
           
        }
    }

}