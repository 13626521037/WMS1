
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using WalkingTec.Mvvm.Core;
using WalkingTec.Mvvm.Core.Extensions;
using WMS.Model.KnifeManagement;
using WMS.Model;
namespace WMS.ViewModel.KnifeManagement.KnifeScrapVMs
{
    public partial class KnifeScrapSearcher : BaseSearcher
    {
        
        public List<string> KnifeManagementKnifeScrapSTempSelected { get; set; }

        protected override void InitVM()
        {
            
        }
    }

}