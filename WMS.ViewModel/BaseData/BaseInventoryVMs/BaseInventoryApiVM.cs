using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using WalkingTec.Mvvm.Core;
using WalkingTec.Mvvm.Core.Extensions;
using WMS.Model.BaseData;
using Microsoft.EntityFrameworkCore;
using WMS.ViewModel.BaseData.BaseWhLocationVMs;
using WMS.ViewModel.BaseData.BaseItemMasterVMs;
using WMS.Model;
using Elsa;


namespace WMS.ViewModel.BaseData.BaseInventoryVMs
{
    public partial class BaseInventoryApiVM : BaseCRUDVM<BaseInventory>
    {

        public BaseInventoryApiVM()
        {
            SetInclude(x => x.ItemMaster);
            SetInclude(x => x.WhLocation);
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
        /// 根据条码获取库存数据
        /// </summary>
        /// <param name="sn">条码</param>
        /// <returns></returns>
        public BaseInventoryReturn GetDataBySn(string sn)
        {
            // 重启服务时，其它信息正常，whid会为空（暂未找到合适的方法解决重启服务的问题）
            if (!LoginUserInfo.Attributes.HasKey("WhId") || LoginUserInfo.Attributes["WhId"] == null)
            {
                MSD.AddModelError("", "登录信息已过期，请重新登录");
                return null;
            }
            Guid whid;
            Guid.TryParse(LoginUserInfo.Attributes["WhId"].ToString(), out whid);
            BaseInventory data = DC.Set<BaseInventory>()
                .AsNoTracking()
                .Where(x => x.WhLocation.WhArea.WareHouseId == whid)
                .Include(x => x.ItemMaster)
                .Include(x => x.WhLocation.WhArea.WareHouse)
                .FirstOrDefault(x => x.SerialNumber == sn);
            if (data == null)
            {
                MSD.AddModelError("", "条码在当前存储地点中无效");
                return null;
            }

            return new BaseInventoryReturn(data);
        }

        /// <summary>
        /// 创建库存数据
        /// </summary>
        /// <param name="itemCode"></param>
        /// <param name="locationCode"></param>
        /// <param name="qty"></param>
        /// <param name="isAbandoned"></param>
        /// <param name="itemSourceType"></param>
        /// <param name="frozenStatus"></param>
        public void Create(string itemCode, string locationCode, decimal qty, bool isAbandoned, int itemSourceType, int frozenStatus)
        {
            BaseWhLocation location = DC.Set<BaseWhLocation>()
                .Where(x => x.Code == locationCode)
                .Include(x => x.WhArea.WareHouse.Organization)
                .AsNoTracking()
                .FirstOrDefault();
            if (location == null)
            {
                MSD.AddModelError("", "库位编码不正确");
                return;
            }
            BaseItemMaster item = DC.Set<BaseItemMaster>()
                .Where(x => x.OrganizationId == location.WhArea.WareHouse.OrganizationId && x.Code == itemCode)
                .AsNoTracking()
                .FirstOrDefault();
            if (item == null)
            {
                MSD.AddModelError("", "物料编码不正确");
                return;
            }
            if (itemSourceType != 1 && itemSourceType != 3)
            {
                MSD.AddModelError("", "物料来源类型不正确");
                return;
            }
            if (frozenStatus != 0 && frozenStatus != 1)
            {
                MSD.AddModelError("", "冻结状态不正确");
                return;
            }
            Entity = new BaseInventory
            {
                ItemMasterId = item.ID,
                WhLocationId = location.ID,
                BatchNumber = DateTime.Now.ToString("yyyyMMddHHmmssfff"),   // 乱写的，后面要按实际的生产规则来
                SerialNumber = Guid.NewGuid().ToString(),   // 乱写的，后面要按实际的生产规则来
                Seiban = "",
                Qty = qty,
                IsAbandoned = isAbandoned,
                ItemSourceType = (ItemSourceTypeEnum)itemSourceType,
                FrozenStatus = (FrozenStatusEnum)frozenStatus,
            };
            DoAdd();
        }
    }

    /// <summary>
    /// 库存信息返回实体
    /// </summary>
    public class BaseInventoryReturn
    {
        public Guid? ItemID { get; set; }

        public string ItemCode { get; set; }

        public string ItemName { get; set; }

        public string ItemSPECS { get; set; }

        public string ItemMateriaModel { get; set; }

        public decimal? Qty { get; set; }

        public FrozenStatusEnum? FrozenStatus { get; set; }

        public Guid? LocationID { get; set; }

        public string LocationCode { get; set; }

        public string LocationName { get; set; }

        public Guid? AreaID { get; set; }

        public string AreaCode { get; set; }

        public string AreaName { get; set; }

        public Guid? WhID { get; set; }

        public string WhCode { get; set; }

        public string WhName { get; set; }
        public BaseInventoryReturn(BaseInventory inventory)
        {
            ItemID = inventory?.ItemMaster.ID;
            ItemCode = inventory?.ItemMaster.Code;
            ItemName = inventory?.ItemMaster.Name;
            ItemSPECS = inventory?.ItemMaster.SPECS;
            ItemMateriaModel = inventory?.ItemMaster.MateriaModel;
            Qty = inventory?.Qty;
            FrozenStatus = inventory?.FrozenStatus;
            LocationID = inventory?.WhLocation.ID;
            LocationCode = inventory?.WhLocation.Code;
            LocationName = inventory?.WhLocation.Name;
            AreaID = inventory?.WhLocation.WhArea.ID;
            AreaCode = inventory?.WhLocation.WhArea.Code;
            AreaName = inventory?.WhLocation.WhArea.Name;
            WhID = inventory?.WhLocation.WhArea.WareHouse.ID;
            WhCode = inventory?.WhLocation.WhArea.WareHouse.Code;
            WhName = inventory?.WhLocation.WhArea.WareHouse.Name;
        }
    }
}
