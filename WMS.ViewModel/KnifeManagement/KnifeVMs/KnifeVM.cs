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
using Elsa;
using NPOI.SS.Formula.Functions;
using WMS.Model.BaseData;
using WMS.Util;
using WMS.ViewModel.KnifeManagement.KnifeCheckOutVMs;
using WMS.ViewModel.KnifeManagement.KnifeCheckInVMs;
using Microsoft.EntityFrameworkCore.Storage;
using DotLiquid.Util;
using WMS.ViewModel.BaseData.BaseSequenceDefineVMs;
namespace WMS.ViewModel.KnifeManagement.KnifeVMs
{
    public partial class KnifeVM : BaseCRUDVM<Knife>
    {

        public List<string> KnifeManagementKnifeFTempSelected { get; set; }

        public KnifeVM()
        {

        }

        protected override void InitVM()
        {

        }

        public override DuplicatedInfo<Knife> SetDuplicatedCheck()
        {
            var rv = CreateFieldsInfo(SimpleField(x => x.KnifeNo));
            return rv;

        }

        public void DoAdd(string operationU9SourceLineID)
        {
            try
            {
                DoAdd();
                var currentTime = DateTime.Now;
                //  新增刀具时 操作记录-建档
                DC.Set<KnifeOperation>().Add(new KnifeOperation
                {
                    Knife = Entity,
                    KnifeId = Entity.ID,
                    DocNo = "-",
                    OperationType = KnifeOperationTypeEnum.Created,
                    OperationTime = currentTime,

                    HandledBy = Entity.HandledBy,
                    HandledById = Entity.HandledById,
                    UsedDays = 0,//Entity.TotalUsedDays,
                    RemainingDays = Entity.RemainingUsedDays,

                    WhLocation = Entity.WhLocation,
                    WhLocationId = Entity.WhLocationId,
                    GrindNum = 0,
                    U9SourceLineID = operationU9SourceLineID,
                    CreateTime = currentTime,
                    CreateBy = LoginUserInfo.Name,
                });
                DC.SaveChanges();
            }
            catch (Exception ex)
            {
                MSD.AddModelError("", $"新建刀具时 刀具操作记录建档失败: {ex.Message}");
                return;
            }

        }
        public override void DoAdd()
        {
            base.DoAdd(); // 执行原有的刀具新增操作
        }

        public override async Task DoEditAsync(bool updateAllFields = false)
        {

            await base.DoEditAsync();

        }

        public override async Task DoDeleteAsync()
        {
            await base.DoDeleteAsync();

        }

