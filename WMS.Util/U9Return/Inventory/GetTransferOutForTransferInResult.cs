using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WMS.Util
{
    public class GetTransferOutForTransferInResult
    {
        public string DocNo { get; set; }

        public string TransferInOrg { get; set; }

        public string TransferInWh { get; set; }

        public List<GetTransferOutForTransferInLineResult> Lines { get; set; }
    }

    public class GetTransferOutForTransferInLineResult
    {
        public int DocLineNo { get; set; }

        public string ItemID { get; set; }

        public string ItemCode { get; set; }

        public string ItemName { get; set; }

        public string SPECS { get; set; }

        public decimal Qty { get; set; }
    }
}
