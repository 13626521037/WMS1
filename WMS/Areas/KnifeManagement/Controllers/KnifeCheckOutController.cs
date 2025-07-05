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
using WMS.ViewModel.KnifeManagement.KnifeCheckOutVMs;

namespace WMS.KnifeManagement.Controllers
{
    public partial class KnifeCheckOutController : BaseController
    {
        
        [ActionDescription("_Page.KnifeManagement.KnifeCheckOut.Create")]
        public ActionResult Create()
        {

            var vm = Wtm.CreateVM<WMS.ViewModel.KnifeManagement.KnifeCheckOutVMs.KnifeCheckOutVM>();
            return PartialView(vm);
        }

        
        [ActionDescription("_Page.KnifeManagement.KnifeCheckOut.Edit")]
        public ActionResult Edit(string id)
        {

            var vm = Wtm.CreateVM<WMS.ViewModel.KnifeManagement.KnifeCheckOutVMs.KnifeCheckOutVM>(id);
            vm.KnifeCheckOutLineKnifeCheckOutList1.Searcher.KnifeCheckOutId = id;
            return PartialView(vm);
        }

        
        [ActionDescription("_Page.KnifeManagement.KnifeCheckOut.Index", IsPage = true)]
        public ActionResult Index(string id)
        {

            var vm = Wtm.CreateVM<WMS.ViewModel.KnifeManagement.KnifeCheckOutVMs.KnifeCheckOutListVM>();
            if (string.IsNullOrEmpty(id) == false)
            {
            }
            return PartialView(vm);
        }

        
        [ActionDescription("_Page.KnifeManagement.KnifeCheckOut.Details")]
        public ActionResult Details(string id)
        {

            var vm = Wtm.CreateVM<WMS.ViewModel.KnifeManagement.KnifeCheckOutVMs.KnifeCheckOutVM>(id);
            vm.KnifeCheckOutLineKnifeCheckOutList2.Searcher.KnifeCheckOutId = id;
            return PartialView(vm);
        }

        
        [ActionDescription("_Page.KnifeManagement.KnifeCheckOut.Import")]
        public ActionResult Import()
        {

            var vm = Wtm.CreateVM<WMS.ViewModel.KnifeManagement.KnifeCheckOutVMs.KnifeCheckOutImportVM>();
            return PartialView(vm);
        }

        
        [ActionDescription("_Page.KnifeManagement.KnifeCheckOut.BatchEdit")]
        [HttpPost]
        public ActionResult BatchEdit(string[] IDs)
        {

            var vm = Wtm.CreateVM<WMS.ViewModel.KnifeManagement.KnifeCheckOutVMs.KnifeCheckOutBatchVM>(Ids: IDs);
            return PartialView(vm);
        }


        #region Search
        [ActionDescription("SearchKnifeCheckOut")]
        [HttpPost]
        public IActionResult SearchKnifeCheckOut(WMS.ViewModel.KnifeManagement.KnifeCheckOutVMs.KnifeCheckOutSearcher searcher)
        {
            var vm = Wtm.CreateVM<WMS.ViewModel.KnifeManagement.KnifeCheckOutVMs.KnifeCheckOutListVM>(passInit: true);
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
        public IActionResult KnifeCheckOutExportExcel(WMS.ViewModel.KnifeManagement.KnifeCheckOutVMs.KnifeCheckOutListVM vm)
        {
            return vm.GetExportData();
        }
        
    }
}