        public KnifeItemMasterReturn GetNewKnifeInfo(string bar)
        {
            try
            {
                KnifeItemMasterReturn entity = new KnifeItemMasterReturn();
                if (!Wtm.LoginUserInfo.Attributes.HasKey("WarehouseId") || Wtm.LoginUserInfo.Attributes["WarehouseId"] == null)
                {
                    MSD.AddModelError("", "登录信息已过期，请重新登录");
                    return null;
                }
                Guid whid;//当前pda持有者(仓管员)的存储地点
                Guid.TryParse(Wtm.LoginUserInfo.Attributes["WarehouseId"].ToString(), out whid);
                //找到库存信息
                var inventory = DC.Set<BaseInventory>().AsNoTracking()
                        .Include(x => x.ItemMaster)
                            .ThenInclude(x => x.ItemCategory)
                        .Include(x => x.WhLocation)
                            .ThenInclude(x => x.WhArea)
                               .ThenInclude(x => x.WareHouse)
                        .Where(x => x.SerialNumber.Equals(bar))//条码表中存在 
                        .FirstOrDefault();
                if (inventory == null)
                {
                    MSD.AddModelError("", "库存信息中未找到此条码 请检查");
                    return null;
                }
                if (inventory.ItemSourceType != ItemSourceTypeEnum.Buy)
                {
                    MSD.AddModelError("", "此条码的物料并非外购件 请检查");
                    return null;
                }
                if (inventory.FrozenStatus != FrozenStatusEnum.Normal)
                {
                    MSD.AddModelError("", "此条码已被冻结 不可用");
                    return null;
                }
                if (inventory.IsAbandoned != false)
                {
                    MSD.AddModelError("", "此条码已作废 不可用");
                    return null;
                }
                if (!inventory.ItemMaster.ItemCategory.Code.StartsWith("17"))
                {
                    MSD.AddModelError("", "此条码的物料并非刀具 不可用");
                    return null;
                }
                if (inventory.Qty <= 0)
                {
                    MSD.AddModelError("", "此条码数量不足 不可用");
                    return null;
                }
                if (inventory.WhLocation.WhArea.WareHouseId != whid)
                {
                    MSD.AddModelError("", "此条码与仓管员不在同一存储地点 不可用");
                    return null;
                }
                entity = new KnifeItemMasterReturn
                {
                    ItemID = inventory.ItemMaster.ID.ToString(),
                    ItemName = inventory.ItemMaster.Name,
                    ItemCode = inventory.ItemMaster.Code,
                    SPECS = inventory.ItemMaster.SPECS,
                    Qty = inventory.Qty
                };
                return entity;

            }
            catch (Exception ex)
            {
                MSD.AddModelError("", "错误信息:" + ex.Message);
                return null;
            }
        }
        //老刀 根据刀号 获取刀具信息
        public KnifeItemMasterReturn GetOldKnifeInfo(string KnifeNo, int type)//0领用 1归还 2报废
        {
            try
            {
                KnifeItemMasterReturn entity = new KnifeItemMasterReturn();
                if (!Wtm.LoginUserInfo.Attributes.HasKey("WarehouseId") || Wtm.LoginUserInfo.Attributes["WarehouseId"] == null)
                {
                    MSD.AddModelError("", "登录信息已过期，请重新登录");
                    return null;
                }
                Guid whid;//当前pda持有者(仓管员)的存储地点
                Guid.TryParse(Wtm.LoginUserInfo.Attributes["WarehouseId"].ToString(), out whid);
                //找到这把刀
                var knife = DC.Set<Knife>().AsNoTracking()
                        .Include(x => x.ItemMaster)
                        .Include(x => x.CurrentCheckOutBy)
                            .ThenInclude(x => x.Department)
                        .Include(x => x.WhLocation)
                            .ThenInclude(x => x.WhArea)
                               .ThenInclude(x => x.WareHouse)
                        .Where(x => x.KnifeNo.Equals(KnifeNo))
                        .FirstOrDefault();
                if (knife == null)
                {
                    MSD.AddModelError("", "未找到此刀号 请检查");
                    return null;
                }
                if (knife.WhLocation.WhArea.WareHouseId != whid)
                {
                    MSD.AddModelError("", "此刀号与仓管员不在同一存储地点 不可用");
                    return null;
                }
                entity = new KnifeItemMasterReturn
                {
                    ItemID = knife.ItemMaster.ID.ToString(),
                    ItemName = knife.ItemMaster.Name,
                    ItemCode = knife.ItemMaster.Code,
                    SPECS = knife.ItemMaster.SPECS,
                    Qty = 1,
                    KnifeID = knife.ID.ToString()
                };
                if (type == 0)//领用时
                {
                    if (knife.Status != KnifeStatusEnum.InStock)
                    {
                        MSD.AddModelError("", "此刀号不在库 不可领用");
                        return null;
                    }
                }

                if (type == 1)//归还时
                {
                    if (knife.Status != KnifeStatusEnum.CheckOut)
                    {
                        MSD.AddModelError("", "此刀号未被领用 不可归还");
                        return null;
                    }
                    if (knife.Status == KnifeStatusEnum.CheckOut)//归还时 把刀的领用人部门信息给上  三个字段 
                    {
                        entity.DeptName = knife.CurrentCheckOutBy.Department.Name;
                        entity.CheckOutByID = knife.CurrentCheckOutBy.ID.ToString();
                        entity.CheckOutByName = knife.CurrentCheckOutBy.Name;
                    }
                }
                if (type == 2)//报废时
                {
                    if (knife.Status != KnifeStatusEnum.InStock)
                    {
                        MSD.AddModelError("", "此刀号不在库 不可报废");
                        return null;
                    }
                }


                return entity;

            }
            catch (Exception ex)
            {
                MSD.AddModelError("", "异常 错误信息:" + ex.Message);
                return null;
            }

        }

