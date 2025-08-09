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
using Microsoft.IdentityModel.Tokens;
using WMS.ViewModel.KnifeManagement.KnifeCombineVMs;
using Microsoft.EntityFrameworkCore.Storage;
using Elsa;
using WMS.Model.BaseData;
using WMS.Util;
using WMS.ViewModel.BaseData.BaseSequenceDefineVMs;
using WMS.ViewModel.KnifeManagement.KnifeVMs;
using WMS.ViewModel.KnifeManagement.KnifeScrapVMs;
using WMS.ViewModel.KnifeManagement.KnifeCheckInLineVMs;
namespace WMS.ViewModel.KnifeManagement.KnifeCheckInVMs
{
    public partial class KnifeCheckInVM : BaseCRUDVM<KnifeCheckIn>
    {
        
        public List<string> KnifeManagementKnifeCheckInFTempSelected { get; set; }
        public KnifeCheckInLineKnifeCheckInDetailListVM KnifeCheckInLineKnifeCheckInList { get; set; }
        public KnifeCheckInLineKnifeCheckInDetailListVM1 KnifeCheckInLineKnifeCheckInList1 { get; set; }
        public KnifeCheckInLineKnifeCheckInDetailListVM2 KnifeCheckInLineKnifeCheckInList2 { get; set; }

        public KnifeCheckInVM()
        {
            SetInclude(x => x.CheckInBy);
            SetInclude(x => x.HandledBy);
            SetInclude(x => x.WareHouse);
            SetInclude(x => x.KnifeCheckInLine_KnifeCheckIn);
            
            KnifeCheckInLineKnifeCheckInList = new KnifeCheckInLineKnifeCheckInDetailListVM();
            KnifeCheckInLineKnifeCheckInList.DetailGridPrix = "Entity.KnifeCheckInLine_KnifeCheckIn";
            KnifeCheckInLineKnifeCheckInList1 = new KnifeCheckInLineKnifeCheckInDetailListVM1();
            KnifeCheckInLineKnifeCheckInList1.DetailGridPrix = "Entity.KnifeCheckInLine_KnifeCheckIn";
            KnifeCheckInLineKnifeCheckInList2 = new KnifeCheckInLineKnifeCheckInDetailListVM2();
            KnifeCheckInLineKnifeCheckInList2.DetailGridPrix = "Entity.KnifeCheckInLine_KnifeCheckIn";
        }

        protected override void InitVM()
        {
            KnifeCheckInLineKnifeCheckInList.CopyContext(this);
            KnifeCheckInLineKnifeCheckInList1.CopyContext(this);
            KnifeCheckInLineKnifeCheckInList2.CopyContext(this);
        }

