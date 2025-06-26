
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using WalkingTec.Mvvm.Core;
using WalkingTec.Mvvm.Core.Extensions;
using WMS.Model.KnifeManagement;
using WMS.Model;

using WMS.Model.KnifeManagement;


namespace WMS.ViewModel.KnifeManagement.KnifeCombineLineVMs
{
    public partial class KnifeCombineLineKnifeCombineDetailListVM : BasePagedListVM<KnifeCombineLine, KnifeCombineLineDetailSearcher>
    {
        
        protected override List<GridAction> InitGridAction()
        {
            return new List<GridAction>
            {
            };
        }
 
        protected override IEnumerable<IGridColumn<KnifeCombineLine>> InitGridHeader()
        {
            return new List<GridColumn<KnifeCombineLine>>{
                
                this.MakeGridHeader(x => x.KnifeId).SetEditType(EditTypeEnum.ComboBox,DC.Set<Knife>().GetSelectListItems(Wtm, x => x.KnifeNo,SortByName:true)).SetTitle(@Localizer["Page.刀具"].Value),

            };
        }

        
        public override IOrderedQueryable<KnifeCombineLine> GetSearchQuery()
        {
                
            var id = (Guid?)Searcher.KnifeCombineId.ConvertValue(typeof(Guid?));
            if (id == null)
                return new List<KnifeCombineLine>().AsQueryable().OrderBy(x => x.ID);
            var query = DC.Set<KnifeCombineLine>()
                .Where(x => id == x.KnifeCombineId)

                .OrderBy(x => x.ID);
            return query;
        }

    }

    public partial class KnifeCombineLineDetailSearcher : BaseSearcher
    {
        
        [Display(Name = "_Model._KnifeCombineLine._KnifeCombine")]
        public string KnifeCombineId { get; set; }
    }

}

