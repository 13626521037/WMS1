using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using WalkingTec.Mvvm.Core;
using WalkingTec.Mvvm.Core.Extensions;
using WMS.Model;
using WMS.Model.BaseData;
using WMS.Model.SalesManagement;


namespace WMS.ViewModel.SalesManagement.SalesReturnReceivementVMs
{
    public partial class SalesReturnReceivementApiVM : BaseCRUDVM<SalesReturnReceivement>
    {
        #region 原生代码

        public SalesReturnReceivementApiVM()
        {
            SetInclude(x => x.Organization);
            SetInclude(x => x.Customer);
        }

        protected override void InitVM()
        {
        }

        public override void DoAdd()
        {
            base.DoAdd();
        }

        public override void DoEdit(bool updateAllFields = false)
        {
            base.DoEdit(updateAllFields);
        }

        public override void DoDelete()
        {
            base.DoDelete();
        }

        #endregion

        /// <summary>
        /// 创建单据（ERP调用）
        /// </summary>
        /// <param name="entity"></param>
        public void Create(SalesReturnReceivement entity)
        {
            MSD.Clear();    // 看下是否需要判断
            var existEntity = DC.Set<SalesReturnReceivement>().Where(x => x.DocNo == entity.DocNo).FirstOrDefault();
            if (existEntity != null)
            {
                MSD.AddModelError("", "单据编号已存在");
                return;
            }
            // 引用类型外部系统ID转换
            string r = this.SSIdAttrToId(entity, entity.Organization, "Organization");    // 组织
            if (!string.IsNullOrEmpty(r)) { MSD.AddModelError("", r); return; }
            r = this.SSIdAttrToId(entity, entity.Customer, "Customer");   // 供应商
            if (!string.IsNullOrEmpty(r)) { MSD.AddModelError("", r); return; }
            foreach (var line in entity.SalesReturnReceivementLine_ReturnReceivement)
            {
                r = this.SSIdAttrToId(line, line.ItemMaster, "ItemMaster");   // 转换物料
                if (!string.IsNullOrEmpty(r)) { MSD.AddModelError("", r); return; }
                r = this.SSIdAttrToId(line, line.WareHouse, "WareHouse");   // 转换存储地点
                if (!string.IsNullOrEmpty(r)) { MSD.AddModelError("", r); return; }
            }
            foreach (var line in entity.SalesReturnReceivementLine_ReturnReceivement)
            {
                line.Status = Model.SalesReturnReceivementLineStatusEnum.NotReceive;
                line.ToBeReceiveQty = line.Qty;
                line.ToBeInWhQty = 0;
                line.ReceiveQty = 0;
                line.InWhQty = 0;
            }
            // 将单据保存到本系统中
            Entity = entity;
            Entity.Status = Model.SalesReturnReceivementStatusEnum.NotReceive;
            DoAdd();
        }

        /// <summary>
        /// 判断单据是否存在
        /// </summary>
        /// <param name="sourceSystemId">来源系统单据ID</param>
        /// <returns></returns>
        public bool IsDocExist(string sourceSystemId)
        {
            var entity = DC.Set<SalesReturnReceivement>().Where(x => x.SourceSystemId == sourceSystemId).AsNoTracking().FirstOrDefault();
            if (entity == null)
            {
                return false;
            }
            else
            {
                if (entity.Status == SalesReturnReceivementStatusEnum.NotReceive)
                {
                    MSD.AddModelError("", $"G2WMS中已存在此单据，请先删除G2WMS中的单据，再进行操作");
                    return true;
                }
                else
                {
                    MSD.AddModelError("", $"G2WMS中已存在此单据，且已有收货记录，U9单据禁止手动操作");
                    return true;
                }
            }
        }
    }
}
