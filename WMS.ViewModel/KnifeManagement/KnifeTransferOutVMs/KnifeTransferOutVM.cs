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
using FluentStorage.Utils.Extensions;
using WMS.ViewModel.KnifeManagement.KnifeVMs;
using WMS.ViewModel.KnifeManagement.KnifeTransferOutLineVMs;
namespace WMS.ViewModel.KnifeManagement.KnifeTransferOutVMs
{
    public partial class KnifeTransferOutVM : BaseCRUDVM<KnifeTransferOut>
    {

        public List<string> KnifeManagementKnifeTransferOutFTempSelected { get; set; }
        public KnifeTransferOutLineKnifeTransferOutDetailListVM KnifeTransferOutLineKnifeTransferOutList { get; set; }
        public KnifeTransferOutLineKnifeTransferOutDetailListVM1 KnifeTransferOutLineKnifeTransferOutList1 { get; set; }
        public KnifeTransferOutLineKnifeTransferOutDetailListVM2 KnifeTransferOutLineKnifeTransferOutList2 { get; set; }

        public KnifeTransferOutVM()
        {

            SetInclude(x => x.HandledBy);
            SetInclude(x => x.ToWh);
            KnifeTransferOutLineKnifeTransferOutList = new KnifeTransferOutLineKnifeTransferOutDetailListVM();
            KnifeTransferOutLineKnifeTransferOutList.DetailGridPrix = "Entity.KnifeTransferOutLine_KnifeTransferOut";
            KnifeTransferOutLineKnifeTransferOutList1 = new KnifeTransferOutLineKnifeTransferOutDetailListVM1();
            KnifeTransferOutLineKnifeTransferOutList1.DetailGridPrix = "Entity.KnifeTransferOutLine_KnifeTransferOut";
            KnifeTransferOutLineKnifeTransferOutList2 = new KnifeTransferOutLineKnifeTransferOutDetailListVM2();
            KnifeTransferOutLineKnifeTransferOutList2.DetailGridPrix = "Entity.KnifeTransferOutLine_KnifeTransferOut";

        }

        protected override void InitVM()
        {

            KnifeTransferOutLineKnifeTransferOutList.CopyContext(this);
            KnifeTransferOutLineKnifeTransferOutList1.CopyContext(this);
            KnifeTransferOutLineKnifeTransferOutList2.CopyContext(this);

        }

