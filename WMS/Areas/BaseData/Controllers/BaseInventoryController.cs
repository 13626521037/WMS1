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
using WMS.ViewModel.BaseData.BaseInventoryVMs;
using NPOI.SS.Formula.Functions;

namespace WMS.BaseData.Controllers
{
    public partial class BaseInventoryController : BaseController
    {

        [ActionDescription("_Page.BaseData.BaseInventory.Create")]
        public ActionResult Create()
        {

            var vm = Wtm.CreateVM<WMS.ViewModel.BaseData.BaseInventoryVMs.BaseInventoryVM>();
            return PartialView(vm);
        }


        [ActionDescription("_Page.BaseData.BaseInventory.Edit")]
        public ActionResult Edit(string id)
        {

            var vm = Wtm.CreateVM<WMS.ViewModel.BaseData.BaseInventoryVMs.BaseInventoryVM>(id);
            return PartialView(vm);
        }


        [ActionDescription("_Page.BaseData.BaseInventory.Index", IsPage = true)]
        public ActionResult Index(string id)
        {

            var vm = Wtm.CreateVM<WMS.ViewModel.BaseData.BaseInventoryVMs.BaseInventoryListVM>();
            if (string.IsNullOrEmpty(id) == false)
            {
            }
            return PartialView(vm);
        }


        [ActionDescription("_Page.BaseData.BaseInventory.Details")]
        public ActionResult Details(string id)
        {

            var vm = Wtm.CreateVM<WMS.ViewModel.BaseData.BaseInventoryVMs.BaseInventoryVM>(id);
            string code = $"{(int)vm.Entity.ItemSourceType}@{vm.Entity.ItemMaster.Code}@{(int)vm.Entity.Qty}@{vm.Entity.SerialNumber}";
            ViewBag.code = code;
            return PartialView(vm);
        }


        [ActionDescription("_Page.BaseData.BaseInventory.Import")]
        public ActionResult Import()
        {

            var vm = Wtm.CreateVM<WMS.ViewModel.BaseData.BaseInventoryVMs.BaseInventoryImportVM>();
            return PartialView(vm);
        }


        [ActionDescription("_Page.BaseData.BaseInventory.BatchEdit")]
        [HttpPost]
        public ActionResult BatchEdit(string[] IDs)
        {

            var vm = Wtm.CreateVM<WMS.ViewModel.BaseData.BaseInventoryVMs.BaseInventoryBatchVM>(Ids: IDs);
            return PartialView(vm);
        }


        #region Search
        [ActionDescription("SearchBaseInventory")]
        [HttpPost]
        public IActionResult SearchBaseInventory(WMS.ViewModel.BaseData.BaseInventoryVMs.BaseInventorySearcher searcher)
        {
            var vm = Wtm.CreateVM<WMS.ViewModel.BaseData.BaseInventoryVMs.BaseInventoryListVM>(passInit: true);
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
        public IActionResult BaseInventoryExportExcel(WMS.ViewModel.BaseData.BaseInventoryVMs.BaseInventoryListVM vm)
        {
            return vm.GetExportData();
        }

        [ActionDescription("二维码")]
        public IActionResult QrCode(string id)
        {
            var vm = Wtm.CreateVM<WMS.ViewModel.BaseData.BaseInventoryVMs.BaseInventoryVM>(id);
            if (vm.Entity != null)
            {
                string code = $"{(int)vm.Entity.ItemSourceType}@{vm.Entity.ItemMaster.Code}@{(int)vm.Entity.Qty}@{vm.Entity.SerialNumber}";
                ViewBag.code = code;
                return PartialView();
            }
            else
            {
                ViewBag.code = "";
                return PartialView();
            }
        }

        [ActionDescription("库存拆分")]
        public IActionResult Split(string id)
        {
            var vm = Wtm.CreateVM<BaseInventoryVM>(id);

            return PartialView(vm);
        }

        [ActionDescription("库存拆分")]
        [HttpPost]
        public IActionResult DoSplit(BaseInventoryVM vm, IFormCollection nouse)
        {
            vm.Split();
            if (!ModelState.IsValid)
            {
                return PartialView(vm.FromView, vm);
            }
            return FFResult().CloseDialog().RefreshGrid();
        }
    }
}


