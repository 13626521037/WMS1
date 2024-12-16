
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

namespace WMS.ViewModel.BaseData.BaseInventoryVMs
{
    public partial class BaseInventoryBatchVM : BaseBatchVM<BaseInventory, BaseInventory_BatchEdit>
    {
        public BaseInventoryBatchVM()
        {
            ListVM = new BaseInventoryListVM();
            LinkedVM = new BaseInventory_BatchEdit();
        }

        public override bool DoBatchEdit()
        {
            
            return base.DoBatchEdit();
        }
    }

	/// <summary>
    /// Class to define batch edit fields
    /// </summary>
    public class BaseInventory_BatchEdit : BaseVM
    {

        
        public List<string> BaseDataBaseInventoryBTempSelected { get; set; }
        [Display(Name = "_Model._BaseInventory._ItemMaster")]
        public Guid? ItemMasterId { get; set; }
        [Display(Name = "_Model._BaseInventory._WhLocation")]
        public Guid? WhLocationId { get; set; }
        [Display(Name = "_Model._BaseInventory._BatchNumber")]
        public string BatchNumber { get; set; }
        [Display(Name = "_Model._BaseInventory._SerialNumber")]
        public string SerialNumber { get; set; }
        [Display(Name = "_Model._BaseInventory._Seiban")]
        public string Seiban { get; set; }
        [Display(Name = "_Model._BaseInventory._Qty")]
        public decimal? Qty { get; set; }
        [Display(Name = "_Model._BaseInventory._IsAbandoned")]
        public bool? IsAbandoned { get; set; }
        [Display(Name = "_Model._BaseInventory._ItemSourceType")]
        public int? ItemSourceType { get; set; }
        [Display(Name = "_Model._BaseInventory._FrozenStatus")]
        public FrozenStatusEnum? FrozenStatus { get; set; }

        protected override void InitVM()
        {
           
        }
    }

}