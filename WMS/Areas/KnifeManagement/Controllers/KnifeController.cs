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
using WMS.ViewModel.KnifeManagement.KnifeVMs;

namespace WMS.KnifeManagement.Controllers
{
    public partial class KnifeController : BaseController
    {
        
        [ActionDescription("_Page.KnifeManagement.Knife.Index", IsPage = true)]
        public ActionResult Index(string id)
        {

            var vm = Wtm.CreateVM<WMS.ViewModel.KnifeManagement.KnifeVMs.KnifeListVM>();
            if (string.IsNullOrEmpty(id) == false)
            {
            }
            return PartialView(vm);
        }

        
        [ActionDescription("_Page.KnifeManagement.Knife.Details")]
        public ActionResult Details(string id)
        {

            var vm = Wtm.CreateVM<WMS.ViewModel.KnifeManagement.KnifeVMs.KnifeVM>(id);
            return PartialView(vm);
        }

        
        [ActionDescription("_Page.KnifeManagement.Knife.Import")]
        public ActionResult Import()
        {

            var vm = Wtm.CreateVM<WMS.ViewModel.KnifeManagement.KnifeVMs.KnifeImportVM>();
            return PartialView(vm);
        }


        #region Search
        [ActionDescription("SearchKnife")]
        [HttpPost]
        public IActionResult SearchKnife(WMS.ViewModel.KnifeManagement.KnifeVMs.KnifeSearcher searcher)
        {
            var vm = Wtm.CreateVM<WMS.ViewModel.KnifeManagement.KnifeVMs.KnifeListVM>(passInit: true);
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
        public IActionResult KnifeExportExcel(WMS.ViewModel.KnifeManagement.KnifeVMs.KnifeListVM vm)
        {
            return vm.GetExportData();
        }
        
    }
}


