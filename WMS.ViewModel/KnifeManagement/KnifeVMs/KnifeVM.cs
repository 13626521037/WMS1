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
        public override  void DoAdd()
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
                    MSD.AddModelError("","登录信息已过期，请重新登录");
                    return null;
                }
                Guid whid;//当前pda持有者(仓管员)的存储地点
                Guid.TryParse(Wtm.LoginUserInfo.Attributes["WarehouseId"].ToString(), out whid);
                //找到库存信息
                var inventory = DC.Set<BaseInventory>().AsNoTracking()
                        .Include(x=>x.ItemMaster)
                            .ThenInclude(x=>x.ItemCategory)
                        .Include(x => x.WhLocation)
                            .ThenInclude(x => x.WhArea)
                               .ThenInclude(x => x.WareHouse)
                        .Where(x => x.SerialNumber.Equals(bar) )//条码表中存在 
                        .FirstOrDefault();
                if(inventory == null)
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
                if (inventory.Qty<= 0)
                {
                    MSD.AddModelError("", "此条码数量不足 不可用");
                    return null;
                }
                if (inventory.WhLocation.WhArea.WareHouseId != whid)
                {
                    MSD.AddModelError("", "此条码与仓管员不在同一存储地点 不可用");
                    return null;
                }
                entity = new KnifeItemMasterReturn { 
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
                MSD.AddModelError("", "错误信息:"+ex.Message);
                return null;
            }
        }
        //老刀 根据刀号 获取刀具信息
        public KnifeItemMasterReturn GetOldKnifeInfo(string KnifeNo , int type)//0领用 1归还 2报废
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
                        .Include(x=>x.WhLocation)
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
               
                if(type == 1 )//归还时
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
    
    }
}
