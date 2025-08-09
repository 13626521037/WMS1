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
using WMS.ViewModel.KnifeManagement.KnifeCombineVMs;
using System.Numerics;
using WMS.Model.BaseData;
using WMS.ViewModel.KnifeManagement.KnifeVMs;
using WMS.ViewModel.BaseData.BaseSequenceDefineVMs;
using Microsoft.EntityFrameworkCore.Storage;
using WMS.Util;
using Elsa;
using NPOI.OpenXmlFormats.Spreadsheet;
using WMS.Util.U9Para.Knife;
using WMS.Model.PurchaseManagement;
using WMS.ViewModel.KnifeManagement.KnifeCheckOutLineVMs;
namespace WMS.ViewModel.KnifeManagement.KnifeCheckOutVMs
{
    public partial class KnifeCheckOutVM : BaseCRUDVM<KnifeCheckOut>
    {
        
        public List<string> KnifeManagementKnifeCheckOutFTempSelected { get; set; }
        public KnifeCheckOutLineKnifeCheckOutDetailListVM KnifeCheckOutLineKnifeCheckOutList { get; set; }
        public KnifeCheckOutLineKnifeCheckOutDetailListVM1 KnifeCheckOutLineKnifeCheckOutList1 { get; set; }
        public KnifeCheckOutLineKnifeCheckOutDetailListVM2 KnifeCheckOutLineKnifeCheckOutList2 { get; set; }
        public KnifeCheckOutVM()
        {
            SetInclude(x => x.CheckOutBy);
            SetInclude(x => x.HandledBy);
            KnifeCheckOutLineKnifeCheckOutList = new KnifeCheckOutLineKnifeCheckOutDetailListVM();
            KnifeCheckOutLineKnifeCheckOutList.DetailGridPrix = "Entity.KnifeCheckOutLine_KnifeCheckOut";
            KnifeCheckOutLineKnifeCheckOutList1 = new KnifeCheckOutLineKnifeCheckOutDetailListVM1();
            KnifeCheckOutLineKnifeCheckOutList1.DetailGridPrix = "Entity.KnifeCheckOutLine_KnifeCheckOut";
            KnifeCheckOutLineKnifeCheckOutList2 = new KnifeCheckOutLineKnifeCheckOutDetailListVM2();
            KnifeCheckOutLineKnifeCheckOutList2.DetailGridPrix = "Entity.KnifeCheckOutLine_KnifeCheckOut";
        }

        protected override void InitVM()
        {
            KnifeCheckOutLineKnifeCheckOutList.CopyContext(this);
            KnifeCheckOutLineKnifeCheckOutList1.CopyContext(this);
            KnifeCheckOutLineKnifeCheckOutList2.CopyContext(this);
        }

        public override DuplicatedInfo<KnifeCheckOut> SetDuplicatedCheck()
        {
            var rv = CreateFieldsInfo(SimpleField(x => x.DocNo));
            return rv;

        }
        public override void Validate()
        {
            if (Entity.KnifeCheckOutLine_KnifeCheckOut.GroupBy(x => new { x.KnifeCheckOutId, x.KnifeId }).Any(x => x.Count() > 1))
            {
                MSD.AddModelError("", "刀具重复");
                return;
            }

            base.Validate();
        }