        public override DuplicatedInfo<KnifeCheckIn> SetDuplicatedCheck()
        {
            var rv = CreateFieldsInfo(SimpleField(x => x.DocNo));
            return rv;

        }
        public override void Validate()
        {
            if (Entity.KnifeCheckInLine_KnifeCheckIn.GroupBy(x => new { x.KnifeCheckInId, x.KnifeId }).Any(x => x.Count() > 1))
            {
                MSD.AddModelError("", "刀具重复");
                return;
            }

            base.Validate();
        }
        public override void DoAdd()        
        {
            //新增归还单的时候 固定值写死
            //单号可以考虑在这里 事务转这里 必要性? 报废归还要生成报废单 还是要事务 没必要 写在外面吧
            //状态写死 新建就是开立 到也没必要 都在外面过一遍 不然有漏的不好找 doadd就不加默认值了
            //Entity.Status = KnifeOrderStatusEnum.Open;
            if (Entity.KnifeCheckInLine_KnifeCheckIn.Count == 0)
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

        public void DoInitByInfo(KnifeCheckInInputInfo info, IDbContextTransaction tran)
        {
            try
            {
                //登录校验
                if (!Wtm.LoginUserInfo.Attributes.HasKey("WarehouseId") || Wtm.LoginUserInfo.Attributes["WarehouseId"] == null)
                {
                    MSD.AddModelError("", "登录信息已过期，请重新登录");
                    return;
                }
                Guid whid;//当前pda持有者(仓管员)的存储地点
                Guid.TryParse(Wtm.LoginUserInfo.Attributes["WarehouseId"].ToString(), out whid);

                //通用参数
                var DocNoVm = Wtm.CreateVM<BaseSequenceDefineVM>();//单号vm
                var KnifeCheckInDocNo = DocNoVm.GetSequence("KnifeCheckInRule", tran);//生成归还单单号
                var currentTime = DateTime.Now;//当前时间
                var checkInBy = DC.Set<BaseOperator>()
                    .Include(x => x.Department)
                    .ThenInclude(x => x.Organization)
                    .FirstOrDefault(x => x.ID.ToString() == info.CheckInByID);//
                var handledBy = DC.Set<FrameworkUser>().FirstOrDefault(x => x.Name == LoginUserInfo.Name);//经办人
               

                //校验阶段
                //初步校验info 归还人 归还类型 归还刀具与库位 非空
                if (!Enum.IsDefined(typeof(KnifeCheckInTypeEnum), info.CheckInType))
                {
                    MSD.AddModelError("", "不正确的归还类型");
                    return;
                }
                if (checkInBy is null)
                {
                    MSD.AddModelError("", "归还人不存在 请检查输入");
                    return;
                }
                if (info.Lines is null ||info.Lines.Count == 0)
                {
                    MSD.AddModelError("", "刀具列表为空 请扫描刀具");
                    return;
                }
                foreach(var line in info.Lines)
                {
                    if(string.IsNullOrEmpty(line.KnifeId)|| string.IsNullOrEmpty(line.WhLocationId))
                    {
                        MSD.AddModelError("", "刀具列表参数有误 请检查");
                        return;
                    }
                }
                var KnifeIDs = info.Lines.Select(x => x.KnifeId).ToList();//归还单的刀
                var knifes = DC.Set<Knife>().Include(x => x.WhLocation).ThenInclude(x => x.WhArea).ThenInclude(x => x.WareHouse)
                    .Where(x => KnifeIDs.Contains(x.ID.ToString())).ToList();
                //校验:刀信息有效
                if (knifes is null || knifes.Count != info.Lines.Count)
                {
                    MSD.AddModelError("", $"存在错误的刀具id 请检查输入");
                    return;
                }
                //校验:归还时归还的刀都是同一个人领的  可以在这里加入归还人和领用人必须相同的判定
                foreach (var knife in knifes)
                {
                    if (knife.CurrentCheckOutById != knifes[0].CurrentCheckOutById)
                    {
                        MSD.AddModelError("", $"刀具列表中领用人不唯一 请检查");
                        return;
                    }
                    if (knife.CurrentCheckOutById.ToString().ToUpper() != info.CheckInByID.ToUpper())
                    {
                        MSD.AddModelError("", $"{knife.SerialNumber}的领用人与当前归还人不一致");
                        return;
                    }
                }            
                //校验:归还单里的刀具状态应该都为领用 领用时的存储地点和当前归还的存储地点要相同
                foreach (var knife in knifes)
                {
                    if (knife.Status != KnifeStatusEnum.CheckOut)
                    {
                        MSD.AddModelError("", $"{knife.SerialNumber}刀具没有被领用 无法归还");
                        return;
                    }
                    if (knife.WhLocation.WhArea.WareHouseId != whid)
                    {
                        MSD.AddModelError("", $"{knife.SerialNumber}领用时的存储地点不属于当前存储地点 不可归还");
                        return;
                    }
                }
                var WhLocationIDs = info.Lines.Select(x => x.WhLocationId).ToList();//归还库位
                var WhLocations = DC.Set<BaseWhLocation>().Include(x => x.WhArea).ThenInclude(x => x.WareHouse)
                    .Where(x => WhLocationIDs.Contains(x.ID.ToString())).ToList();
                //校验 归还库位都属于当前存储地点
                foreach (var whLocation in WhLocations)
                {
                    if (whLocation.WhArea.WareHouseId != whid)
                    {
                        MSD.AddModelError("", $"库位[{whLocation.Code}]{whLocation.Name}不属于当前登录的存储地点");
                        return;
                    }
                    if (whLocation.Locked == true)
                    {
                        MSD.AddModelError("", $"库位[{whLocation.Code}]已锁定 不可用");
                        return;
                    }
                }

                //校验 错领归还仅限领取的当天
                if (info.CheckInType == KnifeCheckInTypeEnum.WrongPickupCheckIn)
                {
                    foreach (var knife in knifes)
                    {

                        if (knife.LastOperationDate.Date != currentTime.Date)
                        {
                            MSD.AddModelError("", $"{knife.SerialNumber}无法归还 错领归还仅限领取的当天");
                            return;
                        }
                    }
                }              
                //校验 组合归还类型时 组合刀号不可空 刀具和组合单需要一一对应
                if (info.CheckInType == KnifeCheckInTypeEnum.CombineCheckIn)
                {
                    if (info.CombineKnifeNo.IsNullOrEmpty() && info.CheckInType == KnifeCheckInTypeEnum.CombineCheckIn)
                    {
                        MSD.AddModelError("", "组合归还时 组合刀号不可为空");
                        return;
                    }
                    var combineOrder = DC.Set<KnifeCombine>()
                                .Where(x => x.Status == KnifeOrderStatusEnum.Approved)
                                .Include(x => x.KnifeCombineLine_KnifeCombine)
                                .FirstOrDefault(x => x.CombineKnifeNo == info.CombineKnifeNo);
                    if (combineOrder is null)
                    {
                        MSD.AddModelError("", $"此组合刀号在已审核的组合单中不存在,检查是否已归还");
                        return;
                    }
                    // 获取组合单中的所有刀具编码
                    var combineKnifeIDs = combineOrder.KnifeCombineLine_KnifeCombine.Select(x => x.KnifeId.ToString().ToUpper()).ToList();
                    // 获取归还单中的所有刀具编码
                    var checkInKnifeIDs = KnifeIDs;
                    // 验证领用明细里的刀具在组合单明细里都能找到且两者总数相等
                    if (combineKnifeIDs.Count != checkInKnifeIDs.Count ||
                        checkInKnifeIDs.Any(x => !combineKnifeIDs.Contains(x.ToUpper())))
                    {
                        MSD.AddModelError("", $"归还单中的刀具与组合单中的刀具无法一一对应 请检查");
                        return;
                    }
                }
                //校验 不是组合归还类型时  归还单明细的所有刀具都不应该存在于已审核的组合单中
                if (info.CheckInType != KnifeCheckInTypeEnum.CombineCheckIn)
                {
                    // 获取审核状态下的组合单中的所有刀具编码
                    var combineKnifeIDs = DC.Set<KnifeCombine>()
                                .Where(x => x.Status == KnifeOrderStatusEnum.Approved)
                                .SelectMany(x => x.KnifeCombineLine_KnifeCombine.Select(d => d.KnifeId.ToString()))  
                                .Distinct()
                                .ToList();
                    // 获取归还单中的所有刀具编码
                    var checkInKnifeIDs =info.Lines.Select(x=>x.KnifeId).ToList();
                    // 归还的刀具不能在已审核的组合单中出现过
                    if (checkInKnifeIDs.Any(x => combineKnifeIDs.Contains(x)))
                    {
                        MSD.AddModelError("", $"存在刀具已经被组合领用 不可归还");
                        return;
                    }
                }

                //校验通过 进行vm的初始化
                Entity.DocType = info.CheckInType;
                Entity.DocNo = KnifeCheckInDocNo;
                Entity.CheckInBy = checkInBy;
                Entity.CheckInById = checkInBy.ID;
                Entity.HandledBy = handledBy;
                Entity.HandledById = handledBy.ID.ToString();
                Entity.Status = KnifeOrderStatusEnum.Open;
                Entity.CombineKnifeNo = info.CombineKnifeNo;
                Entity.WareHouseId = whid;
                Entity.KnifeCheckInLine_KnifeCheckIn = new List<KnifeCheckInLine>();

                foreach (var line in info.Lines)
                {
                    
                    Guid KnifeId_guid = Guid.Parse(line.KnifeId);
                    var knife = knifes.Where(x => x.ID ==KnifeId_guid).FirstOrDefault();
                    Guid ToWhLocationId_guid = Guid.Parse(line.WhLocationId);
                    Entity.KnifeCheckInLine_KnifeCheckIn.Add(new KnifeCheckInLine {
                        KnifeId = KnifeId_guid,
                        FromWhLocationId = knife.WhLocationId,
                        ToWhLocationId = ToWhLocationId_guid,
                    });
                }
                DC.SaveChanges();
            }
            catch (Exception e)
            {
                MSD.AddModelError("", "归还初始化vm失败 错误原因:" + e.Message);
            }
        }

        //归还单审核操作  
        public void DoApproved(IDbContextTransaction tran)
        {

            try
            {
                // 重新加载 Entity 并包含导航属性
                Entity =  DC.Set<KnifeCheckIn>()
                    .Include(x => x.KnifeCheckInLine_KnifeCheckIn)
                        .ThenInclude(line => line.Knife) // 加载刀具
                    .Include(x => x.KnifeCheckInLine_KnifeCheckIn)
                        .ThenInclude(line => line.ToWhLocation) // 加载库位
                    .FirstOrDefault(x => x.ID == Entity.ID);
                //校验: 归还单 单据状态需要未审核  
                if (Entity.Status != KnifeOrderStatusEnum.Open)
                {
                    MSD.AddModelError("", "归还单单据状态不是开立 无法被审核");
                    return;
                }
                //校验:刀具状态需要领用 才可以归还
                foreach (KnifeCheckInLine line in Entity.KnifeCheckInLine_KnifeCheckIn)
                {
                    if (line.Knife.Status != KnifeStatusEnum.CheckOut)
                    {
                        MSD.AddModelError("", $"刀具{line.Knife.SerialNumber}的状态不是领用 无法被归还");
                        return;
                    }
                }
                //校验 组合归还类型时 组合刀号不可空 刀具和组合单需要一一对应
                if (Entity.DocType == KnifeCheckInTypeEnum.CombineCheckIn)
                {
                    if (Entity.CombineKnifeNo.IsNullOrEmpty())
                    {
                        MSD.AddModelError("", $"组合归还时组合刀号必须填写");
                        return;
                    }
                    var combineOrder = DC.Set<KnifeCombine>()
                                .Where(x => x.Status == KnifeOrderStatusEnum.Approved)
                                .Include(x => x.KnifeCombineLine_KnifeCombine)
                                .FirstOrDefault(x => x.CombineKnifeNo == Entity.CombineKnifeNo);
                    if (combineOrder is null)
                    {
                        MSD.AddModelError("", $"此组合刀号在已审核的组合单中不存在,检查是否已归还");
                        return;
                    }
                    // 获取组合单中的所有刀具编码
                    var combineKnifeIDs = combineOrder.KnifeCombineLine_KnifeCombine.Select(x => x.KnifeId).ToList();
                    // 获取归还单中的所有刀具编码
                    var checkInKnifeIDs = Entity.KnifeCheckInLine_KnifeCheckIn.Select(x => x.KnifeId).ToList();
                    // 验证领用明细里的刀具在组合单明细里都能找到且两者总数相等
                    if (combineKnifeIDs.Count != checkInKnifeIDs.Count ||
                        checkInKnifeIDs.Any(x => !combineKnifeIDs.Contains(x)))
                    {
                        MSD.AddModelError("", $"归还单中的刀具与组合单中的刀具无法一一对应 请检查");
                        return;
                    }
                }
                //校验 不是组合归还类型时  归还单明细的所有刀具都不应该存在于已审核的组合单中
                if (Entity.DocType != KnifeCheckInTypeEnum.CombineCheckIn)
                {
                    // 获取审核状态下的组合单中的所有刀具编码
                    var combineKnifeIDs =  DC.Set<KnifeCombine>()
                                .Where(x => x.Status == KnifeOrderStatusEnum.Approved)
                                .SelectMany(x => x.KnifeCombineLine_KnifeCombine)  // 此时返回的是IQueryable<CombinationOrderDetail>
                                .Select(d => d.KnifeId)
                                .Distinct()
                                .ToList();
                    // 获取归还单中的所有刀具编码
                    var checkInKnifeIDs = Entity.KnifeCheckInLine_KnifeCheckIn.Select(x => x.KnifeId).ToList();
                    // 归还的刀具不能在已审核的组合单中出现过
                    if (checkInKnifeIDs.Any(x => combineKnifeIDs.Contains(x)))
                    {
                        MSD.AddModelError("", $"存在刀具已经被组合领用 只能整刀组合归还");
                        return;
                    }
                }
                var knifeIds = Entity.KnifeCheckInLine_KnifeCheckIn
                        .Where(line => line.Knife != null)
                        .Select(line => line.KnifeId)
                        .ToList();
                var latestOperations = DC.Set<KnifeOperation>()
                        .Include(x => x.Knife)
                        .Where(x => knifeIds.Contains((Guid)x.KnifeId))
                        .GroupBy(x => x.KnifeId)
                        .Select(g => g.OrderByDescending(x => x.OperationTime).FirstOrDefault())
                        .ToList();
                //校验:刀具的最后一次操作是领用/或者系统月初领用 //未必 盘点也可能了  这步不做最后操作的判断了
               /* foreach (var o in latestOperations)
                {
                    if (o.OperationType != KnifeOperationTypeEnum.CheckOut&& o.OperationType != KnifeOperationTypeEnum.MonthlyCheckOut)
                    {
                        MSD.AddModelError("", $"刀具{o.Knife.SerialNumber}的最后一次操作不是领用 无法被归还");
                        return;
                    }
                }*/

                //修改阶段   归还单自己  刀具的详细信息  操作记录-归还
                var currentTime = DateTime.Now;
                //归还单变化 状态 审核时间 经办人  修改时间 修改人 
                Entity.Status = KnifeOrderStatusEnum.Approved;
                Entity.HandledBy = DC.Set<FrameworkUser>().FirstOrDefault(x => x.ITCode == LoginUserInfo.ITCode);
                Entity.ApprovedTime = currentTime;
                Entity.UpdateBy = LoginUserInfo.Name;
                Entity.UpdateTime = currentTime;
                //归还类型:普通归还  错领归还   报废归还 不良品报废归还  组合归还
                //刀具  和  操作记录同步变化  一条归一条
                switch (Entity.DocType)
                {
                    case KnifeCheckInTypeEnum.NormalCheckIn:
                        foreach (KnifeCheckInLine checkInline in Entity.KnifeCheckInLine_KnifeCheckIn)
                        {
                            var knife = checkInline.Knife;
                            var lastOperation = latestOperations
                                .Where(x => knife.ID.Equals(x.KnifeId))
                                .FirstOrDefault();//通常是领用操作
                            // 计算使用天数
                            DateTime receiveDate = (DateTime)lastOperation.OperationTime;//归还日期
                            var usedDays = (currentTime.Date - receiveDate.Date).Days + 1; // 使用天数包含当天


                            //修改 刀具
                            knife.Status = KnifeStatusEnum.InStock;
                            knife.CurrentCheckOutBy = null;
                            knife.CurrentCheckOutById = null;
                            knife.HandledBy = Entity.HandledBy;
                            knife.HandledById = Entity.HandledBy.ID.ToString();
                            knife.WhLocation = checkInline.ToWhLocation;
                            knife.WhLocationId = checkInline.ToWhLocationId;
                            knife.LastOperationDate = currentTime;

                            knife.TotalUsedDays += usedDays;//累计使用天数
                            knife.RemainingUsedDays = Math.Max(0, (int)(knife.RemainingUsedDays - usedDays));//剩余使用天数


                            knife.UpdateBy = LoginUserInfo.Name;
                            knife.UpdateTime = currentTime;
                            //新增 操作记录-归还
                            DC.Set<KnifeOperation>().Add(new KnifeOperation
                            {
                                KnifeId = knife.ID,
                                DocNo = Entity.DocNo,
                                OperationType = KnifeOperationTypeEnum.CheckIn,
                                OperationTime = currentTime,
                                OperationBy = Entity.CheckInBy,//操作人=归还人
                                OperationById = Entity.CheckInById,//操作人=归还人
                                WhLocation = checkInline.ToWhLocation,
                                WhLocationId = checkInline.ToWhLocationId,
                                HandledBy = Entity.HandledBy,
                                HandledById = Entity.HandledById,
                                UsedDays = usedDays,
                                RemainingDays = knife.RemainingUsedDays,
                                TotalUsedDays = knife.TotalUsedDays,
                                CurrentLife = knife.CurrentLife,
                                GrindNum = knife.GrindCount,
                                CreateBy = LoginUserInfo.Name,
                                CreateTime = currentTime,
                            });
                        }
                        break;//普通归还
                    case KnifeCheckInTypeEnum.WrongPickupCheckIn:
                        foreach (KnifeCheckInLine checkInline in Entity.KnifeCheckInLine_KnifeCheckIn)
                        {
                            var knife = checkInline.Knife;
                            /*var lastOperation = latestOperations
                                .Where(x => knife.ID.Equals(x.KnifeId))
                                .FirstOrDefault();*///不需要计算领用时间
                            //校验 错领归还仅限领取的当天
                            if (knife.LastOperationDate.Date != currentTime.Date)
                            {
                                MSD.AddModelError("", $"{knife.SerialNumber}无法归还 错领归还仅限领取的当天");
                                return;
                            }
                            //修改 刀具
                            knife.Status = KnifeStatusEnum.InStock;
                            knife.CurrentCheckOutBy = null;
                            knife.CurrentCheckOutById = null;
                            knife.HandledBy = Entity.HandledBy;
                            knife.HandledById = Entity.HandledById;
                            knife.LastOperationDate = currentTime;
                            knife.WhLocation = checkInline.ToWhLocation;
                            knife.WhLocationId = checkInline.ToWhLocationId;

                            knife.UpdateBy = LoginUserInfo.Name;
                            knife.UpdateTime = currentTime;
                            //新增 操作记录-归还
                            DC.Set<KnifeOperation>().Add(new KnifeOperation
                            {
                                KnifeId = knife.ID,
                                DocNo = Entity.DocNo,
                                OperationType = KnifeOperationTypeEnum.CheckIn,
                                OperationTime = currentTime,
                                OperationBy = Entity.CheckInBy,//操作人=归还人
                                OperationById = Entity.CheckInById,//操作人=归还人
                                WhLocation = checkInline.ToWhLocation,
                                WhLocationId = checkInline.ToWhLocationId,
                                HandledBy = Entity.HandledBy,
                                HandledById = Entity.HandledById,
                                RemainingDays = knife.RemainingUsedDays,
                                UsedDays = 0,
                                TotalUsedDays = knife.TotalUsedDays,
                                CurrentLife = knife.CurrentLife,
                                GrindNum = knife.GrindCount,

                                CreateBy = LoginUserInfo.Name,
                                CreateTime = currentTime,

                               
                            });
                        }
                        break;//错领归还
                    case KnifeCheckInTypeEnum.ScrapCheckIn:
                        //正常归还 刀+操作 然后 +报废单的新建审核操作
                        foreach (KnifeCheckInLine checkInline in Entity.KnifeCheckInLine_KnifeCheckIn)
                        {
                            var knife = checkInline.Knife;
                            var lastOperation = latestOperations
                                .Where(x => knife.ID.Equals(x.KnifeId))
                                .FirstOrDefault();
                            // 计算使用天数
                            DateTime receiveDate = (DateTime)lastOperation.OperationTime;//归还日期
                            var usedDays = (currentTime.Date - receiveDate.Date).Days + 1; // 使用天数包含当天
                            //不计算折旧金额
                            //var depreciationAmount = knife.CurrentAmount / knife.CurrentLife * usedDays;

                            //修改 刀具
                            knife.Status = KnifeStatusEnum.InStock;
                            knife.CurrentCheckOutBy = null;
                            knife.CurrentCheckOutById = null;
                            knife.HandledBy = Entity.HandledBy;
                            knife.HandledById = Entity.HandledBy.ID.ToString();
                            knife.LastOperationDate = currentTime;
                            knife.WhLocation = checkInline.ToWhLocation;
                            knife.WhLocationId = checkInline.ToWhLocationId;

                            knife.TotalUsedDays += usedDays;//累计使用天数
                            knife.RemainingUsedDays = Math.Max(0, (int)(knife.RemainingUsedDays - usedDays));//剩余使用天数
                           

                            knife.UpdateBy = LoginUserInfo.Name;
                            knife.UpdateTime = currentTime;
                            //新增 操作记录-归还
                            DC.Set<KnifeOperation>().Add(new KnifeOperation
                            {
                                KnifeId = knife.ID,
                                DocNo = Entity.DocNo,
                                OperationType = KnifeOperationTypeEnum.CheckIn,
                                OperationTime = currentTime,
                                OperationBy = Entity.CheckInBy,//操作人=归还人
                                OperationById = Entity.CheckInById,
                                HandledBy = Entity.HandledBy,
                                HandledById = Entity.HandledById,
                                WhLocation = checkInline.ToWhLocation,
                                WhLocationId = checkInline.ToWhLocationId,
                                UsedDays = usedDays,
                                RemainingDays = knife.RemainingUsedDays,
                                TotalUsedDays = knife.TotalUsedDays,
                                CurrentLife = knife.CurrentLife,
                                GrindNum = knife.GrindCount,
                                CreateBy = LoginUserInfo.Name,
                                CreateTime = currentTime,
                            });
                        }
                        //新建报废单  然后审核报废单
                        //新建:直接数据库新建表和表行?   编数据然后vm.addsync?
                        var scrapVm = Wtm.CreateVM<KnifeScrapVM>();
                        var DocNoVm = Wtm.CreateVM<BaseSequenceDefineVM>();//单号vm
                        var KnifeScrapDocNo = DocNoVm.GetSequence("KnifeScrapRule", tran);//生成报废单单号 
                        scrapVm.Entity = new KnifeScrap
                        {
                            DocNo = KnifeScrapDocNo,
                            DocType = KnifeScrapTypeEnum.NormalScrap,
                            Status = KnifeOrderStatusEnum.Open,
                            HandledBy = Entity.HandledBy,
                            HandledById = Entity.HandledById,
                            KnifeScrapLine_KnifeScrap = new List<KnifeScrapLine>(),
                        };
                        //报废单明细赋值
                        foreach (var checkInline in Entity.KnifeCheckInLine_KnifeCheckIn)
                        {
                            scrapVm.Entity.KnifeScrapLine_KnifeScrap.Add(new KnifeScrapLine
                            {
                                KnifeId = checkInline.KnifeId,
                                FromWhLocationId =checkInline.ToWhLocationId,
                                ToWhLocationId =checkInline .ToWhLocationId,
                            });
                        }
                        scrapVm.DoAdd();
                        scrapVm.DoApproved();
                        break;//报废归还
                    case KnifeCheckInTypeEnum.DefectiveCheckIn:
                        MSD.AddModelError("", "未被记录的归还单单据类型 操作中止 数据已回滚");
                        return;//取消开发
                    case KnifeCheckInTypeEnum.CombineCheckIn:
                        //和普通归相同的操作 然后多一步 把组合单关闭了 
                        foreach (KnifeCheckInLine checkInline in Entity.KnifeCheckInLine_KnifeCheckIn)
                        {
                            var knife = checkInline.Knife;
                            var lastOperation = latestOperations
                                .Where(x => knife.ID.Equals(x.KnifeId))
                                .FirstOrDefault();//通常是领用操作
                            // 计算使用天数
                            DateTime receiveDate = (DateTime)lastOperation.OperationTime;//归还日期
                            var usedDays = (currentTime.Date - receiveDate.Date).Days + 1; // 使用天数包含当天


                            //修改 刀具
                            knife.Status = KnifeStatusEnum.InStock;
                            knife.CurrentCheckOutBy = null;
                            knife.CurrentCheckOutById = null;
                            knife.HandledBy = Entity.HandledBy;
                            knife.HandledById = Entity.HandledBy.ID.ToString();
                            knife.WhLocation = checkInline.ToWhLocation;
                            knife.WhLocationId = checkInline.ToWhLocationId;
                            knife.LastOperationDate = currentTime;

                            knife.TotalUsedDays += usedDays;//累计使用天数
                            knife.RemainingUsedDays = Math.Max(0, (int)(knife.RemainingUsedDays - usedDays));//剩余使用天数



                            knife.UpdateBy = LoginUserInfo.Name;
                            knife.UpdateTime = currentTime;
                            //新增 操作记录-归还
                            DC.Set<KnifeOperation>().Add(new KnifeOperation
                            {
                                KnifeId = knife.ID,
                                DocNo = Entity.DocNo,
                                OperationType = KnifeOperationTypeEnum.CheckIn,
                                OperationTime = currentTime,
                                OperationBy = Entity.CheckInBy,//操作人=归还人
                                OperationById = Entity.CheckInById,//操作人=归还人
                                HandledBy = Entity.HandledBy,
                                HandledById = Entity.HandledById,
                                WhLocation = checkInline.ToWhLocation,
                                WhLocationId = checkInline.ToWhLocationId,
                                UsedDays = usedDays,
                                RemainingDays = knife.RemainingUsedDays,
                                TotalUsedDays = knife.TotalUsedDays,
                                CurrentLife = knife.CurrentLife,
                                GrindNum = knife.GrindCount,
                                CreateBy = LoginUserInfo.Name,
                                CreateTime = currentTime,
                            });
                        }
                        DC.SaveChanges();

                        //关闭刀具组合单
                        var knifeCombineVM = Wtm.CreateVM<KnifeCombineVM>();
                        var combineOrder = DC.Set<KnifeCombine>()
                                .Where(x => x.Status == KnifeOrderStatusEnum.Approved)
                                //.Include(x => x.KnifeCombineLine_KnifeCombine)
                                .FirstOrDefault(x => x.CombineKnifeNo == Entity.CombineKnifeNo);
                        knifeCombineVM.Entity = combineOrder;
                        knifeCombineVM.DoClose(Entity.KnifeCheckInLine_KnifeCheckIn); 
                        break;//组合归还
                    default:
                        MSD.AddModelError("", "未被记录的归还单单据类型 操作中止 数据已回滚");
                        return;
                }

                DC.SaveChanges();
                if (!MSD.IsValid) // 校验未通过
                {
                    MSD.AddModelError("", "msd校验不通过 本次审核归还单失败  已回滚数据");
                    return;
                }
            }
            catch (Exception ex)
            {
                MSD.AddModelError("", $"嵌套事务审核归还单失败: {ex.Message} 已回滚");
                return;
            }

        }



    }
}