        public override DuplicatedInfo<KnifeTransferOut> SetDuplicatedCheck()
        {
            var rv = CreateFieldsInfo(SimpleField(x => x.DocNo));
            return rv;

        }
        public override void Validate()
        {
            if (Entity.KnifeTransferOutLine_KnifeTransferOut.GroupBy(x => new { x.KnifeTransferOutId, x.KnifeId }).Any(x => x.Count() > 1))
            {
                MSD.AddModelError("", "刀具重复");
                return;
            }
            base.Validate();
        }
        public override void DoAdd()
        {
            if (Entity.KnifeTransferOutLine_KnifeTransferOut.Count == 0)
            {
                MSD.AddModelError("", "请输入刀具");
                return;
            }
            base.DoAdd();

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
        /// 刀具调出预处理
        /// </summary>
        /// <param name="info"></param>
        /// <param name="tran"></param>
        public void DoInitByInfo(KnifeTransferOutInputInfo info, IDbContextTransaction tran)
        {
            try
            {
                //校验
                //1.仓管员当前登录状态
                if (!Wtm.LoginUserInfo.Attributes.HasKey("WarehouseId") || Wtm.LoginUserInfo.Attributes["WarehouseId"] == null)
                {
                    MSD.AddModelError("", "登录信息已过期，请重新登录");
                    return;
                }
                Guid whid;//当前pda持有者(仓管员)的存储地点
                Guid.TryParse(Wtm.LoginUserInfo.Attributes["WarehouseId"].ToString(), out whid);
                //2.info非空检验
                if (string.IsNullOrEmpty(info.ToWhId) 
                    //|| string.IsNullOrEmpty(info.FromWhId) //泽宇周六不在没得改 调出单的调出存储地点先用系统里的
                    || info.Knifes is null || info.Knifes.Count == 0
                    )
                {
                    MSD.AddModelError("", "输入参数不足 请检查");
                    return;
                }
                //3.调出单的目标调入存储地点和和当前登录用户的所在存储地点不可一致    一致的属于移库操作 在一步式的初始化中实现 这里是单独的调出操作
                var ToWh = DC.Set<BaseWareHouse>().FirstOrDefault(x => x.ID.ToString() == info.ToWhId);
                if (ToWh.ID == whid)
                {
                    MSD.AddModelError("", "调出单的目标调入存储地点不可与当前登录的存储地点一致");
                    return;
                }
               /* var FromWh = DC.Set<BaseWareHouse>().FirstOrDefault(x => x.ID.ToString() == info.FromWhId);
                if (FromWh.ID != whid)
                {
                    MSD.AddModelError("", "调出单的调出存储地点只能是当前登录的存储地点");
                    return;
                }*/
                //4.调出单的刀具的存储地点与当前登录用户的存储地点一致 刀具都是在库的
                var knifeIds = info.Knifes.Select(x => x.KnifeId).ToList();
                var knifes = DC.Set<Knife>()
                    .Include(x=>x.WhLocation)
                        .ThenInclude(x=>x.WhArea)
                            .ThenInclude(x=>x.WareHouse)
                    .CheckIDs(knifeIds)
                    .ToList();
                foreach(var knife in knifes)
                {
                    if (knife.WhLocation.WhArea.WareHouse.ID != whid)
                    {
                        MSD.AddModelError("",$"{knife.SerialNumber}的存储地点与当前用户登录的不一致 无法进行调出操作");
                        return;
                    }
                    if (knife.Status != KnifeStatusEnum.InStock)
                    {
                        MSD.AddModelError("", $"{knife.SerialNumber}不在库 无法进行调出操作");
                        return;
                    }
                    if (knife.WhLocation.Locked == true)
                    {
                        MSD.AddModelError("", $"{knife.SerialNumber}所在的库位{knife.WhLocation.Code}已锁定 不可用");
                        return;
                    }
                    if (knife.WhLocation.IsEffective == EffectiveEnum.Ineffective || knife.WhLocation.AreaType != WhLocationEnum.Normal)
                    {
                        MSD.AddModelError("", $"刀具{knife.SerialNumber}所在库位{knife.WhLocation.Code}无效");
                        return ;
                    }
                }
                //给调出单vm赋值
                var handledBy = DC.Set<FrameworkUser>().FirstOrDefault(x => x.ITCode == LoginUserInfo.ITCode);//经办人
                var DocNoVm = Wtm.CreateVM<BaseSequenceDefineVM>();//单号vm
                var KnifeTransferOutDocNo = DocNoVm.GetSequence("KnifeTransferOutRule", tran);//生成调出单单号

                Entity.DocNo = KnifeTransferOutDocNo;
                Entity.Status = KnifeOrderStatusEnum.Open;
                Entity.HandledById = handledBy.ID.ToString();
                Entity.ToWhId =Guid.Parse(info.ToWhId);
                //Entity.FromWHId =Guid.Parse(info.FromWhId);
                Entity.FromWHId =whid;
                Entity.Memo =info.Memo;
                Entity.WareHouseId = whid;

                Entity.KnifeTransferOutLine_KnifeTransferOut = new List<KnifeTransferOutLine>();
                foreach( var line in info.Knifes)
                {
                    var knife = knifes.FirstOrDefault(x => x.ID == Guid.Parse(line.KnifeId));
                    Entity.KnifeTransferOutLine_KnifeTransferOut.Add( new KnifeTransferOutLine { 
                        KnifeId= Guid.Parse(line.KnifeId),
                        Status=KnifeOrderStatusEnum.Open ,
                        FromWhLocationId = knife.WhLocationId,
                    }) ;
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
                        toCloseCombine.CloseTime = DateTime.Now;
                    }
                }
                #endregion
                DC.SaveChanges();

            }
            catch (Exception e)
            {
                MSD.AddModelError("", "捕获到异常:"+ e.Message);
                return;
            }
        }
        /// <summary>
        /// 刀具调出审核
        /// </summary>
        public void DoApproved()
        {
            try
            {
                //校验
                //1.仓管员当前登录状态
                if (!Wtm.LoginUserInfo.Attributes.HasKey("WarehouseId") || Wtm.LoginUserInfo.Attributes["WarehouseId"] == null)
                {
                    MSD.AddModelError("", "登录信息已过期，请重新登录");
                    return;
                }
                Guid whid;//当前pda持有者(仓管员)的存储地点
                Guid.TryParse(Wtm.LoginUserInfo.Attributes["WarehouseId"].ToString(), out whid);
                //2.调出单非空检验
                if (string.IsNullOrEmpty(Entity.DocNo)
                    || string.IsNullOrEmpty(Entity.HandledById)
                    || string.IsNullOrEmpty(Entity.ToWhId.ToString())
                    || Entity.Status!=KnifeOrderStatusEnum.Open
                    || Entity.KnifeTransferOutLine_KnifeTransferOut is null || Entity.KnifeTransferOutLine_KnifeTransferOut.Count == 0
                    )
                {
                    MSD.AddModelError("", "调出单参数不足 请检查");
                    return;
                }
                //3.调出单的目标调入存储地点和和当前登录用户的所在存储地点不一致 这点不需要 这是两步式独有的  这类审核是通用的
               
                //4.调出单的刀具的存储地点与当前登录用户的存储地点一致 刀具都是在库的
                var knifeIds = Entity.KnifeTransferOutLine_KnifeTransferOut.Select(x => x.KnifeId.ToString()).ToList();
                var knifes = DC.Set<Knife>()
                    .Include(x => x.WhLocation)
                        .ThenInclude(x => x.WhArea)
                            .ThenInclude(x => x.WareHouse)
                    .CheckIDs(knifeIds)
                    .ToList();
                foreach (var knife in knifes)
                {
                    if (knife.WhLocation.WhArea.WareHouse.ID != whid)
                    {
                        MSD.AddModelError("", $"{knife.SerialNumber}的存储地点与当前用户登录的不一致 无法进行调出操作");
                        return;
                    }
                    if (knife.Status != KnifeStatusEnum.InStock)
                    {
                        MSD.AddModelError("", $"{knife.SerialNumber}不在库 无法进行调出操作");
                        return;
                    }
                }

                //审核阶段 自己 刀具 操作
                var currentTime = DateTime.Now;//当前时间
                var handledBy = DC.Set<FrameworkUser>().FirstOrDefault(x => x.ITCode == LoginUserInfo.ITCode);//仓管员
                if (handledBy is null)
                {
                    MSD.AddModelError("", "未找到有效的仓管员");
                    return;
                }
                var handledBy_operator = DC.Set<BaseOperator>()
                    .Include(x => x.Department)
                        .ThenInclude(x => x.Organization)
                    .Where(x => x.IsValid == true)
                    .FirstOrDefault(x => x.Code.ToString() == LoginUserInfo.ITCode && x.Department.Organization.Code == "0410");//仓管员_业务员类型
                if (handledBy_operator is null)
                {
                    MSD.AddModelError("", "请先配置U9仓管员的业务员身份并同步到wms");
                    return;
                }
                Entity.Status = KnifeOrderStatusEnum.Approved;
                Entity.HandledById = handledBy.ID.ToString();
                Entity.HandledBy = handledBy;
                Entity.ApprovedTime = currentTime;
                Entity.UpdateBy = handledBy.Name;
                Entity.UpdateTime = currentTime;
                foreach(var line in Entity.KnifeTransferOutLine_KnifeTransferOut)
                {
                    line.Status = KnifeOrderStatusEnum.Approved;
                }
                foreach(var knife in knifes)
                {
                    //刀变化
                    knife.Status = KnifeStatusEnum.Transferring;
                    knife.HandledById = Entity.HandledById;
                    knife.HandledBy = handledBy;
                    knife.HandledByName = handledBy.Name;
                    knife.LastOperationDate = currentTime;
                    knife.UpdateBy = handledBy.Name;
                    knife.UpdateTime = currentTime;
                    //生成操作
                    DC.Set<KnifeOperation>().Add(new KnifeOperation
                    {
                        KnifeId = knife.ID,
                        DocNo = Entity.DocNo,
                        OperationType = KnifeOperationTypeEnum.TransferOut,
                        OperationTime = currentTime,
                        OperationBy = handledBy_operator,
                        OperationById = handledBy_operator.ID,
                        HandledById = handledBy.ID.ToString(),
                        HandledBy = handledBy,
                        HandledByName = handledBy.Name,
                        UsedDays = 0,
                        TotalUsedDays = knife.TotalUsedDays,
                        RemainingDays = knife.RemainingUsedDays,
                        CurrentLife = knife.CurrentLife,
                        WhLocationId = knife.WhLocationId,
                        GrindNum = knife.GrindCount,
                        CreateBy = LoginUserInfo.Name,
                        CreateTime = currentTime
                    });
                }
                               
                DC.SaveChanges();

            }
            catch (Exception e)
            {
                MSD.AddModelError("捕获到异常:", e.Message);
                return;
            }
        }

