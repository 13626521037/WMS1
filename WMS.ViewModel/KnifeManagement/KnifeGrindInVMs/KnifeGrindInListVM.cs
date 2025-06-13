using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using WalkingTec.Mvvm.Core;
using WalkingTec.Mvvm.Core.Extensions;
using WMS.Model.KnifeManagement;
using WMS.Model;

namespace WMS.ViewModel.KnifeManagement.KnifeGrindInVMs
{
    public partial class KnifeGrindInListVM : BasePagedListVM<KnifeGrindIn_View, KnifeGrindInSearcher>
    {
        
        protected override List<GridAction> InitGridAction()
        {
            return new List<GridAction>
            {
            };
        }
 

        protected override IEnumerable<IGridColumn<KnifeGrindIn_View>> InitGridHeader()
        {
            return new List<GridColumn<KnifeGrindIn_View>>{
                
                this.MakeGridHeaderAction(width: 200).SetHide(true)
            };
        }

        
        public override IOrderedQueryable<KnifeGrindIn_View> GetSearchQuery()
        {
            var query = DC.Set<KnifeGrindIn>()
                                .Select(x => new KnifeGrindIn_View
                {
				    ID = x.ID,
                                    })
                .OrderBy(x => x.ID);
            return query;
        }

        
    }
    public class KnifeGrindIn_View: KnifeGrindIn
    {
        
    }

}