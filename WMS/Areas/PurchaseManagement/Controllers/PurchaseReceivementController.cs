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
using WMS.ViewModel.PurchaseManagement.PurchaseReceivementVMs;
using WMS.Util;

namespace WMS.PurchaseManagement.Controllers
{
    public partial class PurchaseReceivementController : BaseController
    {
        
        [ActionDescription("_Page.PurchaseManagement.PurchaseReceivement.Create")]
        public ActionResult Create()
        {

            var vm = Wtm.CreateVM<WMS.ViewModel.PurchaseManagement.PurchaseReceivementVMs.PurchaseReceivementVM>();
            return PartialView(vm);
        }

        
        [ActionDescription("_Page.PurchaseManagement.PurchaseReceivement.Edit")]
        public ActionResult Edit(string id)
        {

            var vm = Wtm.CreateVM<WMS.ViewModel.PurchaseManagement.PurchaseReceivementVMs.PurchaseReceivementVM>(id);
            return PartialView(vm);
        }

        
        [ActionDescription("_Page.PurchaseManagement.PurchaseReceivement.Index", IsPage = true)]
        public ActionResult Index(string id)
        {

            var vm = Wtm.CreateVM<WMS.ViewModel.PurchaseManagement.PurchaseReceivementVMs.PurchaseReceivementListVM>();
            if (string.IsNullOrEmpty(id) == false)
            {
            }
            return PartialView(vm);
        }

        
        [ActionDescription("_Page.PurchaseManagement.PurchaseReceivement.Details")]
        public ActionResult Details(string id)
        {

            var vm = Wtm.CreateVM<WMS.ViewModel.PurchaseManagement.PurchaseReceivementVMs.PurchaseReceivementVM>(id);
            vm.PurchaseReceivementLinePurchaseReceivementList.Searcher.PurchaseReceivementId = id;
            return PartialView(vm);
        }

        
        [ActionDescription("_Page.PurchaseManagement.PurchaseReceivement.Import")]
        public ActionResult Import()
        {

            var vm = Wtm.CreateVM<WMS.ViewModel.PurchaseManagement.PurchaseReceivementVMs.PurchaseReceivementImportVM>();
            return PartialView(vm);
        }

        
        [ActionDescription("_Page.PurchaseManagement.PurchaseReceivement.BatchEdit")]
        [HttpPost]
        public ActionResult BatchEdit(string[] IDs)
        {

            var vm = Wtm.CreateVM<WMS.ViewModel.PurchaseManagement.PurchaseReceivementVMs.PurchaseReceivementBatchVM>(Ids: IDs);
            return PartialView(vm);
        }


        #region Search
        [ActionDescription("SearchPurchaseReceivement")]
        [HttpPost]
        public IActionResult SearchPurchaseReceivement(WMS.ViewModel.PurchaseManagement.PurchaseReceivementVMs.PurchaseReceivementSearcher searcher)
        {
            var vm = Wtm.CreateVM<WMS.ViewModel.PurchaseManagement.PurchaseReceivementVMs.PurchaseReceivementListVM>(passInit: true);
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
        public IActionResult PurchaseReceivementExportExcel(WMS.ViewModel.PurchaseManagement.PurchaseReceivementVMs.PurchaseReceivementListVM vm)
        {
            return vm.GetExportData();
        }

        [ActionDescription("取消收货操作")]
        public IActionResult CancelReceive(string id)
        {
            PurchaseReceivementApiVM vm = Wtm.CreateVM<PurchaseReceivementApiVM>();
            vm.CancelReceive(Guid.Parse(id));
            if (!ModelState.IsValid)
            {
                return FFResult().Alert(ModelState.GetErrorJson().GetFirstError());
            }
            else
            {
                return FFResult().CloseDialog().RefreshGridRow(CurrentWindowId);
            }
        }
    }
}


