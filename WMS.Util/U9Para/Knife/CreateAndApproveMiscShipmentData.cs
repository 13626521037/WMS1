using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WMS.Model.BaseData;
using WMS.Model.KnifeManagement;
using WMS.Model.PurchaseManagement;

namespace WMS.Util.U9Para.Knife
{
    internal class CreateAndApproveMiscShipmentData : U9ApiBasePara
    {
        public string org { get; set; }
        public string miscShipDocType { get; set; }
        public string memo { get; set; }
        public string stronghold_Org { get; set; }
        public List<CreateAndApproveMiscShipmentDataLine> miscShipmentLine { get; set; }

        public CreateAndApproveMiscShipmentData(BaseOperator handledBy_operator, List<WMS.Model.KnifeManagement.Knife> knifes)
        {
            //刀具引起的杂发领用 固定类型固定组织
            org = "0405";
            miscShipDocType = "MiscShip001";
            memo = "刀具台账领用新刀";
            stronghold_Org = "0405";
            miscShipmentLine = new List<CreateAndApproveMiscShipmentDataLine>();
            foreach (var knife in knifes)
            {
                miscShipmentLine.Add(new CreateAndApproveMiscShipmentDataLine
                {
                    knifeId = knife.ID.ToString(),
                    ItemInfo_ItemCode = knife.ItemMaster.Code,
                    Wh = knife.WhLocation.WhArea.WareHouse.Code,
                    StoreUOMQty =  "1",
                    Seiban = "",
                    BenefitOrg = handledBy_operator.Department.Organization.SourceSystemId,
                    BenefitDept = handledBy_operator.Department.SourceSystemId,
                    BenefitPsn = handledBy_operator.SourceSystemId,
                    KnifeNo = knife.KnifeNo,
                    CheckOutBy = handledBy_operator.Name,
                });
            }
        }


    }
    public class CreateAndApproveMiscShipmentDataLine
    {
        
        public string knifeId { get; set; }
        public string ItemInfo_ItemCode { get; set; }
        public string Wh { get; set; }
        public string StoreUOMQty { get; set; }
        public string Seiban { get; set; }
        public string BenefitOrg { get; set; }
        public string BenefitDept { get; set; }
        public string BenefitPsn { get; set; }
        public string KnifeNo { get; set; }
        public string CheckOutBy { get; set; }

        
    }
    public class MiscShipmentData 
    {
        public string DocNo { get; set; }
        public string ID { get; set; }
        public List<MiscShipmentDataLine> Lines { get; set; }


    }
    public class MiscShipmentDataLine
    {
        public string ID { get; set; }
        public string KnifeNo { get; set; }
    }


}
