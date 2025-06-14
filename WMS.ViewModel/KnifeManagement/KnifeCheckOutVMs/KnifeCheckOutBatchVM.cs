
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

namespace WMS.ViewModel.KnifeManagement.KnifeCheckOutVMs
{
    public partial class KnifeCheckOutBatchVM : BaseBatchVM<KnifeCheckOut, KnifeCheckOut_BatchEdit>
    {
        public KnifeCheckOutBatchVM()
        {
            ListVM = new KnifeCheckOutListVM();
            LinkedVM = new KnifeCheckOut_BatchEdit();
        }

        public override bool DoBatchEdit()
        {
            
            return base.DoBatchEdit();
        }
    }

	/// <summary>
    /// Class to define batch edit fields
    /// </summary>
    public class KnifeCheckOut_BatchEdit : BaseVM
    {

        
        public List<string> KnifeManagementKnifeCheckOutBTempSelected { get; set; }

        protected override void InitVM()
        {
           
        }
    }

}