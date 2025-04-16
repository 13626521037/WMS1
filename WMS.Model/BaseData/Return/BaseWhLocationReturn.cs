using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WMS.Model.BaseData
{
    public class BaseWhLocationReturn
    {
        public Guid ID { get; set; }

        public string Code { get; set; }

        public string Name { get; set; }

        public Guid? WhAreaId { get; set; }
    }
}
