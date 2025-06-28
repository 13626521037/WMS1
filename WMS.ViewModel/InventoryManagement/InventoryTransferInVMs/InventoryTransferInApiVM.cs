using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using WalkingTec.Mvvm.Core;
using WalkingTec.Mvvm.Core.Extensions;
using WMS.Model.InventoryManagement;
using WMS.Model.BaseData;
using WMS.Util;
using Elsa;
using Microsoft.EntityFrameworkCore;
using WMS.ViewModel.BaseData.BaseWareHouseVMs;


namespace WMS.ViewModel.InventoryManagement.InventoryTransferInVMs
{
    public partial class InventoryTransferInApiVM : BaseCRUDVM<InventoryTransferIn>
    {

        public InventoryTransferInApiVM()
        {
            SetInclude(x => x.TransInOrganization);
            SetInclude(x => x.TransInWh);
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
        /// 获取调出单（用于生成调入单）
        /// </summary>
        /// <param name="docNo">调出单单号</param>
        /// <returns></returns>
        public GetTransferOutForTransferInResult GetTransferOutForTransferIn(string docNo) 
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
            U9Return<GetTransferOutForTransferInResult> u9Return = apiHelper.GetTransferOutForTransferIn(docNo);
            if (u9Return.Success)
            {
                string temp = this.GetIdBySourceSystemId<InventoryTransferIn, BaseOrganization>(u9Return.Entity.TransferInOrg)?.ToString();   // 转换组织
                if (string.IsNullOrEmpty(temp))
                {
                    MSD.AddModelError("", $"本系统中调入组织({u9Return.Entity.TransferInOrg})不存在，请尝试同步组织信息");
                    return null;
                }
                u9Return.Entity.TransferInOrg = temp;
                temp = this.GetIdBySourceSystemId<InventoryTransferIn, BaseWareHouse>(u9Return.Entity.TransferInWh)?.ToString();   // 转换存储地点
                if (string.IsNullOrEmpty(temp))
                {
                    MSD.AddModelError("", $"本系统中调入存储地点({u9Return.Entity.TransferInWh})不存在，请尝试同步存储地点信息");
                    return null;
                }
                u9Return.Entity.TransferInWh = temp;

                foreach (var line in u9Return.Entity.Lines)
                {
                    temp = this.GetIdBySourceSystemId<InventoryTransferIn, BaseItemMaster>(line.ItemID)?.ToString();   // 转换料品
                    if (string.IsNullOrEmpty(temp))
                    {
                        MSD.AddModelError("", $"本系统中料号({line.ItemCode})不存在，请尝试同步料号信息");
                        return null;
                    }
                    line.ItemID = temp;
                }
                // 判断调入存储地点是否匹配（转换完了才能进行匹配，不然没有值）
                if (u9Return.Entity.TransferInWh != whid.ToString())
                {
                    MSD.AddModelError("", $"单据{docNo}的调入存储地点与当前登录用户的存储地点{loginWh.Code}不匹配");
                    return null;
                }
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
