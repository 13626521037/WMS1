using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WMS.Model.BaseData;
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

        public CreateAndApproveMiscShipmentData(BaseOperator handledBy_operator, List<BaseInventory> knifeInventorys)
        {
            //刀具引起的杂发领用 固定类型固定组织
            org = "0405";
            miscShipDocType = "MiscShip001";
            memo = "刀具台账领用新刀";
            stronghold_Org = "0405";
            miscShipmentLine = new List<CreateAndApproveMiscShipmentDataLine>();
            foreach (var knifeInventory in knifeInventorys)
            {
                miscShipmentLine.Add(new CreateAndApproveMiscShipmentDataLine
                {
                    knifeInventoryId = knifeInventory.ID.ToString(),
                    ItemInfo_ItemCode = knifeInventory.ItemMaster.Code,
                    Wh = knifeInventory.WhLocation.WhArea.WareHouse.Code,
                    StoreUOMQty =  (knifeInventory.Qty??0).ToString(),
                    Seiban = knifeInventory.Seiban,
                    BenefitOrg = handledBy_operator.Department.Organization.Code,
                    BenefitDept = handledBy_operator.Department.Code,
                    BenefitPsn = handledBy_operator.Code,
                });
            }
        }


    }
    public class CreateAndApproveMiscShipmentDataLine
    {
        
        public string knifeInventoryId { get; set; }
        public string ItemInfo_ItemCode { get; set; }
        public string Wh { get; set; }
        public string StoreUOMQty { get; set; }
        public string Seiban { get; set; }
        public string BenefitOrg { get; set; }
        public string BenefitDept { get; set; }
        public string BenefitPsn { get; set; }

        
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
    }


}
