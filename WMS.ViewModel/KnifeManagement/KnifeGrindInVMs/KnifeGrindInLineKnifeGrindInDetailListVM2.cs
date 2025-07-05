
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


namespace WMS.ViewModel.KnifeManagement.KnifeGrindInLineVMs
{
    public partial class KnifeGrindInLineKnifeGrindInDetailListVM2 : BasePagedListVM<KnifeGrindInLine, KnifeGrindInLineDetailSearcher2>
    {
        
        protected override List<GridAction> InitGridAction()
        {
            return new List<GridAction>
            {
            };
        }
 
        protected override IEnumerable<IGridColumn<KnifeGrindInLine>> InitGridHeader()
        {
            return new List<GridColumn<KnifeGrindInLine>>{
                
                this.MakeGridHeader(x => x.KnifeId).SetEditType(EditTypeEnum.ComboBox,DC.Set<Knife>().GetSelectListItems(Wtm, x => x.KnifeNo,SortByName:true)).SetTitle(@Localizer["Page.刀具"].Value),

            };
        }

        
        public override IOrderedQueryable<KnifeGrindInLine> GetSearchQuery()
        {
                
            var id = (Guid?)Searcher.KnifeGrindInId.ConvertValue(typeof(Guid?));
            if (id == null)
                return new List<KnifeGrindInLine>().AsQueryable().OrderBy(x => x.ID);
            var query = DC.Set<KnifeGrindInLine>()
                .Where(x => id == x.KnifeGrindInId)

                .OrderBy(x => x.ID);
            return query;
        }

    }

    public partial class KnifeGrindInLineDetailSearcher2 : BaseSearcher
    {
        
        [Display(Name = "_Model._KnifeGrindInLine._KnifeGrindIn")]
        public string KnifeGrindInId { get; set; }
    }

}

