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
using WMS.ViewModel.PrintManagement.PrintMOVMs;

namespace WMS.PrintManagement.Controllers
{
    public partial class PrintMOController : BaseController
    {
        
        [ActionDescription("_Page.PrintManagement.PrintMO.Create")]
        public ActionResult Create()
        {

            var vm = Wtm.CreateVM<WMS.ViewModel.PrintManagement.PrintMOVMs.PrintMOVM>();
            return PartialView(vm);
        }

        
        [ActionDescription("_Page.PrintManagement.PrintMO.Edit")]
        public ActionResult Edit(string id)
        {

            var vm = Wtm.CreateVM<WMS.ViewModel.PrintManagement.PrintMOVMs.PrintMOVM>(id);
            return PartialView(vm);
        }

        
        [ActionDescription("_Page.PrintManagement.PrintMO.Index", IsPage = true)]
        public ActionResult Index(string id)
        {

            var vm = Wtm.CreateVM<WMS.ViewModel.PrintManagement.PrintMOVMs.PrintMOListVM>();
            if (string.IsNullOrEmpty(id) == false)
            {
            }
            return PartialView(vm);
        }

        
        [ActionDescription("_Page.PrintManagement.PrintMO.Details")]
        public ActionResult Details(string id)
        {

            var vm = Wtm.CreateVM<WMS.ViewModel.PrintManagement.PrintMOVMs.PrintMOVM>(id);
            return PartialView(vm);
        }

        
        [ActionDescription("_Page.PrintManagement.PrintMO.Import")]
        public ActionResult Import()
        {

            var vm = Wtm.CreateVM<WMS.ViewModel.PrintManagement.PrintMOVMs.PrintMOImportVM>();
            return PartialView(vm);
        }

        
        [ActionDescription("_Page.PrintManagement.PrintMO.BatchEdit")]
        [HttpPost]
        public ActionResult BatchEdit(string[] IDs)
        {

            var vm = Wtm.CreateVM<WMS.ViewModel.PrintManagement.PrintMOVMs.PrintMOBatchVM>(Ids: IDs);
            return PartialView(vm);
        }


        #region Search
        [ActionDescription("SearchPrintMO")]
        [HttpPost]
        public IActionResult SearchPrintMO(WMS.ViewModel.PrintManagement.PrintMOVMs.PrintMOSearcher searcher)
        {
            var vm = Wtm.CreateVM<WMS.ViewModel.PrintManagement.PrintMOVMs.PrintMOListVM>(passInit: true);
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
        public IActionResult PrintMOExportExcel(WMS.ViewModel.PrintManagement.PrintMOVMs.PrintMOListVM vm)
        {
            return vm.GetExportData();
        }
        
    }
}


