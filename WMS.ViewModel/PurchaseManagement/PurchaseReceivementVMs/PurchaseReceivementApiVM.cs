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


namespace WMS.ViewModel.PurchaseManagement.PurchaseReceivementVMs
{
    public partial class PurchaseReceivementApiVM : BaseCRUDVM<PurchaseReceivement>
    {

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
            base.DoDelete();
        }

        /// <summary>
        /// 获取单据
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
            BaseOrganization org = doc.Organization;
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
                if(line.InspectStatus == Model.PurchaseReceivementLineInspectStatusEnum.AllInspected)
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
                if (dataLine.UnqualifiedAcceptQty > 0)
                {
                    if (dataLine.UnqualifiedAcceptDeal == null)
                    {
                        MSD.AddModelError("", $"行“{line.DocLineNo}”不合格接收数量大于0，不合格接收处理方式不能为空");
                        return;
                    }
                    if(dataLine.UnqualifiedAcceptDeal != 2 && dataLine.UnqualifiedAcceptDeal != 3 && dataLine.UnqualifiedAcceptDeal != 5)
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
    }
}
