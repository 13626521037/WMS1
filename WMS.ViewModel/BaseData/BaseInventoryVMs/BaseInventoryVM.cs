using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using WalkingTec.Mvvm.Core;
using WalkingTec.Mvvm.Core.Extensions;
using Microsoft.EntityFrameworkCore;

using WMS.ViewModel.BaseData.BaseItemMasterVMs;
using WMS.ViewModel.BaseData.BaseWhLocationVMs;
using WMS.Model.BaseData;
using WMS.Model;
using WMS.Model.InventoryManagement;
using WMS.ViewModel.InventoryManagement.InventorySplitVMs;
namespace WMS.ViewModel.BaseData.BaseInventoryVMs
{
    public partial class BaseInventoryVM : BaseCRUDVM<BaseInventory>
    {

        public List<string> BaseDataBaseInventoryFTempSelected { get; set; }

        [Display(Name = "拆分数量")]
        public decimal? SplitQty { get; set; }

        public BaseInventoryVM()
        {

            SetInclude(x => x.ItemMaster);
            SetInclude(x => x.WhLocation.WhArea.WareHouse);

        }

        protected override void InitVM()
        {


        }

        public override DuplicatedInfo<BaseInventory> SetDuplicatedCheck()
        {
            return null;

        }

        public override async Task DoAddAsync()
        {

            await base.DoAddAsync();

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
        /// 拆分库存
        /// </summary>
        public void Split()
        {
            MSD.Clear();
            if (Entity.ID == Guid.Empty)
            {
                MSD.AddModelError("", "数据不存在，请刷新后重试");
                return;
            }
            if (SplitQty == null || SplitQty <= 0)
            {
                MSD.AddModelError("", "拆分数量必须大于0");
                return;
            }
            BaseInventory oldEntity = DC.Set<BaseInventory>()
               .Where(x => x.ID == Entity.ID)
               .AsNoTracking()
               .FirstOrDefault();
            if (SplitQty >= oldEntity.Qty)
            {
                MSD.AddModelError("", $"拆分数量必须小于原库存数量({oldEntity.Qty})");
                return;
            }

            InventorySplit splitDoc = new InventorySplit()
            {
                OldInvId = oldEntity.ID,
                OrigQty = oldEntity.Qty,
                SplitQty = SplitQty
            };
            MSD.Clear();
            var vm = Wtm.CreateVM<InventorySplitApiVM>();
            vm.Save(splitDoc, true);
        }
    }
}
