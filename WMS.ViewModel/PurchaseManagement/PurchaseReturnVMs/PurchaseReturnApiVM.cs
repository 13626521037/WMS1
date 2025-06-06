using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using WalkingTec.Mvvm.Core;
using WalkingTec.Mvvm.Core.Extensions;
using WMS.Model.PurchaseManagement;
using WMS.Model.BaseData;
using Elsa;
using WMS.ViewModel.BaseData.BaseWareHouseVMs;
using Microsoft.EntityFrameworkCore;
using WMS.Util;
using WMS.Model;
using System.Linq.Expressions;


namespace WMS.ViewModel.PurchaseManagement.PurchaseReturnVMs
{
    public partial class PurchaseReturnApiVM : BaseCRUDVM<PurchaseReturn>
    {

        public PurchaseReturnApiVM()
        {
            SetInclude(x => x.Organization);
            SetInclude(x => x.Supplier);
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
        /// 获取单据列表
        /// </summary>
        /// <param name="type">0-待下架，1-待审核</param>
        /// <returns></returns>
        public List<PurchaseReturnReturn> GetList(int type = 0)
        {
            if (!LoginUserInfo.Attributes.HasKey("WarehouseId") || LoginUserInfo.Attributes["WarehouseId"] == null)
            {
                MSD.AddModelError("", "登录信息已过期，请重新登录");
                return null;
            }
            Guid whid;
            Guid.TryParse(LoginUserInfo.Attributes["WarehouseId"].ToString(), out whid);
            if (whid == Guid.Empty)
            {
                MSD.AddModelError("", "登录信息已过期，请重新登录2");
                return null;
            }
            if (type != 0 && type != 1)
            {
                MSD.AddModelError("", "参数错误");
                return null;
            }
            List<PurchaseReturnReturn> list = new List<PurchaseReturnReturn>();
            Expression<Func<PurchaseReturn, bool>> queryable;
            if (type == 0)  // 待下架（未全部下架）。需匹配登录用户的存储地点
            {
                queryable = x => (x.Status == PurchaseReturnStatusEnum.InWh
                    || x.Status == PurchaseReturnStatusEnum.PartOff)
                    && x.PurchaseReturnLine_PurchaseReturn.Any(y => y.WareHouseId == whid);
            }
            else
            {
                queryable = x => x.Status == PurchaseReturnStatusEnum.AllOff 
                    && x.PurchaseReturnLine_PurchaseReturn.Any(y => y.WareHouseId == whid);
            }
            list = DC.Set<PurchaseReturn>()
               .Where(queryable)
               .AsNoTracking()
               .Select(x => new PurchaseReturnReturn
               {
                   ID = x.ID,
                   DocNo = x.DocNo,
                   DocType = x.DocType,
                   Status = x.Status.GetEnumDisplayName(),
                   BusinessDate = ((DateTime)x.BusinessDate).ToString("yyyy-MM-dd"),
                   Supplier = x.Supplier.Name,
                   SumQty = (int)(x.PurchaseReturnLine_PurchaseReturn.Sum(y => y.Qty) ?? 0),
                   CreateTime = x.CreateTime
               }).OrderByDescending(x => x.CreateTime).ToList();
            if (list.Count > 50)
            {
                // 只返回前50条
                list = list.Take(50).ToList();
            }
            return list;
        }

        /// <summary>
        /// 获取单据
        /// </summary>
        /// <param name="docNo">单据编号</param>
        public PurchaseReturnReturn GetDoc(string docNo)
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

            PurchaseReturn doc = DC.Set<PurchaseReturn>()
                .Where(x => x.DocNo == docNo)
                .Include(x => x.Organization)
                .Include(x => x.Supplier)
                .Include(x => x.PurchaseReturnLine_PurchaseReturn)
                .ThenInclude(x => x.WareHouse)
                .Include(x => x.PurchaseReturnLine_PurchaseReturn)
                .ThenInclude(x => x.ItemMaster)
                .AsNoTracking().FirstOrDefault();
            if (doc != null)    // 单据在本系统中存在
            {
                // 判断行存储地点释放匹配当前登录用户的存储地点
                PurchaseReturnLine line = doc.PurchaseReturnLine_PurchaseReturn.Find(x => x.WareHouseId != whid);
                if (line != null)
                {
                    // 存在行存储地点不匹配，返回错误信息
                    MSD.AddModelError("", $"单据{docNo}的存储地点为{line.WareHouse.Code}，与当前登录用户的存储地点{loginWh.Code}不匹配");
                    return null;
                }
                // 判断单据状态：只有在库和部分下架的才允许操作
                if (doc.Status != Model.PurchaseReturnStatusEnum.InWh && doc.Status != Model.PurchaseReturnStatusEnum.PartOff)
                {
                    MSD.AddModelError("", $"当前单据状态“{doc.Status.GetEnumDisplayName()}”不允许进行下架操作");
                    return null;
                }
                return new PurchaseReturnReturn(doc);
            }
            // 本系统不存在时，尝试从ERP获取
            string u9Url = Wtm.ConfigInfo.AppSettings["U9Url"];
            string entCode = Wtm.ConfigInfo.AppSettings["EntCode"];
            U9ApiHelper apiHelper = new U9ApiHelper(u9Url, entCode);
            U9Return<PurchaseReturn> u9Return = apiHelper.GetPurchaseReturn(docNo);
            if (u9Return.Success)
            {
                // 引用类型外部系统ID转换
                string r = this.SSIdAttrToId(u9Return.Entity, u9Return.Entity.Organization, "Organization");    // 转换组织
                if (!string.IsNullOrEmpty(r)) { MSD.AddModelError("", r); return null; }
                r = this.SSIdAttrToId(u9Return.Entity, u9Return.Entity.Supplier, "Supplier");   // 转换供应商
                if (!string.IsNullOrEmpty(r)) { MSD.AddModelError("", r); return null; }
                foreach (var line in u9Return.Entity.PurchaseReturnLine_PurchaseReturn)
                {
                    r = this.SSIdAttrToId(line, line.ItemMaster, "ItemMaster");   // 转换物料
                    if (!string.IsNullOrEmpty(r)) { MSD.AddModelError("", r); return null; }
                    r = this.SSIdAttrToId(line, line.WareHouse, "WareHouse");   // 转换存储地点
                    if (!string.IsNullOrEmpty(r)) { MSD.AddModelError("", r); return null; }
                }
                // 判断存储地点是否匹配（转换完了才能进行匹配，不然没有值）
                foreach (var line in u9Return.Entity.PurchaseReturnLine_PurchaseReturn)
                {
                    if (line.WareHouseId != whid)
                    {
                        // 存在行存储地点不匹配，返回错误信息
                        MSD.AddModelError("", $"单据{docNo}的存储地点与当前登录用户的存储地点{loginWh.Code}不匹配");
                        return null;
                    }
                    line.Status = Model.PurchaseReturnLineStatusEnum.InWh;
                    line.ToBeOffQty = 0;
                    line.ToBeShipQty = 0;
                    line.OffQty = 0;
                    line.ShippedQty = 0;
                }
                // 将单据保存到本系统中
                Entity = u9Return.Entity;
                Entity.Status = Model.PurchaseReturnStatusEnum.InWh;
                DoAdd();
                if (!MSD.IsValid)
                {
                    return null;
                }
                doc = DC.Set<PurchaseReturn>()
                    .Where(x => x.DocNo == docNo)
                    .Include(x => x.Organization)
                    .Include(x => x.Supplier)
                    .Include(x => x.PurchaseReturnLine_PurchaseReturn)
                    .ThenInclude(x => x.WareHouse)
                    .Include(x => x.PurchaseReturnLine_PurchaseReturn)
                    .ThenInclude(x => x.ItemMaster)
                    .AsNoTracking().FirstOrDefault();   // 要重新获取，否则有些外键实体会为null
                if (doc == null)
                {
                    MSD.AddModelError("", "单据已同步，但未能正常显示。请尝试退出后重试");    // 不会出现这种情况
                    return null;
                }
                return new PurchaseReturnReturn(doc);
            }
            else
            {
                MSD.AddModelError("", u9Return.Msg);
                return null;
            }
        }