        /// <summary>
        /// 调出单界面获取调入存储地点列表
        /// </summary>
        /// <returns></returns>
        public List<BaseWareHoustReturn> GetToWhList()
        {
            var result = new List<BaseWareHoustReturn>();
            try
            {
                Guid whid;//当前pda持有者(仓管员)的存储地点
                Guid.TryParse(Wtm.LoginUserInfo.Attributes["WarehouseId"].ToString(), out whid);
                var Whs = DC.Set<BaseWareHouse>()
                    
                    .Where(x => x.IsEffective == EffectiveEnum.Effective
                                && x.Code.StartsWith("D") && x.Name.Contains("刀具")&&x.Organization.Code=="0410"
                                && !x.Name.Contains("失效") && !x.Name.Contains("报废") && !x.Name.Contains("维修") && !x.Name.Contains("事业")
                                && x.ID!= whid//不要当前仓库
                                )
                    .ToList();
                if(Whs is null || Whs.Count == 0)
                {
                    MSD.AddModelError("", "未找到有效的存储地点");
                    return null;
                }
                foreach(var wh in Whs)
                {
                    result.Add(new BaseWareHoustReturn
                    {
                        Name= wh.Name,
                        ID=wh.ID,
                    });
                }
                return result;
            }
            catch (Exception e)
            {
                MSD.AddModelError("", "捕获到异常:"+e.Message);
                return null;
            }
        }
        /// <summary>
        /// 通过调出单获取刀具信息
        /// </summary>
        /// <param name="docNo">已审核的调出单单号</param>
        /// <returns></returns>
        public List<KnifeTransferOutLineReturn> GetKnifesByTransferOutDocNo(string docNo)
        {

            try
            {
                Guid whid;//当前pda持有者(仓管员)的存储地点
                Guid.TryParse(Wtm.LoginUserInfo.Attributes["WarehouseId"].ToString(), out whid);
                if (!Wtm.LoginUserInfo.Attributes.HasKey("WarehouseId") || Wtm.LoginUserInfo.Attributes["WarehouseId"] == null)
                {
                    MSD.AddModelError("", "登录信息已过期，请重新登录");
                    return null;
                }
                var transferOut = DC.Set<KnifeTransferOut>()
                    .Include(x=>x.KnifeTransferOutLine_KnifeTransferOut)
                        .ThenInclude(x=>x.Knife)
                    .FirstOrDefault(x => x.DocNo == docNo && x.Status == KnifeOrderStatusEnum.Approved );
                if (transferOut is null)
                {
                    MSD.AddModelError("", "未找到有效的调出单");
                    return null;
                }
                if (transferOut.ToWhId!= whid)
                {
                    MSD.AddModelError("", "当前存储地点获取调出单失败");
                    //MSD.AddModelError("", "调出单的调入存储地点与当前登录存储地点不符 调出单获取失败");
                    return null;
                }

                var result = new List<KnifeTransferOutLineReturn>();
                foreach ( var line in transferOut.KnifeTransferOutLine_KnifeTransferOut)
                {
                    result.Add(new KnifeTransferOutLineReturn
                    {
                        KnifeId = line.KnifeId.ToString(),
                        SerialNumber = line.Knife.SerialNumber,
                        IsClose = line.Status == KnifeOrderStatusEnum.ApproveClose
                    });
                }

                return result;
            }
            catch (Exception e)
            {
                MSD.AddModelError("", "捕获到异常:" + e.Message);
                return null;
            }
        }
    }
}
