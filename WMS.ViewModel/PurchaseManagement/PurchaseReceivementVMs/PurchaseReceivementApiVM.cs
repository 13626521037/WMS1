using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using WalkingTec.Mvvm.Core;
using WalkingTec.Mvvm.Core.Extensions;
using WMS.Model.PurchaseManagement;
using WMS.Model.BaseData;
using Microsoft.EntityFrameworkCore;
using NPOI.SS.Formula.Functions;
using WMS.Util;
using Elsa;
using WMS.ViewModel.BaseData.BaseWareHouseVMs;
using NetTopologySuite.Index.HPRtree;
using WMS.Model;
using WMS.DataAccess;
using EFCore.BulkExtensions;
using System.Linq.Expressions;


namespace WMS.ViewModel.PurchaseManagement.PurchaseReceivementVMs
{
    public partial class PurchaseReceivementApiVM : BaseCRUDVM<PurchaseReceivement>
    {
        #region 系统标准方法

        public PurchaseReceivementApiVM()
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
            if (Entity.Status != PurchaseReceivementStatusEnum.NotReceive)
            {
                MSD.AddModelError("", $"当前单据状态“{Entity.Status.GetEnumDisplayName()}”不允许删除");
                return;
            }
            base.DoDelete();
        }

        #endregion

