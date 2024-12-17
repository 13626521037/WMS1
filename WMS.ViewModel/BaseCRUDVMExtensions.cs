using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using WalkingTec.Mvvm.Core;
using WMS.Model._Admin;

namespace WMS.ViewModel
{
    public static class BaseCRUDVMExtensions
    {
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
    }
}
