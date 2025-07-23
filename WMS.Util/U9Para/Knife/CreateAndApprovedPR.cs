using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WalkingTec.Mvvm.Core;
using WMS.Model.BaseData;
using WMS.Model.PurchaseManagement;

namespace WMS.Util.U9Para.Knife
{
    internal class CreateAndApprovedPR : U9ApiBasePara
    {
        public string docType { get; set; }
        public string demander { get; set; }
        public string demandDept { get; set; }
        public string demandOrg { get; set; }
        public string demandDate { get; set; }
        public string businessType { get; set; }

        public List<CreateAndApprovedPRDataLine> lines { get; set; }

        public CreateAndApprovedPR(BaseOperator handledBy_operator, List<WMS.Model.KnifeManagement.Knife> knifes , string grindRequestDocNo)
        {
            string currentTime = DateTime.Now.ToString("yyyy-MM-dd");

            docType = "PR02";//刀具修磨请购
            demander = handledBy_operator.Code;
            demandDept = handledBy_operator.Department.Code;
            demandOrg = handledBy_operator.Department.Organization.Code;
            demandDate = currentTime;
            businessType = "0";
            lines = new List<CreateAndApprovedPRDataLine>();
            foreach (var k in knifes)
            {
                lines.Add(new CreateAndApprovedPRDataLine
                {
                    ItemCode= "1800004577",
                    SpecifyType="",
                    Memo="刀具修磨申请",
                    DeliveryDate= currentTime,
                    PurNum="1",
                    Uom="",
                    ApprovalNum="1",
                    ReqEmployee= handledBy_operator.Code,
                    ReqDept= handledBy_operator.Department.Code,
                    RegOrg= handledBy_operator.Department.Organization.Code,
                    RcvOrg= handledBy_operator.Department.Organization.Code,
                    KnifeNo=k.KnifeNo,
                    KnifeItemCode = k.ItemMaster.Code,
                    KnifeName=k.ItemMaster.Code,
                    KnifeSPECS= k.ItemMaster.Code,
                    KnifeDescription= k.ItemMaster.Code,
                    //KnifeName = k.ItemMaster.Name,
                    //KnifeSPECS = k.ItemMaster.SPECS,
                    //KnifeDescription = k.ItemMaster.Description,
                    GrindRequestDocNo = grindRequestDocNo,
                });
            }
        }


    }
    public class CreateAndApprovedPRDataLine
    {
        
        public string ItemCode { get; set; }
        public string SpecifyType { get; set; }
        public string Memo { get; set; }
        public string DeliveryDate { get; set; }
        public string PurNum { get; set; }
        public string Uom { get; set; }
        public string ApprovalNum { get; set; }
        public string ReqEmployee { get; set; }
        public string ReqDept { get; set; }
        public string RegOrg { get; set; }
        public string RcvOrg { get; set; }
        public string KnifeNo { get; set; }
        public string KnifeItemCode { get; set; }
        public string KnifeName { get; set; }
        public string KnifeSPECS { get; set; }
        public string KnifeDescription { get; set; }
        public string GrindRequestDocNo { get; set; }

        
    }
    public class PrlineAndKnifeNOLine
    {
        public long PrlineId { get; set; }
        public string KnifeNO { get; set; }

    }
    public class PRInfoReturn
    {
        public string DocNo { get; set; }
        public List<PrlineAndKnifeNOLine> Lines { get; set; }
        public PRInfoReturn()
        {
            Lines = new List<PrlineAndKnifeNOLine>();
        }
    }

}
