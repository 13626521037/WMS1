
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


namespace WMS.ViewModel.KnifeManagement.KnifeCheckInLineVMs
{
    public partial class KnifeCheckInLineKnifeCheckInDetailListVM2 : BasePagedListVM<KnifeCheckInLine, KnifeCheckInLineDetailSearcher2>
    {
        
        protected override List<GridAction> InitGridAction()
        {
            return new List<GridAction>
            {
            };
        }
 
        protected override IEnumerable<IGridColumn<KnifeCheckInLine>> InitGridHeader()
        {
            return new List<GridColumn<KnifeCheckInLine>>{
                
                this.MakeGridHeader(x => x.KnifeId).SetEditType(EditTypeEnum.ComboBox,DC.Set<Knife>().GetSelectListItems(Wtm, x => x.KnifeNo,SortByName:true)).SetTitle(@Localizer["Page.刀具"].Value),

            };
        }

        
        public override IOrderedQueryable<KnifeCheckInLine> GetSearchQuery()
        {
                
            var id = (Guid?)Searcher.KnifeCheckInId.ConvertValue(typeof(Guid?));
            if (id == null)
                return new List<KnifeCheckInLine>().AsQueryable().OrderBy(x => x.ID);
            var query = DC.Set<KnifeCheckInLine>()
                .Where(x => id == x.KnifeCheckInId)

                .OrderBy(x => x.ID);
            return query;
        }

    }

    public partial class KnifeCheckInLineDetailSearcher2 : BaseSearcher
    {
        
        [Display(Name = "_Model._KnifeCheckInLine._KnifeCheckIn")]
        public string KnifeCheckInId { get; set; }
    }

}

