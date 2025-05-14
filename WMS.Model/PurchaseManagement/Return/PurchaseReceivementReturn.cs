using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WalkingTec.Mvvm.Core;

namespace WMS.Model.PurchaseManagement
{
    public class PurchaseReceivementReturn
    {
        public Guid ID { get; set; }

        public string DocNo { get; set; }

        public string Status { get; set; }

        public int? StatusValue { get; set; }

        public string InspectStatus { get; set; }

        public int? InspectStatusValue { get; set; }

        public string DocType { get; set; }

        public string Organization { get; set; }

        public string BusinessDate { get; set; }

        public string Supplier { get; set; }

        public string Memo { get; set; }

        public string CreatePerson { get; set; }

        public Guid? WareHouseID { get; set; }

        public string WareHouseCode { get; set; }

        public string WareHouseName { get; set; }

        public int? SumQty { get; set; }

        public List<PurchaseReceivementReturnLine> Lines { get; set; }

        public PurchaseReceivementReturn(PurchaseReceivement receive)
        {
            if (receive != null)
            {
                ID = receive.ID;
                DocNo = receive.DocNo;
                Status = receive.Status.GetEnumDisplayName();
                StatusValue = (int)receive.Status;
                InspectStatus = receive.InspectStatus.GetEnumDisplayName();
                InspectStatusValue = (int)receive.InspectStatus;
                DocType = receive.DocType;
                Organization = receive.Organization.Name;
                BusinessDate = receive.BusinessDate?.ToString("yyyy-MM-dd");
                Supplier = receive.Supplier.Name;
                Memo = receive.Memo;
                CreatePerson = receive.CreatePerson;
                Lines = new List<PurchaseReceivementReturnLine>();
                if (receive.PurchaseReceivementLine_PurchaseReceivement != null && receive.PurchaseReceivementLine_PurchaseReceivement.Count > 0)
                {
                    WareHouseID = receive.PurchaseReceivementLine_PurchaseReceivement[0].WareHouse.ID;
                    WareHouseCode = receive.PurchaseReceivementLine_PurchaseReceivement[0].WareHouse.Code;
                    WareHouseName = receive.PurchaseReceivementLine_PurchaseReceivement[0].WareHouse.Name;
                    foreach (var line in receive.PurchaseReceivementLine_PurchaseReceivement)
                    {
                        Lines.Add(new PurchaseReceivementReturnLine
                        {
                            ID = line.ID,
                            DocLineNo = line.DocLineNo,
                            ItemID = line.ItemMaster.ID,
                            ItemCode = line.ItemMaster.Code,
                            ItemName = line.ItemMaster.Name,
                            InspectStatus = line.InspectStatus.GetEnumDisplayName(),
                            InspectStatusValue = (int)line.InspectStatus,
                            Qty = line.Qty,
                            QualifiedQty = line.QualifiedQty,
                            UnqualifiedRejectQty = line.UnqualifiedRejectQty,
                            UnqualifiedAcceptQty = line.UnqualifiedAcceptQty,
                            ConcessionAcceptQty = line.ConcessionAcceptQty,
                            UnqualifiedRejectDeal = line.UnqualifiedRejectDeal == null ? null :(int)line.UnqualifiedRejectDeal,
                            UnqualifiedAcceptDeal = line.UnqualifiedAcceptDeal == null ? null : (int)line.UnqualifiedAcceptDeal
                        });
                    }
                }
            }
        }

        public PurchaseReceivementReturn()
        {

        }
    }

    public class PurchaseReceivementReturnLine
    {
        public Guid ID { get; set; }

        public int? DocLineNo { get; set; }

        public Guid ItemID { get; set; }

        public string ItemCode { get; set; }

        public string ItemName { get; set; }

        public string InspectStatus { get; set; }

        public int? InspectStatusValue { get; set; }

        public decimal? Qty { get; set; }

        public decimal? QualifiedQty { get; set; }

        public decimal? UnqualifiedRejectQty { get; set; }

        public decimal? UnqualifiedAcceptQty { get; set; }

        public decimal? ConcessionAcceptQty { get; set; }

        public int? UnqualifiedRejectDeal { get; set; }

        public int? UnqualifiedAcceptDeal { get; set; }
    }
}
