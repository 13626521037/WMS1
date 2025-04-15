using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WMS.Model.BaseData;

namespace WMS.Util
{
    /// <summary>
    /// 常用的工具类
    /// </summary>
    public class Common
    {
        /// <summary>
        /// 添加详情弹窗
        /// </summary>
        /// <param name="url"></param>
        /// <param name="id"></param>
        /// <param name="dialogTitle"></param>
        /// <param name="content"></param>
        /// <param name="dialogWidth"></param>
        /// <returns></returns>
        public static string AddDetailDialog(string url, string id, string dialogTitle, string content, int dialogWidth = 800)
        {
            return $"<span style='text-decoration: underline;cursor: pointer;' onclick='ff.OpenDialog(&quot;{url}?id={id}&quot;,&quot;f44227f2045345c190156c1c72c2bdd5&quot;,&quot;{dialogTitle}&quot;,{dialogWidth},null,undefined,false)'>{content}</span>";
        }

        /// <summary>
        /// 添加库存信息详情弹窗
        /// </summary>
        /// <param name="url"></param>
        /// <param name="id"></param>
        /// <param name="dialogTitle"></param>
        /// <param name="content"></param>
        /// <param name="dialogWidth"></param>
        /// <returns></returns>
        public static string AddInventoryDialog(BaseInventory inventory)
        {
            if (inventory == null)
                return "";
            return AddDetailDialog("/BaseData/BaseInventory/Details", inventory.ID.ToString(), "库存信息", inventory.SerialNumber, 1000);
        }

        /// <summary>
        /// 添加库位信息详情弹窗
        /// </summary>
        /// <param name="location"></param>
        /// <returns></returns>
        public static string AddLocationDialog(BaseWhLocation location)
        {
            if (location == null)
                return "";
            return AddDetailDialog("/BaseData/BaseWhLocation/Details", location.ID.ToString(), "库位信息", location.Code, 800);
        }
    }
}
