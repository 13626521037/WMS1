using Microsoft.EntityFrameworkCore;
using NetBox.Extensions;
using NPOI.SS.Formula.Functions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using WalkingTec.Mvvm.Core;
using WMS.Model;
using WMS.Model._Admin;
using WMS.Model.BaseData;
using WMS.Model.InventoryManagement;
using WMS.ViewModel.BaseData.BaseInventoryLogVMs;

namespace WMS.ViewModel
{
    public static class BaseCRUDVMExtensions
    {
        /// <summary>
        /// 用来存放额外的属性值（需手动释放，否则忘记的话，此对象会越来越大，不用此方法）
        /// </summary>
        //private static Dictionary<(Type, object), object> ExtensionPropertyValues = new Dictionary<(Type, object), object>();

        /// <summary>
        /// 根据来源系统ID获取ID
        /// </summary>
        /// <param name="vm"></param>
        /// <returns></returns>
        public static Guid? GetIdBySourceSystemId<T>(this BaseCRUDVM<T> vm, string sourceSystemId) where T : BaseExternal, new()
        {
            T entity = vm.DC.Set<T>().AsNoTracking().Where(x => x.SourceSystemId == sourceSystemId && x.IsValid).FirstOrDefault();
            return entity?.ID;
        }

        /// <summary>
        /// 根据来源系统ID获取ID（从缓存中取，适合批量操作时调用。为了避免与数据库做过多的交互影响效率）
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="vm"></param>
        /// <param name="sourceSystemId"></param>
        /// <returns></returns>
        public static Guid? GetIdBySourceSystemIdFromCache<T>(this BaseCRUDVM<T> vm, string sourceSystemId) where T : BaseExternal, new()
        {
            if (vm.Entity.AllDatas == null)
            {
                vm.Entity.AllDatas = vm.DC.Set<T>().AsNoTracking().Where(x => x.IsValid).ToList();
            }
            if (vm.Entity.AllDatas != null)
            {
                try
                {
                    List<T> datas = (List<T>)vm.Entity.AllDatas;
                    return datas.Find(x => x.SourceSystemId == sourceSystemId)?.ID;
                }
                catch (Exception ex)
                {
                    return null;
                }
            }
            return null;
        }

        /// <summary>
        /// 根据来源系统ID获取实体
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="vm"></param>
        /// <param name="sourceSystemId">来源系统ID</param>
        /// <returns></returns>
        public static T GetEntityBySourceSystemId<T>(this BaseCRUDVM<T> vm, string sourceSystemId) where T : BaseExternal, new()
        {
            T entity = vm.DC.Set<T>().AsNoTracking().Where(x => x.SourceSystemId == sourceSystemId && x.IsValid).FirstOrDefault();

            return entity;
        }

        /// <summary>
        /// 根据Code获取ID
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="vm"></param>
        /// <param name="code"></param>
        /// <returns></returns>
        public static Guid? GetIdByCode<T>(this BaseCRUDVM<T> vm, string code) where T : BaseExternal, new()
        {
            T entity = vm.DC.Set<T>().AsNoTracking().Where(x => x.Code.ToString() == code && x.IsValid).FirstOrDefault();
            return entity?.ID;
        }

        /// <summary>
        /// 根据Code获取ID（从缓存中取，适合批量操作时调用。为了避免与数据库做过多的交互影响效率）
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="vm"></param>
        /// <param name="code"></param>
        /// <returns></returns>
        public static Guid? GetIdByCodeFromCache<T>(this BaseCRUDVM<T> vm, string code) where T : BaseExternal, new()
        {
            if (vm.Entity.AllDatas == null)
            {
                vm.Entity.AllDatas = vm.DC.Set<T>().AsNoTracking().Where(x => x.IsValid).ToList();
            }
            if (vm.Entity.AllDatas != null)
            {
                try
                {
                    List<T> datas = (List<T>)vm.Entity.AllDatas;
                    return datas.Find(x => x.Code.ToString() == code)?.ID;
                }
                catch (Exception ex)
                {
                    return null;
                }
            }
            return null;
        }

        /// <summary>
        /// 创建一条库存流水记录
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="vm"></param>
        public static bool CreateInvLog<T>(this BaseCRUDVM<T> vm, OperationTypeEnum operationType, string DocNo, Guid? sourceInventoryId, Guid? targetInventoryId, decimal? sourceDiffQty, decimal? targetDiffQty, string memo ="") where T : TopBasePoco, new()
        {
            if (!vm.MSD.IsValid)
            {
                return false;
            }
            if (string.IsNullOrEmpty(DocNo))
            {
                vm.MSD.AddModelError("", "库存流水记录创建失败，单据号不能为空");
                return false;
            }
            if(sourceInventoryId == null && targetInventoryId == null)
            {
                vm.MSD.AddModelError("", "库存流水记录创建失败，来源库存信息和目标库存信息不能同时为空");
                return false;
            }
            BaseInventoryLog log = new BaseInventoryLog();
            log.OperationType = operationType;
            log.DocNo = DocNo;
            log.SourceInventoryId = sourceInventoryId;
            log.TargetInventoryId = targetInventoryId;
            log.SourceDiffQty = sourceDiffQty;
            log.TargetDiffQty = targetDiffQty;
            log.Memo = memo;
            BaseInventoryLogVM logVM = vm.Wtm.CreateVM<BaseInventoryLogVM>();
            logVM.Entity = log;
            logVM.DoAdd();
            if (vm.MSD.IsValid)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        /// <summary>
        /// 判断库存是否在托盘中
        /// </summary>
        /// <param name="vm"></param>
        /// <param name="inventoryId"></param>
        /// <returns></returns>
        public static bool IsInvInPallet<T>(this BaseCRUDVM<T> vm, Guid? inventoryId) where T : TopBasePoco, new()
        {
            if (inventoryId == null)
            {
                return false;
            }
            InventoryPalletVirtualLine palletLine = vm.DC.Set<InventoryPalletVirtualLine>().AsNoTracking().Where(x => x.BaseInventoryId == inventoryId).FirstOrDefault();
            if (palletLine == null)
            {
                return false;
            }
            return true;
        }
    }
}