        public void KnifeReplaceInitByInfo(KnifeReplaceInputInfo info, KnifeCheckOutVM vm_checkOut, KnifeCheckInVM vm_checkIn, IDbContextTransaction tran)
        {
            try
            {
                //校验info
                //1.仓管员当前登录状态
                if (!Wtm.LoginUserInfo.Attributes.HasKey("WarehouseId") || Wtm.LoginUserInfo.Attributes["WarehouseId"] == null)
                {
                    MSD.AddModelError("", "登录信息已过期，请重新登录");
                    return;
                }
                Guid whid;//当前pda持有者(仓管员)的存储地点
                Guid.TryParse(Wtm.LoginUserInfo.Attributes["WarehouseId"].ToString(), out whid);
                //2.info非空检验
                if (string.IsNullOrEmpty(info.KnifeReplaceByID) || string.IsNullOrEmpty(info.CombineKnifeNo)
                    || info.Lines is null || info.Lines.Count == 0
                    )
                {
                    MSD.AddModelError("", "输入参数不足 请检查");
                    return;
                }
                //3.info有效性校验
                //3.1组合刀号
                var knifeCombine = DC.Set<KnifeCombine>()
                    .Include(x => x.KnifeCombineLine_KnifeCombine)
                        .ThenInclude(x => x.Knife)
                            .ThenInclude(x => x.WhLocation)
                    .Where(x => x.Status == KnifeOrderStatusEnum.Approved && x.CombineKnifeNo == info.CombineKnifeNo)
                    .FirstOrDefault();
                if (knifeCombine is null)
                {
                    MSD.AddModelError("", "未检测到有效的组合刀号 检查是否已关闭");
                    return;
                }
                //3.2 替换人有效性校验 
                var KnifeReplaceBy = DC.Set<BaseOperator>().FirstOrDefault(x => x.ID.ToString() == info.KnifeReplaceByID);//替换人
                if (knifeCombine is null)
                {
                    MSD.AddModelError("", "无效的替换人");
                    return;
                }
                //3.3 组合刀具替换行同料号校验
                foreach(var line in info.Lines)
                {
                    var oldknife = DC.Set<Knife>().Include(x=>x.ItemMaster).FirstOrDefault(x => x.ID.ToString() == line.OldKnifeId);
                    var newknife = DC.Set<Knife>().Include(x => x.ItemMaster).FirstOrDefault(x => x.ID.ToString() == line.NewKnifeId);
                    if (oldknife.ItemMaster.Code != newknife.ItemMaster.Code)
                    {
                        MSD.AddModelError("", $"替换{oldknife.KnifeNo}刀具的新刀料号不一致 请检查");
                        return;
                    }
                }
                //3.4 组合刀具有效性校验
                var combineKnifeIds = knifeCombine.KnifeCombineLine_KnifeCombine.Select(line => line.KnifeId.ToString().ToUpper()).ToList();//组合单的所有行的刀id
                var combineKnifes = DC.Set<Knife>().Where(x => combineKnifeIds.Contains(x.ID.ToString().ToUpper())).ToList();//组合单的所有行的刀id
                var oldKnifeIds = info.Lines.Select(x => x.OldKnifeId.ToUpper()).ToList();//被替换的老刀id
                var oldKnifes = DC.Set<Knife>().Where(x => oldKnifeIds.Contains(x.ID.ToString().ToUpper())).ToList();//被替换的老刀
                var unChangeOldKnifeIds = combineKnifeIds.Where(x => !oldKnifeIds.Contains(x.ToUpper())).ToList();//不变的老刀
                var unChangeOldKnifes = DC.Set<Knife>().Where(x => unChangeOldKnifeIds.Contains(x.ID.ToString().ToUpper())).ToList();//不变的老刀
                var newKnifeIds = info.Lines.Select(x => x.NewKnifeId.ToUpper()).ToList();//新刀id
                var newKnifes = DC.Set<Knife>().Where(x => newKnifeIds.Contains(x.ID.ToString().ToUpper())).ToList();//新刀
                if (oldKnifeIds.Any(x => !combineKnifeIds.Contains(x)))
                {
                    MSD.AddModelError("", "被替换的刀列表存在刀具不属于组合刀");
                    return;
                }
                if (oldKnifes.Select(x => x.CurrentCheckOutById).Distinct().ToList().Count != 1)
                {
                    MSD.AddModelError("", "被替换的刀列表的原领用人不止一个 请检查");
                    return;
                }
                if (oldKnifes.Any(x => x.Status != KnifeStatusEnum.CheckOut))
                {
                    MSD.AddModelError("", "被替换的刀列表存在刀具状态不为领用 请检查");
                    return;
                }
                if (newKnifes.Any(x => x.Status != KnifeStatusEnum.InStock))
                {
                    MSD.AddModelError("", "替换的刀列表存在刀具状态不为在库 请检查");
                    return;
                }
                var handledBy = DC.Set<FrameworkUser>().FirstOrDefault(x => x.Name == LoginUserInfo.Name);//经办人

                //给两个vm赋值
                //准备参数 当前时间 单号
                //组合归还  相当于是组合归还全部
                var currentTime = DateTime.Now;//当前时间
                var DocNoVm = Wtm.CreateVM<BaseSequenceDefineVM>();//单号vm
                var KnifeCheckInDocNo = DocNoVm.GetSequence("KnifeCheckInRule", tran);//生成组合归还单单号
                var KnifeCheckOutDocNo = DocNoVm.GetSequence("KnifeCheckOutRule", tran);//生成组合领用单单号
                vm_checkIn.Entity.DocType = KnifeCheckInTypeEnum.CombineCheckIn;
                vm_checkIn.Entity.DocNo = KnifeCheckInDocNo;
                vm_checkIn.Entity.CheckInById = oldKnifes[0].CurrentCheckOutById;//任意老刀的当前领用人就是归还人
                vm_checkIn.Entity.HandledById = handledBy.ID.ToString();
                vm_checkIn.Entity.Status = KnifeOrderStatusEnum.Open;
                vm_checkIn.Entity.CombineKnifeNo = info.CombineKnifeNo;
                vm_checkIn.Entity.KnifeCheckInLine_KnifeCheckIn = new List<KnifeCheckInLine>();
                foreach (var knifeid in combineKnifeIds)
                {
                    vm_checkIn.Entity.KnifeCheckInLine_KnifeCheckIn.Add(new KnifeCheckInLine
                    {
                        KnifeId = Guid.Parse(knifeid)
                    });
                }
                //组合领用
                vm_checkOut.Entity.DocType = KnifeCheckOutTypeEnum.CombinedCheckOut;
                vm_checkOut.Entity.DocNo = KnifeCheckOutDocNo;
                vm_checkOut.Entity.CheckOutById = KnifeReplaceBy.ID;//领用人就是替换人
                vm_checkOut.Entity.HandledById = handledBy.ID.ToString();
                vm_checkOut.Entity.Status = KnifeOrderStatusEnum.Open;
                vm_checkOut.Entity.KnifeCheckOutLine_KnifeCheckOut = new List<KnifeCheckOutLine>();
                foreach (var unChangeOldKnifeId in unChangeOldKnifeIds)
                {
                    vm_checkOut.Entity.KnifeCheckOutLine_KnifeCheckOut.Add(new KnifeCheckOutLine
                    {
                        KnifeId = Guid.Parse(unChangeOldKnifeId)
                    });
                }
                foreach (var newKnifeId in newKnifeIds)
                {
                    vm_checkOut.Entity.KnifeCheckOutLine_KnifeCheckOut.Add(new KnifeCheckOutLine
                    {
                        KnifeId = Guid.Parse(newKnifeId)
                    });
                }
                DC.SaveChanges();
            }
            catch (Exception e)
            {
                MSD.AddModelError("", "初始化错误 原因:" + e.Message);
                return;
            }
        }
    }
}

