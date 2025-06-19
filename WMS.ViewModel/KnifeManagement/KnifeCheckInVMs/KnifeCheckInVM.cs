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
namespace WMS.ViewModel.KnifeManagement.KnifeCheckInVMs
{
    public partial class KnifeCheckInVM : BaseCRUDVM<KnifeCheckIn>
    {
        
        public List<string> KnifeManagementKnifeCheckInFTempSelected { get; set; }

        public KnifeCheckInVM()
        {
            
        }

        protected override void InitVM()
        {
            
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
        public override async Task DoAddAsync()        
        {
            if (Entity.KnifeCheckInLine_KnifeCheckIn.Count == 0)
            {
                MSD.AddModelError("", "请输入刀具");
                return;
            }
            await base.DoAddAsync();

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

        //归还单审核操作  
/*        public async Task DoApprovedAsync()
        {

            try
            {
                // 重新加载 Entity 并包含导航属性
                Entity = await DC.Set<KnifeCheckIn>()
                    .Include(x => x.KnifeCheckInLine_KnifeCheckIn)
                    .ThenInclude(line => line.Knife) // 关键点：加载刀具
                    .FirstOrDefaultAsync(x => x.ID == Entity.ID);
                //校验: 归还单 单据状态需要未审核  
                if (Entity.Status != KnifeOrderStatusEnum.Open)
                {
                    //await tran.RollbackAsync();
                    MSD.AddModelError("", "归还单单据状态不是开立 无法被审核");
                    return;
                }
                //校验:刀具状态需要领用 才可以归还
                foreach (KnifeCheckInLine line in Entity.KnifeCheckInLine_KnifeCheckIn)
                {
                    if (line.Knife.Status != KnifeStatusEnum.CheckOut)
                    {
                        MSD.AddModelError("", $"刀具{line.Knife.KnifeNo}的状态不是领用 无法被归还");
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
                    var combineOrder = await DC.Set<KnifeCombine>()
                                .Where(x => x.Status == KnifeOrderStatusEnum.Approved)
                                .Include(x => x.KnifeCombineLine_KnifeCombine)
                                .FirstOrDefaultAsync(x => x.CombineKnifeNo == Entity.CombineKnifeNo);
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
                    var combineKnifeIDs = await DC.Set<KnifeCombine>()
                                .Where(x => x.Status == KnifeOrderStatusEnum.Approved)
                                .SelectMany(x => x.KnifeCombineLine_KnifeCombine)  // 此时返回的是IQueryable<CombinationOrderDetail>
                                .Select(d => d.KnifeId)
                                .Distinct()
                                .ToListAsync();
                    // 获取归还单中的所有刀具编码
                    var checkInKnifeIDs = Entity.KnifeCheckInLine_KnifeCheckIn.Select(x => x.KnifeId).ToList();
                    // 归还的刀具不能在已审核的组合单中出现过
                    if (checkInKnifeIDs.Any(x => combineKnifeIDs.Contains(x)))
                    {
                        MSD.AddModelError("", $"存在刀具已经被组合领用 只能整刀组合归还");
                        return;
                    }
                }
                //校验:刀具的最后一次操作是领用
                var knifeIds = Entity.KnifeCheckInLine_KnifeCheckIn
                        .Where(line => line.Knife != null)
                        .Select(line => line.KnifeId)
                        .ToList();
                var latestOperations = DC.Set<KnifeOperation>()
                        .Include(x => x.Knife)
                        .Where(x => knifeIds.Contains((Guid)x.KnifeId))
                        .GroupBy(x => x.KnifeId)
                        .Select(g => g.OrderByDescending(x => x.CreateTime).FirstOrDefault())
                        .ToList();
                foreach (var o in latestOperations)
                {
                    if (o.OperationType != KnifeOperationTypeEnum.CheckOut)
                    {
                        MSD.AddModelError("", $"刀具{o.Knife.KnifeNo}的最后一次操作不是领用 无法被归还");
                        return;
                    }
                }

                //修改阶段   归还单自己  刀具的详细信息  操作记录-归还
                var currentTime = DateTime.Now;
                //归还单变化 状态 审核时间 经办人  修改时间 修改人 
                Entity.Status = KnifeOrderStatusEnum.Approved;
                Entity.HandledBy = DC.Set<FrameworkUser>().FirstOrDefault(x=>x.ITCode == LoginUserInfo.Name);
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
                                .FirstOrDefault();
                            // 计算使用天数
                            DateTime receiveDate = (DateTime)lastOperation.OperationTime;//归还日期
                            var usedDays = (currentTime.Date - receiveDate).Days + 1; // 包含当天
                                                                                      //计算折旧金额
                            var depreciationAmount = knife.CurrentAmount / knife.CurrentLife * usedDays;

                            //修改 刀具
                            knife.Status = KnifeStatusEnum.InStock;
                            knife.CurrentCheckOutBy = null;
                            Entity.HandledBy = DC.Set<FrameworkUser>().FirstOrDefault(x => x.ITCode == LoginUserInfo.Name);
                            knife.LastOperationDate = currentTime;

                            knife.TotalUsedDays += usedDays;//累计使用天数
                            knife.RemainingUsedDays = Math.Max(0, (int)(knife.RemainingUsedDays - usedDays));//剩余使用天数
                            knife.TotalUsedAmount = Math.Min((decimal)knife.CurrentAmount, (decimal)(knife.TotalUsedAmount + depreciationAmount));//累计折旧金额
                            knife.RemainingUsedAmount = Math.Max((decimal)0, (decimal)(knife.RemainingUsedAmount - depreciationAmount));//剩余可折旧金额

                            knife.UpdateBy = LoginUserInfo.Name;
                            knife.UpdateTime = currentTime;
                            //新增 操作记录-归还
                            await DC.Set<KnifeOperation>().AddAsync(new KnifeOperation
                            {
                                KnifeId = knife.ID,
                                OperationType = KnifeOperationTypeEnum.CheckIn,
                                OperationTime = currentTime,

                                OperationBy = Entity.CheckInBy,//操作人=归还人
                                HandledBy = DC.Set<FrameworkUser>().FirstOrDefault(x => x.ITCode == LoginUserInfo.Name),
                                UsedDays = usedDays,
                                RemainingDays = knife.RemainingUsedDays,
                                UsedAmount = depreciationAmount,
                                RemainingAmount = knife.RemainingUsedDays,
                                CreateBy = LoginUserInfo.Name,
                                CreateTime = currentTime,
                            });
                        }

                        break;//普通归还
                    case KnifeCheckInTypeEnum.WrongPickupCheckIn:
                        foreach (KnifeCheckInLine checkInline in Entity.KnifeCheckInLine_KnifeCheckIn)
                        {
                            var knife = checkInline.Knife;
                            var lastOperation = latestOperations
                                .Where(x => knife.ID.Equals(x.KnifeId))
                                .FirstOrDefault();
                            //修改 刀具
                            knife.Status = KnifeStatusEnum.InStock;
                            knife.CurrentCheckOutBy = null;
                            knife.HandledBy = DC.Set<FrameworkUser>().FirstOrDefault(x => x.ITCode == LoginUserInfo.Name);
                            knife.LastOperationDate = currentTime;

                            knife.UpdateBy = LoginUserInfo.Name;
                            knife.UpdateTime = currentTime;
                            //新增 操作记录-归还
                            await DC.Set<KnifeOperation>().AddAsync(new KnifeOperation
                            {
                                KnifeId = knife.ID,
                                OperationType = KnifeOperationTypeEnum.CheckIn,
                                OperationTime = currentTime,

                                OperationBy = Entity.CheckInBy,//操作人=归还人
                                HandledBy = DC.Set<FrameworkUser>().FirstOrDefault(x => x.ITCode == LoginUserInfo.Name),

                                CreateBy = LoginUserInfo.Name,
                                CreateTime = currentTime,
                            });
                        }
                        break;//错领归还
                    case KnifeCheckInTypeEnum.ScrapCheckIn:
                        foreach (CheckInLine checkInline in Entity.CheckInLine_CheckIn)
                        {
                            var knife = checkInline.CheckInKnife;
                            var lastOperation = latestOperations
                                .Where(x => knife.ID.Equals(x.KnifeId))
                                .FirstOrDefault();
                            // 计算使用天数
                            DateTime receiveDate = (DateTime)lastOperation.OperationTime;//归还日期
                            var usedDays = (currentTime.Date - receiveDate).Days + 1; // 包含当天
                                                                                      //计算折旧金额
                            var depreciationAmount = knife.CurrentAmount / knife.CurrentLife * usedDays;

                            //修改 刀具
                            knife.Status = KnifeStatusEnum.InStock;
                            knife.CurrentUsedBy = null;
                            knife.HandledBy = LoginUserInfo.Name;
                            knife.LastOperationDate = currentTime;

                            knife.TotalUsedDays += usedDays;//累计使用天数
                            knife.RemainingUsedDays = Math.Max(0, (int)(knife.RemainingUsedDays - usedDays));//剩余使用天数
                            knife.TotalUsedAmount = Math.Min((decimal)knife.CurrentAmount, (decimal)(knife.TotalUsedAmount + depreciationAmount));//累计折旧金额
                            knife.RemainingUsedAmount = Math.Max((decimal)0, (decimal)(knife.RemainingUsedAmount - depreciationAmount));//剩余可折旧金额

                            knife.UpdateBy = LoginUserInfo.Name;
                            knife.UpdateTime = currentTime;
                            //新增 操作记录-归还
                            await DC.Set<KnifeOperation>().AddAsync(new KnifeOperation
                            {
                                KnifeId = knife.ID,
                                OperationType = KnifeOperationTypeEnum.CheckIn,
                                OperationTime = currentTime,

                                OperationBy = Entity.CheckInBy,//操作人=归还人
                                HandledBy = LoginUserInfo.Name,
                                UsedDays = usedDays,
                                RemainingDays = knife.RemainingUsedDays,
                                UsedAmount = depreciationAmount,
                                RemainingAmount = knife.RemainingUsedDays,
                                CreateBy = LoginUserInfo.Name,
                                CreateTime = currentTime,
                            });
                        }
                        //新建报废单  然后审核报废单
                        //新建:直接数据库新建表和表行?   编数据然后vm.addsync?
                        var scrapVm = Wtm.CreateVM<ScrapVM>();
                        scrapVm.Entity = new Scrap
                        {
                            DocNo = "006",
                            HandledBy = LoginUserInfo.Name,
                            Status = OrderStatusEnum.Open,
                            ScrapType = ScrapTypeEnum.NormalScrap,
                            ScrapLine_Scrap = new List<ScrapLine>(),

                        };
                        //头和明细
                        foreach (CheckInLine checkInline in Entity.CheckInLine_CheckIn)
                        {
                            scrapVm.Entity.ScrapLine_Scrap.Add(new ScrapLine
                            {
                                ScrapId = scrapVm.Entity.ID,
                                KnifeId = checkInline.CheckInKnifeId
                            });
                        }
                        await scrapVm.DoAddAsync();
                        await scrapVm.DoApprovedAsync();
                        break;//报废归还
                    case CheckInTypeEnum.DefectiveCheckIn:
                        break;//不良品归还
                    case CheckInTypeEnum.CombineCheckIn:
                        //和普通归相同的操作 
                        foreach (CheckInLine checkInline in Entity.CheckInLine_CheckIn)
                        {
                            var knife = checkInline.CheckInKnife;
                            var lastOperation = latestOperations
                                .Where(x => knife.ID.Equals(x.KnifeId))
                                .FirstOrDefault();
                            // 计算使用天数
                            DateTime receiveDate = (DateTime)lastOperation.OperationTime;//归还日期
                            var usedDays = (currentTime.Date - receiveDate).Days + 1; // 包含当天
                                                                                      //计算折旧金额
                            var depreciationAmount = knife.CurrentAmount / knife.CurrentLife * usedDays;

                            //修改 刀具
                            knife.Status = KnifeStatusEnum.InStock;
                            knife.CurrentUsedBy = null;
                            knife.HandledBy = LoginUserInfo.Name;
                            knife.LastOperationDate = currentTime;

                            knife.TotalUsedDays += usedDays;//累计使用天数
                            knife.RemainingUsedDays = Math.Max(0, (int)(knife.RemainingUsedDays - usedDays));//剩余使用天数
                            knife.TotalUsedAmount = Math.Min((decimal)knife.CurrentAmount, (decimal)(knife.TotalUsedAmount + depreciationAmount));//累计折旧金额
                            knife.RemainingUsedAmount = Math.Max((decimal)0, (decimal)(knife.RemainingUsedAmount - depreciationAmount));//剩余可折旧金额

                            knife.UpdateBy = LoginUserInfo.Name;
                            knife.UpdateTime = currentTime;
                            //新增 操作记录-归还
                            await DC.Set<KnifeOperation>().AddAsync(new KnifeOperation
                            {
                                KnifeId = knife.ID,
                                OperationType = KnifeOperationTypeEnum.CheckIn,
                                OperationTime = currentTime,

                                OperationBy = Entity.CheckInBy,//操作人=归还人
                                HandledBy = LoginUserInfo.Name,
                                UsedDays = usedDays,
                                RemainingDays = knife.RemainingUsedDays,
                                UsedAmount = depreciationAmount,
                                RemainingAmount = knife.RemainingUsedDays,
                                CreateBy = LoginUserInfo.Name,
                                CreateTime = currentTime,
                            });
                        }
                        //关闭刀具组合单
                        var knifeCombineVM = Wtm.CreateVM<KnifeCombineVM>();
                        var combineOrder = await DC.Set<KnifeCombine>()
                                .Where(x => x.Status == OrderStatusEnum.Approved)
                                .Include(x => x.KnifeCombineLine_KnifeCombine)
                                .FirstOrDefaultAsync(x => x.CombineKnifeNo == Entity.CombineKnifeNo);
                        knifeCombineVM.Entity = combineOrder;
                        await knifeCombineVM.DoCloseAsync();

                        break;//组合归还
                    default:
                        MSD.AddModelError("", "未被记录的归还单单据类型 操作中止 数据已回滚");
                        return;

                }

                await DC.SaveChangesAsync();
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
*/


    }
}
