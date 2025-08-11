using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using WalkingTec.Mvvm.Core;
using WalkingTec.Mvvm.Core.Extensions;
using Microsoft.EntityFrameworkCore;

using WMS.ViewModel.BaseData.BaseWareHouseVMs;
using WMS.ViewModel.InventoryManagement.InventoryStockTakingLineVMs;
using WMS.ViewModel.InventoryManagement.InventoryStockTakingLocationsVMs;
using WMS.Model.InventoryManagement;
using WMS.Model;
using WMS.ViewModel.BaseData.BaseSequenceDefineVMs;
using WMS.Model.InventoryManagement.Return;
using WMS.Model.BaseData;
using WMS.DataAccess;
using EFCore.BulkExtensions;
using Org.BouncyCastle.Crypto;
namespace WMS.ViewModel.InventoryManagement.InventoryStockTakingVMs
{
    public partial class InventoryStockTakingVM : BaseCRUDVM<InventoryStockTaking>
    {

        public List<string> InventoryManagementInventoryStockTakingFTempSelected { get; set; }
        public InventoryStockTakingLineStockTakingDetailListVM InventoryStockTakingLineStockTakingList { get; set; }
        public InventoryStockTakingLocationsStockTakingDetailListVM InventoryStockTakingLocationsStockTakingList { get; set; }

        public InventoryStockTakingVM()
        {

            SetInclude(x => x.Wh);
            InventoryStockTakingLineStockTakingList = new InventoryStockTakingLineStockTakingDetailListVM();
            InventoryStockTakingLineStockTakingList.DetailGridPrix = "Entity.InventoryStockTakingLine_StockTaking";
            InventoryStockTakingLocationsStockTakingList = new InventoryStockTakingLocationsStockTakingDetailListVM();
            InventoryStockTakingLocationsStockTakingList.DetailGridPrix = "Entity.InventoryStockTakingLocations_StockTaking";

        }

        protected override void InitVM()
        {

            InventoryStockTakingLineStockTakingList.CopyContext(this);
            InventoryStockTakingLocationsStockTakingList.CopyContext(this);

        }

        public override DuplicatedInfo<InventoryStockTaking> SetDuplicatedCheck()
        {
            return null;

        }

        public override async Task DoAddAsync()
        {
            if (Entity.ID != Guid.Empty)
            {
                MSD.AddModelError("", "方法调用错误，当前为修改状态");
                return;
            }
            if (Entity.WhId == null || Entity.WhId == Guid.Empty)
            {
                MSD.AddModelError("", "存储地点不能为空");
                return;
            }
            using (var trans = DC.BeginTransaction())
            {
                // 生成单号
                Entity.DocNo = Wtm.CreateVM<BaseSequenceDefineVM>().GetSequence("InventoryStockTakingDocNoRule", trans);
                await base.DoAddAsync();
                trans.Commit();
            }
        }

        public override async Task DoEditAsync(bool updateAllFields = false)
        {
            await Task.Run(() =>
            {
                // 只修改备注字段
                DC.UpdateProperty(Entity, x => x.Memo);
                DC.SaveChanges();
            });
            //await base.DoEditAsync();

        }

        public override async Task DoDeleteAsync()
        {
            await base.DoDeleteAsync();

        }

        /// <summary>
        /// 删除盘点单
        /// </summary>
        public override void DoDelete()
        {
            if (Entity.Status != InventoryStockTakingStatusEnum.Opened)
            {
                MSD.AddModelError("", $"当前单据状态“{Entity.Status.GetEnumDisplayName()}”不允许删除");
                return;
            }
            List<BaseWhLocation> locations = DC.Set<InventoryStockTakingLocations>()
                .Include(x => x.Location).AsNoTracking()
                .Where(x => x.StockTakingId == Entity.ID).Select(x => x.Location).ToList();
            using (var trans = DC.BeginTransaction())
            {
                foreach (var location in locations)
                {
                    if (location.Locked == true)    // 库位解锁
                        location.Locked = false;
                }
                // 批量更新数据（数量大时，必须批量更新）
                ((DataContext)DC).BulkUpdate(locations);
                base.DoDelete();
                if (MSD.IsValid)
                    trans.Commit();
            }
        }

