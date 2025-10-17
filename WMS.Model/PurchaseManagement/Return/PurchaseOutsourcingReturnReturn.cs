using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WalkingTec.Mvvm.Core;

namespace WMS.Model.PurchaseManagement
{
    public class PurchaseOutsourcingReturnReturn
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

        public string CreatePerson { get; set; }

        public Guid? WareHouseID { get; set; }

        public string WareHouseCode { get; set; }

        public string WareHouseName { get; set; }

        public int? SumQty { get; set; }

        public DateTime? CreateTime { get; set; }

        public List<PurchaseOutsourcingReturnReturnLine> Lines { get; set; }

        public PurchaseOutsourcingReturnReturn(PurchaseOutsourcingReturn entity)
        {
            if (entity != null)
            {
                ID = entity.ID;
                DocNo = entity.DocNo;
                Status = entity.Status.GetEnumDisplayName();
                StatusValue = (int)entity.Status;
                DocType = entity.DocType;
                Organization = entity.Organization.Name;
                BusinessDate = entity.BusinessDate?.ToString("yyyy-MM-dd");
                Supplier = entity.Supplier.Name;
                Memo = entity.Memo;
                CreatePerson = entity.CreatePerson;
                CreateTime = entity.CreateTime;
                Lines = new List<PurchaseOutsourcingReturnReturnLine>();
                if (entity.PurchaseOutsourcingReturnLine_OutsourcingReturn != null && entity.PurchaseOutsourcingReturnLine_OutsourcingReturn.Count > 0)
                {
                    WareHouseID = entity.PurchaseOutsourcingReturnLine_OutsourcingReturn[0].WareHouse.ID;
                    WareHouseCode = entity.PurchaseOutsourcingReturnLine_OutsourcingReturn[0].WareHouse.Code;
                    WareHouseName = entity.PurchaseOutsourcingReturnLine_OutsourcingReturn[0].WareHouse.Name;
                    foreach (var line in entity.PurchaseOutsourcingReturnLine_OutsourcingReturn)
                    {
                        Lines.Add(new PurchaseOutsourcingReturnReturnLine
                        {
                            ID = line.ID,
                            DocLineNo = line.DocLineNo,
                            ItemID = line.ItemMaster.ID,
                            ItemCode = line.ItemMaster.Code,
                            ItemName = line.ItemMaster.Name,
                            SPECS = line.ItemMaster.SPECS,
                            Status = line.Status.GetEnumDisplayName(),
                            StatusValue = (int)line.Status,
                            Qty = line.Qty,
                            ToBeReceiveQty = line.ToBeReceiveQty,
                            ToBeInWhQty = line.ToBeInWhQty,
                            ReceiveQty = line.ReceiveQty,
                            InWhQty = line.InWhQty,
                        });
                    }
                }
            }
        }

        public PurchaseOutsourcingReturnReturn()
        {

        }
    }

    public class PurchaseOutsourcingReturnReturnLine
    {
        public Guid ID { get; set; }

        public int? DocLineNo { get; set; }

        public Guid ItemID { get; set; }

        public string ItemCode { get; set; }

        public string ItemName { get; set; }

        public string SPECS { get; set; }

        public decimal? Qty { get; set; }

        public decimal? ToBeReceiveQty { get; set; }

        public decimal? ToBeInWhQty { get; set; }

        public decimal? ReceiveQty { get; set; }

        public decimal? InWhQty { get; set; }

        public string Status { get; set; }

        public int? StatusValue { get; set; }

        public List<PurchaseOutsourcingReturnReturnSubLine> SubLines { get; set; }

        public List<PurchaseOutsourcingReturnReturnLineSuggestLoc> SuggestLocs { get; set; }
    }

    public class PurchaseOutsourcingReturnReturnSubLine
    {
        public Guid InvID { get; set; }

        public string BarCode { get; set; }

        public string SN { get; set; }

        public decimal TotalQty { get; set; }

        public decimal OccupyQty { get; set; }
    }

    public class PurchaseOutsourcingReturnReturnLineSuggestLoc
    {
        public string AreaCode { get; set; }

        public string LocCode { get; set; }
    }
}
