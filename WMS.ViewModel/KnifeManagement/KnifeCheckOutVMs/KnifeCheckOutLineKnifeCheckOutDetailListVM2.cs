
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
using WMS.ViewModel.KnifeManagement.KnifeCheckOutLineVMs;
using WMS.Util;


namespace WMS.ViewModel.KnifeManagement.KnifeCheckOutLineVMs
{
    public partial class KnifeCheckOutLineKnifeCheckOutDetailListVM2 : BasePagedListVM<KnifeCheckOutLineDetail_View, KnifeCheckOutLineDetailSearcher2>
    {
        
        protected override List<GridAction> InitGridAction()
        {
            return new List<GridAction>
            {
            };
        }
 
        protected override IEnumerable<IGridColumn<KnifeCheckOutLineDetail_View>> InitGridHeader()
        {
            return new List<GridColumn<KnifeCheckOutLineDetail_View>>{


                this.MakeGridHeader(x => x.KnifeNo).SetTitle("刀号").SetWidth(120),
                this.MakeGridHeader(x => x.BarCode).SetTitle("条码").SetWidth(250),
                this.MakeGridHeader(x => x.KnifeCheckOutLine_FromWhLocation).SetTitle("领用库位").SetWidth(250),
            };
        }

        
        public override IOrderedQueryable<KnifeCheckOutLineDetail_View> GetSearchQuery()
        {
                
            var id = (Guid?)Searcher.KnifeCheckOutId.ConvertValue(typeof(Guid?));
            if (id == null)
                return new List<KnifeCheckOutLineDetail_View>().AsQueryable().OrderBy(x => x.ID);
            var query = DC.Set<KnifeCheckOutLine>()
                .Where(x => id == x.KnifeCheckOutId)
                 .Select(x => new KnifeCheckOutLineDetail_View
                 {
                     KnifeNo = x.Knife.KnifeNo,
                     BarCode = Common.AddBarCodeDialog($"5@{x.Knife.ItemMaster.Code}@1@{x.Knife.KnifeNo}"),
                     KnifeCheckOutLine_FromWhLocation = x.FromWhLocation.Name,
                 })
                .OrderBy(x => x.KnifeNo);
            return query;
        }

    }

    public partial class KnifeCheckOutLineDetailSearcher2 : BaseSearcher
    {
        
        [Display(Name = "_Model._KnifeCheckOutLine._KnifeCheckOut")]
        public string KnifeCheckOutId { get; set; }
    }
    public class KnifeCheckOutLineDetail_View : KnifeCheckOutLine
    {

        public string KnifeNo { get; set; }
        public string BarCode { get; set; }
        public string KnifeCheckOutLine_FromWhLocation { get; set; }

    }
}

