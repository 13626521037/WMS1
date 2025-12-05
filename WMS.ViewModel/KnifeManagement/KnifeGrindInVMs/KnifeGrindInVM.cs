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
using WMS.Util;
using Microsoft.EntityFrameworkCore.Storage;
using Elsa;
using WMS.ViewModel.BaseData.BaseSequenceDefineVMs;
using WMS.ViewModel.KnifeManagement.KnifeVMs;
using WMS.ViewModel.KnifeManagement.KnifeGrindInLineVMs;
using WMS.Model.BaseData;
using WMS.Util.U9Para.Knife;
namespace WMS.ViewModel.KnifeManagement.KnifeGrindInVMs
{
    public partial class KnifeGrindInVM : BaseCRUDVM<KnifeGrindIn>
    {

        public List<string> KnifeManagementKnifeGrindInFTempSelected { get; set; }
        public KnifeGrindInLineKnifeGrindInDetailListVM KnifeGrindInLineKnifeGrindInList { get; set; }
        public KnifeGrindInLineKnifeGrindInDetailListVM1 KnifeGrindInLineKnifeGrindInList1 { get; set; }
        public KnifeGrindInLineKnifeGrindInDetailListVM2 KnifeGrindInLineKnifeGrindInList2 { get; set; }
        public KnifeGrindInVM()
        {
            SetInclude(x => x.HandledBy);
            KnifeGrindInLineKnifeGrindInList = new KnifeGrindInLineKnifeGrindInDetailListVM();
            KnifeGrindInLineKnifeGrindInList.DetailGridPrix = "Entity.KnifeGrindInLine_KnifeGrindIn";
            KnifeGrindInLineKnifeGrindInList1 = new KnifeGrindInLineKnifeGrindInDetailListVM1();
            KnifeGrindInLineKnifeGrindInList1.DetailGridPrix = "Entity.KnifeGrindInLine_KnifeGrindIn";
            KnifeGrindInLineKnifeGrindInList2 = new KnifeGrindInLineKnifeGrindInDetailListVM2();
            KnifeGrindInLineKnifeGrindInList2.DetailGridPrix = "Entity.KnifeGrindInLine_KnifeGrindIn";
        }

        protected override void InitVM()
        {
            KnifeGrindInLineKnifeGrindInList.CopyContext(this);
            KnifeGrindInLineKnifeGrindInList1.CopyContext(this);
            KnifeGrindInLineKnifeGrindInList2.CopyContext(this);


        }

        public override DuplicatedInfo<KnifeGrindIn> SetDuplicatedCheck()
        {
            var rv = CreateFieldsInfo(SimpleField(x => x.DocNo));
            return rv;

        }

        public override async Task DoAddAsync()        
        {
            
            await base.DoAddAsync();

        }

        public override async Task DoEditAsync(bool updateAllFields = false)
        {
            
            await base.DoEditAsync();

        }

        public override async Task DoDeleteAsync()
        {
            await base.DoDeleteAsync();

        }
        public override void Validate()
        {
            if (Entity.KnifeGrindInLine_KnifeGrindIn.Count == 0)
            {
                MSD.AddModelError("", "请输入刀具");
                return;
            }
            if (Entity.KnifeGrindInLine_KnifeGrindIn.GroupBy(x => new { x.KnifeGrindInId, x.KnifeId }).Any(x => x.Count() > 1))
            {
                MSD.AddModelError("", "刀具重复");
                return;
            }

            base.Validate();
        }

