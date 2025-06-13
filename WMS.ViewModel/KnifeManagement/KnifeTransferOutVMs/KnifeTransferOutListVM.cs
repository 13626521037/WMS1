using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using WalkingTec.Mvvm.Core;
using WalkingTec.Mvvm.Core.Extensions;
using WMS.Model.KnifeManagement;
using WMS.Model;

namespace WMS.ViewModel.KnifeManagement.KnifeTransferOutVMs
{
    public partial class KnifeTransferOutListVM : BasePagedListVM<KnifeTransferOut_View, KnifeTransferOutSearcher>
    {
        
        protected override List<GridAction> InitGridAction()
        {
            return new List<GridAction>
            {
            };
        }
 

        protected override IEnumerable<IGridColumn<KnifeTransferOut_View>> InitGridHeader()
        {
            return new List<GridColumn<KnifeTransferOut_View>>{
                
                this.MakeGridHeaderAction(width: 200).SetHide(true)
            };
        }

        
        public override IOrderedQueryable<KnifeTransferOut_View> GetSearchQuery()
        {
            var query = DC.Set<KnifeTransferOut>()
                                .Select(x => new KnifeTransferOut_View
                {
				    ID = x.ID,
                                    })
                .OrderBy(x => x.ID);
            return query;
        }

        
    }
    public class KnifeTransferOut_View: KnifeTransferOut
    {
        
    }

}