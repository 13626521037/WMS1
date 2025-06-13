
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

namespace WMS.ViewModel.KnifeManagement.KnifeTransferInVMs
{
    public partial class KnifeTransferInBatchVM : BaseBatchVM<KnifeTransferIn, KnifeTransferIn_BatchEdit>
    {
        public KnifeTransferInBatchVM()
        {
            ListVM = new KnifeTransferInListVM();
            LinkedVM = new KnifeTransferIn_BatchEdit();
        }

        public override bool DoBatchEdit()
        {
            
            return base.DoBatchEdit();
        }
    }

	/// <summary>
    /// Class to define batch edit fields
    /// </summary>
    public class KnifeTransferIn_BatchEdit : BaseVM
    {

        
        public List<string> KnifeManagementKnifeTransferInBTempSelected { get; set; }

        protected override void InitVM()
        {
           
        }
    }

}