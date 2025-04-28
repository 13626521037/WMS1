using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using WalkingTec.Mvvm.Core;
using WalkingTec.Mvvm.Core.Extensions;
using Microsoft.EntityFrameworkCore;

using WMS.ViewModel.BaseData.BaseItemMasterVMs;
using WMS.Model.BaseData;
using WMS.Model;
using WMS.Util;
namespace WMS.ViewModel.BaseData.BaseBarCodeVMs
{
    public partial class BaseBarCodeVM : BaseCRUDVM<BaseBarCode>
    {

        public List<string> BaseDataBaseBarCodeFTempSelected { get; set; }

        public BaseBarCodeVM()
        {

            SetInclude(x => x.Item);

        }

        protected override void InitVM()
        {


        }

        public override DuplicatedInfo<BaseBarCode> SetDuplicatedCheck()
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
        /// 创建一个条码
        /// </summary>
        /// <param name="itemCode"></param>
        /// <param name="qty"></param>
        /// <param name="docNo"></param>
        /// <param name="docLineNo"></param>
        /// <param name="orgCode"></param>
        /// <param name="sourceType"></param>
        /// <returns></returns>
        public string CreateBarCode(bool onlyCode ,string itemCode, decimal qty, string docNo = "", int docLineNo = 0, string orgCode = "", int sourceType = 3)
        {
            MSD.Clear();
            if (sourceType != 3 && sourceType != 1)
            {
                MSD.AddModelError("", "来源类型参数错误");
                return "";
            }
            if (string.IsNullOrEmpty(docNo) && string.IsNullOrEmpty(orgCode))
            {
                MSD.AddModelError("", "单据编号或组织编码参数不能同时为空");
                return "";
            }
            if (qty <= 0)
            {
                MSD.AddModelError("", "数量必须大于0");
                return "";
            }
            if (string.IsNullOrEmpty(itemCode))
            {
                MSD.AddModelError("", "料号不能为空");
                return "";
            }

            // 生成一个条码
            string barCode = "";
            barCode = Common.GetRandom13();
            while (DC.Set<BaseBarCode>().Any(x => x.Code == barCode))   // 重复条码判定
            {
                barCode = Common.GetRandom13();
            }

            // 从U9获取单据信息
            if (!string.IsNullOrEmpty(docNo))
            {
                // 访问U9接口（同时需要判定料号是否与单据的料号一致）........................................

                // 构建条码信息
                Entity = new BaseBarCode
                {
                    DocNo = docNo,
                    Code = barCode,
                    Qty = qty,
                    // 从U9接口返回的信息..................................
                };
            }
            else
            {
                // BaseOrganization org = DC.Set<BaseOrganization>().AsNoTracking().Where(x => x.Code == orgCode).FirstOrDefault();
                BaseItemMaster itemMaster = DC.Set<BaseItemMaster>().AsNoTracking().Where(x => x.Code == itemCode && x.Organization.Code == orgCode).FirstOrDefault();
                // 构建条码信息
                Entity = new BaseBarCode
                {
                    DocNo = docNo,
                    Code = barCode,
                    Sn = $"{sourceType}@{itemCode}@{(int)qty}@{barCode}",
                    Qty = qty,
                    ItemId = itemMaster.ID,
                };
            }

            // 保存条码信息
            DoAdd();

            // 返回条码
            if (MSD.IsValid)
            {
                return onlyCode ? barCode : Entity.Sn;
            }
            else
            {
                return "";
            }
        }
    }
}
