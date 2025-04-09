using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using WalkingTec.Mvvm.Core;
using WalkingTec.Mvvm.Core.Extensions;
using WMS.Model.InventoryManagement;
using WMS.Model.BaseData;


namespace WMS.ViewModel.InventoryManagement.InventoryFreezeVMs
{
    public partial class InventoryFreezeApiVM : BaseCRUDVM<InventoryFreeze>
    {

        public InventoryFreezeApiVM()
        {
        }

        protected override void InitVM()
        {
        }

        public override void DoAdd()
        {
            base.DoAdd();
        }

        public override void DoEdit(bool updateAllFields = false)
        {
            base.DoEdit(updateAllFields);
        }

        public override void DoDelete()
        {
            base.DoDelete();
        }

        /// <summary>
        /// 获取所有冻结原因
        /// </summary>
        /// <returns></returns>
        public List<string> GetReasons()
        {
            var para = DC.Set<BaseSysPara>().Where(x => x.Code == "InventoryFreezeReason").FirstOrDefault();
            if (para == null)
            {
                MSD.AddModelError("", "冻结原因未设置，请联系管理员");
                return null;
            }
            return para.Value.Split(',').ToList();
        }
    }
}