        public override void DoAdd()
        {
            if (Entity.KnifeGrindInLine_KnifeGrindIn.Count == 0)
            {
                MSD.AddModelError("", "请输入刀具");
                return;
            }
            if (Entity.KnifeGrindInLine_KnifeGrindIn.GroupBy(x => new { x.KnifeGrindInId, x.KnifeId }).Any(x => x.Count() > 1))
            {
                MSD.AddModelError("", "刀具重复");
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
        /// 修磨入库时通过收货单获取刀具信息
        /// </summary>
        /// <param name="RcvDocNo"></param>
        /// <returns></returns>
        public List<KnifeGrindInLineReturn> GetKnifesByRcvDocNo(string RcvDocNo)
        {
            var result = new List<KnifeGrindInLineReturn>();
            try
            {
                //调u9接口  根据单号 获取请购行list
                string u9Url = Wtm.ConfigInfo.AppSettings["U9Url"];
                string entCode = Wtm.ConfigInfo.AppSettings["EntCode"];
                U9ApiHelper apiHelper = new U9ApiHelper(u9Url, entCode, "0410", LoginUserInfo.ITCode);// 固定组织
                U9Return<List<GetKnifeInfosByRcvDocNoResult>> u9Return = (U9Return<List<GetKnifeInfosByRcvDocNoResult>>)apiHelper.GetKnifeInfosByRcvDocNo(RcvDocNo);
                if (!u9Return.Success)
                {
                    MSD.AddModelError("", "" + u9Return.Msg);
                    return null;
                }
                var knifeSerialNumbers = u9Return.Entity.Select(x => x.KnifeNO).ToList();
                var knifes = DC.Set<Knife>().Where(x => knifeSerialNumbers.Contains(x.SerialNumber)).ToList();
                if(knifes.Count!= u9Return.Entity.Count)
                {
                    MSD.AddModelError("", "收货单中存在无效刀具行 ");
                    return null;
                }
                if (knifes.Any(x => x.Status != KnifeStatusEnum.GrindingOut))
                {
                    MSD.AddModelError("", "存在刀具状态不为修磨出库 ");
                    return null;
                }
                foreach (var line in u9Return.Entity)
                {
                    var knife = knifes.FirstOrDefault(x => x.SerialNumber == line.KnifeNO);
                    result.Add(new KnifeGrindInLineReturn
                    {
                        KnifeId = knife.ID.ToString(),
                        SerialNumber = knife.SerialNumber,
                        U9RcvLineId = line.RcvlineId,
                        GrindKnifeNO = knife.GrindKnifeNO,
                    });
                }
                return result;
            }
            catch (Exception e)
            {
                MSD.AddModelError("", "" + e.Message);
                return null;
            }
        }
        /// <summary>
        /// 修磨入库单预处理
        /// </summary>
        /// <param name="info"></param>
        /// <param name="tran"></param>
        public void DoInitByInfo(KnifeGrindInInputInfo info, IDbContextTransaction tran)
        {
            try
            {
                //登录状态校验
                if (!Wtm.LoginUserInfo.Attributes.HasKey("WarehouseId") || Wtm.LoginUserInfo.Attributes["WarehouseId"] == null)
                {
                    MSD.AddModelError("", "登录信息已过期，请重新登录");
                    return;
                }
                Guid whid;//当前pda持有者(仓管员)的存储地点
                Guid.TryParse(Wtm.LoginUserInfo.Attributes["WarehouseId"].ToString(), out whid);
                //校验:传入参数非空
                if (info is null || info.Lines is null || info.Lines.Count == 0||string.IsNullOrEmpty(info.RcvDocNo))
                {
                    MSD.AddModelError("", "修磨入库参数不足");
                    return;
                }
                //校验:传入参数行非空
                foreach (var line in info.Lines)
                {
                    if (string.IsNullOrEmpty(line.WhLocationId))
                    {
                        MSD.AddModelError("", "修磨入库参数不足");
                        return;
                    }
                    if (string.IsNullOrEmpty(line.U9RcvLineId))
                    {
                        MSD.AddModelError("", "修磨入库参数不足");
                        return;
                    }
                    if (string.IsNullOrEmpty(line.KnifeId))
                    {
                        MSD.AddModelError("", "修磨入库参数不足");
                        return;
                    }
                }
                //校验:有效性 刀具状态校验 
                var knifeIds_string = info.Lines.Select(x => x.KnifeId).ToList();
                var knifes = DC.Set<Knife>()
                    .Include(x => x.WhLocation)
                        .ThenInclude(x => x.WhArea)
                            .ThenInclude(x => x.WareHouse)
                    .CheckIDs(knifeIds_string)
                    .ToList();
                if (knifes.Count != info.Lines.Count)
                {
                    MSD.AddModelError("", $"刀具信息有误 存在失效或重复 无法进行操作");
                    return;
                }
                foreach (var k in knifes)
                {
                    if (k.WhLocation.WhArea.WareHouseId != whid)
                    {
                        MSD.AddModelError("", $"{k.SerialNumber}不属于当前登录存储地点 无法进行操作");
                        return;
                    }
                    if (k.Status != KnifeStatusEnum.GrindingOut)
                    {
                        MSD.AddModelError("", $"{k.SerialNumber}未修磨出库 无法进行修磨入库");
                        return;
                    }
                    //修磨入库检查原来的库位?可以考虑不检查 只检查归还的库位  原库位没有意义
                    /*if (k.WhLocation.Locked == true)
                    {
                        MSD.AddModelError("", $"{k.SerialNumber}所在的库位{k.WhLocation.Code}已锁定 不可用");
                        return;
                    }
                    if (k.WhLocation.IsEffective == EffectiveEnum.Ineffective || k.WhLocation.AreaType != WhLocationEnum.Normal)
                    {
                        MSD.AddModelError("", $"刀具{k.SerialNumber}所在库位{k.WhLocation.Code}无效");
                        return ;
                    }*/
                }
                //校验:有效性 存储地点 
                var whlocationIds = info.Lines.Select(x => Guid.Parse(x.WhLocationId)).ToList();
                var whlocations = DC.Set<BaseWhLocation>()
                        .Include(x => x.WhArea)
                            .ThenInclude(x => x.WareHouse)
                    .Where(x=>whlocationIds.Contains(x.ID)).ToList();
                foreach (var whlocation in whlocations)
                {
                    if (whlocation.WhArea.WareHouseId != whid)
                    {
                        MSD.AddModelError("", $"{whlocation.Name}不属于当前登录存储地点 无法进行操作");
                    }
                    if (whlocation.Locked == true)
                    {
                        MSD.AddModelError("", $"库位{whlocation.Code}已锁定 不可用");
                        return;
                    }
                    if (whlocation.IsEffective == EffectiveEnum.Ineffective || whlocation.AreaType != WhLocationEnum.Normal)
                    {
                        MSD.AddModelError("", $"库位{whlocation.Code}无效");
                        return;
                    }
                }
                //生成修磨入库单
                var DocNoVm = Wtm.CreateVM<BaseSequenceDefineVM>();//单号vm
                var KnifeGrindInDocNo = DocNoVm.GetSequence("KnifeGrindInRule", tran);//生成归还单单号
                var handledBy = DC.Set<FrameworkUser>().FirstOrDefault(x => x.ITCode == LoginUserInfo.ITCode);//经办人

                Entity.DocNo = KnifeGrindInDocNo;
                Entity.HandledBy = handledBy;
                Entity.HandledById = handledBy.ID.ToString();
                Entity.Status = KnifeOrderStatusEnum.Open;
                Entity.U9RcvDocNo = info.RcvDocNo;
                Entity.WareHouseId = whid;
                Entity.KnifeGrindInLine_KnifeGrindIn = new List<KnifeGrindInLine>();
                foreach (var line in info.Lines)
                {
                    var knife = knifes.FirstOrDefault(x => x.ID == Guid.Parse(line.KnifeId));
                    Entity.KnifeGrindInLine_KnifeGrindIn.Add(new KnifeGrindInLine { 
                        KnifeId = Guid.Parse(line.KnifeId),
                        ToWhLocationId= Guid.Parse(line.WhLocationId),
                        FromWhLocationId = knife.WhLocationId,
                    }
                    );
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

                return;
            }
            catch (Exception e)
            {
                MSD.AddModelError("", "" + e.Message);
                return;
            }
        }
        /// <summary>
        /// 修磨入库单审核
        /// </summary>
        /// <param name="info"></param>
        /// <param name="tran"></param>
        public void DoApproved(KnifeGrindInInputInfo info,IDbContextTransaction tran)
        {
            //审核 该自己  改刀具  加操作(收货行)  审核收货单  更新刀具平均寿命表(并不)
            try
            {
                Entity = DC.Set<KnifeGrindIn>()
                    .Include(x=>x.KnifeGrindInLine_KnifeGrindIn).ThenInclude(x=>x.Knife).ThenInclude(x => x.ItemMaster)
                    .Where(x => x.ID == Entity.ID).FirstOrDefault();
                var currentTime = DateTime.Now;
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
                Entity.ApprovedTime = currentTime;
                Entity.UpdateBy = LoginUserInfo.Name;
                Entity.UpdateTime = currentTime;

                //U9访问寿命接口 取寿命表 一会给刀具的修磨寿命赋值 一次访问所有料号
                var itemCodes = Entity.KnifeGrindInLine_KnifeGrindIn.Select(x => x.Knife.ItemMaster.Code).Distinct().ToList();
                //var itemLives = GetKnifesLivesSV.GetKnifesLives_1(itemCodes);
                var itemLivesReturn = Wtm.CreateVM<KnifeVM>().GetKnifesLives_2(itemCodes);
                if (itemLivesReturn is null)
                {
                    MSD.AddModelError("", "获取U9刀具寿命失败");
                    return;
                }
                if (itemLivesReturn.Success == false)
                {
                    MSD.AddModelError("", "" + itemLivesReturn.Message);
                    return;
                }

                foreach (var line in Entity.KnifeGrindInLine_KnifeGrindIn)
                {
                    var knife = line.Knife;
                    int currentLife = 0;


                    //修改 刀具
                    knife.Status = KnifeStatusEnum.InStock;
                    knife.HandledBy = Entity.HandledBy;
                    knife.HandledById = Entity.HandledById;
                    knife.LastOperationDate = currentTime;
                    knife.WhLocationId = line.ToWhLocationId;
                    knife.GrindCount += 1;
                    switch (knife.GrindCount)
                    {
                        case 1:
                            currentLife = (int)itemLivesReturn.Data.Where(x => x.ItemMaster == line.Knife.ItemMaster.Code).Select(x => x.FirstDepreciationLife).First();
                            break;
                        case 2:
                            currentLife = (int)itemLivesReturn.Data.Where(x => x.ItemMaster == line.Knife.ItemMaster.Code).Select(x => x.SecondDepreciationLife).First();
                            break;
                        case 3:
                            currentLife = (int)itemLivesReturn.Data.Where(x => x.ItemMaster == line.Knife.ItemMaster.Code).Select(x => x.ThirdDepreciationLife).First();
                            break;
                        case 4:
                            currentLife = (int)itemLivesReturn.Data.Where(x => x.ItemMaster == line.Knife.ItemMaster.Code).Select(x => x.FourthDepreciationLife).First();
                            break;
                        case 5:
                            currentLife = (int)itemLivesReturn.Data.Where(x => x.ItemMaster == line.Knife.ItemMaster.Code).Select(x => x.FifthDepreciationLife).First();
                            break;
                        default://5次以及之后都使用第五次的数据
                            currentLife = (int)itemLivesReturn.Data.Where(x => x.ItemMaster == line.Knife.ItemMaster.Code).Select(x => x.FifthDepreciationLife).First();
                            break;
                    }
 
                    knife.CurrentLife = currentLife;
                    knife.RemainingUsedDays = currentLife;

                    knife.UpdateBy = LoginUserInfo.Name;
                    knife.UpdateTime = currentTime;
                    //新增 操作记录-
                    DC.Set<KnifeOperation>().Add(new KnifeOperation
                    {
                        KnifeId = knife.ID,
                        DocNo = Entity.DocNo,
                        OperationType = KnifeOperationTypeEnum.GrindingIn,
                        OperationTime = currentTime,
                        OperationBy = handledBy_operator,
                        OperationById = handledBy_operator.ID,
                        HandledBy = Entity.HandledBy,
                        HandledById = Entity.HandledById,
                        UsedDays = 0,
                        TotalUsedDays =knife.TotalUsedDays,
                        RemainingDays = knife.RemainingUsedDays,
                        CurrentLife =knife.CurrentLife,
                        WhLocationId = line.ToWhLocationId,
                        GrindNum = knife.GrindCount,
                        U9SourceLineID = info.Lines.Where(x => Guid.Parse(x.KnifeId) == knife.ID).Select(x => x.U9RcvLineId).FirstOrDefault(),
                        CreateBy = LoginUserInfo.Name,
                        CreateTime = currentTime,
                    });

                }
                //回写修磨出库行  行和头的关闭逻辑
                //修磨入库单的刀
                var knifes = Entity.KnifeGrindInLine_KnifeGrindIn.Select(x => x.Knife).ToList();
                var grindOutLines = DC.Set<KnifeGrindOutLine>()
                   .Include(x => x.Knife)
                   .Include(x => x.KnifeGrindOut).ThenInclude(x => x.KnifeGrindOutLine_KnifeGrindOut).ThenInclude(x => x.Knife)
                   .Where(x => knifes.Contains(x.Knife) && x.Status == KnifeOrderStatusEnum.Approved)//已审核未关闭的
                   .ToList();
                if (knifes.Count != grindOutLines.Count)
                {
                    MSD.AddModelError("", "修磨入库的刀无法与未关闭的修磨出库行的刀一一对应 修磨入库失败");
                    return;
                }
                //修磨出库行关闭
                foreach (var line in grindOutLines)
                {
                    line.Status = KnifeOrderStatusEnum.ApproveClose;
                }
                //如果所有行都已被回写 关闭单
                var grindOuts = grindOutLines
                   .Select(x => x.KnifeGrindOut)
                   .Distinct()
                   .ToList();
                foreach (var grindOut in grindOuts)
                {
                    var unCloseLines = grindOut.KnifeGrindOutLine_KnifeGrindOut.Where(x => x.Status != KnifeOrderStatusEnum.ApproveClose).ToList();
                    if (unCloseLines.Count == 0)
                    {
                        grindOut.Status = KnifeOrderStatusEnum.ApproveClose;
                    }
                }

                //调用U9接口  审核收货单
                string u9Url = Wtm.ConfigInfo.AppSettings["U9Url"];
                string entCode = Wtm.ConfigInfo.AppSettings["EntCode"];
                U9ApiHelper apiHelper = new U9ApiHelper(u9Url, entCode, "0410", LoginUserInfo.ITCode);
                U9Return u9Return = apiHelper.ApproveRcv(info.RcvDocNo);
                if (!u9Return.Success)
                {
                    MSD.AddModelError("", u9Return.Msg);
                    return;
                }

                DC.SaveChanges();
                if (!MSD.IsValid)
                {
                    MSD.AddModelError("", "校验未通过:" + MSD.GetFirstError());
                    return;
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
