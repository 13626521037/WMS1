using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WMS.Model.PurchaseManagement
{
    public class PurchaseReturnDataPara
    {
        public Guid ID { get; set; }

        public List<PurchaseReturnDataLinePara> Lines { get; set; }
    }

    public class PurchaseReturnDataLinePara
    {
        public Guid ID { get; set; }

        public List<PurchaseReturnDataSubLinePara> SubLines { get; set; }
    }

    public class PurchaseReturnDataSubLinePara
    {
        /// <summary>
        /// 库存信息ID
        /// </summary>
        public Guid InvID { get; set; }

        /// <summary>
        /// 下架数量
        /// </summary>
        public decimal OffQty { get; set; }
    }
}
