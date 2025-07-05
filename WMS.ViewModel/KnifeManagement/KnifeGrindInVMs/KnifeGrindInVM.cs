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
        public List<KnifeGrindInLineReturn> GetKnifesByRcvDocNo(string RcvDocNo)
        {
            var result = new List<KnifeGrindInLineReturn>();
            try
            {
                //调u9接口  根据单号 获取请购行list
                string u9Url = Wtm.ConfigInfo.AppSettings["U9Url"];
                string entCode = Wtm.ConfigInfo.AppSettings["EntCode"];
                U9ApiHelper apiHelper = new U9ApiHelper(u9Url, entCode, "0405", LoginUserInfo.Name);// 固定组织
                U9Return<List<GetKnifeInfosByRcvDocNoResult>> u9Return = (U9Return<List<GetKnifeInfosByRcvDocNoResult>>)apiHelper.GetKnifeInfosByRcvDocNo(RcvDocNo);
                foreach(var line in u9Return.Entity)
                {
                    var knife = DC.Set<Knife>().FirstOrDefault(x => x.KnifeNo == line.KnifeNO);
                    result.Add(new KnifeGrindInLineReturn
                    {
                        KnifeId = knife.ID.ToString(),
                        KnifeNo = knife.KnifeNo,
                        U9RcvLineId = line.RcvlineId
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
                //校验:非空
                if (info is null || info.Lines is null || info.Lines.Count == 0)
                {
                    MSD.AddModelError("", "修磨入库刀具为空");
                    return;
                }
                //校验:有效性 刀具状态校验 
                var knifeIds = info.Lines.Select(x => x.KnifeId).ToList();
                var knifes = DC.Set<Knife>()
                    .Include(x => x.WhLocation)
                        .ThenInclude(x => x.WhArea)
                            .ThenInclude(x => x.WareHouse)
                    .CheckIDs(knifeIds).ToList(); 
                foreach (var k in knifes)
                {
                    if (k.WhLocation.WhArea.WareHouseId != whid)
                    {
                        MSD.AddModelError("", $"{k.KnifeNo}不属于当前登录存储地点 无法进行操作");

                    }
                    if (k.Status != KnifeStatusEnum.GrindingOut)
                    {
                        MSD.AddModelError("", $"{k.KnifeNo}未修磨出库 无法进行修磨入库");
                        return;
                    }
                }
                //生成修磨入库单
                var DocNoVm = Wtm.CreateVM<BaseSequenceDefineVM>();//单号vm
                var KnifeGrindInDocNo = DocNoVm.GetSequence("KnifeGrindInRule", tran);//生成归还单单号
                var handledBy = DC.Set<FrameworkUser>().FirstOrDefault(x => x.Name == LoginUserInfo.Name);//经办人

                Entity.DocNo = KnifeGrindInDocNo;
                Entity.HandledBy = handledBy;
                Entity.HandledById = handledBy.ID.ToString();
                Entity.Status = KnifeOrderStatusEnum.Open;
                Entity.KnifeGrindInLine_KnifeGrindIn = new List<KnifeGrindInLine>();
                foreach (var knife in knifes)
                {
                    Entity.KnifeGrindInLine_KnifeGrindIn.Add(new KnifeGrindInLine { KnifeId = Guid.Parse(knife.ID.ToString()), Knife = knife });
                }
                DC.SaveChanges();

                return;
            }
            catch (Exception e)
            {
                MSD.AddModelError("", "" + e.Message);
                return;
            }
        }

        public void DoApproved(KnifeGrindInInputInfo info,IDbContextTransaction tran)
        {
            //审核 该自己  改刀具  加操作(收货行)  审核收货单  更新刀具平均寿命表
            try
            {
                var currentTime = DateTime.Now;
                var handledBy = DC.Set<FrameworkUser>().FirstOrDefault(x => x.ITCode == LoginUserInfo.ITCode);//经办人

                Entity.Status = KnifeOrderStatusEnum.Approved;
                Entity.HandledById = handledBy.ID.ToString();
                Entity.ApprovedTime = currentTime;
                Entity.UpdateBy = LoginUserInfo.Name;
                Entity.UpdateTime = currentTime;

                foreach (var line in Entity.KnifeGrindInLine_KnifeGrindIn)
                {
                    var knife = line.Knife;

                    //修改 刀具
                    knife.Status = KnifeStatusEnum.InStock;
                    knife.HandledBy = Entity.HandledBy;
                    knife.HandledById = Entity.HandledById;
                    knife.LastOperationDate = currentTime;

                    knife.GrindCount += 1;
                    if (knife.GrindCount == 1)
                    {
                        //获取此刀累计使用天数(第一次修磨或者报废) 更新寿命表中数据
                    }
                    var rate = (decimal)0.8;//修磨减值比例  取表中数据   
                    knife.CurrentLife = rate * (decimal)knife.CurrentLife;
                    knife.RemainingUsedDays = knife.CurrentLife;

                    knife.UpdateBy = LoginUserInfo.Name;
                    knife.UpdateTime = currentTime;
                    //新增 操作记录-
                    DC.Set<KnifeOperation>().Add(new KnifeOperation
                    {
                        KnifeId = knife.ID,
                        DocNo = Entity.DocNo,
                        OperationType = KnifeOperationTypeEnum.GrindingIn,
                        OperationTime = currentTime,
                        HandledBy = Entity.HandledBy,
                        HandledById = Entity.HandledById,
                        UsedDays = knife.TotalUsedDays,
                        RemainingDays = knife.RemainingUsedDays,
                        GrindNum = knife.GrindCount,
                        U9SourceLineID = info.Lines.Where(x => Guid.Parse(x.KnifeId) == knife.ID).Select(x => x.U9RcvLineId).FirstOrDefault(),
                        CreateBy = LoginUserInfo.Name,
                        CreateTime = currentTime,
                    });
                    //u9接口  审核收货行
                    // 调用U9接口
                    string u9Url = Wtm.ConfigInfo.AppSettings["U9Url"];
                    string entCode = Wtm.ConfigInfo.AppSettings["EntCode"];
                    U9ApiHelper apiHelper = new U9ApiHelper(u9Url, entCode, "0405", LoginUserInfo.Name);
                    U9Return u9Return = apiHelper.ApproveRcv(info.RcvDocNo);
                    if (!u9Return.Success)
                    {
                        MSD.AddModelError("", u9Return.Msg);
                        return;
                    }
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
