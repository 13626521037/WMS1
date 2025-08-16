using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using WalkingTec.Mvvm.Core;
using WalkingTec.Mvvm.Core.Extensions;
using WMS.Model.InventoryManagement;
using WMS.Model.BaseData;
using Elsa;
using WMS.Model;
using WMS.Util;
using WMS.ViewModel.BaseData.BaseWareHouseVMs;
using Microsoft.EntityFrameworkCore;


namespace WMS.ViewModel.InventoryManagement.InventoryStockTakingVMs
{
    public partial class InventoryStockTakingApiVM : BaseCRUDVM<InventoryStockTaking>
    {

        public InventoryStockTakingApiVM()
        {
            SetInclude(x => x.Wh);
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
        /// 扫码获取盘点单
        /// </summary>
        /// <param name="docNo">单据编号</param>
        public InventoryStockTakingReturn GetDoc(string docNo)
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

            InventoryStockTaking doc = DC.Set<InventoryStockTaking>()
                .Where(x => x.DocNo == docNo)
                .Include(x => x.Wh)
                .AsNoTracking().FirstOrDefault();
            if (doc != null)    // 单据在本系统中存在
            {
                if (doc.WhId != loginWh.ID)
                {
                    MSD.AddModelError("", "单据存储地点与登录用户的存储地点不一致，请尝试重新登录");
                    return null;
                }
                // 非审核中状态下只能查看，不能进行盘点
                //if (doc.Status != InventoryStockTakingStatusEnum.Approving) // 只有审核中状态下才能进行盘点
                //{
                //    MSD.AddModelError("", $"当前单据状态“{doc.Status.GetEnumDisplayName()}”无法进行盘点");
                //    return null;
                //}
                return new InventoryStockTakingReturn(doc);
            }
            else
            {
                MSD.AddModelError("", "单据不存在");
                return null;
            }
        }

        /// <summary>
        /// 扫码获取库位
        /// </summary>
        /// <param name="docId">盘点单ID</param>
        /// <param name="code">库位编码</param>
        /// <returns></returns>
        public BaseReturn GetLocation(Guid? docId, string code)
        {
            BaseWhLocation location = DC.Set<BaseWhLocation>()
                .Where(x => x.Code.ToLower().Equals(code.ToLower()))
                .AsNoTracking()
                .FirstOrDefault();
            if (location == null)
            {
                MSD.AddModelError("", "库位不存在");
                return null;
            }
            if (location.IsEffective != Model.EffectiveEnum.Effective)
            {
                MSD.AddModelError("", "库位已失效");
                return null;
            }
            // 盘点单状态为审核中才能进行盘点
            var doc = DC.Set<InventoryStockTaking>().Where(x => x.ID == docId).AsNoTracking().FirstOrDefault();
            if (doc == null)
            {
                MSD.AddModelError("", "盘点单不存在");
                return null;
            }
            if (doc.Status != InventoryStockTakingStatusEnum.Approving)
            {
                MSD.AddModelError("", $"当前单据状态“{doc.Status.GetEnumDisplayName()}”无法进行盘点");
                return null;
            }
            // 判断扫描库位是否属于本盘点单的库位范围
            if (!DC.Set<InventoryStockTakingLocations>().Any(x => x.StockTakingId == docId && x.LocationId == location.ID))
            {
                MSD.AddModelError("", $"库位{code}不属于本盘点单的盘点范围");
                return null;
            }
            return new BaseReturn { ID = location.ID, Code = location.Code, Name = location.Name };
        }
    }
}
