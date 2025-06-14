using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using WalkingTec.Mvvm.Core;
using WalkingTec.Mvvm.Core.Extensions;
using WMS.Model.KnifeManagement;


namespace WMS.ViewModel.KnifeManagement.KnifeCheckOutVMs
{
    public partial class KnifeCheckOutApiBatchVM : BaseBatchVM<KnifeCheckOut, KnifeCheckOutApi_BatchEdit>
    {
        public KnifeCheckOutApiBatchVM()
        {
            ListVM = new KnifeCheckOutApiListVM();
            LinkedVM = new KnifeCheckOutApi_BatchEdit();
        }

    }

	/// <summary>
    /// Class to define batch edit fields
    /// </summary>
    public class KnifeCheckOutApi_BatchEdit : BaseVM
    {

        protected override void InitVM()
        {
        }

    }

}