        /// <summary>
        /// 判断单据是否存在
        /// </summary>
        /// <param name="sourceSystemId">来源系统单据ID</param>
        /// <returns></returns>
        public bool IsDocExist(string sourceSystemId)
        {
            var entity = DC.Set<PurchaseReturn>().Where(x => x.SourceSystemId == sourceSystemId).AsNoTracking().FirstOrDefault();
            if (entity == null)
            {
                return false;
            }
            else
            {
                if (entity.Status == PurchaseReturnStatusEnum.InWh)
                {
                    MSD.AddModelError("", $"G2WMS中已存在此单据，请先删除G2WMS中的单据，再进行操作");
                    return true;
                }
                else
                {
                    MSD.AddModelError("", $"G2WMS中已存在此单据，且已有下架记录，U9单据禁止手动操作");
                    return true;
                }
            }
        }

        /// <summary>
        /// 获取已下架明细（根据返回前端的单据格式）
        /// </summary>
        /// <param name="doc"></param>
        public void GetOffDetails(PurchaseReturnReturn doc)
        {
            // 稍后在做，待产生了数据再做
        }

        /// <summary>
        /// 获取推荐库位（根据返回前端的单据格式）
        /// </summary>
        /// <param name="doc"></param>
        public void GetSuggestLocs(PurchaseReturnReturn doc)
        {
            foreach (var line in doc.Lines)
            {
                line.SuggestLocs = new List<PurchaseReturnReturnLineSuggestLoc>();
                List<BaseInventory> invs = this.GetItemInventory(line.ItemID, line.WhId);
                if (invs.Count > 0)
                {
                    invs = invs.OrderByDescending(x => x.CreateTime).ToList();  // 采购退货单需按创建时间倒序排列（越新的越可能是退货的物料）
                    foreach (var inv in invs)
                    {
                        line.SuggestLocs.Add(new PurchaseReturnReturnLineSuggestLoc
                        {
                            AreaCode = inv.WhLocation.WhArea.Code,
                            LocCode = inv.WhLocation.Code,
                            Sn = inv.SerialNumber,
                            Batch = inv.BatchNumber,
                            Qty = (decimal)inv.Qty,
                        });
                    }
                }
            }
        }
    }
}
