using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using WalkingTec.Mvvm.Core;
using WalkingTec.Mvvm.Core.Extensions;
using WMS.Model.InventoryManagement;
using WMS.Model.BaseData;


namespace WMS.ViewModel.InventoryManagement.InventoryOtherShipVMs
{
    public partial class InventoryOtherShipApiVM : BaseCRUDVM<InventoryOtherShip>
    {

        public InventoryOtherShipApiVM()
        {
            SetInclude(x => x.DocType);
            SetInclude(x => x.BenefitOrganization);
            SetInclude(x => x.BenefitDepartment);
            SetInclude(x => x.BenefitPerson);
            SetInclude(x => x.Wh);
            SetInclude(x => x.OwnerOrganization);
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
