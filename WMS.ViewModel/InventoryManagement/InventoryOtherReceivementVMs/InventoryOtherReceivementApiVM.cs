using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using WalkingTec.Mvvm.Core;
using WalkingTec.Mvvm.Core.Extensions;
using WMS.Model.InventoryManagement;
using Elsa;
using WMS.Model.BaseData;
using WMS.Util;
using WMS.ViewModel.BaseData.BaseWareHouseVMs;


namespace WMS.ViewModel.InventoryManagement.InventoryOtherReceivementVMs
{
    public partial class InventoryOtherReceivementApiVM : BaseCRUDVM<InventoryOtherReceivement>
    {

        public InventoryOtherReceivementApiVM()
        {
        }

        protected override void InitVM()
        {
        }

        public override void DoAdd()
        {
            base.DoAdd();
        }

        public override void DoEdit(bool updateAllFields = false)
        {
            base.DoEdit(updateAllFields);
        }

        public override void DoDelete()
        {
            base.DoDelete();
        }

        /// <summary>
        /// 获取杂发单（用于生成杂收单）
        /// </summary>
        /// <param name="docNo">其它出库单（杂发单）单号</param>
        /// <returns></returns>
        public GetMiscShipForMiscRcvResult GetMiscShipForMiscRcv(string docNo)
        {
            if (!LoginUserInfo.Attributes.HasKey("WarehouseId") || LoginUserInfo.Attributes["WarehouseId"] == null)
            {
                MSD.AddModelError("", "登录信息已过期，请重新登录");
                return null;
            }
            Guid whid;
            Guid.TryParse(LoginUserInfo.Attributes["WarehouseId"].ToString(), out whid);
            var whVm = Wtm.CreateVM<BaseWareHouseVM>();
            BaseWareHouse loginWh = whVm.GetEntityById(whid);
            if (loginWh == null)
            {
                MSD.AddModelError("", "存储地点信息无效，请尝试重新登录");
                return null;
            }

            string u9Url = Wtm.ConfigInfo.AppSettings["U9Url"];
            string entCode = Wtm.ConfigInfo.AppSettings["EntCode"];
            U9ApiHelper apiHelper = new U9ApiHelper(u9Url, entCode);
            U9Return<GetMiscShipForMiscRcvResult> u9Return = apiHelper.GetMiscShipForMiscRcv(docNo);
            if (u9Return.Success)
            {
                var temp = this.GetEntityBySourceSystemId<InventoryOtherReceivement, BaseOrganization>(u9Return.Entity.BenefitOrgID);   // 转换受益组织
                if (temp == null)
                {
                    MSD.AddModelError("", $"本系统中受益组织({u9Return.Entity.BenefitOrgID})不存在或已禁用，请尝试同步组织信息");
                    return null;
                }
                u9Return.Entity.BenefitOrgID = temp.ID.ToString();
                u9Return.Entity.BenefitOrgCode = temp.Code;
                u9Return.Entity.BenefitOrgName = temp.Name;

                var temp2 = this.GetEntityBySourceSystemId<InventoryOtherReceivement, BaseOrganization>(u9Return.Entity.SourceOrgID);   // 转换来源组织
                if (temp2 == null)
                {
                    MSD.AddModelError("", $"本系统中来源组织({u9Return.Entity.SourceOrgID})不存在或已禁用，请尝试同步组织信息");
                    return null;
                }
                u9Return.Entity.SourceOrgID = temp2.ID.ToString();
                u9Return.Entity.SourceOrgCode = temp2.Code;
                u9Return.Entity.SourceOrgName = temp2.Name;
                
                var temp3 = this.GetEntityBySourceSystemId<InventoryOtherReceivement, BaseWareHouse>(u9Return.Entity.SourceWhID);   // 转换来源存储地点
                if (temp3 == null)
                {
                    MSD.AddModelError("", $"本系统中来源存储地点({u9Return.Entity.SourceWhID})不存在或已禁用，请尝试同步组织信息");
                    return null;
                }
                u9Return.Entity.SourceWhID = temp3.ID.ToString();
                u9Return.Entity.SourceWhCode = temp3.Code;
                u9Return.Entity.SourceWhName = temp3.Name;

                foreach (var line in u9Return.Entity.Lines)
                {
                    var temp4 = this.GetEntityBySourceSystemId<InventoryOtherReceivement, BaseItemMaster>(line.ItemID);   // 转换料品
                    if (temp4 == null)
                    {
                        MSD.AddModelError("", $"本系统中料品({line.ItemID})不存在或已禁用，请尝试同步料号信息");
                        return null;
                    }
                    line.ItemID = temp4.ID.ToString();
                    line.ItemName = temp4.Name;
                    line.ItemCode = temp4.Code;
                    line.SPECS = temp4.SPECS;
                }
                // 判断受益组织是否匹配（转换完了才能进行匹配，不然没有值）
                if (u9Return.Entity.BenefitOrgID != loginWh.OrganizationId.ToString())
                {
                    MSD.AddModelError("", $"单据{docNo}的受益组织与登录存储地点的组织不匹配，请尝试重新登录");
                    return null;
                }
                //TransferOutMatch(u9Return.Entity);    // 匹配杂发单的扫码记录（来自调出调入的逻辑），暂时先不做
                return u9Return.Entity;
            }
            else
            {
                MSD.AddModelError("", u9Return.Msg);
                return null;
            }
        }
    }
}
