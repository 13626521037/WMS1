using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using WalkingTec.Mvvm.Core;
using WalkingTec.Mvvm.Core.Extensions;
using WMS.Model.KnifeManagement;
using WMS.Model;


namespace WMS.ViewModel.KnifeManagement.KnifeCheckOutVMs
{
    public partial class KnifeCheckOutApiTemplateVM : BaseTemplateVM
    {
        [Display(Name = "_Model._KnifeCheckOut._DocType")]
        public ExcelPropety DocType_Excel = ExcelPropety.CreateProperty<KnifeCheckOut>(x => x.DocType);
        [Display(Name = "_Model._KnifeCheckOut._DocNo")]
        public ExcelPropety DocNo_Excel = ExcelPropety.CreateProperty<KnifeCheckOut>(x => x.DocNo);
        [Display(Name = "_Model._KnifeCheckOut._CheckOutBy")]
        public ExcelPropety CheckOutBy_Excel = ExcelPropety.CreateProperty<KnifeCheckOut>(x => x.CheckOutBy);
        [Display(Name = "_Model._KnifeCheckOut._Status")]
        public ExcelPropety Status_Excel = ExcelPropety.CreateProperty<KnifeCheckOut>(x => x.Status);
        [Display(Name = "_Model._KnifeCheckOut._ApprovedTime")]
        public ExcelPropety ApprovedTime_Excel = ExcelPropety.CreateProperty<KnifeCheckOut>(x => x.ApprovedTime);

	    protected override void InitVM()
        {
        }

    }

    public class KnifeCheckOutApiImportVM : BaseImportVM<KnifeCheckOutApiTemplateVM, KnifeCheckOut>
    {

    }

}
