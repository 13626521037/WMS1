using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WalkingTec.Mvvm.Core;

namespace WMS.Model.PurchaseManagement
{
    public class PurchaseReturnReturn
    {
        public Guid ID { get; set; }

        public string DocNo { get; set; }

        public string Status { get; set; }

        public int? StatusValue { get; set; }

        public string DocType { get; set; }

        public string Organization { get; set; }

        public string BusinessDate { get; set; }

        public string Supplier { get; set; }

        public string Memo { get; set; }

        public int? SumQty { get; set; }

        public DateTime? CreateTime { get; set; }

        public List<PurchaseReturnReturnLine> Lines { get; set; }

        public PurchaseReturnReturn(PurchaseReturn purchaseReturn)
        {
            if (purchaseReturn != null)
            {
                ID = purchaseReturn.ID;
                DocNo = purchaseReturn.DocNo;
                Status = purchaseReturn.Status.GetEnumDisplayName();
                StatusValue = (int)purchaseReturn.Status;
                DocType = purchaseReturn.DocType;
                Organization = purchaseReturn.Organization?.Name;
                BusinessDate = purchaseReturn.BusinessDate?.ToString("yyyy-MM-dd");
                Supplier = purchaseReturn.Supplier?.Name;
                Memo = purchaseReturn.Memo;
                Lines = new List<PurchaseReturnReturnLine>();
                CreateTime = purchaseReturn.CreateTime;
                foreach (var line in purchaseReturn.PurchaseReturnLine_PurchaseReturn)
                {
                    PurchaseReturnReturnLine returnLine = new PurchaseReturnReturnLine();
                    returnLine.ID = line.ID;
                    returnLine.DocLineNo = line.DocLineNo;
                    returnLine.ItemID = line.ItemMaster?.ID;
                    returnLine.ItemCode = line.ItemMaster?.Code;
                    returnLine.ItemName = line.ItemMaster?.Name;
                    returnLine.SPECS = line.ItemMaster?.SPECS;
                    returnLine.Qty = line.Qty;
                    returnLine.ToBeOffQty = line.ToBeOffQty;
                    returnLine.ToBeShipQty = line.ToBeShipQty;
                    returnLine.OffQty = line.OffQty;
                    returnLine.ShippedQty = line.ShippedQty;
                    returnLine.Status = line.Status.GetEnumDisplayName();
                    returnLine.StatusValue = (int)line.Status;
                    Lines.Add(returnLine);
                }
            }
        }

        public PurchaseReturnReturn()
        {

        }
    }

    public class PurchaseReturnReturnLine
    {
        public Guid ID { get; set; }

        public int? DocLineNo { get; set; }

        public Guid? ItemID { get; set; }

        public string ItemCode { get; set; }

        public string ItemName { get; set; }

        public string SPECS { get; set; }

        public decimal? Qty { get; set; }

        public decimal? ToBeOffQty { get; set; }

        public decimal? ToBeShipQty { get; set; }

        public decimal? OffQty { get; set; }

        public decimal? ShippedQty { get; set; }

        public string Status { get; set; }

        public int? StatusValue { get; set; }
    }
}