        /// <summary>
        /// 获取单据列表
        /// </summary>
        /// <param name="type">0-待收货，1-待检验</param>
        /// <returns></returns>
        public List<PurchaseReceivementReturn> GetList(int type = 0)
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
            List<PurchaseReceivementReturn> list = new List<PurchaseReceivementReturn>();
            Expression<Func<PurchaseReceivement, bool>> queryable;
            if (type == 0)  // 待收货（未全部收货）。需匹配登录用户的存储地点
            {
                queryable = x => (x.Status == PurchaseReceivementStatusEnum.NotReceive 
                    || x.Status == PurchaseReceivementStatusEnum.PartReceive)
                    && x.PurchaseReceivementLine_PurchaseReceivement.Any(y => y.WareHouseId == whid)
                    && x.InspectStatus == PurchaseReceivementInspectStatusEnum.AllInspected;
            }
            else    // 待检验（未全部检验）。无需匹配登录用户的存储地点，可任意检验
            {
                queryable = x => (x.InspectStatus == PurchaseReceivementInspectStatusEnum.NotInspect
                    || x.InspectStatus == PurchaseReceivementInspectStatusEnum.PartInspected);
                    //&& x.Status == PurchaseReceivementStatusEnum.AllReceive;
            }
            list = DC.Set<PurchaseReceivement>()
               .Where(queryable)
               .AsNoTracking()
               .Select(x => new PurchaseReceivementReturn
               {
                   ID = x.ID,
                   DocNo = x.DocNo,
                   DocType = x.DocType,
                   Status = x.Status.GetEnumDisplayName(),
                   InspectStatus = x.InspectStatus.GetEnumDisplayName(),
                   BusinessDate = ((DateTime)x.BusinessDate).ToString("yyyy-MM-dd"),
                   Supplier = x.Supplier.Name,
                   SumQty = (int)(x.PurchaseReceivementLine_PurchaseReceivement.Sum(y => y.Qty) ?? 0),
               }).ToList();
            if(list.Count > 50)
            {
                // 只返回前50条
                list = list.Take(50).ToList();
            }
            return list;
        }

        /// <summary>
        /// 获取单据（检验）
        /// </summary>
        /// <param name="docNo">单据编号</param>
        public PurchaseReceivementReturn GetDoc(string docNo)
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

            PurchaseReceivement doc = DC.Set<PurchaseReceivement>()
                .Where(x => x.DocNo == docNo)
                .Include(x => x.Organization)
                .Include(x => x.Supplier)
                .Include(x => x.PurchaseReceivementLine_PurchaseReceivement)
                .ThenInclude(x => x.WareHouse)
                .Include(x => x.PurchaseReceivementLine_PurchaseReceivement)
                .ThenInclude(x => x.ItemMaster)
                .AsNoTracking().FirstOrDefault();
            if (doc != null)    // 单据在本系统中存在
            {
                // 判断行存储地点释放匹配当前登录用户的存储地点
                PurchaseReceivementLine line = doc.PurchaseReceivementLine_PurchaseReceivement.Find(x => x.WareHouseId != whid);
                if (line != null)
                {
                    // 存在行存储地点不匹配，返回错误信息
                    MSD.AddModelError("", $"单据{docNo}的存储地点为{line.WareHouse.Code}，与当前登录用户的存储地点{loginWh.Code}不匹配");
                    return null;
                }
                if (doc.InspectStatus == PurchaseReceivementInspectStatusEnum.AllInspected) // 已全部检验，不允许再次检验
                {
                    MSD.AddModelError("", $"单据{docNo}已全部检验");
                    return null;
                }
                if (doc.Status != PurchaseReceivementStatusEnum.NotReceive) // 只有未收货状态下才允许检验（冗余判断。上面的判断已包含此情况）
                {
                    MSD.AddModelError("", $"当前单据状态“{doc.Status.GetEnumDisplayName()}”不允许检验");
                    return null;
                }
                return new PurchaseReceivementReturn(doc);
            }
            // 本系统不存在时，尝试从ERP获取
            string u9Url = Wtm.ConfigInfo.AppSettings["U9Url"];
            string entCode = Wtm.ConfigInfo.AppSettings["EntCode"];
            U9ApiHelper apiHelper = new U9ApiHelper(u9Url, entCode);
            U9Return<PurchaseReceivement> u9Return = apiHelper.GetPurchaseReceivement(docNo);
            if (u9Return.Success)
            {
                // 引用类型外部系统ID转换
                string r = this.SSIdAttrToId(u9Return.Entity, u9Return.Entity.Organization, "Organization");    // 转换组织
                if (!string.IsNullOrEmpty(r)) { MSD.AddModelError("", r); return null; }
                r = this.SSIdAttrToId(u9Return.Entity, u9Return.Entity.Supplier, "Supplier");   // 转换供应商
                if (!string.IsNullOrEmpty(r)) { MSD.AddModelError("", r); return null; }
                foreach (var line in u9Return.Entity.PurchaseReceivementLine_PurchaseReceivement)
                {
                    r = this.SSIdAttrToId(line, line.ItemMaster, "ItemMaster");   // 转换物料
                    if (!string.IsNullOrEmpty(r)) { MSD.AddModelError("", r); return null; }
                    r = this.SSIdAttrToId(line, line.WareHouse, "WareHouse");   // 转换存储地点
                    if (!string.IsNullOrEmpty(r)) { MSD.AddModelError("", r); return null; }
                }
                // 判断存储地点是否匹配（转换完了才能进行匹配，不然没有值）
                foreach (var line in u9Return.Entity.PurchaseReceivementLine_PurchaseReceivement)
                {
                    if (line.WareHouseId != whid)
                    {
                        // 存在行存储地点不匹配，返回错误信息
                        MSD.AddModelError("", $"单据{docNo}的存储地点与当前登录用户的存储地点{loginWh.Code}不匹配");
                        return null;
                    }
                    line.Status = Model.PurchaseReceivementLineStatusEnum.NotReceive;
                    line.InspectStatus = Model.PurchaseReceivementLineInspectStatusEnum.NotInspect;
                    line.QualifiedQty = 0;
                    line.UnqualifiedRejectQty = 0;
                    line.UnqualifiedAcceptQty = 0;
                    line.ConcessionAcceptQty = 0;
                    line.ToBeReceiveQty = 0;
                    line.ToBeInspectQty = 0;
                    line.ToBeInWhQty = 0;
                    line.InspectQty = 0;
                    line.ReceiveQty = 0;
                    line.InWhQty = 0;
                }
                // 将单据保存到本系统中
                Entity = u9Return.Entity;
                Entity.Status = Model.PurchaseReceivementStatusEnum.NotReceive;
                Entity.InspectStatus = Model.PurchaseReceivementInspectStatusEnum.NotInspect;
                DoAdd();
                if (!MSD.IsValid)
                {
                    return null;
                }
                doc = DC.Set<PurchaseReceivement>()
                    .Where(x => x.DocNo == docNo)
                    .Include(x => x.Organization)
                    .Include(x => x.Supplier)
                    .Include(x => x.PurchaseReceivementLine_PurchaseReceivement)
                    .ThenInclude(x => x.WareHouse)
                    .Include(x => x.PurchaseReceivementLine_PurchaseReceivement)
                    .ThenInclude(x => x.ItemMaster)
                    .AsNoTracking().FirstOrDefault();   // 要重新获取，否则有些外键实体会为null
                if (doc == null)
                {
                    MSD.AddModelError("", "单据已同步，但未能正常显示。请尝试退出后重试");    // 不会出现这种情况
                    return null;
                }
                return new PurchaseReceivementReturn(doc);
            }
            else
            {
                MSD.AddModelError("", u9Return.Msg);
                return null;
            }
        }

        /// <summary>
        /// 获取单据（收货）
        /// </summary>
        /// <param name="docNo"></param>
        /// <returns></returns>
        public PurchaseReceivementReturn GetDocForReceive(string docNo)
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

            PurchaseReceivement doc = DC.Set<PurchaseReceivement>()
                .Where(x => x.DocNo == docNo)
                .Include(x => x.Organization)
                .Include(x => x.Supplier)
                .Include(x => x.PurchaseReceivementLine_PurchaseReceivement)
                .ThenInclude(x => x.WareHouse)
                .Include(x => x.PurchaseReceivementLine_PurchaseReceivement)
                .ThenInclude(x => x.ItemMaster)
                .AsNoTracking().FirstOrDefault();
            if (doc != null)    // 单据在本系统中存在
            {
                // 判断行存储地点释放匹配当前登录用户的存储地点
                PurchaseReceivementLine line = doc.PurchaseReceivementLine_PurchaseReceivement.Find(x => x.WareHouseId != whid);
                if (line != null)
                {
                    // 存在行存储地点不匹配，返回错误信息
                    MSD.AddModelError("", $"单据{docNo}的存储地点为{line.WareHouse.Code}，与当前登录用户的存储地点{loginWh.Code}不匹配");
                    return null;
                }
                if (doc.InspectStatus != PurchaseReceivementInspectStatusEnum.AllInspected)
                {
                    MSD.AddModelError("", $"单据{docNo}的检验状态为{doc.InspectStatus.GetEnumDisplayName()}，无法进行收货");
                    return null;
                }
                if (doc.Status != PurchaseReceivementStatusEnum.NotReceive && doc.Status != PurchaseReceivementStatusEnum.PartReceive)
                {
                    MSD.AddModelError("", $"单据{docNo}的状态为{doc.Status.GetEnumDisplayName()}，无法进行收货");
                    return null;
                }
                PurchaseReceivementReturn result = new PurchaseReceivementReturn(doc);
                return result;
            }
            else
            {
                MSD.AddModelError("", "单据不存在");
                return null;
            }
        }

        /// <summary>
        /// 获取单据（审核）
        /// </summary>
        /// <param name="docNo"></param>
        /// <returns></returns>
        public PurchaseReceivementReturn GetDocForApprove(string docNo)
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

            PurchaseReceivement doc = DC.Set<PurchaseReceivement>()
                .Where(x => x.DocNo == docNo)
                .Include(x => x.Organization)
                .Include(x => x.Supplier)
                .Include(x => x.PurchaseReceivementLine_PurchaseReceivement)
                .ThenInclude(x => x.WareHouse)
                .Include(x => x.PurchaseReceivementLine_PurchaseReceivement)
                .ThenInclude(x => x.ItemMaster)
                .AsNoTracking().FirstOrDefault();
            if (doc != null)    // 单据在本系统中存在
            {
                // 判断行存储地点释放匹配当前登录用户的存储地点
                PurchaseReceivementLine line = doc.PurchaseReceivementLine_PurchaseReceivement.Find(x => x.WareHouseId != whid);
                if (line != null)
                {
                    // 存在行存储地点不匹配，返回错误信息
                    MSD.AddModelError("", $"单据{docNo}的存储地点为{line.WareHouse.Code}，与当前登录用户的存储地点{loginWh.Code}不匹配");
                    return null;
                }
                //if (doc.InspectStatus != PurchaseReceivementInspectStatusEnum.AllInspected)
                //{
                //    MSD.AddModelError("", $"单据{docNo}的检验状态为{doc.InspectStatus.GetEnumDisplayName()}，无法进行审核");
                //    return null;
                //}
                if (doc.Status != PurchaseReceivementStatusEnum.AllReceive)
                {
                    MSD.AddModelError("", $"单据{docNo}的状态为{doc.Status.GetEnumDisplayName()}，无法进行审核");
                    return null;
                }
                PurchaseReceivementReturn result = new PurchaseReceivementReturn(doc);
                // 获取单据库存关联关系数据
                var relations = DC.Set<BaseDocInventoryRelation>()
                    .AsNoTracking()
                    .Include(x => x.Inventory)
                    .Where(x => x.BusinessId == doc.ID)
                    .ToList();
                result.SetSubLines(relations);
                return result;
            }
            else
            {
                MSD.AddModelError("", "单据不存在");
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
            return DC.Set<PurchaseReceivement>().Any(x => x.SourceSystemId == sourceSystemId);
        }

        /// <summary>
        /// 保存检验数据
        /// </summary>
        /// <param name="data"></param>
        public void SaveInspectionData(ReceivementSaveInspectionDataPara data)
        {
            #region 验证数据有效性
            if (data == null)
            {
                MSD.AddModelError("", "参数不能为空");
                return;
            }
            if (data.Lines == null || data.Lines.Count == 0)
            {
                MSD.AddModelError("", "参数行数据不能为空");
                return;
            }
            PurchaseReceivement doc = DC.Set<PurchaseReceivement>().AsNoTracking()
                .Include(x => x.PurchaseReceivementLine_PurchaseReceivement)
                .Include(x => x.Organization)
                .Where(x => x.ID == data.ID)
                .FirstOrDefault();
            if (doc == null)
            {
                MSD.AddModelError("", "单据不存在");
                return;
            }
            if (doc.Status != Model.PurchaseReceivementStatusEnum.NotReceive)
            {
                MSD.AddModelError("", "单据已发生收货业务，无法进行检验");  // 正常不会出现这种情况
                return;
            }
            if (doc.InspectStatus == Model.PurchaseReceivementInspectStatusEnum.AllInspected)   // 已全部检验
            {
                MSD.AddModelError("", "单据已检验，无法再次检验");
                return;
            }
            BaseOrganization org = doc.Organization;
            foreach (var dataLine in data.Lines)
            {
                var line = doc.PurchaseReceivementLine_PurchaseReceivement.Find(x => x.ID == dataLine.ID);
                if (line == null)
                {
                    MSD.AddModelError("", $"行数据“{dataLine.ID}”不存在");
                    return;
                }
                if (line.Status != Model.PurchaseReceivementLineStatusEnum.NotReceive)
                {
                    MSD.AddModelError("", $"行“{line.DocLineNo}”已发生收货业务，无法进行检验");  // 正常不会出现这种情况
                    return;
                }
                if (line.InspectStatus == Model.PurchaseReceivementLineInspectStatusEnum.AllInspected)
                {
                    MSD.AddModelError("", $"行“{line.DocLineNo}”已检验，无法再次检验");
                    return;
                }
                decimal qty = (dataLine.QualifiedQty ?? 0) + (dataLine.UnqualifiedRejectQty ?? 0) + (dataLine.UnqualifiedAcceptQty ?? 0) + (dataLine.ConcessionAcceptQty ?? 0);
                if (line.Qty != qty)
                {
                    MSD.AddModelError("", $"行“{line.DocLineNo}”数量{line.Qty}与检验数据{qty}不匹配");
                    return;
                }
                if (doc.DocType.Contains("委外"))
                {
                    if (dataLine.UnqualifiedAcceptQty > 0)
                    {
                        if (dataLine.UnqualifiedAcceptDeal == null)
                        {
                            MSD.AddModelError("", $"行“{line.DocLineNo}”不合格接收数量大于0，不合格接收处理方式不能为空");
                            return;
                        }
                        if (dataLine.UnqualifiedAcceptDeal != 2 && dataLine.UnqualifiedAcceptDeal != 3 && dataLine.UnqualifiedAcceptDeal != 5)
                        {
                            MSD.AddModelError("", $"行“{line.DocLineNo}”不合格接收处理方式参数不正确");
                            return;
                        }
                        line.UnqualifiedAcceptDeal = (Model.QCRejectDealEnum)dataLine.UnqualifiedAcceptDeal;
                    }
                    else
                    {
                        if (dataLine.UnqualifiedAcceptDeal != null)
                        {
                            MSD.AddModelError("", $"行“{line.DocLineNo}”不合格接收数量为0，不合格接收处理方式参数不应有值");
                            return;
                        }
                    }
                    if (dataLine.UnqualifiedRejectQty > 0)
                    {
                        if (dataLine.UnqualifiedRejectDeal == null)
                        {
                            MSD.AddModelError("", $"行“{line.DocLineNo}”不合格拒收数量大于0，不合格拒收原因不能为空");
                            return;
                        }
                        if (dataLine.UnqualifiedRejectDeal != 1 && dataLine.UnqualifiedRejectDeal != 4)
                        {
                            MSD.AddModelError("", $"行“{line.DocLineNo}”不合格拒收原因参数不正确");
                            return;
                        }
                        line.UnqualifiedRejectDeal = (Model.QCRejectDealEnum)dataLine.UnqualifiedRejectDeal;
                    }
                    else
                    {
                        if (dataLine.UnqualifiedRejectDeal != null)
                        {
                            MSD.AddModelError("", $"行“{line.DocLineNo}”不合格拒收数量为0，不合格拒收原因参数不应有值");
                            return;
                        }
                    }
                }
                line.QualifiedQty = dataLine.QualifiedQty;
                line.UnqualifiedRejectQty = dataLine.UnqualifiedRejectQty;
                line.UnqualifiedAcceptQty = dataLine.UnqualifiedAcceptQty;
                line.ConcessionAcceptQty = dataLine.ConcessionAcceptQty;
                line.InspectStatus = Model.PurchaseReceivementLineInspectStatusEnum.AllInspected;
                line.ToBeReceiveQty = line.QualifiedQty + line.UnqualifiedAcceptQty + line.ConcessionAcceptQty - line.ReceiveQty;   // 待收货数量
            }
            // 判断是否全部行均已检验，并更新单据检验状态
            bool hasNotInspectLine = doc.PurchaseReceivementLine_PurchaseReceivement.Any(x => x.InspectStatus != Model.PurchaseReceivementLineInspectStatusEnum.AllInspected);
            if (hasNotInspectLine)
            {
                doc.InspectStatus = Model.PurchaseReceivementInspectStatusEnum.PartInspected;
            }
            else
            {
                doc.InspectStatus = Model.PurchaseReceivementInspectStatusEnum.AllInspected;
            }
            #endregion

            #region 保存数据，并过账ERP
            using (var trans = DC.BeginTransaction())
            {
                Entity = doc;
                DoEdit(true);
                //DC.SaveChanges();
                if (!MSD.IsValid)
                {
                    trans.Rollback();
                    return;
                }
                if (!hasNotInspectLine)
                {
                    // 过账ERP
                    string u9Url = Wtm.ConfigInfo.AppSettings["U9Url"];
                    string entCode = Wtm.ConfigInfo.AppSettings["EntCode"];
                    U9ApiHelper apiHelper = new U9ApiHelper(u9Url, entCode, org.Code, LoginUserInfo.Name);
                    U9Return u9Return = apiHelper.SaveInspectionData(doc);
                    if (u9Return.Success)
                    {
                        trans.Commit();
                    }
                    else
                    {
                        MSD.AddModelError("", u9Return.Msg);
                        return;
                    }
                }
                else
                {
                    trans.Commit();
                }
            }
            #endregion
        }

        /// <summary>
        /// 收货操作
        /// </summary>
        /// <param name="data"></param>
        public void Receiving(ReceivementReceivingPara data)
        {
            if (!LoginUserInfo.Attributes.HasKey("WarehouseId") || LoginUserInfo.Attributes["WarehouseId"] == null)
            {
                MSD.AddModelError("", "登录信息已过期，请重新登录");
                return;
            }
            Guid whid;
            Guid.TryParse(LoginUserInfo.Attributes["WarehouseId"].ToString(), out whid);
            // 验证数据有效性
            if (data == null)
            {
                MSD.AddModelError("", "参数不能为空");
                return;
            }
            if (data.Lines == null || data.Lines.Count == 0)
            {
                MSD.AddModelError("", "参数行数据不能为空");
                return;
            }
            using (var trans = DC.BeginTransaction())
            {
                PurchaseReceivement doc = DC.Set<PurchaseReceivement>()             //.AsNoTracking()
                    .Include(x => x.PurchaseReceivementLine_PurchaseReceivement)
                    .Where(x => x.ID == data.ID)
                    .FirstOrDefault();
                if (doc == null)
                {
                    MSD.AddModelError("", "单据不存在");
                    return;
                }
                if (doc.Status != Model.PurchaseReceivementStatusEnum.NotReceive && doc.Status != Model.PurchaseReceivementStatusEnum.PartReceive)
                {
                    MSD.AddModelError("", "单据已完成收货业务，无法继续进行收货操作");
                    return;
                }
                if (doc.InspectStatus != PurchaseReceivementInspectStatusEnum.AllInspected)
                {
                    MSD.AddModelError("", "单据未完成检验，无法进行收货操作");
                    return;
                }
                // 获取当前存储地点的待收库位
                BaseWhLocation location = DC.Set<BaseWhLocation>()
                    .Where(x => x.WhArea.WareHouseId == whid && x.AreaType == Model.WhLocationEnum.WaitForReceive)
                    .AsNoTracking()
                    .FirstOrDefault();
                if (location == null)
                {
                    MSD.AddModelError("", "当前存储地点未配置待收库位，无法进行收货操作");
                    return;
                }
                // 新增的库存信息集合（后面统一插入数据库）
                List<BaseInventory> newInventoryList = new List<BaseInventory>();
                Dictionary<string, (decimal, decimal)> barcodeOccupyQtyDict = new Dictionary<string, (decimal, decimal)>();  // 条码库存占用（第一个数字是库存数量，第二个数字是本次占用数量）
                List<(Guid, Guid, decimal)> lineIdToInvIdDict = new List<(Guid, Guid, decimal)>();  // 行ID与库存ID的对应关系（第一个Guid是行ID，第二个Guid是库存ID，第三个数字是本次收货数量）
                // 循环收货行参数
                foreach (var dataLine in data.Lines)
                {
                    var line = doc.PurchaseReceivementLine_PurchaseReceivement.Find(x => x.ID == dataLine.ID);
                    if (line == null)
                    {
                        MSD.AddModelError("", $"行数据“{dataLine.ID}”不存在");
                        return;
                    }
                    if (line.Status != Model.PurchaseReceivementLineStatusEnum.NotReceive && line.Status != Model.PurchaseReceivementLineStatusEnum.PartReceive)
                    {
                        MSD.AddModelError("", $"行“{line.DocLineNo}”已完成收货业务，无法进行收货操作");
                        return;
                    }
                    if (line.ToBeReceiveQty <= 0)
                    {
                        MSD.AddModelError("", $"行“{line.DocLineNo}”待收货数量为0，无需收货");
                        return;
                    }
                    if (dataLine.SubLines == null || dataLine.SubLines.Count == 0)
                    {
                        MSD.AddModelError("", $"行“{line.DocLineNo}”收货子行数据不能为空");
                        return;
                    }
                    decimal receiveQty = 0; // 本次收货数量
                                            // 循环收货子行参数
                    foreach (var dataSubLine in dataLine.SubLines)
                    {
                        var barcode = DC.Set<BaseBarCode>().Where(x => x.ID == dataSubLine.BarcodeID).AsNoTracking().FirstOrDefault();
                        if (barcode == null)
                        {
                            MSD.AddModelError("", $"行“{line.DocLineNo}”，子行“{dataSubLine.BarcodeID}”条码不存在");
                            return;
                        }
                        if (barcode.ItemId != line.ItemMasterId)
                        {
                            MSD.AddModelError("", $"行“{line.DocLineNo}”，子行“{barcode.Code}”条码与行物料不匹配");
                            return;
                        }
                        if (barcode.DocNo != doc.DocNo)
                        {
                            MSD.AddModelError("", $"行“{line.DocLineNo}”，子行“{barcode.Code}”条码与单据不匹配");
                            return;
                        }
                        // 使用字典对条码库存占用进行累加
                        if (barcodeOccupyQtyDict.ContainsKey(barcode.Code))
                        {
                            if (barcodeOccupyQtyDict.TryGetValue(barcode.Code, out (decimal, decimal) v))
                            {
                                barcodeOccupyQtyDict[barcode.Code] = (v.Item1, v.Item2 + dataSubLine.BarcodeOccupyQty);
                            }
                        }
                        else
                        {
                            // 判断条码是否已被使用
                            if (DC.Set<BaseInventory>().Any(x => x.SerialNumber == barcode.Sn && x.IsAbandoned == false))
                            {
                                MSD.AddModelError("", $"条码“{barcode.Code}”已被使用，请使用新条码");
                                return;
                            }

                            barcodeOccupyQtyDict.Add(barcode.Code, ((decimal)barcode.Qty, dataSubLine.BarcodeOccupyQty));
                        }
                        if (barcode.Qty < barcodeOccupyQtyDict[barcode.Code].Item2)
                        {
                            MSD.AddModelError("", $"行“{line.DocLineNo}”，“{barcode.Code}”条码数量“{barcode.Qty}”不能满足截止当前行{line.DocLineNo}的总需求数量“{barcodeOccupyQtyDict[barcode.Code].Item2}”");
                            return;
                        }
                        receiveQty += dataSubLine.BarcodeOccupyQty;
                        // 待收库位增加库存
                        if (newInventoryList.Any(x => x.SerialNumber == barcode.Sn))
                        {
                            var inventory = newInventoryList.Find(x => x.SerialNumber == barcode.Sn);
                            inventory.Qty += dataSubLine.BarcodeOccupyQty;
                            lineIdToInvIdDict.Add((line.ID, inventory.ID, dataSubLine.BarcodeOccupyQty));
                        }
                        else
                        {
                            newInventoryList.Add(new BaseInventory
                            {
                                ID = Guid.NewGuid(),
                                ItemMasterId = barcode.ItemId,
                                WhLocationId = location.ID,
                                BatchNumber = doc.DocNo,
                                SerialNumber = barcode.Sn,
                                Seiban = "",
                                Qty = dataSubLine.BarcodeOccupyQty,
                                IsAbandoned = false,
                                ItemSourceType = ItemSourceTypeEnum.Buy,
                                FrozenStatus = FrozenStatusEnum.Normal,
                                CreateBy = LoginUserInfo.ITCode,
                                CreateTime = DateTime.Now
                            });
                            lineIdToInvIdDict.Add((line.ID, newInventoryList.Last().ID, dataSubLine.BarcodeOccupyQty));
                        }
                    }
                    
                    // 更新行已收货数量和待收货数量
                    if (receiveQty > line.ToBeReceiveQty)   // 本次总收货数量大于待收货数量
                    {
                        MSD.AddModelError("", $"行“{line.DocLineNo}”，总收货数量“{receiveQty}”大于待收货数量“{line.ToBeReceiveQty}”");
                    }
                    else
                    {
                        line.ReceiveQty += receiveQty;
                        line.ToBeReceiveQty -= receiveQty;
                        line.ToBeInWhQty = line.ReceiveQty - line.InWhQty;  // 待入库数量=已收货数量-已入库数量
                    }
                    // 设置行状态
                    if (line.ToBeReceiveQty == 0)
                    {
                        line.Status = Model.PurchaseReceivementLineStatusEnum.AllReceive;
                    }
                    else if (line.ReceiveQty == 0)
                    {
                        line.Status = Model.PurchaseReceivementLineStatusEnum.NotReceive;
                    }
                    else
                    {
                        line.Status = Model.PurchaseReceivementLineStatusEnum.PartReceive;
                    }
                }
                // 验证所有条码均被完全使用
                foreach (var item in barcodeOccupyQtyDict)
                {
                    if (item.Value.Item1 < item.Value.Item2)
                    {
                        MSD.AddModelError("", $"“{item.Key}”条码数量“{item.Value.Item1}”不能满足总需求数量“{item.Value.Item2}”");
                        return;
                    }
                    else if (item.Value.Item1 > item.Value.Item2)
                    {
                        MSD.AddModelError("", $"“{item.Key}”条码数量“{item.Value.Item1}”，总需求数量“{item.Value.Item2}”，条码数量必须被完全收货");
                        return;
                    }
                }

                // 设置单据状态
                if (doc.PurchaseReceivementLine_PurchaseReceivement.All(x => x.Status == Model.PurchaseReceivementLineStatusEnum.AllReceive))   // 全部行已收货
                {
                    doc.Status = Model.PurchaseReceivementStatusEnum.AllReceive;
                }
                else if (doc.PurchaseReceivementLine_PurchaseReceivement.All(x => x.Status == Model.PurchaseReceivementLineStatusEnum.NotReceive))  // 全部行未收货（收货动作不会出现这种情况）
                {
                    doc.Status = Model.PurchaseReceivementStatusEnum.NotReceive;
                }
                else
                {
                    doc.Status = Model.PurchaseReceivementStatusEnum.PartReceive;
                }

                ((DataContext)DC).BulkInsert(newInventoryList);

                foreach (var inventory in newInventoryList)
                {
                    // 创建库存流水
                    if (!this.CreateInvLog(OperationTypeEnum.PurchaseReceivementReceive, doc.DocNo, null, inventory.ID, null, inventory.Qty))
                    {
                        return;
                    }
                }
                foreach (var item in lineIdToInvIdDict)
                {
                    // 创建单据库存关联关系
                    if (!this.CreateInvRelation(DocTypeEnum.PurchaseReceivement, item.Item2, doc.ID, item.Item1, item.Item3))  // 采购收货单收货操作
                    {
                        return;
                    }
                }

                DC.SaveChanges();
                trans.Commit();
            }
        }

        /// <summary>
        /// 取消收货（只有整单取消收货，不允许行取消收货）
        /// </summary>
        /// <param name="docId"></param>
        public void CancelReceive(Guid? docId)
        {
            if (docId == null || docId == Guid.Empty)
            {
                MSD.AddModelError("", "参数不能为空");
                return;
            }
            using (var trans = DC.BeginTransaction())
            {
                var doc = DC.Set<PurchaseReceivement>().Include(x => x.PurchaseReceivementLine_PurchaseReceivement).Where(x => x.ID == docId).FirstOrDefault();
                if (doc == null)
                {
                    MSD.AddModelError("", "单据不存在");
                    return;
                }
                if (doc.Status == Model.PurchaseReceivementStatusEnum.NotReceive)
                {
                    MSD.AddModelError("", "单据尚未进行收货业务，无法进行取消收货操作");
                    return;
                }
                if (doc.Status == PurchaseReceivementStatusEnum.AllInWh || doc.Status == PurchaseReceivementStatusEnum.PartInWh)
                {
                    MSD.AddModelError("", "单据已入库，无法进行取消收货操作");
                    return;
                }
                // 新增的库存信息集合（后面统一插入数据库）
                //List<BaseInventory> newInventoryList = new List<BaseInventory>();
                // 取消收货
                foreach (var line in doc.PurchaseReceivementLine_PurchaseReceivement)
                {
                    if (line.Status == PurchaseReceivementLineStatusEnum.NotReceive)
                    {
                        //MSD.AddModelError("", $"行“{line.DocLineNo}”尚未进行收货业务，无法进行取消收货操作");
                        //return;
                        continue;
                    }
                    if (line.ReceiveQty <= 0)
                    {
                        //MSD.AddModelError("", $"行“{line.DocLineNo}”已收货数量为0，无需取消收货");
                        //return;
                        continue;
                    }
                    else if (line.Status == PurchaseReceivementLineStatusEnum.PartInWh || line.Status == PurchaseReceivementLineStatusEnum.AllInWh) // 不会出现。当前设置逻辑为必须一次性全部入库。单据头判断已经进行了过滤
                    {
                        MSD.AddModelError("", $"行“{line.DocLineNo}”已入库，无法进行取消收货操作");
                        return;
                    }
                    if (line.InWhQty > 0)
                    {
                        MSD.AddModelError("", $"行“{line.DocLineNo}”已入库，无法进行取消收货操作2");
                        return;
                    }
                    line.ToBeReceiveQty = line.ToBeReceiveQty + line.ToBeInWhQty;
                    line.ReceiveQty = line.ReceiveQty - line.ToBeInWhQty;
                    line.ToBeInWhQty = 0;
                    line.Status = Model.PurchaseReceivementLineStatusEnum.NotReceive;
                }
                // 设置单据状态
                if (doc.PurchaseReceivementLine_PurchaseReceivement.All(x => x.Status == Model.PurchaseReceivementLineStatusEnum.AllReceive))   // 全部行已收货（取消收货动作不会出现这种情况）
                {
                    doc.Status = Model.PurchaseReceivementStatusEnum.AllReceive;
                }
                else if (doc.PurchaseReceivementLine_PurchaseReceivement.All(x => x.Status == Model.PurchaseReceivementLineStatusEnum.NotReceive))  // 全部行未收货
                {
                    doc.Status = Model.PurchaseReceivementStatusEnum.NotReceive;
                }
                else
                {
                    doc.Status = Model.PurchaseReceivementStatusEnum.PartReceive;
                }
                // 查询单据库存关联关系
                var invRelations = DC.Set<BaseDocInventoryRelation>()
                    .Where(x => x.BusinessId == doc.ID && x.DocType == DocTypeEnum.PurchaseReceivement).ToList();

                foreach (var relation in invRelations)
                {
                    var inventory = DC.Set<BaseInventory>().Where(y => y.ID == relation.InventoryId).FirstOrDefault();
                    if (inventory == null || inventory.IsAbandoned == true)
                    {
                        // 删除单据库存关联关系
                        DC.DeleteEntity(relation);
                        continue;
                    }
                    // 创建库存流水
                    if (!this.CreateInvLog(OperationTypeEnum.PurchaseReceivementReceiveCancel, doc.DocNo, relation.InventoryId, null, -inventory.Qty, null))
                    {
                        return;
                    }
                    // 待收库位的库存信息清零
                    inventory.Qty = 0;
                    inventory.IsAbandoned = true;
                    inventory.UpdateBy = LoginUserInfo.ITCode;
                    inventory.UpdateTime = DateTime.Now;
                    // 删除单据库存关联关系
                    DC.DeleteEntity(relation);
                }
                DC.SaveChanges();
                trans.Commit();
            }
        }

        /// <summary>
        /// 审核并上架
        /// </summary>
        /// <param name="docId"></param>
        //public void ApproveAndPutaway(Guid? docId)
        //{
        //    if (docId == null || docId == Guid.Empty)
        //    {
        //        MSD.AddModelError("", "参数不能为空");
        //        return;
        //    }
        //    using (var trans = DC.BeginTransaction())
        //    {
        //        var doc = DC.Set<PurchaseReceivement>().Include(x => x.PurchaseReceivementLine_PurchaseReceivement).Where(x => x.ID == docId).FirstOrDefault();
        //        if (doc == null)
        //        {
        //            MSD.AddModelError("", "单据不存在");
        //            return;
        //        }
        //        if (doc.Status != Model.PurchaseReceivementStatusEnum.AllReceive)
        //        {
        //            MSD.AddModelError("", "单据尚未全部收货，无法进行审核并上架操作");
        //            return;
        //        }
        //        if (doc.Status == PurchaseReceivementStatusEnum.AllInWh || doc.Status == PurchaseReceivementStatusEnum.PartInWh)
        //        {
        //            MSD.AddModelError("", "单据已入库，无法进行审核并上架操作");
        //            return;
        //        }
        //        // 新增的库存信息集合（后面统一插入数据库）
        //        List<BaseInventory> newInventoryList = new List<BaseInventory>();
        //        // 审核并上架
        //        foreach (var line in doc.PurchaseReceivementLine_PurchaseReceivement)
        //        {
        //            if (line.Status != Model.PurchaseReceivementLineStatusEnum.AllReceive)
        //            {
        //                MSD.AddModelError("", $"行“{line.DocLineNo}”尚未全部收货，无法进行审核并上架操作");
        //                return;
        //            }
        //            if (line.InWhQty > 0)
        //            {
        //                MSD.AddModelError("", $"行“{line.DocLineNo}”已入库，无法进行审核并上架操作");
        //                return;
        //            }
        //            if (line.ReceiveQty <= 0)
        //            {
        //                MSD.AddModelError("", $"行“{line.DocLineNo}”已收货数量为0，无需上架");
        //                return;
        //            }
        //            line.InWhQty = line.ReceiveQty;
        //            line.Status = Model.PurchaseReceivementLineStatusEnum.AllInWh;
        //            // 新增库存信息
        //            foreach (var subLine in line.PurchaseReceivementLineSub_PurchaseReceivement)
        //            {
        //                var barcode = DC.Set<BaseBarCode>().Where(x => x.ID == subLine.BarcodeID).AsNoTracking().FirstOrDefault();
        //                if (barcode == null)
        //                {
        //                    MSD.AddModelError("", $"行“{line.DocLineNo}”，子行“{subLine.BarcodeID}”条码不存在");
        //                    return;
        //                }
        //                if (subLine.BarcodeOccupyQty <= 0)
        //                {
        //                    MSD.AddModelError("", $"行“{line.DocLineNo}”，子行“{subLine.BarcodeID}”条码数量为0，无需上架");
        //                    return;
        //                }
        //                // 判断条码是否已被使用
        //                if (DC.Set<BaseInventory>().Any(x => x.SerialNumber == barcode.Sn && x.IsAbandoned == false))
        //                {
        //                    MSD.AddModelError("", $"行“{line.DocLineNo}”，子行“{subLine.BarcodeID}”条码“{barcode.Code}”已被使用，请使用新条码");
        //                    return;
        //                }
        //                newInventoryList.Add(new BaseInventory
        //                {
        //                    ID = Guid.NewGuid(),
        //                    ItemMasterId = barcode.ItemId,
        //                    WhLocationId = doc.ToLocationId,
        //                    BatchNumber = doc.DocNo,
        //                    SerialNumber = barcode.Sn,
        //                    Seiban = "",
        //                    Qty = subLine.BarcodeOccupyQty,
        //                    IsAbandoned = false,
        //                    ItemSourceType = ItemSourceTypeEnum.Buy,
        //                    FrozenStatus = FrozenStatusEnum.Normal,
        //                    CreateBy = LoginUserInfo.ITCode,
        //                    CreateTime = DateTime.Now
        //                });
        //            }
        //        }
        //        // 设置单据状态
        //        doc.Status = Model.PurchaseReceivementStatusEnum.AllInWh;
        //        // 创建库存流水
        //        foreach (var inventory in newInventoryList)
        //        {
        //            if (!this.CreateInvLog(OperationTypeEnum.PurchaseReceivementPutaway, doc.DocNo, null, inventory.ID, null, inventory.Qty))
        //            {
        //                return;
        //            }
        //            // 创建单据库存关联关系
        //            if (!this.CreateInvRelation(DocTypeEnum.PurchaseReceivement, inventory.ID, doc.ID, inventory.Qty))  // 采购收货单上架操作
        //            {
        //                return;
        //            }
        //        }
        //        DC.SaveChanges();
        //        trans.Commit();
        //    }
        //}
    }
}
