using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WMS.Util
{
    /// <summary>
    /// U9API访问参数基类
    /// </summary>
    public class U9ApiBasePara
    {
        /// <summary>
        /// U9基础上下文对象
        /// </summary>
        public U9ApiContext context = new U9ApiContext();

        /// <summary>
        /// 最后更新时间
        /// </summary>
        public string lastUpdateTime { get; set; }

        public U9ApiBasePara()
        {
        }
    }

    /// <summary>
    /// U9API标准Context
    /// </summary>
    public class U9ApiContext
    {
        public string CultureName { get; set; }

        public string EntCode { get; set; }

        public string OrgCode { get; set; }

        public string UserCode { get; set; }

        public U9ApiContext()
        {
            CultureName = "zh-CN";
            UserCode = "G2WMS_API";
        }
    }
}
