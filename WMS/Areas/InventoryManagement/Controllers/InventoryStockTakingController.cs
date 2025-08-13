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
using WMS.ViewModel.InventoryManagement.InventoryStockTakingLocationsVMs;
using Elsa.Models;
using WMS.ViewModel.InventoryManagement.InventoryStockTakingErpDiffLineVMs;

namespace WMS.InventoryManagement.Controllers
{
    public partial class InventoryStockTakingController : BaseController
    {
        /// <summary>
        /// 创建功能兼容修改功能（为了前端只做一次，方便修改维护）
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [ActionDescription("_Page.InventoryManagement.InventoryStockTaking.Create")]
        public ActionResult Create(string id)
        {
            var vm = Wtm.CreateVM<WMS.ViewModel.InventoryManagement.InventoryStockTakingVMs.InventoryStockTakingVM>();
            if (!string.IsNullOrEmpty(id))
            {
                vm.SetEntityById(id);
                vm.InventoryStockTakingLocationsStockTakingList.Searcher.StockTakingId = id;
            }

            vm.Entity.Dimension = InventoryStockTakingDimensionEnum.Location;   // 此字段已取消。一律设置为按库位进行盘点。
            vm.Entity.Status = InventoryStockTakingStatusEnum.Opened;
            return PartialView(vm);
        }


        [ActionDescription("_Page.InventoryManagement.InventoryStockTaking.Edit")]
        public ActionResult Edit(string id)
        {
            return RedirectToAction("Create", new { id = id });
        }

        [ActionDescription("Sys.Delete")]
        public ActionResult Delete(string id)
        {
            var vm = Wtm.CreateVM<InventoryStockTakingVM>(id);
            vm.InventoryStockTakingLineStockTakingList.Searcher.StockTakingId = id;
            vm.InventoryStockTakingLocationsStockTakingList.Searcher.StockTakingId = id;
            vm.InventoryStockTakingErpDiffLineStockTakingList.Searcher.StockTakingId = id;
            vm.InventoryStockTakingLocationsStockTakingList.HideDeleteButton = true;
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
            vm.InventoryStockTakingLocationsStockTakingList.HideDeleteButton = true;
            vm.InventoryStockTakingLocationsStockTakingList.Searcher.StockTakingId = id;
            vm.InventoryStockTakingErpDiffLineStockTakingList.Searcher.StockTakingId = id;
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

        [ActionDescription("盘点明细行查询")]
        [HttpPost]
        public IActionResult SearchInventoryStockTakingLine(ViewModel.InventoryManagement.InventoryStockTakingLineVMs.InventoryStockTakingLineDetailSearcher searcher)
        {
            var vm = Wtm.CreateVM< ViewModel.InventoryManagement.InventoryStockTakingLineVMs.InventoryStockTakingLineStockTakingDetailListVM>(passInit: true);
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

        [ActionDescription("盘点库位明细查询")]
        [HttpPost]
        public IActionResult SearchInventoryStockTakingLocations(InventoryStockTakingLocationsDetailSearcher searcher)
        {
            var vm = Wtm.CreateVM<InventoryStockTakingLocationsStockTakingDetailListVM>(passInit: true);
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

        [ActionDescription("盘点前ERP差异明细查询")]
        [HttpPost]
        public IActionResult SearchInventoryStockTakingErpDiffLine(InventoryStockTakingErpDiffLineDetailSearcher searcher)
        {
            var vm = Wtm.CreateVM<InventoryStockTakingErpDiffLineStockTakingDetailListVM>(passInit: true);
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

        [ActionDescription("导出盘点明细")]
        [HttpPost]
        public IActionResult ExportDetail(ViewModel.InventoryManagement.InventoryStockTakingLineVMs.InventoryStockTakingLineStockTakingDetailListVM vm)
        {
            return vm.GetExportData();
        }

        [ActionDescription("选择盘点库位")]
        public IActionResult SelectLocation(string id)
        {
            var vm = Wtm.CreateVM<InventoryStockTakingLocationsSelectListVM>();
            if (string.IsNullOrEmpty(id))
            {
                return FFResult().Message("请先保存盘点单再添加库位！");
            }
            if (Guid.TryParse(id, out Guid result))
                vm.Searcher.StockTakingId = result;
            return PartialView(vm);
        }

        [ActionDescription("选择盘点库位")]
        [HttpPost]
        public IActionResult SearchSelectLocation(InventoryStockTakingLocationsSelectSearcher searcher)
        {
            var vm = Wtm.CreateVM<InventoryStockTakingLocationsSelectListVM>(passInit: true);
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

        //public IActionResult GetAllLocations(string id)
        //{
        //    var vm = Wtm.CreateVM<InventoryStockTakingVM>(id);
        //    return Ok(vm);
        //}

        [ActionDescription("添加选中库位")]
        public IActionResult AddSelectedLocations(string[] IDs, string docId)
        {
            var vm = Wtm.CreateVM<InventoryStockTakingVM>();
            vm.AddSelectedLocations(IDs, docId);
            if (ModelState.IsValid)
            {
                return FFResult().RefreshGrid().AddCustomScript("ff.RefreshGrid('InventoryStockTaking_Create_Locations',0);");  // 刷新本页面的Grid和父页面的Grid
            }
            else
            {
                return FFResult().Alert(ModelState.GetErrorJson().GetFirstError());
            }
        }

        [ActionDescription("删除选中库位")]
        public IActionResult DeleteSelectedLocations(string[] IDs)
        {
            var vm = Wtm.CreateVM<InventoryStockTakingVM>();
            vm.DeleteSelectedLocations(IDs);
            if (ModelState.IsValid)
            {
                return FFResult().RefreshGrid();
            }
            else
            {
                return FFResult().Alert(ModelState.GetErrorJson().GetFirstError());
            }
        }

        /// <summary>
        /// 前端框架内表格调用专用
        /// </summary>
        /// <returns></returns>
        [ActionDescription("获取判定单的库位列表")]
        [HttpPost]
        public IActionResult GetStockTakingLocations(InventoryStockTakingLocationsDetailSearcher searcher)
        {
            var vm = Wtm.CreateVM<InventoryStockTakingLocationsStockTakingDetailListVM>(passInit: true);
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

        [ActionDescription("提交")]
        public IActionResult Submit(string id)
        {
            var vm = Wtm.CreateVM<InventoryStockTakingVM>(id);
            vm.InventoryStockTakingLineStockTakingList.Searcher.StockTakingId = id;
            vm.InventoryStockTakingLocationsStockTakingList.Searcher.StockTakingId = id;
            vm.InventoryStockTakingErpDiffLineStockTakingList.Searcher.StockTakingId = id;
            vm.InventoryStockTakingLocationsStockTakingList.HideDeleteButton = true;
            return PartialView(vm);
        }

        [ActionDescription("终止关闭")]
        public IActionResult ForceClose(string id)
        {
            var vm = Wtm.CreateVM<InventoryStockTakingVM>(id);
            vm.InventoryStockTakingLineStockTakingList.Searcher.StockTakingId = id;
            vm.InventoryStockTakingLocationsStockTakingList.Searcher.StockTakingId = id;
            vm.InventoryStockTakingErpDiffLineStockTakingList.Searcher.StockTakingId = id;
            return PartialView(vm);
        }
    }
}


