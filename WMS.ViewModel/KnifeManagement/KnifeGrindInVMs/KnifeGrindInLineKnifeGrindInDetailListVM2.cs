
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
using WMS.ViewModel.KnifeManagement.KnifeCombineLineVMs;
using WMS.Util;


namespace WMS.ViewModel.KnifeManagement.KnifeGrindInLineVMs
{
    public partial class KnifeGrindInLineKnifeGrindInDetailListVM2 : BasePagedListVM<KnifeGrindInLineDetail_View, KnifeGrindInLineDetailSearcher2>
    {
        
        protected override List<GridAction> InitGridAction()
        {
            return new List<GridAction>
            {
            };
        }
 
        protected override IEnumerable<IGridColumn<KnifeGrindInLineDetail_View>> InitGridHeader()
        {
            return new List<GridColumn<KnifeGrindInLineDetail_View>>{
                
                this.MakeGridHeader(x => x.KnifeNo).SetTitle("刀号"),
                this.MakeGridHeader(x => x.BarCode).SetTitle("条码").SetWidth(250),

            };
        }

        
        public override IOrderedQueryable<KnifeGrindInLineDetail_View> GetSearchQuery()
        {
                
            var id = (Guid?)Searcher.KnifeGrindInId.ConvertValue(typeof(Guid?));
            if (id == null)
                return new List<KnifeGrindInLineDetail_View>().AsQueryable().OrderBy(x => x.ID);
            var query = DC.Set<KnifeGrindInLine>()
                .Where(x => id == x.KnifeGrindInId)
                .Select(x => new KnifeGrindInLineDetail_View
                {
                     KnifeNo = x.Knife.KnifeNo,
                     BarCode = Common.AddBarCodeDialog($"5@{x.Knife.ItemMaster.Code}@1@{x.Knife.KnifeNo}"),
                })
               .OrderBy(x => x.KnifeNo);
            return query;
        }

    }

    public partial class KnifeGrindInLineDetailSearcher2 : BaseSearcher
    {
        
        [Display(Name = "_Model._KnifeGrindInLine._KnifeGrindIn")]
        public string KnifeGrindInId { get; set; }
    }
    public class KnifeGrindInLineDetail_View : KnifeGrindInLine
    {

        public string KnifeNo { get; set; }
        public string BarCode { get; set; }

    }
}

