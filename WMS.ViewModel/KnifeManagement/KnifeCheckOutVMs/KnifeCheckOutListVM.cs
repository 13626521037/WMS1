using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using WalkingTec.Mvvm.Core;
using WalkingTec.Mvvm.Core.Extensions;
using WMS.Model.KnifeManagement;
using WMS.Model;

namespace WMS.ViewModel.KnifeManagement.KnifeCheckOutVMs
{
    public partial class KnifeCheckOutListVM : BasePagedListVM<KnifeCheckOut_View, KnifeCheckOutSearcher>
    {
        
        protected override List<GridAction> InitGridAction()
        {
            return new List<GridAction>
            {
            };
        }
 

        protected override IEnumerable<IGridColumn<KnifeCheckOut_View>> InitGridHeader()
        {
            return new List<GridColumn<KnifeCheckOut_View>>{
                
                this.MakeGridHeaderAction(width: 200).SetHide(true)
            };
        }

        
        public override IOrderedQueryable<KnifeCheckOut_View> GetSearchQuery()
        {
            var query = DC.Set<KnifeCheckOut>()
                                .Select(x => new KnifeCheckOut_View
                {
				    ID = x.ID,
                                    })
                .OrderBy(x => x.ID);
            return query;
        }

        
    }
    public class KnifeCheckOut_View: KnifeCheckOut
    {
        
    }

}