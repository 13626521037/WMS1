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
using WMS.ViewModel.InventoryManagement.InventoryStockTakingVMs;

namespace WMS.InventoryManagement.Controllers
{
    public partial class InventoryStockTakingController : BaseController
    {
        
        [ActionDescription("_Page.InventoryManagement.InventoryStockTaking.Create")]
        public ActionResult Create()
        {

            var vm = Wtm.CreateVM<WMS.ViewModel.InventoryManagement.InventoryStockTakingVMs.InventoryStockTakingVM>();
            return PartialView(vm);
        }

        
        [ActionDescription("_Page.InventoryManagement.InventoryStockTaking.Edit")]
        public ActionResult Edit(string id)
        {

            var vm = Wtm.CreateVM<WMS.ViewModel.InventoryManagement.InventoryStockTakingVMs.InventoryStockTakingVM>(id);
            return PartialView(vm);
        }

        
        [ActionDescription("_Page.InventoryManagement.InventoryStockTaking.Index", IsPage = true)]
        public ActionResult Index(string id)
        {

            var vm = Wtm.CreateVM<WMS.ViewModel.InventoryManagement.InventoryStockTakingVMs.InventoryStockTakingListVM>();
            if (string.IsNullOrEmpty(id) == false)
            {
            }
            return PartialView(vm);
        }

        
        [ActionDescription("_Page.InventoryManagement.InventoryStockTaking.Details")]
        public ActionResult Details(string id)
        {

            var vm = Wtm.CreateVM<WMS.ViewModel.InventoryManagement.InventoryStockTakingVMs.InventoryStockTakingVM>(id);
            vm.InventoryStockTakingLineStockTakingList.Searcher.StockTakingId = id;
            vm.InventoryStockTakingLocationsStockTakingList.Searcher.StockTakingId = id;
            return PartialView(vm);
        }

        
        [ActionDescription("_Page.InventoryManagement.InventoryStockTaking.Import")]
        public ActionResult Import()
        {

            var vm = Wtm.CreateVM<WMS.ViewModel.InventoryManagement.InventoryStockTakingVMs.InventoryStockTakingImportVM>();
            return PartialView(vm);
        }

        
        [ActionDescription("_Page.InventoryManagement.InventoryStockTaking.BatchEdit")]
        [HttpPost]
        public ActionResult BatchEdit(string[] IDs)
        {

            var vm = Wtm.CreateVM<WMS.ViewModel.InventoryManagement.InventoryStockTakingVMs.InventoryStockTakingBatchVM>(Ids: IDs);
            return PartialView(vm);
        }


        #region Search
        [ActionDescription("SearchInventoryStockTaking")]
        [HttpPost]
        public IActionResult SearchInventoryStockTaking(WMS.ViewModel.InventoryManagement.InventoryStockTakingVMs.InventoryStockTakingSearcher searcher)
        {
            var vm = Wtm.CreateVM<WMS.ViewModel.InventoryManagement.InventoryStockTakingVMs.InventoryStockTakingListVM>(passInit: true);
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
        public IActionResult InventoryStockTakingExportExcel(WMS.ViewModel.InventoryManagement.InventoryStockTakingVMs.InventoryStockTakingListVM vm)
        {
            return vm.GetExportData();
        }
        
    }
}


