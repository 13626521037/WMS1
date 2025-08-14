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
using WMS.Util.U9Para.Knife;
using WMS.ViewModel.KnifeManagement.KnifeTransferOutVMs;
using WMS.ViewModel.KnifeManagement.KnifeTransferInVMs;
using System.Linq.Expressions;
using System.Net.Quic;
using Elsa.Models;
using NPOI.POIFS.FileSystem;
namespace WMS.ViewModel.KnifeManagement.KnifeVMs
{
    public partial class KnifeVM : BaseCRUDVM<Knife>
    {

        public List<string> KnifeManagementKnifeFTempSelected { get; set; }

        public List<ComboSelectListItem> PrintModules { get; set; }

        [Display(Name = "打印模板")]
        public string SelectedPrintModule { get; set; }



        public KnifeVM()
        {
            SetInclude(x => x.CurrentCheckOutBy);
            SetInclude(x => x.HandledBy);
            SetInclude(x => x.WhLocation);
            SetInclude(x => x.ItemMaster);
        }

        protected override void InitVM()
        {

        }

        public override DuplicatedInfo<Knife> SetDuplicatedCheck()
        {
            var rv = CreateFieldsInfo(SimpleField(x => x.SerialNumber));
            return rv;

        }

        public void DoAdd(string operationU9SourceLineID, string miscShipmentDocNo)
        {
            try
            {
                DoAdd();
                var handledBy_operator = DC.Set<BaseOperator>()
                    .Include(x => x.Department)
                        .ThenInclude(x => x.Organization)
                    .FirstOrDefault(x => x.Code.ToString() == LoginUserInfo.ITCode && x.Department.Organization.Code == "0405");
                var currentTime = DateTime.Now;
                //  新增刀具时 操作记录-建档
                DC.Set<KnifeOperation>().Add(new KnifeOperation
                {
                    Knife = Entity,
                    KnifeId = Entity.ID,
                    DocNo = miscShipmentDocNo,
                    OperationType = KnifeOperationTypeEnum.Created,
                    OperationTime = currentTime,
                    OperationById = handledBy_operator.ID,
                    HandledBy = Entity.HandledBy,
                    HandledById = Entity.HandledById,
                    UsedDays = 0,//Entity.TotalUsedDays,
                    RemainingDays = Entity.RemainingUsedDays,
                    CurrentLife = Entity.CurrentLife,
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

        /// <summary>
        /// 组合替换初始化/校验
        /// </summary>
        public void KnifeReplaceInitByInfo(KnifeReplaceInputInfo info, KnifeCheckOutVM vm_checkOut, KnifeCheckInVM vm_checkIn, IDbContextTransaction tran, ReturnResult<List<BlueToothPrintDataLineReturn>> rr)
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
                //替换人和领用人要相同  任意一把刀就可以了
                if (knifeCombine.KnifeCombineLine_KnifeCombine[0].Knife.CurrentCheckOutById !=Guid.Parse(info.KnifeReplaceByID))
                {
                    MSD.AddModelError("", "替换人不是领用人 无法替换");
                    return;
                }
                //3.2 替换人有效性校验 
                var KnifeReplaceBy = DC.Set<BaseOperator>()
                    .Include(x => x.Department)
                        .ThenInclude(x => x.Organization)
                    .FirstOrDefault(x => x.ID.ToString() == info.KnifeReplaceByID);//替换人
                if (knifeCombine is null)
                {
                    MSD.AddModelError("", "无效的替换人");
                    return;
                }
                //3.3 组合刀具替换行  行信息有效性校验:老刀 新刀+库位
                foreach(var line in info.Lines)
                {
                    var oldknife = DC.Set<Knife>().Include(x=>x.ItemMaster).Include(x=>x.WhLocation).FirstOrDefault(x => x.ID== Guid.Parse(line.OldKnifeId));//被替换的老刀
                    if (oldknife.WhLocation.Locked == true)
                    {
                            MSD.AddModelError("", $"刀具{oldknife.SerialNumber}的库位{oldknife.WhLocation.Code}已锁定 不可用");
                            return;
                    }
                    if (line.NewKnifeInfo.IsNew)//新刀 料品信息在库存信息上
                    {
                        if (string.IsNullOrEmpty(line.NewKnifeInfo.bar))
                        {
                            MSD.AddModelError("", $"用于替换的新刀输入参数不足 不可用");
                            return;
                        }
                        BaseInventory inventory = DC.Set<BaseInventory>().Include(x => x.ItemMaster).Include(x => x.WhLocation).FirstOrDefault(x => x.SerialNumber == line.NewKnifeInfo.SerialNumber);
                        if (inventory == null)
                        {
                            MSD.AddModelError("", $"库存信息中未找到此条码{inventory.SerialNumber} 请检查");
                            return;
                        }
                        if (inventory.ItemSourceType != ItemSourceTypeEnum.Buy)
                        {
                            MSD.AddModelError("", $"{inventory.SerialNumber}此条码的物料并非外购件 请检查");
                            return;
                        }
                        if (inventory.FrozenStatus != FrozenStatusEnum.Normal)
                        {
                            MSD.AddModelError("", $"{inventory.SerialNumber}此条码已被冻结 不可用");
                            return;
                        }
                        if (inventory.IsAbandoned != false)
                        {
                            MSD.AddModelError("", $"{inventory.SerialNumber}此条码已作废 不可用");
                            return;
                        }
                        if (!inventory.ItemMaster.ItemCategory.Code.StartsWith("17"))
                        {
                            MSD.AddModelError("", $"{inventory.SerialNumber}此条码的物料并非刀具 不可用");
                            return;
                        }
                        if (inventory.Qty <= 0)
                        {
                            MSD.AddModelError("", $"{inventory.SerialNumber}此条码数量不足 不可用");
                            return;
                        }
                        if (inventory.WhLocation.WhArea.WareHouseId != whid)
                        {
                            MSD.AddModelError("", "此条码与仓管员不在同一存储地点 不可用");
                            return;
                        }
                        if (inventory.WhLocation.Locked == true)
                        {
                            MSD.AddModelError("", $"条码{inventory.SerialNumber}的库位{inventory.WhLocation.Code}已锁定 不可用");
                            return;
                        }
                        /* if (oldknife.ItemMaster.Code != newknife.ItemMaster.Code)
                         {
                             MSD.AddModelError("", $"替换{oldknife.KnifeNo}刀具的新刀料号不一致 请检查");
                             return;
                         }*/
                    }
                    else if (!line.NewKnifeInfo.IsNew)//已经在库存里了  料品信息在刀具里
                    {
                        Knife newknife = DC.Set<Knife>().Include(x => x.ItemMaster).Include(x => x.WhLocation).FirstOrDefault(x => x.ID.ToString() == line.NewKnifeInfo.KnifeId);
                        if(newknife is null)
                        {
                            MSD.AddModelError("", $"替换{oldknife.SerialNumber}刀具的刀具不存在 请检查");
                            return;
                        }
                        if (newknife.WhLocation.Locked == true)
                        {
                            MSD.AddModelError("", $"刀具{newknife.SerialNumber}的库位{newknife.WhLocation.Code}已锁定 不可用");
                            return;
                        }
                        /* if (oldknife.ItemMaster.Code != newknife.ItemMaster.Code)
                         {
                             MSD.AddModelError("", $"替换{oldknife.KnifeNo}刀具的新刀料号不一致 请检查");
                             return;
                         }*/

                    }
                    var whlocation = DC.Set<BaseWhLocation>()
                        .FirstOrDefault(x => x.ID.ToString() == line.WhLocationId&&x.WhArea.WareHouseId==whid);//存储地点的库位
                    if (whlocation is null)
                    {
                        MSD.AddModelError("", $"替换{oldknife.SerialNumber}刀具的归还库位不存在 请检查");
                        return;
                    }
                    if (whlocation.Locked == true)
                    {
                        MSD.AddModelError("", $"库位{whlocation.Code}已锁定 不可用");
                        return;
                    }

                }
                //3.4 组合刀具有效性校验 准备数据   
                var combineKnifeIds = knifeCombine.KnifeCombineLine_KnifeCombine.Select(line => line.KnifeId.ToString().ToUpper()).ToList();//组合单的所有行的刀id
                var combineKnifes = DC.Set<Knife>().Where(x => combineKnifeIds.Contains(x.ID.ToString().ToUpper())).ToList();//组合单的所有行的刀
                var oldKnifeIds = info.Lines.Select(x => x.OldKnifeId.ToUpper()).ToList();//被替换的老刀id
                var oldKnifes = DC.Set<Knife>().Where(x => oldKnifeIds.Contains(x.ID.ToString().ToUpper())).ToList();//被替换的老刀
                var unChangeOldKnifeIds = combineKnifeIds.Where(x => !oldKnifeIds.Contains(x.ToUpper())).ToList();//不变的老刀
                var unChangeOldKnifes = DC.Set<Knife>().Where(x => unChangeOldKnifeIds.Contains(x.ID.ToString().ToUpper())).ToList();//不变的老刀

                var newKnifeIds_instock = info.Lines.Where(x=>x.NewKnifeInfo.IsNew==false).Select(x => x.NewKnifeInfo.KnifeId).ToList();//用于替换的 台账内的刀id
                var newKnifes_instock = DC.Set<Knife>().Where(x => newKnifeIds_instock.Contains(x.ID.ToString().ToUpper())).ToList();//用于替换的 台账内的刀 
                var newKnifeIds_serial = info.Lines.Where(x => x.NewKnifeInfo.IsNew == true).Select(x => x.NewKnifeInfo.SerialNumber).ToList();//用于替换的 台账外的刀系列号
                var newKnifes_Inventory = DC.Set<BaseInventory>()
                    .Include(x=>x.ItemMaster)
                        .ThenInclude(x=>x.ItemCategory)
                    .Include(x => x.WhLocation)
                        .ThenInclude(x => x.WhArea)
                            .ThenInclude(x => x.WareHouse)
                    .Where(x => newKnifeIds_serial.Contains(x.SerialNumber)).ToList();//用于替换的 台账外的库存记录 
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
                if (newKnifes_instock.Any(x => x.Status != KnifeStatusEnum.InStock))
                {
                    MSD.AddModelError("", "替换的刀列表存在刀具状态不为在库 请检查");
                    return;
                }
                if (newKnifes_Inventory.Any(x=>x.Qty != 1)  )
                {
                    MSD.AddModelError("", $"替换的刀列表的存在条码数量不为1 无法替换");
                    return;
                }
                //校验通过 进行修改 给两个vm赋值
                //组合归还  相当于是组合归还全部
                var handledBy = DC.Set<FrameworkUser>().FirstOrDefault(x => x.Name == LoginUserInfo.Name);//经办人
                var handledBy_operator = DC.Set<BaseOperator>()
                    .Include(x => x.Department)
                        .ThenInclude(x => x.Organization)
                    .FirstOrDefault(x => x.Code == LoginUserInfo.ITCode);//经办人_业务员类型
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
                vm_checkIn.Entity.WareHouseId = whid;
                vm_checkIn.Entity.KnifeCheckInLine_KnifeCheckIn = new List<KnifeCheckInLine>();
                foreach (var line in info.Lines)//被换的刀库位从info里取  不换的刀被换到原来的库位再被领用
                {
                    var knife = combineKnifes.Where(x => x.ID == Guid.Parse(line.OldKnifeId)).FirstOrDefault();
                    vm_checkIn.Entity.KnifeCheckInLine_KnifeCheckIn.Add(new KnifeCheckInLine
                    {
                        KnifeId = Guid.Parse(line.OldKnifeId),
                        ToWhLocationId = Guid.Parse(line.WhLocationId),
                        FromWhLocationId = knife.WhLocationId,
                    });
                }
                foreach (var knife in unChangeOldKnifes)//组合单 里没有被换的刀  库位是原库位
                {
                    vm_checkIn.Entity.KnifeCheckInLine_KnifeCheckIn.Add(new KnifeCheckInLine
                    {
                        KnifeId = knife.ID,
                        FromWhLocationId = knife.WhLocationId,
                        ToWhLocationId = knife.WhLocationId,
                    });
                }


                //组合领用  三部分:原来不换的刀  台账里的新刀  台账外的新刀
                vm_checkOut.Entity.DocType = KnifeCheckOutTypeEnum.CombinedCheckOut;
                vm_checkOut.Entity.DocNo = KnifeCheckOutDocNo;
                vm_checkOut.Entity.CheckOutById = KnifeReplaceBy.ID;//领用人就是替换人
                vm_checkOut.Entity.HandledById = handledBy.ID.ToString();
                vm_checkOut.Entity.Status = KnifeOrderStatusEnum.Open;
                vm_checkOut.Entity.WareHouseId = whid;
                vm_checkOut.Entity.KnifeCheckOutLine_KnifeCheckOut = new List<KnifeCheckOutLine>();
                foreach (var unChangeOldKnife in unChangeOldKnifes)
                {
                    vm_checkOut.Entity.KnifeCheckOutLine_KnifeCheckOut.Add(new KnifeCheckOutLine
                    {
                        KnifeId = unChangeOldKnife.ID,
                        FromWhLocationId = unChangeOldKnife.WhLocationId,

                    });
                }
                foreach (var newKnife_instock in newKnifes_instock)
                {
                    vm_checkOut.Entity.KnifeCheckOutLine_KnifeCheckOut.Add(new KnifeCheckOutLine
                    {
                        KnifeId = newKnife_instock.ID,
                        FromWhLocationId = newKnife_instock.WhLocationId,

                    });
                }
                if ( newKnifes_Inventory is not null && newKnifes_Inventory.Count!=0)//台账外 先进行u9杂发 然后wtm生成库存流水  然后再进行新刀入台账建档 在之后再来组进领用单里
                {
                    //用于替换的属于条码的 要建立杂发单的  新刀列表
                    var newKnifeVMs = new List<(KnifeVM knifeVM, string U9RcvLineId)>();
                    var newKnifes = new List<Knife>();
                    //获取新刀对应料号的寿命
                    //U9访问寿命接口 取初始寿命 以及判断是否进台账决定是否生成刀号 记录等操作  一次访问所有料号 然后程序里进行查询
                    var itemCodes = newKnifes_Inventory.Select(x => x.ItemMaster.Code).Distinct().ToList();
                    var itemLives = GetKnifesLivesSV.GetKnifesLives(itemCodes);
                    if (itemLives.Success == false)
                    {
                        MSD.AddModelError("", "" + itemLives.Message);
                        return;
                    }
                    foreach (var line in itemLives.Data)
                    {
                        if (line.LedgerIncluded == false)
                        {
                            MSD.AddModelError("", $"料号{line.ItemMaster}不进入台账 不可用于替换");
                            return;
                        }
                    }
                    //遍历生成新刀信息(主要是为了刀号)
                    for (int i = 0; i < newKnifes_Inventory.Count; i++)
                    {
                        var line = newKnifes_Inventory[i];
                        //获取关联的采购收货行id 需要条码是由采购收货行或者库存拆分操作生成 其他的比如说调入 杂收 盘盈等重新打的条码 连不上的就是null 没有重新打的不影响
                        var knifeCheckOutVM = Wtm.CreateVM<KnifeCheckOutVM>();
                        string U9RcvLineId = knifeCheckOutVM.GetRcvLineIdBySerialNumber(line.SerialNumber);
                        if (!MSD.IsValid)//||string.IsNullOrEmpty (U9RcvLineId)
                        {
                            MSD.AddModelError("", "新刀获取原采购行失败:" + MSD.GetFirstError());
                            return;
                        }
                        //新建刀具
                       /* var cateNumber = line.ItemMaster.ItemCategory.Code.Substring(0, 5);//料品主分类取五位
                        var KnifeNo = DocNoVm.SetProperty("ItemCategory", cateNumber).GetSequence("KnifeNoRule", tran); //新刀号*/
                        var KnifeVM = Wtm.CreateVM<KnifeVM>();
                        KnifeVM.Entity = new Knife()
                        {
                            CreatedDate = currentTime,
                            SerialNumber = line.SerialNumber,//
                            BarCode = $"{(int)line.ItemSourceType}@{line.ItemMaster.Code}@{(int)line.Qty}@{line.SerialNumber}",
                            Status = KnifeStatusEnum.InStock,
                            HandledById = vm_checkOut.Entity.HandledById,
                            LastOperationDate = currentTime,
                            WhLocation = line.WhLocation,
                            WhLocationId = line.WhLocation.ID,
                            GrindCount = 0,
                            InitialLife = 100,//初始寿命 得换 得动态更新
                            CurrentLife = 100,
                            TotalUsedDays = 0,
                            RemainingUsedDays = 100,
                            //MiscShipLineID = u9Return.Entity.Lines[i].ID,

                            ItemMaster = line.ItemMaster,
                            ItemMasterId = line.ItemMaster.ID

                        };
                        newKnifes.Add(KnifeVM.Entity);
                        newKnifeVMs.Add((KnifeVM, U9RcvLineId));

                        //新刀领用了生成打印信息
                        rr.Entity.Add(new BlueToothPrintDataLineReturn
                        {
                            IsKnife = true,
                            IsNew = true,
                            SerialNumber = line.SerialNumber,
                            bar = $"{(int)line.ItemSourceType}@{line.ItemMaster.Code}@{(int)line.Qty}@{line.SerialNumber}",
                            ItemCode = line.ItemMaster.Code,
                            ItemName = line.ItemMaster.Name,
                            Specs = line.ItemMaster.SPECS,
                            Qty = "1",
                            CurrentDate = currentTime.ToString("yyyy-MM-dd"),
                        });

                        //KnifeVM.DoAdd(U9RcvLineId, u9Return.Entity.DocNo);//新增刀具  同步建档 -操作记录  把刀具的与U9价格相关的采购行关联的id一起传入 在新增刀具操作时写入
                        //vm_checkOut.Entity.KnifeCheckOutLine_KnifeCheckOut.Add(new KnifeCheckOutLine { KnifeId = KnifeVM.Entity.ID });//这把刀完成入台账后加入领用单
                        //新增库存流水
                        //this.CreateInvLog(OperationTypeEnum.InventoryOtherShipCreate, u9Return.Entity.DocNo, line.ID, null, -line.Qty, 0);//流水记录  类型其他出库  出完
                        //库存数量 一次领完  
                        //line.Qty = 0;


                        //
                    }


                    //U9生成杂发单
                    string u9Url = Wtm.ConfigInfo.AppSettings["U9Url"];
                    string entCode = Wtm.ConfigInfo.AppSettings["EntCode"];
                    U9ApiHelper apiHelper = new U9ApiHelper(u9Url, entCode, "0405", LoginUserInfo.Name);//新刀领用固定组织
                    U9Return<MiscShipmentData> u9Return = (U9Return<MiscShipmentData>)apiHelper.CreateAndApprovedMiscShipment(handledBy_operator, newKnifes, KnifeReplaceBy);
                    if (!u9Return.Success)
                    {
                        MSD.AddModelError("", "U9创建并审核杂发单失败:" + u9Return.Msg);
                        return;
                    }
                    //将刀具实际新增 对应的刀具操作记录
                    foreach (var line in newKnifeVMs)
                    {
                        line.knifeVM.Entity.MiscShipLineID = u9Return.Entity.Lines.Where(x => x.KnifeNo == line.knifeVM.Entity.SerialNumber).First().ID;
                        line.knifeVM.DoAdd(line.U9RcvLineId, u9Return.Entity.DocNo);//新增刀具  同步建档 -操作记录  把刀具的与U9关联的id 采购收货行一起传入 在新增刀具操作时(建档)写入
                        vm_checkOut.Entity.KnifeCheckOutLine_KnifeCheckOut.Add(new KnifeCheckOutLine { 
                            KnifeId = line.knifeVM.Entity.ID,
                            KnifeCheckOutId = Entity.ID ,
                            FromWhLocationId = line.knifeVM.Entity.WhLocationId,
                        });
                    }
                    //还有库存日志以及流水
                    for (int i = 0; i < newKnifes_Inventory.Count; i++)
                    {
                        var line = newKnifes_Inventory[i];
                        //新增库存流水
                        this.CreateInvLog(OperationTypeEnum.InventoryOtherShipCreate, u9Return.Entity.DocNo, line.ID, null, -line.Qty, null);//流水记录  类型其他出库  出完
                        //库存数量 一次领完  
                        line.Qty = 0;
                    }


                }
                DC.SaveChanges();
            }
            catch (Exception e)
            {
                MSD.AddModelError("", "初始化错误:" + e.Message);
                return;
            }
        }
        /// <summary>
        /// 刀具移库初始化/校验
        /// </summary>
        public void KnifeMoveInitByInfo(KnifeMoveInputInfo info, KnifeTransferOutVM vm_transferOut, KnifeTransferInVM vm_transferIn, IDbContextTransaction tran)
        {
            try
            {
                //1.仓管员当前登录状态
                if (!Wtm.LoginUserInfo.Attributes.HasKey("WarehouseId") || Wtm.LoginUserInfo.Attributes["WarehouseId"] == null)
                {
                    MSD.AddModelError("", "登录信息已过期，请重新登录");
                    return;
                }
                Guid whid;//当前pda持有者(仓管员)的存储地点
                Guid.TryParse(Wtm.LoginUserInfo.Attributes["WarehouseId"].ToString(), out whid);

                //校验info
                //2.info非空检验
                if (info.Lines is null || info.Lines.Count == 0)
                {
                    MSD.AddModelError("", "输入参数不足 请检查");
                    return;
                }
                //3.info有效性校验
                //3.1 库位  移库是同存储地点移动 所以库位也是系统存储地点的
                var whLocationIds = info.Lines.Select(x => x.WhLocationId).ToList();
                var whLocations = DC.Set<BaseWhLocation>()
                    .Include(x => x.WhArea)
                        .ThenInclude(x => x.WareHouse)
                    .Where(x => whLocationIds.Contains(x.ID.ToString()))
                    .ToList();
                if (whLocations is null )
                {
                    MSD.AddModelError("", "未检测到有效库位");
                    return;
                }
                foreach (var whLocation in whLocations)
                {
                    if (whLocation is null || whLocation.IsEffective != EffectiveEnum.Effective || whLocation.WhArea.WareHouseId != whid)
                    {
                        MSD.AddModelError("", "检测到无效库位 不属于当前登录存储地点或者已失效");
                        return;
                    }
                    if (whLocation.Locked == true)
                    {
                        MSD.AddModelError("", $"库位{whLocation.Code}已锁定 不可用");
                        return;
                    }
                }
                
                //3.2 刀具 库位都是当前的存储地点  状态都是在库
                var knifeIds = info.Lines.Select(k => k.KnifeId.ToUpper()).ToList();
                var knifes = DC.Set<Knife>()
                    .Include(x=>x.WhLocation)
                    .Where(k => k.WhLocation.WhArea.WareHouseId == whid && k.Status == KnifeStatusEnum.InStock && knifeIds.Contains(k.ID.ToString().ToUpper()))
                    .ToList();
                if(knifes is null || knifes.Count != info.Lines.Count)
                {
                    MSD.AddModelError("", "检测到无效刀具 不属于当前登录存储地点或者不在库 请检查");
                    return;
                }
                //遍历刀具  刀具移库不能移动到自己当前所在的库位     刀具所在库位不可被盘点锁定
                foreach(var line in info.Lines)
                {
                    var tempKnife = knifes.FirstOrDefault(x => x.ID == Guid.Parse(line.KnifeId));
                    var tempWhLocation = whLocations.FirstOrDefault(x => x.ID == Guid.Parse(line.WhLocationId));
                    if (tempKnife.WhLocationId == tempWhLocation.ID)
                    {
                        MSD.AddModelError("", $"{tempKnife.SerialNumber}不可以移动到自己当前所在的库位");
                        return;
                    }
                    if (tempKnife.WhLocation.Locked == true)
                    {
                        MSD.AddModelError("", $"{tempKnife.SerialNumber}所在的库位{tempKnife.WhLocation.Code}已锁定 不可用");
                        return;
                    }
                }


                //校验通过 进行修改 给两个vm赋值
                //先调出
                var handledBy = DC.Set<FrameworkUser>().FirstOrDefault(x => x.Name == LoginUserInfo.Name);//经办人
                var handledBy_operator = DC.Set<BaseOperator>()
                    .Include(x => x.Department)
                        .ThenInclude(x => x.Organization)
                    .FirstOrDefault(x => x.Code == LoginUserInfo.ITCode);//经办人_业务员类型
                var currentTime = DateTime.Now;//当前时间
                var DocNoVm = Wtm.CreateVM<BaseSequenceDefineVM>();//单号vm
                var KnifeTransferOutDocNo = DocNoVm.GetSequence("KnifeTransferOutRule", tran);//生成调出单单号
                var KnifeTransferInDocNo = DocNoVm.GetSequence("KnifeTransferInRule", tran);//生成调入单单号
                vm_transferOut.Entity.DocNo = KnifeTransferOutDocNo;
                vm_transferOut.Entity.Status = KnifeOrderStatusEnum.Open;
                vm_transferOut.Entity.HandledById = handledBy.ID.ToString();
                vm_transferOut.Entity.ToWhId =whid;
                vm_transferOut.Entity.FromWHId =whid;
                vm_transferOut.Entity.WareHouseId = whid;
                vm_transferOut.Entity.KnifeTransferOutLine_KnifeTransferOut = new List<KnifeTransferOutLine>();
                foreach (var knife in knifes)
                {
                    vm_transferOut.Entity.KnifeTransferOutLine_KnifeTransferOut.Add(new KnifeTransferOutLine
                    {
                        KnifeId =knife.ID,
                        Status=KnifeOrderStatusEnum.Open,
                        FromWhLocationId = knife.WhLocationId,
                    });
                }
                //再调入
                vm_transferIn.Entity.DocNo = KnifeTransferInDocNo;
                vm_transferIn.Entity.Status = KnifeOrderStatusEnum.Open;
                vm_transferIn.Entity.HandledById = handledBy.ID.ToString();
                vm_transferIn.Entity.TransferOutDocNo = KnifeTransferOutDocNo;
                vm_transferIn.Entity.FromWHId = whid;
                vm_transferIn.Entity.ToWHId = whid;
                vm_transferIn.Entity.WareHouseId = whid;
                vm_transferIn.Entity.KnifeTransferInLine_KnifeTransferIn = new List<KnifeTransferInLine>();
                foreach (var line in info.Lines)
                {
                    var knife = knifes.FirstOrDefault(x => x.ID== Guid.Parse(line.KnifeId));
                    vm_transferIn.Entity.KnifeTransferInLine_KnifeTransferIn.Add(new KnifeTransferInLine
                    {
                        KnifeId = Guid.Parse(line.KnifeId),
                        FromWhLocationId = knife.WhLocationId,
                        ToWhLocationId= Guid.Parse(line.WhLocationId),
                    });
                }
               
                DC.SaveChanges();
            }
            catch (Exception e)
            {
                MSD.AddModelError("", "异常:" + e.Message);
                return;
            }
        }


        /// <summary>
        /// 初始化打印模板选项
        /// </summary>
        public void InitPrintModules()
        {
            // 获取打印模板（从打印服务器）
            string printServer = Wtm.ConfigInfo.AppSettings["PrintServer"];
            string printBusinessName = Wtm.ConfigInfo.AppSettings["KnifeBarCodePrintBusinessName"];
            PrintApiHelper apiHelper = new PrintApiHelper(printServer);
            ReturnResult<List<GetPrintModuleResult>> rr = apiHelper.GetPrintModule(printBusinessName);
            if (rr.Success)
            {
                if (rr.Entity == null)
                {
                    MSD.AddModelError("", "未找到打印模板");
                }
                else
                {
                    PrintModules = new List<ComboSelectListItem>();
                    foreach (var item in rr.Entity)
                    {
                        PrintModules.Add(new ComboSelectListItem { Text = item.ModuleName, Value = item.ID });
                    }
                    if (PrintModules.Count > 0)
                    {
                        SelectedPrintModule = PrintModules[0].Value;
                    }
                }
            }
            else
            {
                MSD.AddModelError("", rr.Msg);
            }
        }

        /// <summary>
        /// 生成打印数据
        /// </summary>
        public string CreatePrintData()
        {
            if (Entity == null || Entity.ID == Guid.Empty)
            {
                MSD.AddModelError("", "参数错误");
                return "";
            }
            Entity = DC.Set<Knife>().Include(x=>x.ItemMaster).FirstOrDefault(x=>x.ID==Entity.ID);
            if (Entity == null)
            {
                MSD.AddModelError("", "数据不存在，请刷新后重试");
                return "";
            }
            CreatePrintDataPara data = new CreatePrintDataPara();
            data.ModuleId = SelectedPrintModule;
            data.OperatorName = LoginUserInfo.Name;
            data.Records = new List<CreatePrintDataLinePara>();

            if (Entity.Status == KnifeStatusEnum.Scrapped)
            {
                MSD.AddModelError("",$"{Entity.SerialNumber}刀已报废 不可打印");
                return "";    
            }
            if (Entity.Status == KnifeStatusEnum.DefectiveReturned)
            {
                MSD.AddModelError("", $"{Entity.SerialNumber}刀已不良退回 不可打印");
                return "";
            }
            BaseItemMaster item = DC.Set<BaseItemMaster>().Include(x => x.Organization).Include(x => x.StockUnit).Where(x => x.ID == Entity.ItemMasterId).AsNoTracking().FirstOrDefault();
            // 获取条码记录
            string BarCode = $"5@{Entity.ItemMaster.Code}@1@{Entity.SerialNumber}";

            CreatePrintDataLinePara line = new CreatePrintDataLinePara();
            line.Fields = [
                new CreatePrintDataSubLinePara { FieldName = "条码", FieldValue = BarCode },
                new CreatePrintDataSubLinePara { FieldName = "刀具料号", FieldValue = item.Code },
                new CreatePrintDataSubLinePara { FieldName = "刀具规格", FieldValue = item.SPECS },
                
            ];
            data.Records.Add(line);

            string printServer = Wtm.ConfigInfo.AppSettings["PrintServer"];
            PrintApiHelper apiHelper = new PrintApiHelper(printServer);
            ReturnResult rr = apiHelper.CreatePrintData(data);
            if (rr.Success)
            {
                if (string.IsNullOrEmpty(rr.Msg))
                {
                    MSD.AddModelError("", "生成打印数据失败");
                }
                return rr.Msg;
            }
            else
            {
                MSD.AddModelError("", rr.Msg);
                return "";
            }
        }

        public KnifeItemMasterReturn GeBarInfo(string bar, int type)//0领用  1归还 2报废 3替换 4调出 5调入 6移库 7修磨申请 8修磨出库 9修磨入库
        {
            KnifeItemMasterReturn result = new KnifeItemMasterReturn();
            try
            {
                #region 校验登录存储地点
                if (!Wtm.LoginUserInfo.Attributes.HasKey("WarehouseId") || Wtm.LoginUserInfo.Attributes["WarehouseId"] == null)
                {
                    MSD.AddModelError("", "登录信息已过期，请重新登录");
                    return null;
                }
                Guid whid;//当前pda持有者(仓管员)的存储地点
                Guid.TryParse(Wtm.LoginUserInfo.Attributes["WarehouseId"].ToString(), out whid);
                #endregion
                #region 校验输入参数格式
                if (string.IsNullOrEmpty(bar))
                {
                    MSD.AddModelError("", "条码不可为空");
                    return null;
                }
                string[] bar_parts = bar.Trim().Split("@");
                if (bar_parts.Length!=4)
                {
                    MSD.AddModelError("", "条码格式错误");
                    return null;
                }
                if (bar_parts[2] != "1")
                {
                    MSD.AddModelError("", "刀具条码数量只可为1");
                    return null;
                }
                #endregion 校验条码 台账刀或者库存刀
                //判断详细内容
                var serialNumber = bar_parts[3];
                var knife = DC.Set<Knife>()
                    .Include(x=>x.CurrentCheckOutBy).ThenInclude(x=>x.Department).ThenInclude(x=>x.Organization)
                    .Include(x=>x.WhLocation).ThenInclude(x=>x.WhArea).ThenInclude(x=>x.WareHouse)
                    .Include(x=>x.ItemMaster).ThenInclude(x=>x.ItemCategory)
                    .Where(x => x.BarCode == bar)
                    .FirstOrDefault();
                if (knife != null)//台账刀
                {
                    if (!knife.ItemMaster.ItemCategory.Code.StartsWith("17"))
                    {
                        MSD.AddModelError("", "未找到有效的刀具/库存");
                        return null;
                    }
                    if (knife.WhLocation.WhArea.WareHouse.ID != whid)
                    {
                        MSD.AddModelError("", $"刀具所在存储地点与当前登录存储地点不同");
                        return null;
                    }
                    if (knife.WhLocation.Locked == true)
                    {
                        MSD.AddModelError("", $"刀具所在库位已锁定");
                        return null;
                    }
                    result = new KnifeItemMasterReturn
                    {
                        IsNew = false,
                        ItemID = knife.ItemMaster.ID.ToString(),
                        ItemName = knife.ItemMaster.Name,
                        ItemCode = knife.ItemMaster.Code,
                        SPECS = knife.ItemMaster.SPECS,
                        Qty = 1,
                        KnifeID = knife.ID.ToString(),
                        SerialNumber = knife.SerialNumber,
                        bar = knife.BarCode,
                        CurrentWhLocationId = knife.WhLocationId.ToString(),
                        CurrentWhLocationCode = knife.WhLocation.Code,
                        CurrentWhLocationName = knife.WhLocation.Name,
                    };
                    if (type == 0)//领用时
                    {
                        if (knife.Status != KnifeStatusEnum.InStock)
                        {
                            MSD.AddModelError("", "此刀不在库 不可领用");
                            return null;
                        }
                    }
                    if (type == 1)//归还时
                    {
                        if (knife.Status != KnifeStatusEnum.CheckOut)
                        {
                            MSD.AddModelError("", "此刀未被领用 不可归还");
                            return null;
                        }
                        if (knife.Status == KnifeStatusEnum.CheckOut)//归还时 把刀的领用人部门信息给上  三个字段 
                        {
                            result.DeptName = knife.CurrentCheckOutBy.Department.Name;
                            result.CheckOutByID = knife.CurrentCheckOutBy.ID.ToString();
                            result.CheckOutByName = knife.CurrentCheckOutBy.Name;
                        }
                    }
                    if (type == 2)//报废时
                    {
                        if (knife.Status != KnifeStatusEnum.InStock)
                        {
                            MSD.AddModelError("", "此刀不在库 不可报废");
                            return null;
                        }
                    }
                    if (type == 3)//替换时 扫描老刀 可能是被换的也可能是换的 状态可能在库或者领用 不能对状态做限制
                    {
                        if (knife.Status != KnifeStatusEnum.InStock&& knife.Status != KnifeStatusEnum.CheckOut)
                        {
                            MSD.AddModelError("", "此刀未被领用也不在库 不可用于替换");
                            return null;
                        }
                    }
                    if (type == 4)//调出时
                    {
                        if (knife.Status != KnifeStatusEnum.InStock)
                        {
                            MSD.AddModelError("", "此刀不在库 不可调出");
                            return null;
                        }
                    }
                    if (type == 5)//调入时
                    {
                        if (knife.Status != KnifeStatusEnum.Transferring)
                        {
                            MSD.AddModelError("", "此刀未调出 不可调入");
                            return null;
                        }
                    }
                    if (type == 6)//移库时
                    {
                        if (knife.Status != KnifeStatusEnum.InStock)
                        {
                            MSD.AddModelError("", "此刀不在库 不可移库");
                            return null;
                        }
                    }
                    if (type == 7)//修磨申请
                    {
                        if (knife.Status != KnifeStatusEnum.InStock)
                        {
                            MSD.AddModelError("", "此刀不在库 不可修磨申请");
                            return null;
                        }
                    }
                    if (type == 8)//修磨出库
                    {
                        if (knife.Status != KnifeStatusEnum.GrindRequested)
                        {
                            MSD.AddModelError("", "此刀未修磨申请 不可修磨出库");
                            return null;
                        }
                    }
                    if (type == 9)//修磨入库
                    {
                        if (knife.Status != KnifeStatusEnum.GrindingOut)
                        {
                            MSD.AddModelError("", "此刀未修磨出库 不可修磨入库");
                            return null;
                        }
                    }
                    
                    return result;
                }
                var inventory = DC.Set<BaseInventory>()
                    .Include(x => x.WhLocation).ThenInclude(x => x.WhArea).ThenInclude(x => x.WareHouse)
                    .Include(x=>x.ItemMaster).ThenInclude(x=>x.ItemCategory)
                    .Where(x => x.SerialNumber == serialNumber&&x.IsAbandoned==false&&x.Qty==1)
                    .OrderByDescending(x=>x.CreateTime)
                    .FirstOrDefault();
                if (inventory != null)//库存刀
                {
                    if (!inventory.ItemMaster.ItemCategory.Code.StartsWith("17"))
                    {
                        MSD.AddModelError("", "此条码对应的料号并非刀具");
                        return null;
                    }
                    if (inventory.WhLocation.WhArea.WareHouse.ID!=whid)
                    {
                        MSD.AddModelError("", $"库存所在存储地点与当前登录存储地点不同");
                        return null;
                    }
                    if (inventory.WhLocation.Locked == true)
                    {
                        MSD.AddModelError("", $"库存所在库位已锁定");
                        return null;
                    }
                    if (inventory.Qty != 1)
                    {
                        MSD.AddModelError("", $"库存数量不为1 不可用");
                        return null;
                    }
                    if (inventory.FrozenStatus == FrozenStatusEnum.Freezed)
                    {
                        MSD.AddModelError("", $"库存已被冻结");
                        return null;
                    }
                    result = new KnifeItemMasterReturn
                    {
                        IsNew = true,
                        ItemID = inventory.ItemMaster.ID.ToString(),
                        ItemName = inventory.ItemMaster.Name,
                        ItemCode = inventory.ItemMaster.Code,
                        SPECS = inventory.ItemMaster.SPECS,
                        Qty = 1,
                        SerialNumber = inventory.SerialNumber,
                        bar = $"{(int)inventory.ItemSourceType}@{inventory.ItemMaster.Code}@{(int)inventory.Qty}@{inventory.SerialNumber}",
                        CurrentWhLocationId = inventory.WhLocationId.ToString(),
                        CurrentWhLocationCode = inventory.WhLocation.Code,
                        CurrentWhLocationName = inventory.WhLocation.Name,
                    };
                    return result;

                }
                //不是台账刀也不是库存刀 无效条码
                MSD.AddModelError("", "未找到有效的刀具/库存" );
                return null;
                #region 
                #endregion
                

            }
            catch (Exception e)
            {
                MSD.AddModelError("", "异常:"+e.Message);
                return null;
            }

        }

        //查询库存/刀具
        public List<GetKnifeAndInventoryReturn> GetKnifeAndInventory(GetKnifeAndInventoryInputInfo info)
        {
            List<GetKnifeAndInventoryReturn> rr = new List<GetKnifeAndInventoryReturn>();
            try
            {
                var knifes =  DC.Set<Knife>()
                    .Include(x=>x.ItemMaster).ThenInclude(x=>x.Organization)
                    .Include(x=>x.WhLocation)
                    .Where(x => x.Status == KnifeStatusEnum.InStock)
                    .WhereIf(!string.IsNullOrEmpty(info.ItemCode), x => x.ItemMaster.Code == info.ItemCode)
                    .WhereIf(!string.IsNullOrEmpty(info.WhLocationCode), x => x.WhLocation.Code == info.WhLocationCode)
                    .WhereIf(!string.IsNullOrEmpty(info.Seiban), x => false)
                    .WhereIf(!string.IsNullOrEmpty(info.Bar), x => x.BarCode == info.Bar)
                    .ToList();
                foreach(var k in knifes)
                {
                    rr.Add( new GetKnifeAndInventoryReturn()
                    {
                        IsKnife =true,
                        ItemID = k.ItemMaster.ID.ToString(),
                        ItemCode = k.ItemMaster.Code,
                        ItemName = k.ItemMaster.Name,
                        ItemSpecs = k.ItemMaster.SPECS,
                        ItemOrgID = k.ItemMaster.Organization.ID.ToString(),
                        ItemOrgCode = k.ItemMaster.Organization.Code,
                        ItemOrgName = k.ItemMaster.Organization.Name,
                        Qty = "1",
                        WhLocationID = k.WhLocation.ID.ToString(),
                        WhLocationCode = k.WhLocation.Code ,
                        WhLocationName = k.WhLocation.Name,
                        Seiban = "",
                        Bar =k.BarCode,
                        BatchNumber="",
                    });
                }
                var inventorys = DC.Set<BaseInventory>()
                    .Include(x => x.ItemMaster).ThenInclude(x => x.Organization)
                    .Include(x => x.WhLocation)
                    .Where(x => x.Qty!=0&&x.IsAbandoned == false)//不作废且数量不为0
                    .WhereIf(!string.IsNullOrEmpty(info.ItemCode), x => x.ItemMaster.Code == info.ItemCode)
                    .WhereIf(!string.IsNullOrEmpty(info.WhLocationCode), x => x.WhLocation.Code == info.WhLocationCode)
                    .WhereIf(!string.IsNullOrEmpty(info.Seiban), x => x.Seiban == info.Seiban)
                    .WhereIf(!string.IsNullOrEmpty(info.Bar), x => ((int)x.ItemSourceType).ToString()+"@"+x.ItemMaster.Code+ "@" + x.Qty.ToString()+ "@" +x.SerialNumber == info.Bar)
                    .ToList();
                foreach (var i in inventorys)
                {
                    rr.Add(new GetKnifeAndInventoryReturn()
                    {
                        IsKnife = false,
                        ItemID = i.ItemMaster.ID.ToString(),
                        ItemCode = i.ItemMaster.Code,
                        ItemName = i.ItemMaster.Name,
                        ItemSpecs = i.ItemMaster.SPECS,
                        ItemOrgID = i.ItemMaster.Organization.ID.ToString(),
                        ItemOrgCode = i.ItemMaster.Organization.Code,
                        ItemOrgName = i.ItemMaster.Organization.Name,
                        Qty = i.Qty.ToString(),
                        WhLocationID = i.WhLocation.ID.ToString(),
                        WhLocationCode = i.WhLocation.Code,
                        WhLocationName = i.WhLocation.Name,
                        Seiban = i.Seiban,
                        Bar = $"{(int)i.ItemSourceType}@{i.ItemMaster.Code}@{i.Qty}@{i.SerialNumber}",
                        BatchNumber = i.BatchNumber,
                    });
                }
                return rr;
            }
            catch (Exception e)
            {
                MSD.AddModelError("", "异常:" + e.Message);
                return null;
            }
        }
    }
}

