using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WalkingTec.Mvvm.Core;
using WalkingTec.Mvvm.Core.Extensions;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using WMS.Model.KnifeManagement;
using WMS.Model;


namespace WMS.ViewModel.KnifeManagement.KnifeCheckOutVMs
{
    public partial class KnifeCheckOutApiListVM : BasePagedListVM<KnifeCheckOutApi_View, KnifeCheckOutApiSearcher>
    {

        protected override IEnumerable<IGridColumn<KnifeCheckOutApi_View>> InitGridHeader()
        {
            return new List<GridColumn<KnifeCheckOutApi_View>>{
                this.MakeGridHeader(x => x.DocType),
                this.MakeGridHeader(x => x.DocNo),
                this.MakeGridHeader(x => x.CheckOutBy),
                this.MakeGridHeader(x => x.Status),
                this.MakeGridHeader(x => x.ApprovedTime),
                this.MakeGridHeaderAction(width: 200)
            };
        }

        public override IOrderedQueryable<KnifeCheckOutApi_View> GetSearchQuery()
        {
            var query = DC.Set<KnifeCheckOut>()
                .Select(x => new KnifeCheckOutApi_View
                {
				    ID = x.ID,
                    DocType = x.DocType,
                    DocNo = x.DocNo,
                    CheckOutBy = x.CheckOutBy,
                    Status = x.Status,
                    ApprovedTime = x.ApprovedTime,
                })
                .OrderBy(x => x.ID);
            return query;
        }

    }

    public class KnifeCheckOutApi_View : KnifeCheckOut{

    }
}
