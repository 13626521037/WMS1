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
        public BaseInventory GetDataBySn(string sn)
        {
            BaseInventory data = DC.Set<BaseInventory>()
                .AsNoTracking()
                .Include(x => x.ItemMaster)
                .Include(x => x.WhLocation)
                .FirstOrDefault(x => x.SerialNumber == sn);

            return data;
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
}
