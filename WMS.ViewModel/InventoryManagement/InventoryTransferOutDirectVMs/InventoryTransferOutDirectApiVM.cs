using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using WalkingTec.Mvvm.Core;
using WalkingTec.Mvvm.Core.Extensions;
using WMS.Model.InventoryManagement;
using WMS.Model.BaseData;


namespace WMS.ViewModel.InventoryManagement.InventoryTransferOutDirectVMs
{
    public partial class InventoryTransferOutDirectApiVM : BaseCRUDVM<InventoryTransferOutDirect>
    {

        public InventoryTransferOutDirectApiVM()
        {
            //SetInclude(x => x.DocType);
            //SetInclude(x => x.TransInOrganization);
            //SetInclude(x => x.TransInWh);
            //SetInclude(x => x.TransOutWh);
            //SetInclude(x => x.TransOutOrganization);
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
    }
}
