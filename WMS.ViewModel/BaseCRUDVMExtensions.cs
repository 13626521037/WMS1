using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using WalkingTec.Mvvm.Core;
using WMS.Model._Admin;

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
    }
}
