using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WalkingTec.Mvvm.Core;
using WalkingTec.Mvvm.Core.WorkFlow;
using WMS.Model.BaseData;
using WMS.Model.KnifeManagement;
using WMS.Model.PurchaseManagement;
namespace WMS.Util.U9Para.Knife
{
    internal class CreateAndApproveMiscRcvTransData : U9ApiBasePara
    {
        public string org { get; set; }
        public string miscShipDocType { get; set; }
        public string memo { get; set; }
        public string businessDate { get; set; }
        public string BenefitOrg { get; set; }
        public string BenefitDept { get; set; }
        public string BenefitPsn { get; set; }
        public string ownerOrg { get; set; }
        public int scrap { get; set; }
        public List<CreateAndApproveMiscRcvTransDataLine> lines { get; set; }

        public CreateAndApproveMiscRcvTransData(BaseOperator handledBy_operator, List<(WMS.Model.KnifeManagement.Knife,string)> knifeTuples)
        {
            //不良退回的杂收单 固定值
            org = "0405";
            miscShipDocType = "MiscRcv002";//不良杂收单
            memo = "不良退回杂收";
            businessDate = DateTime.Now.ToString("yyyy-MM-dd");
            BenefitOrg = handledBy_operator.Department.Organization.Code;
            BenefitDept = handledBy_operator.Department.Code;
            BenefitPsn = handledBy_operator.Code;
            ownerOrg = handledBy_operator.Department.Organization.Code;
            scrap = 0;
            lines = new List<CreateAndApproveMiscRcvTransDataLine>();
            foreach (var knifeTuple in knifeTuples)
            {
                lines.Add(new CreateAndApproveMiscRcvTransDataLine
                {
                    ItemInfo_ItemCode = knifeTuple.Item1.ItemMaster.Code,
                    Wh = knifeTuple.Item1.WhLocation.WhArea.WareHouse.Code,
                    Qty =  "1",
                    SrcID = knifeTuple.Item2,

                });
            }
        }


    }
    public class CreateAndApproveMiscRcvTransDataLine
    {
        
        public string ItemInfo_ItemCode { get; set; }
        public string Wh { get; set; }
        public string Qty { get; set; }
        public string SrcID { get; set; }

        
    }

    public class MiscRcvTransData
    {
        public string DocNo { get; set; }
        public string ID { get; set; }
        public List<MiscShipmentDataLine> Lines { get; set; }


    }
    public class MiscRcvTransDataLine
    {
        public string ID { get; set; }
    }


}
