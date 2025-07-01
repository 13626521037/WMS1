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
        public string CreateBarCode(bool onlyCode ,string itemCode, decimal qty, string docNo = "", int docLineNo = 0, string orgCode = "", int sourceType = 3, string barCode = "")
        {
            MSD.Clear();
            if (sourceType != 3 && sourceType != 1)
            {
                MSD.AddModelError("", "来源类型参数错误");
                return "";
            }
            if (string.IsNullOrEmpty(orgCode))
            {
                MSD.AddModelError("", "组织编码参数不能为空");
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
            if (string.IsNullOrEmpty(barCode))
            {
                barCode = Common.GetRandom13();
                while (DC.Set<BaseBarCode>().Any(x => x.Code == barCode))   // 重复条码判定
                {
                    barCode = Common.GetRandom13();
                }
            }

            // 从U9获取单据信息
            if (!string.IsNullOrEmpty(docNo))
            {
                BaseItemMaster itemMaster = DC.Set<BaseItemMaster>().AsNoTracking().Where(x => x.Code == itemCode && x.Organization.Code == orgCode).FirstOrDefault();
                // 访问U9接口（同时需要判定料号是否与单据的料号一致）........................................

                // 构建条码信息
                Entity = new BaseBarCode
                {
                    DocNo = docNo,
                    Code = $"{sourceType}@{itemCode}@{(int)qty}@{barCode}", // 需组合物料...................
                    Sn = barCode,
                    Qty = qty,
                    ItemId = itemMaster.ID,
                    // 从U9接口返回的各种字段信息..................................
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
                    Code = $"{sourceType}@{itemCode}@{(int)qty}@{barCode}",
                    Sn = barCode,
                    Qty = qty,
                    ItemId = itemMaster.ID,
                };
            }

            // 保存条码信息
            DoAdd();

            // 返回条码
            if (MSD.IsValid)
            {
                return onlyCode ? Entity.Code : Entity.Sn;
            }
            else
            {
                return "";
            }
        }

        /// <summary>
        /// 获取一个未使用但已存在的条码
        /// </summary>
        /// <param name="code"></param>
        /// <returns></returns>
        public BaseBarCode GetUnusedExistingBarcode(string code)
        {
            if (string.IsNullOrEmpty(code))
            {
                MSD.AddModelError("", "条码不能为空");
                return null;
            }
            string[] arr = code.Split('@');
            if (arr.Length!= 4)
            {
                MSD.AddModelError("", "条码格式错误");
                return null;
            }
            // 判断条码是否已被使用
            if (DC.Set<BaseInventory>().Any(x => x.SerialNumber == arr[3]))
            {
                MSD.AddModelError("", "此条码已被使用");
                return null;
            }
            // 判断条码是否已存在
            BaseBarCode barCode = DC.Set<BaseBarCode>().Include(x => x.Item).AsNoTracking().Where(x => x.Code == code).FirstOrDefault();
            if (barCode == null)
            {
                MSD.AddModelError("", "条码不存在");
                return null;
            }
            return barCode;
        }
    }
}
