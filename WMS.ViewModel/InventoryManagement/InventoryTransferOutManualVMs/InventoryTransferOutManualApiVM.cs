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
using WMS.Util;
using WMS.ViewModel.BaseData.BaseWareHouseVMs;
using Microsoft.EntityFrameworkCore;
using WMS.Model;
using System.Linq.Expressions;


namespace WMS.ViewModel.InventoryManagement.InventoryTransferOutManualVMs
{
    public partial class InventoryTransferOutManualApiVM : BaseCRUDVM<InventoryTransferOutManual>
    {
        #region 原生代码

        public InventoryTransferOutManualApiVM()
        {
            SetInclude(x => x.Organization);
            SetInclude(x => x.TransInOrganization);
            SetInclude(x => x.TransInWh);
            SetInclude(x => x.TransOutOrganization);
            SetInclude(x => x.TransOutWh);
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

        #endregion

        /// <summary>
        /// 获取单据列表
        /// </summary>
        /// <param name="type">0-待下架，1-待审核</param>
        /// <returns></returns>
        public List<InventoryTransferOutManualReturn> GetList(int type = 0)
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
            List<InventoryTransferOutManualReturn> list = new List<InventoryTransferOutManualReturn>();
            Expression<Func<InventoryTransferOutManual, bool>> queryable;
            if (type == 0)  // 待下架（未全部下架）。需匹配登录用户的存储地点
            {
                queryable = x => (x.Status == InventoryTransferOutManualStatusEnum.InWh
                    || x.Status == InventoryTransferOutManualStatusEnum.PartOff)
                    && x.TransOutWhId == whid;
            }
            else
            {
                queryable = x => x.Status == InventoryTransferOutManualStatusEnum.AllOff
                    && x.TransOutWhId == whid;
            }
            list = DC.Set<InventoryTransferOutManual>()
               .Where(queryable)
               .AsNoTracking()
               .Select(x => new InventoryTransferOutManualReturn
               {
                   ID = x.ID,
                   DocNo = x.DocNo,
                   DocType = x.DocType,
                   Status = x.Status.GetEnumDisplayName(),
                   BusinessDate = ((DateTime)x.BusinessDate).ToString("yyyy-MM-dd"),
                   SumQty = (int)(x.InventoryTransferOutManualLine_InventoryTransferOutManual.Sum(y => y.Qty) ?? 0),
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
        public InventoryTransferOutManualReturn GetDoc(string docNo)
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

            InventoryTransferOutManual doc = DC.Set<InventoryTransferOutManual>()
                .Where(x => x.DocNo == docNo)
                .Include(x => x.Organization)
                .Include(x => x.TransInOrganization)
                .Include(x => x.TransInWh)
                .Include(x => x.TransOutOrganization)
                .Include(x => x.TransOutWh)
                .Include(x => x.InventoryTransferOutManualLine_InventoryTransferOutManual)
                .ThenInclude(x => x.ItemMaster)
                .AsNoTracking().FirstOrDefault();
            if (doc != null)    // 单据在本系统中存在
            {
                // 判断调出存储地点是否匹配当前登录用户的存储地点
                if(doc.TransOutWhId != whid)
                {
                    MSD.AddModelError("", $"单据{docNo}的调出存储地点为{doc.TransOutWh.Code}，与当前登录用户的存储地点{loginWh.Code}不匹配");
                    return null;
                }
                // 判断单据状态：只有在库和部分下架的才允许操作
                if (doc.Status != Model.InventoryTransferOutManualStatusEnum.InWh && doc.Status != Model.InventoryTransferOutManualStatusEnum.PartOff)
                {
                    MSD.AddModelError("", $"当前单据状态“{doc.Status.GetEnumDisplayName()}”不允许进行下架操作");
                    return null;
                }
                return new InventoryTransferOutManualReturn(doc);
            }
            // 本系统不存在时，尝试从ERP获取
            string u9Url = Wtm.ConfigInfo.AppSettings["U9Url"];
            string entCode = Wtm.ConfigInfo.AppSettings["EntCode"];
            U9ApiHelper apiHelper = new U9ApiHelper(u9Url, entCode);
            U9Return<InventoryTransferOutManual> u9Return = apiHelper.GetTransferOut(docNo);
            if (u9Return.Success)
            {
                // 引用类型外部系统ID转换
                string r = this.SSIdAttrToId(u9Return.Entity, u9Return.Entity.Organization, "Organization");    // 组织
                if (!string.IsNullOrEmpty(r)) { MSD.AddModelError("", r); return null; }
                r = this.SSIdAttrToId(u9Return.Entity, u9Return.Entity.TransOutOrganization, "TransOutOrganization");   // 调出组织
                if (!string.IsNullOrEmpty(r)) { MSD.AddModelError("", r); return null; }
                r = this.SSIdAttrToId(u9Return.Entity, u9Return.Entity.TransInOrganization, "TransInOrganization");   // 调入组织
                if (!string.IsNullOrEmpty(r)) { MSD.AddModelError("", r); return null; }
                r = this.SSIdAttrToId(u9Return.Entity, u9Return.Entity.TransOutWh, "TransOutWh");   // 调出存储地点
                if (!string.IsNullOrEmpty(r)) { MSD.AddModelError("", r); return null; }
                r = this.SSIdAttrToId(u9Return.Entity, u9Return.Entity.TransInWh, "TransInWh");   // 调入存储地点
                if (!string.IsNullOrEmpty(r)) { MSD.AddModelError("", r); return null; }
                foreach (var line in u9Return.Entity.InventoryTransferOutManualLine_InventoryTransferOutManual)
                {
                    r = this.SSIdAttrToId(line, line.ItemMaster, "ItemMaster");   // 转换物料
                    if (!string.IsNullOrEmpty(r)) { MSD.AddModelError("", r); return null; }
                }
                // 判断调出存储地点是否匹配（转换完了才能进行匹配，不然没有值）
                if (u9Return.Entity.TransOutWhId != whid)
                {
                    MSD.AddModelError("", $"单据{docNo}的调出存储地点与当前登录用户的存储地点{loginWh.Code}不匹配");
                    return null;
                }
                foreach (var line in u9Return.Entity.InventoryTransferOutManualLine_InventoryTransferOutManual)
                {
                    line.Status = Model.InventoryTransferOutManualLineStatusEnum.InWh;
                    line.ToBeOffQty = line.Qty;
                    line.ToBeShipQty = 0;
                    line.OffQty = 0;
                    line.ShippedQty = 0;
                    line.TransInQty = 0;
                }
                // 将单据保存到本系统中
                Entity = u9Return.Entity;
                Entity.Status = Model.InventoryTransferOutManualStatusEnum.InWh;
                DoAdd();
                if (!MSD.IsValid)
                {
                    return null;
                }
                doc = DC.Set<InventoryTransferOutManual>()
                    .Where(x => x.DocNo == docNo)
                    .Include(x => x.Organization)
                    .Include(x => x.TransInOrganization)
                    .Include(x => x.TransInWh)
                    .Include(x => x.TransOutOrganization)
                    .Include(x => x.TransOutWh)
                    .Include(x => x.InventoryTransferOutManualLine_InventoryTransferOutManual)
                    .ThenInclude(x => x.ItemMaster)
                    .AsNoTracking().FirstOrDefault();   // 要重新获取，否则有些外键实体会为null
                if (doc == null)
                {
                    MSD.AddModelError("", "单据已同步，但未能正常显示。请尝试退出后重试");    // 不会出现这种情况
                    return null;
                }
                return new InventoryTransferOutManualReturn(doc);
            }
            else
            {
                MSD.AddModelError("", u9Return.Msg);
                return null;
            }
        }

        /// <summary>
        /// 获取已下架明细（根据返回前端的单据格式）
        /// </summary>
        /// <param name="doc"></param>
        public void GetOffDetails(InventoryTransferOutManualReturn doc)
        {
            var invRelations = DC.Set<BaseDocInventoryRelation>().AsNoTracking().Include(x => x.Inventory.WhLocation.WhArea.WareHouse)
                .Where(x => x.BusinessId == doc.ID && x.DocType == DocTypeEnum.InventoryTransferOutManual).ToList();
            if (invRelations == null || invRelations.Count == 0)
            {
                return;
            }
            foreach (var line in doc.Lines)
            {
                line.SubLines = new List<InventoryTransferOutManualReturnSubLine>();
                invRelations.FindAll(x => x.BusinessLineId == line.ID).ForEach(x =>
                {
                    // 根据序列号查找原库存信息
                    var originalInv = DC.Set<BaseInventory>()
                        .Include(x => x.WhLocation)
                        .Where(y => y.SerialNumber == x.Inventory.SerialNumber && y.IsAbandoned == false
                            && y.WhLocation.WhArea.WareHouseId == x.Inventory.WhLocation.WhArea.WareHouseId && y.WhLocation.AreaType == WhLocationEnum.Normal)
                        .AsNoTracking()
                        .FirstOrDefault();
                    if (originalInv == null)
                    {
                        MSD.AddModelError("", $"“{x.Inventory.SerialNumber}”原库存信息不存在，无法继续操作。请联系管理员"); // 正常不会出现
                        return;
                    }
                    line.SubLines.Add(new InventoryTransferOutManualReturnSubLine
                    {
                        // 最原始的库位，非当前实际所在的“待发库位”。仅做展示用，审核仅匹配序列号，与ID无关
                        InvID = originalInv.ID,
                        LocCode = originalInv.WhLocation.Code,
                        Batch = originalInv.BatchNumber,
                        SN = originalInv.SerialNumber,
                        TotalQty = (decimal)originalInv.Qty + (decimal)x.Qty,   // TotalQty有啥用？
                        OccupyQty = (decimal)x.Qty,
                    });
                });
            }
        }

        /// <summary>
        /// 获取推荐库位（根据返回前端的单据格式）
        /// </summary>
        /// <param name="doc"></param>
        public void GetSuggestLocs(InventoryTransferOutManualReturn doc)
        {
            foreach (var line in doc.Lines)
            {
                line.SuggestLocs = new List<InventoryTransferOutManualReturnLineSuggestLoc>();
                List<BaseInventory> invs = this.GetItemInventory(line.ItemID, doc.TransOutWhId);
                if (invs.Count > 0)
                {
                    // invs = invs.OrderBy(x => x.CreateTime).ToList(); // 默认升序
                    foreach (var inv in invs)
                    {
                        line.SuggestLocs.Add(new InventoryTransferOutManualReturnLineSuggestLoc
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

        /// <summary>
        /// 判断单据是否存在
        /// </summary>
        /// <param name="sourceSystemId">来源系统单据ID</param>
        /// <returns></returns>
        public bool IsDocExist(string sourceSystemId)
        {
            var entity = DC.Set<InventoryTransferOutManual>().Where(x => x.SourceSystemId == sourceSystemId).AsNoTracking().FirstOrDefault();
            if (entity == null)
            {
                return false;
            }
            else
            {
                if (entity.Status == InventoryTransferOutManualStatusEnum.InWh)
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
    }
}
