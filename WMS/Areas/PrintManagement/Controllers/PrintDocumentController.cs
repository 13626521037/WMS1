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
using WMS.ViewModel.PrintManagement.PrintDocumentVMs;

namespace WMS.PrintManagement.Controllers
{
    public partial class PrintDocumentController : BaseController
    {
        
        [ActionDescription("_Page.PrintManagement.PrintDocument.Create")]
        public ActionResult Create()
        {

            var vm = Wtm.CreateVM<WMS.ViewModel.PrintManagement.PrintDocumentVMs.PrintDocumentVM>();
            return PartialView(vm);
        }

        
        [ActionDescription("_Page.PrintManagement.PrintDocument.Edit")]
        public ActionResult Edit(string id)
        {

            var vm = Wtm.CreateVM<WMS.ViewModel.PrintManagement.PrintDocumentVMs.PrintDocumentVM>(id);
            return PartialView(vm);
        }

        
        [ActionDescription("_Page.PrintManagement.PrintDocument.Index", IsPage = true)]
        public ActionResult Index(string id)
        {

            var vm = Wtm.CreateVM<WMS.ViewModel.PrintManagement.PrintDocumentVMs.PrintDocumentListVM>();
            if (string.IsNullOrEmpty(id) == false)
            {
            }
            return PartialView(vm);
        }

        
        [ActionDescription("_Page.PrintManagement.PrintDocument.Details")]
        public ActionResult Details(string id)
        {

            var vm = Wtm.CreateVM<WMS.ViewModel.PrintManagement.PrintDocumentVMs.PrintDocumentVM>(id);
            return PartialView(vm);
        }

        
        [ActionDescription("_Page.PrintManagement.PrintDocument.Import")]
        public ActionResult Import()
        {

            var vm = Wtm.CreateVM<WMS.ViewModel.PrintManagement.PrintDocumentVMs.PrintDocumentImportVM>();
            return PartialView(vm);
        }

        
        [ActionDescription("_Page.PrintManagement.PrintDocument.BatchEdit")]
        [HttpPost]
        public ActionResult BatchEdit(string[] IDs)
        {

            var vm = Wtm.CreateVM<WMS.ViewModel.PrintManagement.PrintDocumentVMs.PrintDocumentBatchVM>(Ids: IDs);
            return PartialView(vm);
        }


        #region Search
        [ActionDescription("SearchPrintDocument")]
        [HttpPost]
        public IActionResult SearchPrintDocument(WMS.ViewModel.PrintManagement.PrintDocumentVMs.PrintDocumentSearcher searcher)
        {
            var vm = Wtm.CreateVM<WMS.ViewModel.PrintManagement.PrintDocumentVMs.PrintDocumentListVM>(passInit: true);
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
        public IActionResult PrintDocumentExportExcel(WMS.ViewModel.PrintManagement.PrintDocumentVMs.PrintDocumentListVM vm)
        {
            return vm.GetExportData();
        }
        
    }
}