        /// <summary>
        /// 添加选中库位
        /// </summary>
        public void AddSelectedLocations(string[] IDs, string docId)
        {
            if (IDs == null || IDs.Length == 0)
            {
                MSD.AddModelError("", "请至少选择一个库位");
                return;
            }

            if (string.IsNullOrEmpty(docId))
            {
                MSD.AddModelError("", "盘点单ID无效");
                return;
            }

            Guid docGuid = Guid.Empty;
            if (!Guid.TryParse(docId, out docGuid))
            {
                MSD.AddModelError("", "盘点单ID格式错误");
                return;
            }

            // ID类型转换
            List<Guid> ids = new List<Guid>();
            foreach (var id in IDs)
            {
                if (Guid.TryParse(id, out Guid g))
                {
                    ids.Add(g);
                }
                else
                {
                    MSD.AddModelError("", $"库位ID:{id}错误");
                    return;
                }
            }

            // 获取盘点单
            InventoryStockTaking stockTaking = DC.Set<InventoryStockTaking>()
                .AsNoTracking()
                .Include(x => x.InventoryStockTakingLocations_StockTaking).FirstOrDefault(x => x.ID == docGuid);
            if (stockTaking == null)
            {
                MSD.AddModelError("", "盘点单不存在");
                return;
            }
            if (stockTaking.Status != InventoryStockTakingStatusEnum.Opened)
            {
                MSD.AddModelError("", "盘点单非开立状态，不允许维护（添加、删除）盘点库位");
                return;
            }
            int maxLineNum = stockTaking.InventoryStockTakingLocations_StockTaking.Max(x => x.LineNum) ?? 0;

            // 定义盘点库位行（后面批量添加到盘点单的库位行中）
            List<InventoryStockTakingLocations> lines = new List<InventoryStockTakingLocations>();

            // 获取库位信息
            List<BaseWhLocation> locations = DC.Set<BaseWhLocation>().Where(x => ids.ToList().Contains(x.ID)).ToList();
            using (var trans = DC.BeginTransaction())
            {
                foreach (var location in locations)
                {
                    maxLineNum++;
                    if (location.AreaType != WhLocationEnum.Normal)
                    {
                        MSD.AddModelError("", $"库位:{location.Code}的类型不是正常库位");
                        return;
                    }
                    if (location.IsEffective == EffectiveEnum.Ineffective)
                    {
                        MSD.AddModelError("", $"库位:{location.Code}已被禁用");
                        return;
                    }
                    if (location.Locked == true)
                    {
                        MSD.AddModelError("", $"库位:{location.Code}已被其它盘点单锁定");
                        return;
                    }
                    if (stockTaking.InventoryStockTakingLocations_StockTaking.Any(x => x.LocationId == location.ID))
                    {
                        MSD.AddModelError("", $"库位:{location.Code}已存在于盘点单。请尝试重新进入盘点库位选择页面");
                        return;
                    }
                    location.Locked = true;

                    // 定义库位行
                    InventoryStockTakingLocations line = new InventoryStockTakingLocations();
                    line.ID = Guid.NewGuid();
                    line.StockTakingId = stockTaking.ID;
                    line.LocationId = location.ID;
                    line.LineNum = maxLineNum;
                    line.CreateBy = LoginUserInfo.ITCode;
                    line.CreateTime = DateTime.Now;
                    lines.Add(line);
                }
                // 批量添加库位行
                ((DataContext)DC).BulkInsert(lines);
                DC.SaveChanges();
                if(MSD.IsValid)
                    trans.Commit();
            }
        }

        /// <summary>
        /// 批量删除选中库位
        /// </summary>
        /// <param name="IDs"></param>
        public void DeleteSelectedLocations(string[] IDs)
        {
            if (IDs == null || IDs.Length == 0)
            {
                MSD.AddModelError("", "请至少选择一个库位");
                return;
            }

            // ID类型转换
            List<Guid> ids = new List<Guid>();
            foreach (var id in IDs)
            {
                if (Guid.TryParse(id, out Guid g))
                {
                    ids.Add(g);
                }
                else
                {
                    MSD.AddModelError("", $"库位ID:“{id}”错误");
                    return;
                }
            }

            List<InventoryStockTakingLocations> lines = DC.Set<InventoryStockTakingLocations>()
                .Include(x => x.Location)
                .Include(x => x.StockTaking)
                .Where(x => ids.Contains(x.ID)).ToList();
            List<BaseWhLocation> locations = lines.Select(x => x.Location).ToList();
            if (lines.Count == 0)
            {
                return;
            }
            if (lines[0].StockTaking.Status != InventoryStockTakingStatusEnum.Opened)
            {
                MSD.AddModelError("", "盘点单非开立状态，不允许维护（添加、删除）盘点库位");
                return;
            }
            using (var trans = DC.BeginTransaction())
            {
                foreach (var line in lines)
                {
                    if(line.Location.Locked == true)    // 库位解锁
                        line.Location.Locked = false;
                    //DC.DeleteEntity(line);
                }
                // 批量更新数据（数量大时，必须批量更新）
                ((DataContext)DC).BulkUpdate(locations);    // 更新库位
                ((DataContext)DC).BulkDelete(lines);    // 删除库位行
                DC.SaveChanges();
                if (MSD.IsValid)
                    trans.Commit();
            }
        }
    }
}
