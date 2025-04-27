
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using WalkingTec.Mvvm.Core;
using WalkingTec.Mvvm.Core.Extensions;
using Microsoft.EntityFrameworkCore;
using WMS.Model.BaseData;
using WMS.Model;

namespace WMS.ViewModel.BaseData.BaseBarCodeVMs
{
    public partial class BaseBarCodeBatchVM : BaseBatchVM<BaseBarCode, BaseBarCode_BatchEdit>
    {
        public BaseBarCodeBatchVM()
        {
            ListVM = new BaseBarCodeListVM();
            LinkedVM = new BaseBarCode_BatchEdit();
        }

        public override bool DoBatchEdit()
        {
            
            return base.DoBatchEdit();
        }
    }

	/// <summary>
    /// Class to define batch edit fields
    /// </summary>
    public class BaseBarCode_BatchEdit : BaseVM
    {

        
        public List<string> BaseDataBaseBarCodeBTempSelected { get; set; }
        [Display(Name = "_Model._BaseBarCode._DocNo")]
        public string DocNo { get; set; }
        [Display(Name = "_Model._BaseBarCode._Code")]
        public string Code { get; set; }
        [Display(Name = "_Model._BaseBarCode._Item")]
        public Guid? ItemId { get; set; }
        [Display(Name = "_Model._BaseBarCode._Qty")]
        public decimal? Qty { get; set; }
        [Display(Name = "_Model._BaseBarCode._CustomerCode")]
        public string CustomerCode { get; set; }
        [Display(Name = "_Model._BaseBarCode._CustomerName")]
        public string CustomerName { get; set; }
        [Display(Name = "_Model._BaseBarCode._CustomerNameFirstLetter")]
        public string CustomerNameFirstLetter { get; set; }
        [Display(Name = "_Model._BaseBarCode._Seiban")]
        public string Seiban { get; set; }
        [Display(Name = "_Model._BaseBarCode._ExtendedFields1")]
        public string ExtendedFields1 { get; set; }
        [Display(Name = "_Model._BaseBarCode._ExtendedFields2")]
        public string ExtendedFields2 { get; set; }
        [Display(Name = "_Model._BaseBarCode._ExtendedFields3")]
        public string ExtendedFields3 { get; set; }
        [Display(Name = "_Model._BaseBarCode._ExtendedFields4")]
        public string ExtendedFields4 { get; set; }
        [Display(Name = "_Model._BaseBarCode._ExtendedFields5")]
        public string ExtendedFields5 { get; set; }
        [Display(Name = "_Model._BaseBarCode._ExtendedFields6")]
        public string ExtendedFields6 { get; set; }
        [Display(Name = "_Model._BaseBarCode._ExtendedFields7")]
        public string ExtendedFields7 { get; set; }
        [Display(Name = "_Model._BaseBarCode._ExtendedFields8")]
        public string ExtendedFields8 { get; set; }
        [Display(Name = "_Model._BaseBarCode._ExtendedFields9")]
        public string ExtendedFields9 { get; set; }
        [Display(Name = "_Model._BaseBarCode._ExtendedFields10")]
        public string ExtendedFields10 { get; set; }
        [Display(Name = "_Model._BaseBarCode._ExtendedFields11")]
        public string ExtendedFields11 { get; set; }
        [Display(Name = "_Model._BaseBarCode._ExtendedFields12")]
        public string ExtendedFields12 { get; set; }
        [Display(Name = "_Model._BaseBarCode._ExtendedFields13")]
        public string ExtendedFields13 { get; set; }
        [Display(Name = "_Model._BaseBarCode._ExtendedFields14")]
        public string ExtendedFields14 { get; set; }
        [Display(Name = "_Model._BaseBarCode._ExtendedFields15")]
        public string ExtendedFields15 { get; set; }

        protected override void InitVM()
        {
           
        }
    }

}