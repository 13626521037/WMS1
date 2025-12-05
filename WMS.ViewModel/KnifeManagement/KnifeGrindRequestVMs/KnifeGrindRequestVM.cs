using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using WalkingTec.Mvvm.Core;
using WalkingTec.Mvvm.Core.Extensions;
using Microsoft.EntityFrameworkCore;

using WMS.Model.KnifeManagement;
using WMS.Model;
using Microsoft.EntityFrameworkCore.Storage;
using Elsa;
using WMS.Model.BaseData;
using WMS.ViewModel.BaseData.BaseSequenceDefineVMs;
using WMS.ViewModel.KnifeManagement.KnifeCombineVMs;
using WMS.ViewModel.KnifeManagement.KnifeScrapVMs;
using WMS.Util.U9Para.Knife;
using WMS.Util;
using System.Xml.Linq;
using WMS.ViewModel.KnifeManagement.KnifeGrindRequestLineVMs;
namespace WMS.ViewModel.KnifeManagement.KnifeGrindRequestVMs
{
    public partial class KnifeGrindRequestVM : BaseCRUDVM<KnifeGrindRequest>
    {
        
        public List<string> KnifeManagementKnifeGrindRequestFTempSelected { get; set; }
        public KnifeGrindRequestLineKnifeGrindRequestDetailListVM KnifeGrindRequestLineKnifeGrindRequestList { get; set; }
        public KnifeGrindRequestLineKnifeGrindRequestDetailListVM1 KnifeGrindRequestLineKnifeGrindRequestList1 { get; set; }
        public KnifeGrindRequestLineKnifeGrindRequestDetailListVM2 KnifeGrindRequestLineKnifeGrindRequestList2 { get; set; }
        public KnifeGrindRequestVM()
        {
            SetInclude(x => x.HandledBy);
            KnifeGrindRequestLineKnifeGrindRequestList = new KnifeGrindRequestLineKnifeGrindRequestDetailListVM();
            KnifeGrindRequestLineKnifeGrindRequestList.DetailGridPrix = "Entity.KnifeGrindRequestLine_KnifeGrindRequest";
            KnifeGrindRequestLineKnifeGrindRequestList1 = new KnifeGrindRequestLineKnifeGrindRequestDetailListVM1();
            KnifeGrindRequestLineKnifeGrindRequestList1.DetailGridPrix = "Entity.KnifeGrindRequestLine_KnifeGrindRequest";
            KnifeGrindRequestLineKnifeGrindRequestList2 = new KnifeGrindRequestLineKnifeGrindRequestDetailListVM2();
            KnifeGrindRequestLineKnifeGrindRequestList2.DetailGridPrix = "Entity.KnifeGrindRequestLine_KnifeGrindRequest";
        }

        protected override void InitVM()
        {
            KnifeGrindRequestLineKnifeGrindRequestList.CopyContext(this);
            KnifeGrindRequestLineKnifeGrindRequestList1.CopyContext(this);
            KnifeGrindRequestLineKnifeGrindRequestList2.CopyContext(this);
        }

        public override DuplicatedInfo<KnifeGrindRequest> SetDuplicatedCheck()
        {
            var rv = CreateFieldsInfo(SimpleField(x => x.DocNo));
            return rv;

        }

        public override void Validate()
        {
            if (Entity.KnifeGrindRequestLine_KnifeGrindRequest.GroupBy(x => new { x.KnifeGrindRequestId, x.KnifeId }).Any(x => x.Count() > 1))
            {
                MSD.AddModelError("", "刀具重复");
                return;
            }
            if (Entity.KnifeGrindRequestLine_KnifeGrindRequest.Count == 0)
            {
                MSD.AddModelError("", "刀具列表为空");
                return;
            }
            base.Validate();
        }
        public override void DoAdd()
        {
            //新增归还单的时候 固定值写死
            //单号可以考虑在这里 
            //状态写死 新建就是开立 到也没必要 都在外面过一遍 不然有漏的不好找 doadd就不加默认值了
            //Entity.Status = KnifeOrderStatusEnum.Open;
            if (Entity.KnifeGrindRequestLine_KnifeGrindRequest.Count == 0)
            {
                MSD.AddModelError("", "请输入刀具");
                return;
            }
            if (Entity.KnifeGrindRequestLine_KnifeGrindRequest.GroupBy(x => new { x.KnifeGrindRequestId, x.KnifeId }).Any(x => x.Count() > 1))
            {
                MSD.AddModelError("", "刀具重复");
                return;
            }
            base.DoAdd();
        }

