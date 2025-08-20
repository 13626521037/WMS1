using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WMS.Model.InventoryManagement
{
    public class InventorySplitSaveReturn
    {
        public string NewBarCode { get; set; }

        public string OldBarCode { get; set; }
    }
}
