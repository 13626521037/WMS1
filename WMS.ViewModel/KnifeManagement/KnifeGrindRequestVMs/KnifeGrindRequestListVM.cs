using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using WalkingTec.Mvvm.Core;
using WalkingTec.Mvvm.Core.Extensions;
using WMS.Model.KnifeManagement;
using WMS.Model;

namespace WMS.ViewModel.KnifeManagement.KnifeGrindRequestVMs
{
    public partial class KnifeGrindRequestListVM : BasePagedListVM<KnifeGrindRequest_View, KnifeGrindRequestSearcher>
    {
        
        protected override List<GridAction> InitGridAction()
        {
            return new List<GridAction>
            {
            };
        }
 

        protected override IEnumerable<IGridColumn<KnifeGrindRequest_View>> InitGridHeader()
        {
            return new List<GridColumn<KnifeGrindRequest_View>>{
                
                this.MakeGridHeaderAction(width: 200).SetHide(true)
            };
        }

        
        public override IOrderedQueryable<KnifeGrindRequest_View> GetSearchQuery()
        {
            var query = DC.Set<KnifeGrindRequest>()
                                .Select(x => new KnifeGrindRequest_View
                {
				    ID = x.ID,
                                    })
                .OrderBy(x => x.ID);
            return query;
        }

        
    }
    public class KnifeGrindRequest_View: KnifeGrindRequest
    {
        
    }

}