        public override async Task DoEditAsync(bool updateAllFields = false)
        {
            if (Entity.Status != KnifeOrderStatusEnum.Open)
            {
                MSD.AddModelError("", "只有开立状态的单据可以修改");
                return;
            }
            await base.DoEditAsync();

        }

        public override async Task DoDeleteAsync()
        {
            if (Entity.Status != KnifeOrderStatusEnum.Open)
            {
                MSD.AddModelError("", "只有开立状态的单据可以删除");
                return;
            }
            await base.DoDeleteAsync();
        }
        public override void DoEdit(bool updateAllFields = false)
        {
            if (Entity.Status != KnifeOrderStatusEnum.Open)
            {
                MSD.AddModelError("", "只有开立状态的单据可以修改");
                return;
            }
            base.DoEdit();

        }

        public override void DoDelete()
        {
            if (Entity.Status != KnifeOrderStatusEnum.Open)
            {
                MSD.AddModelError("", "只有开立状态的单据可以删除");
                return;
            }
            base.DoDelete();

        }
        /// <summary>
        /// 修磨申请单预处理
        /// </summary>
        /// <param name="info"></param>
        /// <param name="tran"></param>
        public void DoInitByInfo(KnifeGrindRequestInputInfo info, IDbContextTransaction tran)
        {
            try
            {
                if (!Wtm.LoginUserInfo.Attributes.HasKey("WarehouseId") || Wtm.LoginUserInfo.Attributes["WarehouseId"] == null)
                {
                    MSD.AddModelError("", "登录信息已过期，请重新登录");
                    return;
                }
                Guid whid;//当前pda持有者(仓管员)的存储地点
                Guid.TryParse(Wtm.LoginUserInfo.Attributes["WarehouseId"].ToString(), out whid);
                var DocNoVm = Wtm.CreateVM<BaseSequenceDefineVM>();//单号vm
                var KnifeGrindRequestDocNo = DocNoVm.GetSequence("KnifeGrindRequestRule", tran);//生成归还单单号
                var currentTime = DateTime.Now;//当前时间
                var handledBy = DC.Set<FrameworkUser>().FirstOrDefault(x => x.ITCode == LoginUserInfo.ITCode);//经办人
                //info 非空校验
                if (info is null||info.Lines.Count==0)
                {
                    MSD.AddModelError("", "刀具列表为空 请检查");
                    return;
                }
                //刀具有效性校验
                var knifeIds = info.Lines.Select(x => x.KnifeId).ToList();
                var knifes = DC.Set<Knife>()
                    .Include(x=>x.WhLocation)
                        .ThenInclude(x=>x.WhArea)
                            .ThenInclude(x=>x.WareHouse)
                    .CheckIDs(knifeIds).ToList();
                foreach(var k in knifes)
                {
                    if (k.WhLocation.WhArea.WareHouseId != whid)
                    {
                        MSD.AddModelError("", $"{k.SerialNumber}不属于当前存储地点 不可修磨申请");
                        return;
                    }
                    if (k.Status != KnifeStatusEnum.InStock)
                    {
                        MSD.AddModelError("", $"{k.SerialNumber}不在库 无法修磨申请");
                        return;
                    }
                    if (k.WhLocation.Locked ==true)
                    {
                        MSD.AddModelError("", $"{k.SerialNumber}所在的库位{k.WhLocation.Code}已锁定 不可用");
                        return;
                    }
                    if (k.WhLocation.IsEffective == EffectiveEnum.Ineffective || k.WhLocation.AreaType != WhLocationEnum.Normal)
                    {
                        MSD.AddModelError("", $"刀具{k.SerialNumber}所在库位{k.WhLocation.Code}无效");
                        return ;
                    }
                }
                //校验通过 进行vm的初始化
                Entity.DocNo = KnifeGrindRequestDocNo;
                Entity.HandledBy = handledBy;
                Entity.HandledById = handledBy.ID.ToString();
                Entity.Status = KnifeOrderStatusEnum.Open;
                Entity.WareHouseId = whid;
                Entity.KnifeGrindRequestLine_KnifeGrindRequest = new List<KnifeGrindRequestLine>();
                foreach (var knife in knifes)
                {             
                        Entity.KnifeGrindRequestLine_KnifeGrindRequest.Add(new KnifeGrindRequestLine { 
                            KnifeId = knife.ID ,
                            Status = KnifeOrderStatusEnum.Open,
                            FromWhLocationId = knife.WhLocationId,

                        });
                }

                #region 关闭涉及的组合单
                var toCloseCombineLines = DC.Set<KnifeCombineLine>()
                    .Include(x => x.KnifeCombine)
                    .Where(x => x.KnifeCombine.Status == KnifeOrderStatusEnum.Approved)//组合单是已核准状态
                    .Where(x => knifes.Contains(x.Knife))//刀id和组合行的刀id匹配 
                    .ToList();
                if (toCloseCombineLines != null) //涉及的组合单不一定有 有的话关闭 
                {
                    var toCloseCombines = toCloseCombineLines.Select(x => x.KnifeCombine).Distinct().ToList();
                    foreach (var toCloseCombine in toCloseCombines)
                    {
                        toCloseCombine.Status = KnifeOrderStatusEnum.ApproveClose;
                        toCloseCombine.CloseTime = currentTime;
                    }
                }
                #endregion
                DC.SaveChanges();
            }
            catch (Exception e)
            {
                MSD.AddModelError("", " " + e.Message);
            }
        }
        /// <summary>
        /// 刀具修磨申请单审核
        /// </summary>
        /// <param name="tran"></param>
         public void DoApproved(IDbContextTransaction tran)
        {
            try
            {
                //校验的必要性?请求从控制器进入 业务操作先初始化vm  初始化的时候已经校验了 到这一步有可能被修改? 没有吧?  结论:审核不做校验


                // 重新加载 Entity 
                Entity = DC.Set<KnifeGrindRequest>()
                    .Include(x => x.KnifeGrindRequestLine_KnifeGrindRequest)
                        .ThenInclude(line => line.Knife) 
                            .ThenInclude(k => k.ItemMaster) 
                    .FirstOrDefault(x => x.ID == Entity.ID);
                var currentTime = DateTime.Now;
                var handledBy = DC.Set<FrameworkUser>().FirstOrDefault(x => x.ITCode == LoginUserInfo.ITCode);//经办人
                if(handledBy is null)
                {
                    MSD.AddModelError("", $"未检测到有效的登录人");
                    return;
                }
                var handledBy_operator = DC.Set<BaseOperator>()
                   .Include(x => x.Department)
                       .ThenInclude(x => x.Organization)
                       .Where(x => x.IsValid == true)
                   .FirstOrDefault(x => x.Code.ToString() == LoginUserInfo.ITCode&&x.Department.Organization.Code=="0200");//领用人_业务员类型 必定属于刀具中心 修磨请购要在营销中心
                if(handledBy_operator is null)
                {
                    MSD.AddModelError("", $"仓管员的U9的台邦电机工业集团有限中业务员未配置 操作失败");
                    return;
                }
                var knifes = Entity.KnifeGrindRequestLine_KnifeGrindRequest.Select(x => x.Knife).ToList();
                var knifes_actualItem = new List<(Knife knife, BaseItemMaster itemMaster)>();
                foreach(var k in knifes)
                {
                    BaseItemMaster i = k.ItemMaster;
                    if (k.ActualItemCode != k.ItemMaster.Code)
                    {
                        i = DC.Set<BaseItemMaster>()
                            .Where(x => x.Code == k.ActualItemCode && x.Organization.Code == "0200")
                            .FirstOrDefault();
                        if (i == null)
                        {
                            MSD.AddModelError("", $"{k.SerialNumber}的实际料号{k.ActualItemCode}在台邦电机工业集团有限公司[0200]中不存在 无法生成请购单");
                            return;
                        }
                    }
                    knifes_actualItem.Add((k,i));
                }
                //审核修改对象:   修磨申请  刀具的详细信息  操作记录-修磨申请(U9请购)
                //修磨申请单变化 状态 审核时间 经办人  修改时间 修改人 
                Entity.Status = KnifeOrderStatusEnum.Approved;
                Entity.HandledById = handledBy.ID.ToString();
                Entity.HandledBy = handledBy;
                Entity.ApprovedTime = currentTime;
                Entity.UpdateBy = LoginUserInfo.Name;
                Entity.UpdateTime = currentTime;
                //U9 创建并审核请购单
                string u9Url = Wtm.ConfigInfo.AppSettings["U9Url"];
                string entCode = Wtm.ConfigInfo.AppSettings["EntCode"];
                U9ApiHelper apiHelper = new U9ApiHelper(u9Url, entCode, "0200", LoginUserInfo.ITCode);//刀具修磨申请 固定组织 台邦电机工业集团
                U9Return<PRInfoReturn> u9Return = apiHelper.CreateAndApprovedPR(handledBy_operator, knifes_actualItem, Entity.DocNo);
                if (!u9Return.Success)
                {
                    MSD.AddModelError("", "U9创建并审核请购单失败:" + u9Return.Msg);
                    return;
                }
                Entity.U9PRDocNo = u9Return.Entity.DocNo;//修磨申请要加上u9单号
                foreach (var line in Entity.KnifeGrindRequestLine_KnifeGrindRequest)
                {
                    line.Status = KnifeOrderStatusEnum.Approved;
                    var knife = line.Knife;
                    //修改 刀具
                    knife.Status = KnifeStatusEnum.GrindRequested;
                    knife.HandledById = Entity.HandledById;
                    knife.HandledBy = Entity.HandledBy;
                    knife.HandledByName = Entity.HandledBy.Name;

                    knife.LastOperationDate = currentTime;
                    knife.UpdateBy = LoginUserInfo.Name;
                    knife.UpdateTime = currentTime;
                    //新增 操作记录-归还
                    DC.Set<KnifeOperation>().Add(new KnifeOperation
                    {
                        KnifeId = knife.ID,
                        DocNo = Entity.DocNo,
                        OperationType = KnifeOperationTypeEnum.GrindRequest,
                        OperationTime = currentTime,
                        OperationBy = handledBy_operator,
                        OperationById = handledBy_operator.ID,
                        HandledBy = Entity.HandledBy,
                        HandledById = Entity.HandledById,
                        HandledByName = Entity.HandledBy.Name,

                        UsedDays = 0,
                        TotalUsedDays = line.Knife.TotalUsedDays,
                        RemainingDays = line.Knife.RemainingUsedDays,
                        CurrentLife = line.Knife.CurrentLife,
                        WhLocationId = line.Knife.WhLocationId,
                        WhLocation = line.Knife.WhLocation,
                        GrindNum = line.Knife.GrindCount,

                        U9SourceLineID = u9Return.Entity.Lines.Where(x=>x.KnifeNO==knife.SerialNumber).Select(x=>x.PrlineId).First().ToString(),
                        CreateBy = LoginUserInfo.Name,
                        CreateTime = currentTime,
                    });
                }
                      


                DC.SaveChanges();
                if (!MSD.IsValid) 
                {
                    MSD.AddModelError("", "校验未通过:"+MSD.GetFirstError());
                    return;
                }
            }
            catch (Exception ex)
            {
                MSD.AddModelError("", $"捕获异常: {ex.Message} ");
                return;
            }
        }
        /// <summary>
        /// U9采购单审核/弃审回写修磨申请单
        /// </summary>
        /// <param name="info"></param>
        public void UpdateKnifeGrindRequestByU9(List<UpdateKnifeGrindRequestByU9Input> info)
        {
            try
            {
                //校验
                if (info==null||info.Any(x => string.IsNullOrEmpty(x.KnifeSerialNumber)))
                {
                    MSD.AddModelError("", "刀具序列号不可存在空值");
                    return;
                }
                var KnifeSerialNumbers = info.Select(x => x.KnifeSerialNumber).ToList();
                var Knifes = DC.Set<Knife>()
                    .Where(x => KnifeSerialNumbers.Contains(x.SerialNumber))
                    .ToList();
                if(Knifes.Count!= info.Count)
                {
                    MSD.AddModelError("", "存在无效的刀具系列号");
                    return;
                }
                var KnifeGrindRequestLines = DC.Set<KnifeGrindRequestLine>()
                    .Include(x => x.Knife)
                    .Include(x=>x.KnifeGrindRequest)
                    .Where(x => x.Status == KnifeOrderStatusEnum.Approved)
                    .Where(x => KnifeSerialNumbers.Contains(x.Knife.SerialNumber))
                    .ToList();
                if (KnifeGrindRequestLines.Count != Knifes.Count)
                {
                    MSD.AddModelError("", "存在异常的修磨申请行");
                    return;
                }
                //修改
                foreach(var line in KnifeGrindRequestLines)
                {
                    var inputLine = info.FirstOrDefault(x => x.KnifeSerialNumber == line.Knife.SerialNumber);
                    line.U9PODocNo = inputLine.PODocNo;
                    line.U9PODocLineNo = inputLine.PODocLineNo;
                    line.KnifeGrindRequest.LastU9PODocNo = inputLine.PODocNo;
                }
                
            }
            catch (Exception ex)
            {
                MSD.AddModelError("", $"捕获异常: {ex.Message} ");
                return;
            }
        }
    }
}
