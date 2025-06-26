using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using WalkingTec.Mvvm.Core;
using WalkingTec.Mvvm.Mvc;
using WalkingTec.Mvvm.Core.Extensions;
using System.Collections.Generic;
using WMS.Model;
using WMS.ViewModel.KnifeManagement.KnifeCombineVMs;

namespace WMS.KnifeManagement.Controllers
{
    public partial class KnifeCombineController : BaseController
    {
        
        [ActionDescription("_Page.KnifeManagement.KnifeCombine.Index", IsPage = true)]
        public ActionResult Index(string id)
        {

            var vm = Wtm.CreateVM<WMS.ViewModel.KnifeManagement.KnifeCombineVMs.KnifeCombineListVM>();
            if (string.IsNullOrEmpty(id) == false)
            {
            }
            return PartialView(vm);
        }

        
        [ActionDescription("_Page.KnifeManagement.KnifeCombine.Details")]
        public ActionResult Details(string id)
        {

            var vm = Wtm.CreateVM<WMS.ViewModel.KnifeManagement.KnifeCombineVMs.KnifeCombineVM>(id);
            vm.KnifeCombineLineKnifeCombineList.Searcher.KnifeCombineId = id;
            return PartialView(vm);
        }

        
        [ActionDescription("_Page.KnifeManagement.KnifeCombine.Import")]
        public ActionResult Import()
        {

            var vm = Wtm.CreateVM<WMS.ViewModel.KnifeManagement.KnifeCombineVMs.KnifeCombineImportVM>();
            return PartialView(vm);
        }


        #region Search
        [ActionDescription("SearchKnifeCombine")]
        [HttpPost]
        public IActionResult SearchKnifeCombine(WMS.ViewModel.KnifeManagement.KnifeCombineVMs.KnifeCombineSearcher searcher)
        {
            var vm = Wtm.CreateVM<WMS.ViewModel.KnifeManagement.KnifeCombineVMs.KnifeCombineListVM>(passInit: true);
            if (ModelState.IsValid)
            {
                vm.Searcher = searcher;
                return Content(vm.GetJson(false));
            }
            else
            {
                return Content(vm.GetError());
            }
        }
        #endregion

        [ActionDescription("Sys.Export")]
        [HttpPost]
        public IActionResult KnifeCombineExportExcel(WMS.ViewModel.KnifeManagement.KnifeCombineVMs.KnifeCombineListVM vm)
        {
            return vm.GetExportData();
        }
        
    }
}


