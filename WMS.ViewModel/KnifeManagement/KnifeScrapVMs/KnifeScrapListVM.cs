using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using WalkingTec.Mvvm.Core;
using WalkingTec.Mvvm.Core.Extensions;
using WMS.Model.KnifeManagement;
using WMS.Model;

namespace WMS.ViewModel.KnifeManagement.KnifeScrapVMs
{
    public partial class KnifeScrapListVM : BasePagedListVM<KnifeScrap_View, KnifeScrapSearcher>
    {
        
        protected override List<GridAction> InitGridAction()
        {
            return new List<GridAction>
            {
            };
        }
 

        protected override IEnumerable<IGridColumn<KnifeScrap_View>> InitGridHeader()
        {
            return new List<GridColumn<KnifeScrap_View>>{
                
                this.MakeGridHeaderAction(width: 200).SetHide(true)
            };
        }

        
        public override IOrderedQueryable<KnifeScrap_View> GetSearchQuery()
        {
            var query = DC.Set<KnifeScrap>()
                                .Select(x => new KnifeScrap_View
                {
				    ID = x.ID,
                                    })
                .OrderBy(x => x.ID);
            return query;
        }

        
    }
    public class KnifeScrap_View: KnifeScrap
    {
        
    }

}