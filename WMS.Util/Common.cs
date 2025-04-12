using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
        /// <param name="vm"></param>
        /// <param name="inventoryId"></param>
        /// <returns></returns>
        public static string AddDetailDialog(string url, string id, string dialogTitle, string content, int dialogWidth = 800)
        {
            return $"<span style='text-decoration: underline;cursor: pointer;' onclick='ff.OpenDialog(&quot;{url}?id={id}&quot;,&quot;f44227f2045345c190156c1c72c2bdd5&quot;,&quot;{dialogTitle}&quot;,{dialogWidth},null,undefined,false)'>{content}</span>";
        }
    }
}