        public override void DoAdd()
        {
            if (Entity.KnifeCheckOutLine_KnifeCheckOut.Count == 0)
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
        //领用单审核操作  需要嵌套事务吗? 会被循环调用吗?  不需要 方法从控制器出发 事务都在控制器里 异常需要回滚呢?执行完vm操作都有校验 有异常已实现回滚 vm里不需要考虑事务相关.成立 不考虑事务
        public void DoApproved(IDbContextTransaction tran, ReturnResult<List<BlueToothPrintDataLineReturn>> rr)
        {
            try
            {
                // 重新加载 Entity 并包含导航属性   //一次操作实现新建并审核 所以以一次性的操作 重载会取数据里的数据导致变成0条  不能重载
                Entity =  DC.Set<KnifeCheckOut>()
                    .Include(x => x.KnifeCheckOutLine_KnifeCheckOut)
                    .ThenInclude(line => line.Knife) // 关键点：加载刀具
                    .FirstOrDefault(x => x.ID == Entity.ID);
                
                
                //校验: 领用单自身的数据:单据类型  单号 领用人 状态 审核时间 单据状态需要未审核  
                if (Entity.DocType == null || string.IsNullOrEmpty(Entity.DocNo) || Entity.CheckOutBy is null || Entity.Status != KnifeOrderStatusEnum.Open || string.IsNullOrEmpty(Entity.DocNo))
                {
                    MSD.AddModelError("", "领用单数据有误 请检查");
                    return;
                }
                //校验:刀具状态需要在库且剩余天数不为0
                foreach (KnifeCheckOutLine line in Entity.KnifeCheckOutLine_KnifeCheckOut)
                {
                    if (line.Knife.Status != KnifeStatusEnum.InStock)
                    {
                        MSD.AddModelError("", $"刀具{line.Knife.SerialNumber}不在库 无法领用");
                        return;
                    }
                    if (line.Knife.RemainingUsedDays <= 0)
                    {
                        MSD.AddModelError("", $"刀具{line.Knife.SerialNumber}寿命已归零 无法领用");
                        return;
                    }
                }

                //修改
                var currentTime = DateTime.Now;
                var handledBy = DC.Set<FrameworkUser>().FirstOrDefault(x => x.ITCode == LoginUserInfo.ITCode);
                switch ((KnifeCheckOutTypeEnum)Entity.DocType)
                {
                    case KnifeCheckOutTypeEnum.NormalCheckOut:

                        //领用单变化 状态 审核时间 经办人  修改时间 修改人 
                        Entity.Status = KnifeOrderStatusEnum.Approved;
                        Entity.HandledBy = handledBy;
                        Entity.ApprovedTime = currentTime;

                        //刀具变化  状态 当前领用人 经办人 最近操作日期
                        foreach (KnifeCheckOutLine line in Entity.KnifeCheckOutLine_KnifeCheckOut)
                        {
                            line.Knife.Status = KnifeStatusEnum.CheckOut;
                            line.Knife.CurrentCheckOutBy = Entity.CheckOutBy;
                            line.Knife.HandledBy = handledBy;
                            line.Knife.LastOperationDate = currentTime;
                        }
                        //操作记录新增 操作记录-领用
                        foreach (KnifeCheckOutLine line in Entity.KnifeCheckOutLine_KnifeCheckOut)
                        {
                            DC.Set<KnifeOperation>().Add(new KnifeOperation
                            {
                                Knife = line.Knife,
                                KnifeId = line.Knife.ID,
                                DocNo = line.KnifeCheckOut.DocNo,
                                OperationType = KnifeOperationTypeEnum.CheckOut,
                                OperationTime = currentTime,
                                OperationBy = Entity.CheckOutBy,
                                OperationById = Entity.CheckOutBy.ID,
                                HandledBy = Entity.HandledBy,
                                HandledById = handledBy.ID.ToString(),
                                UsedDays = 0,
                                TotalUsedDays = line.Knife.TotalUsedDays,
                                RemainingDays = line.Knife.RemainingUsedDays,
                                CurrentLife = line.Knife.CurrentLife,
                                WhLocationId = line.Knife.WhLocationId,
                                WhLocation = line.Knife.WhLocation,
                                GrindNum = line.Knife.GrindCount,
                                CreateBy = LoginUserInfo.Name,
                                CreateTime = currentTime
                            });
                        }
                        break;
                    case KnifeCheckOutTypeEnum.CombinedCheckOut:
                        //组合领用 创建并审核一张组合单
                        var knifeCombineVM = Wtm.CreateVM<KnifeCombineVM>();
                        var baseSequenceDefineVM = Wtm.CreateVM<BaseSequenceDefineVM>();
                        var combineKnifeNo = baseSequenceDefineVM.SetProperty("ItemCategory", "ZHDH").GetSequence("KnifeNoRule", tran);//组合刀号就前缀不同 组合刀号的首拼音
                        knifeCombineVM.Entity = new KnifeCombine
                        {
                            DocNo = baseSequenceDefineVM.GetSequence("KnifeCombineDocNoRule",tran),//组合单号
                            HandledBy = Entity.HandledBy,
                            HandledById = Entity.HandledById,
                            Status = KnifeOrderStatusEnum.Open,//
                            CombineKnifeNo = combineKnifeNo,
                            CheckOutBy =Entity.CheckOutBy,
                            CheckOutById =Entity.CheckOutById,
                            KnifeCombineLine_KnifeCombine = new List<KnifeCombineLine>(),
                        };
                        //头和明细
                        foreach (KnifeCheckOutLine checkOutLine in Entity.KnifeCheckOutLine_KnifeCheckOut)
                        {
                            knifeCombineVM.Entity.KnifeCombineLine_KnifeCombine.Add(new KnifeCombineLine
                            {
                                KnifeId = checkOutLine.KnifeId,
                                FromWhLocationId = checkOutLine.FromWhLocationId,
                            });
                        }
                        knifeCombineVM.DoAdd();
                        knifeCombineVM.DoApproved();

                        //领用单变化 状态 审核时间 经办人  修改时间 修改人 
                        Entity.Status = KnifeOrderStatusEnum.Approved;
                        Entity.HandledBy =Entity.HandledBy;
                        Entity.ApprovedTime = currentTime;
                        Entity.UpdateBy = LoginUserInfo.Name;
                        Entity.UpdateTime = currentTime;
                        //刀具变化  状态 当前领用人 经办人 最近操作日期
                        foreach (KnifeCheckOutLine line in Entity.KnifeCheckOutLine_KnifeCheckOut)
                        {
                            line.Knife.Status = KnifeStatusEnum.CheckOut;
                            line.Knife.CurrentCheckOutBy = Entity.CheckOutBy;
                            line.Knife.HandledBy = Entity.HandledBy;
                            line.Knife.LastOperationDate = currentTime;
                            DC.Set<KnifeOperation>().Add(new KnifeOperation
                            {
                                Knife = line.Knife,
                                KnifeId = line.Knife.ID,
                                DocNo = line.KnifeCheckOut.DocNo,
                                OperationType = KnifeOperationTypeEnum.CheckOut,
                                OperationTime = currentTime,
                                OperationBy = Entity.CheckOutBy,
                                OperationById = Entity.CheckOutBy.ID,
                                HandledBy = Entity.HandledBy,
                                HandledById = handledBy.ID.ToString(),
                                UsedDays = 0,
                                TotalUsedDays = line.Knife.TotalUsedDays,
                                RemainingDays = line.Knife.RemainingUsedDays,
                                CurrentLife = line.Knife.CurrentLife,
                                WhLocationId = line.Knife.WhLocationId,
                                WhLocation = line.Knife.WhLocation,
                                GrindNum = line.Knife.GrindCount,
                                CreateBy = LoginUserInfo.Name,
                                CreateTime = currentTime
                            });
                        }
                        rr.Entity.Add(new BlueToothPrintDataLineReturn
                        {
                            IsKnife = false,
                            bar = combineKnifeNo,
                            Qty = Entity.KnifeCheckOutLine_KnifeCheckOut.Count.ToString(),
                            CurrentDate = currentTime.ToString("yyyy-MM-dd"),
                        });
                        break;
                    case KnifeCheckOutTypeEnum.CombinePartCheckOut:
                        //配件替换功能  不存在使用场景 替换是整单归还然后整单领用 不会部分领用 部分是业务角度 代码实现就是全部 不开发.
                        //配件都要在审核状态的组合单的组合单行中存在
                        MSD.AddModelError("", $"领用组合属于配件替换 开发中 请等待");
                        return;
                    default:
                        MSD.AddModelError("", $"预期外的领用单类型 请检查");
                        return;

                }
                if (!MSD.IsValid)
                {
                    MSD.AddModelError("", "msd校验不通过 本次审核领用单失败");
                    return;
                }

            }
            catch (Exception ex)
            {
                MSD.AddModelError("", $"审核领用单失败 异常信息: {ex.Message}");
                return;
            }

        }

        //根据接口信息初始化领用单vm 要对新刀做领用入台账的操作
        public void DoInitByInfo(KnifeCheckOutInputInfo info, IDbContextTransaction tran, ReturnResult<List<BlueToothPrintDataLineReturn>> rr)//
        {
            try
            {
                if (!Wtm.LoginUserInfo.Attributes.HasKey("WarehouseId") || Wtm.LoginUserInfo.Attributes["WarehouseId"] == null)
                {
                    MSD.AddModelError("", "登录信息已过期，请重新登录");
                    return ;
                }
                Guid whid;//当前pda持有者(仓管员)的存储地点
                Guid.TryParse(Wtm.LoginUserInfo.Attributes["WarehouseId"].ToString(), out whid);

                var currentTime = DateTime.Now;//当前时间
                var checkOutBy = DC.Set<BaseOperator>()
                    .Include(x=>x.Department)
                        .ThenInclude(x=>x.Organization)
                    .FirstOrDefault(x=>x.ID.ToString() == info.CheckOutByID);//领用人
                var handledBy = DC.Set<FrameworkUser>().FirstOrDefault(x => x.Name == LoginUserInfo.Name);//经办人
                var handledBy_operator = DC.Set<BaseOperator>()
                    .Include(x => x.Department)
                        .ThenInclude(x => x.Organization)
                    .FirstOrDefault(x => x.Code.ToString() == LoginUserInfo.ITCode && x.Department.Organization.Code == "0405");//领用人_业务员类型
                if (handledBy_operator is null )
                {
                    MSD.AddModelError("", "请先配置U9仓管员的业务员身份并同步到wms");
                    return;
                }
                //领用单单号
                var DocNoVm = Wtm.CreateVM<BaseSequenceDefineVM>();//单号vm

                var KnifeCheckOutDocNo = DocNoVm.GetSequence("KnifeCheckOutRule", tran);//生成领用单单号
                //初步校验info 非空
                if (!Enum.IsDefined(typeof(KnifeCheckOutTypeEnum), info.CheckOutType))
                {
                    MSD.AddModelError("", "领用类型有误 请检查输入");
                    return;
                }
                if (checkOutBy is null)
                {
                    MSD.AddModelError("", "领用人不存在 请检查输入");
                    return;
                }
                if (info.Knifes.Count ==0)
                {
                    MSD.AddModelError("", "刀具列表为空 请扫描刀具");
                    return;
                }
                if (info.Knifes.Any(x => !x.IsNew && string.IsNullOrEmpty(x.KnifeId)))//老刀没有刀id
                {
                    MSD.AddModelError("", "刀具领用输入参数不足");
                    return;
                }
                if (info.Knifes.Any(x => x.IsNew && string.IsNullOrEmpty(x.bar)))//新刀没有bar
                {
                    MSD.AddModelError("", "刀具领用输入参数不足");
                    return;
                }
                //领用单vm的基本信息进行赋值
                Entity.DocType = info.CheckOutType;
                Entity.CheckOutBy = checkOutBy;
                Entity.CheckOutById = checkOutBy.ID;
                Entity.DocNo = KnifeCheckOutDocNo;
                Entity.HandledBy = handledBy;
                Entity.HandledById = handledBy.ID.ToString();
                Entity.Status = KnifeOrderStatusEnum.Open;
                Entity.WareHouseId = whid;
                Entity.KnifeCheckOutLine_KnifeCheckOut = new List<KnifeCheckOutLine>();
                //老刀初步校验 刀存在  都属于当前存储地点
                var oldKnifesID = info.Knifes.Where(x => !x.IsNew).Select(x => x.KnifeId).ToList();
                var oldKnifes = DC.Set<Knife>().Include(x=>x.WhLocation).ThenInclude(x=>x.WhArea).ThenInclude(x=>x.WareHouse)
                    .Where(x => oldKnifesID.Contains(x.ID.ToString())).ToList();
                if ((oldKnifes is null && oldKnifesID is not null)|| oldKnifes.Count != oldKnifesID.Count)
                {
                    MSD.AddModelError("", $"错误的刀具id 请检查输入");
                    return;
                }
                foreach(var k in oldKnifes)
                {
                    if (k.WhLocation.WhArea.WareHouseId != whid)
                    {
                        MSD.AddModelError("", $"{k.SerialNumber}不属于当前存储地点 不可领用");
                        return;
                    }
                    if (k.WhLocation.Locked== true)
                    {
                        MSD.AddModelError("", $"刀具{k.SerialNumber}所在库位{k.WhLocation.Code}已锁定 不可进行领用操作");
                        return;
                    } 
                }
                //给领用单写入 老刀
                foreach (var knife in oldKnifes)
                {
                    if(knife.Status != KnifeStatusEnum.InStock)
                    {
                        MSD.AddModelError("",$"{knife.SerialNumber}不在库 不可领用");
                        return;
                    }
                    Entity.KnifeCheckOutLine_KnifeCheckOut.Add(new KnifeCheckOutLine { 
                        KnifeId = knife.ID,
                        KnifeCheckOutId = Entity.ID ,
                        FromWhLocationId = knife.WhLocationId,
                    });
                }

                // 获取刀具库存信息  
                var newKnifes_Serial = info.Knifes.Where(x => x.IsNew).Select(x=>x.SerialNumber).ToList();
               
                var NewKnifes_Inventory = DC.Set<BaseInventory>()
                    .Include(x => x.ItemMaster)
                        .ThenInclude(x=>x.ItemCategory)
                    .Include(x=>x.WhLocation)
                        .ThenInclude(x=>x.WhArea)
                            .ThenInclude(x=>x.WareHouse)
                    .Where(x => newKnifes_Serial.Contains(x.SerialNumber)&& x.IsAbandoned!=true&&x.Qty!=0)//单次复杂查询 优于 多次简单查询
                    .ToList();
                
                if(NewKnifes_Inventory != null&& NewKnifes_Inventory.Count > 0)//如果有新刀
                {
                    //新刀列表
                    var newKnifeVMs = new List<(KnifeVM knifeVM,string U9RcvLineId)>();
                    var newKnifes = new List<Knife>();
                    //获取新刀对应料号的寿命
                    //U9访问寿命接口 取初始寿命 以及判断是否进台账决定是否生成刀号 记录等操作  一次访问所有料号 然后程序里进行查询
                    var itemCodes = NewKnifes_Inventory.Select(x => x.ItemMaster.Code).Distinct().ToList(); 
                    var itemLives = GetKnifesLivesSV.GetKnifesLives(itemCodes);
                    if (itemLives.Success ==false)
                    {
                        MSD.AddModelError("", ""+itemLives.Message);
                        return;
                    }
                    if(itemLives is null)
                    {
                        MSD.AddModelError("", "获取U9刀具寿命失败");
                        return;
                    }
                    foreach (var line in itemLives.Data)
                    {
                        if (line.LedgerIncluded == false)
                        {
                            MSD.AddModelError("", $"料号{line.ItemMaster}不进入台账 不可领用");
                            return;
                        }
                    }
                   
                    //新刀/条码做校验
                    foreach (var inventory in NewKnifes_Inventory)
                    {
                        if (inventory == null)
                        {
                            MSD.AddModelError("", $"库存信息中未找到此条码{inventory.SerialNumber} 请检查");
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
                        if (inventory.Qty != 1)
                        {
                            MSD.AddModelError("", $"{inventory.SerialNumber}此条码数量不为1 不可用");
                            return;
                        }
                        if (inventory.WhLocation.WhArea.WareHouseId != whid)
                        {
                            MSD.AddModelError("", "此条码与仓管员不在同一存储地点 不可用");
                            return;
                        }
                        if (inventory.WhLocation.Locked == true)
                        {
                            MSD.AddModelError("", $"{inventory.SerialNumber}所在库位{inventory.WhLocation.Code}已锁定 不可进行领用操作");
                            return;
                        }
                    }

                    //遍历序列号 新刀进行准备数据 
                    for (int i = 0; i < NewKnifes_Inventory.Count; i++)
                    {
                        var line = NewKnifes_Inventory[i];
                        var KnifeItemLife = itemLives.Data.First(x => x.ItemMaster == line.ItemMaster.Code);
                        if(KnifeItemLife.CurrentLife == 0)
                        {
                            MSD.AddModelError("", $"{line.ItemMaster.Code}初始寿命为零 领用失败");
                            return;
                        }
                        //获取关联的采购收货行id 需要条码是由采购收货行或者库存拆分操作生成 其他的比如说调入 杂收 盘盈等重新打的条码 连不上的就是null 没有重新打的不影响
                        string U9RcvLineId = GetRcvLineIdBySerialNumber(line.SerialNumber);
                        if (!MSD.IsValid)//|| string.IsNullOrEmpty(U9RcvLineId) 盘点或者其他方式的进入方式也允许
                        {
                            MSD.AddModelError("", "新刀获取原采购行失败:" + MSD.GetFirstError());
                            return;
                        }
                        
                        //新建刀具
                        var cateNumber = line.ItemMaster.ItemCategory.Code.Substring(0, 5);//料品主分类取五位
                        for (int j = 1; j <= line.Qty; j++)//一个序列号的都领走
                        {
                            //var KnifeNo = DocNoVm.SetProperty("ItemCategory", cateNumber).GetSequence("KnifeNoRule", tran); //新刀号 不需要了
                            var KnifeVM = Wtm.CreateVM<KnifeVM>();
                            
                            KnifeVM.Entity = new Knife()
                            {
                                CreatedDate = currentTime,
                                SerialNumber = line.SerialNumber,
                                BarCode = $"{(int)line.ItemSourceType}@{line.ItemMaster.Code}@{(int)line.Qty}@{line.SerialNumber}",
                                Status = KnifeStatusEnum.InStock,
                                HandledBy = Entity.HandledBy,
                                HandledById = Entity.HandledById,
                                LastOperationDate = currentTime,
                                WhLocation = line.WhLocation,
                                WhLocationId = line.WhLocation.ID,
                                GrindCount = 0,
                                InitialLife = KnifeItemLife.CurrentLife,//初始寿命 得换 得动态更新
                                CurrentLife = KnifeItemLife.CurrentLife,
                                TotalUsedDays = 0,
                                RemainingUsedDays = KnifeItemLife.CurrentLife,
                                //MiscShipLineID = u9Return.Entity.Lines[i].ID,

                                ItemMaster = line.ItemMaster,
                                ItemMasterId = line.ItemMaster.ID

                            };
                            newKnifes.Add(KnifeVM.Entity);
                            newKnifeVMs.Add((KnifeVM, U9RcvLineId));


                            //新刀加入打印的数据里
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


                            //KnifeVM.DoAdd(U9RcvLineId, u9Return.Entity.DocNo);//新增刀具  同步建档 -操作记录  把刀具的与U9关联的id 采购收货行一起传入 在新增刀具操作时(建档)写入
                            //Entity.KnifeCheckOutLine_KnifeCheckOut.Add(new KnifeCheckOutLine { KnifeId = KnifeVM.Entity.ID, KnifeCheckOutId = Entity.ID });

                        }
                        //新增库存流水
                        //this.CreateInvLog(OperationTypeEnum.InventoryOtherShipCreate, u9Return.Entity.DocNo, line.ID, null, -line.Qty, null);//流水记录  类型其他出库  出完
                        //库存数量 一次领完  
                        //line.Qty = 0;


                        //
                    }

                    // U9生成杂发单  
                    string u9Url = Wtm.ConfigInfo.AppSettings["U9Url"];
                    string entCode = Wtm.ConfigInfo.AppSettings["EntCode"];
                    U9ApiHelper apiHelper = new U9ApiHelper(u9Url, entCode, "0405", LoginUserInfo.Name);//新刀领用固定组织
                    U9Return<MiscShipmentData> u9Return = (U9Return<MiscShipmentData>)apiHelper.CreateAndApprovedMiscShipment(handledBy_operator, newKnifes, checkOutBy);
                    if (!u9Return.Success)
                    {
                        MSD.AddModelError("", "U9创建并审核杂发单失败:" + u9Return.Msg);
                        return;
                    }
                    //将刀具实际新增 对应的刀具操作记录
                    foreach (var line in newKnifeVMs)
                    {
                        var tempKnifeNo = line.knifeVM.Entity.SerialNumber;
                        line.knifeVM.Entity.MiscShipLineID = u9Return.Entity.Lines.Where(x => x.KnifeNo == line.knifeVM.Entity.SerialNumber).First().ID;
                        line.knifeVM.DoAdd(line.U9RcvLineId, u9Return.Entity.DocNo);//新增刀具  同步建档 -操作记录  把刀具的与U9关联的id 采购收货行一起传入 在新增刀具操作时(建档)写入
                        Entity.KnifeCheckOutLine_KnifeCheckOut.Add(new KnifeCheckOutLine { 
                            KnifeId = line.knifeVM.Entity.ID,
                            KnifeCheckOutId = Entity.ID ,
                            FromWhLocationId =line.knifeVM.Entity.WhLocationId,
                        });
                    }
                    //还有库存日志以及流水
                    for (int i = 0; i < NewKnifes_Inventory.Count; i++)
                    {
                        var line = NewKnifes_Inventory[i];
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
                MSD.AddModelError("", "异常:"+e.Message);
                return;
            }
            



        }

        public  string GetRcvLineIdBySerialNumber(string serialNumber)
        {
            //通过库存信息获取原来的采购收货行id
            try
            {
                string U9RcvLineId = null;
                var serialNumber_temp = serialNumber;
                var log_temp = DC.Set<BaseInventoryLog>()
                    .Include(x => x.SourceInventory)
                    .Include(x => x.TargetInventory)
                    .Where(x => x.TargetInventory.SerialNumber == serialNumber_temp)
                    .OrderBy(x => x.CreateTime)   //升序 取最早的记录
                    .First();
                if (log_temp == null)
                {
                    MSD.AddModelError("", $"未找到{serialNumber}的库存日志信息");
                    return null;
                }
                while (log_temp.OperationType != OperationTypeEnum.PurchaseReceivementReceive)//类型不是采购收货收货
                {
                    if(log_temp.OperationType== OperationTypeEnum.InventorySplitCreate)//如果是拆行拆出来的  找到上一层继续循环
                    {
                        serialNumber_temp = log_temp.SourceInventory.SerialNumber;
                        log_temp = DC.Set<BaseInventoryLog>()
                            .Include(x => x.SourceInventory)
                            .Include(x => x.TargetInventory)
                            .Where(x => x.TargetInventory.SerialNumber == serialNumber_temp)
                            .OrderBy(x => x.CreateTime)   //升序 取最早的记录
                            .First();
                        continue;
                    }
                    /*//最早记录不是采购收货收进来的也不是拆行拆出来的
                    //MSD.AddModelError("", $"此条码不通过采购收货/拆分生成 不能定位到他的价格");
                    //return null;*/

                    //其他存储地点调入/重新打条码的杂收/重新打条码的盘盈  不能定位 没有采购收货行
                    log_temp = null;
                    break;

                }
                //出了循环 为空 说明是其他方式进来的
                if (log_temp == null)
                {
                    return "";
                }
                //出了循环 不为空 说明是采购收货收货类型的日志记录了
                var RcvLineId = DC.Set<BaseDocInventoryRelation>().Where(x => x.InventoryId == log_temp.TargetInventoryId && x.DocType == DocTypeEnum.PurchaseReceivement).FirstOrDefault().BusinessLineId;
                U9RcvLineId = DC.Set<PurchaseReceivementLine>().Where(X => X.ID == RcvLineId).FirstOrDefault().SourceSystemId;//采购收货行id对应每张条码
                return U9RcvLineId;
            }
            catch (Exception e)
            {
                MSD.AddModelError("", "异常:" + e.Message);
                return null;
            }

        }
    }
}
