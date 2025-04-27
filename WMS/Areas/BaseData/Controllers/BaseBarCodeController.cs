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
using WMS.ViewModel.BaseData.BaseBarCodeVMs;

namespace WMS.BaseData.Controllers
{
    public partial class BaseBarCodeController : BaseController
    {
        
        [ActionDescription("_Page.BaseData.BaseBarCode.Create")]
        public ActionResult Create()
        {

            var vm = Wtm.CreateVM<WMS.ViewModel.BaseData.BaseBarCodeVMs.BaseBarCodeVM>();
            return PartialView(vm);
        }

        
        [ActionDescription("_Page.BaseData.BaseBarCode.Edit")]
        public ActionResult Edit(string id)
        {

            var vm = Wtm.CreateVM<WMS.ViewModel.BaseData.BaseBarCodeVMs.BaseBarCodeVM>(id);
            return PartialView(vm);
        }

        
        [ActionDescription("_Page.BaseData.BaseBarCode.Index", IsPage = true)]
        public ActionResult Index(string id)
        {

            var vm = Wtm.CreateVM<WMS.ViewModel.BaseData.BaseBarCodeVMs.BaseBarCodeListVM>();
            if (string.IsNullOrEmpty(id) == false)
            {
            }
            return PartialView(vm);
        }

        
        [ActionDescription("_Page.BaseData.BaseBarCode.Details")]
        public ActionResult Details(string id)
        {

            var vm = Wtm.CreateVM<WMS.ViewModel.BaseData.BaseBarCodeVMs.BaseBarCodeVM>(id);
            return PartialView(vm);
        }

        
        [ActionDescription("_Page.BaseData.BaseBarCode.Import")]
        public ActionResult Import()
        {

            var vm = Wtm.CreateVM<WMS.ViewModel.BaseData.BaseBarCodeVMs.BaseBarCodeImportVM>();
            return PartialView(vm);
        }

        
        [ActionDescription("_Page.BaseData.BaseBarCode.BatchEdit")]
        [HttpPost]
        public ActionResult BatchEdit(string[] IDs)
        {

            var vm = Wtm.CreateVM<WMS.ViewModel.BaseData.BaseBarCodeVMs.BaseBarCodeBatchVM>(Ids: IDs);
            return PartialView(vm);
        }


        #region Search
        [ActionDescription("SearchBaseBarCode")]
        [HttpPost]
        public IActionResult SearchBaseBarCode(WMS.ViewModel.BaseData.BaseBarCodeVMs.BaseBarCodeSearcher searcher)
        {
            var vm = Wtm.CreateVM<WMS.ViewModel.BaseData.BaseBarCodeVMs.BaseBarCodeListVM>(passInit: true);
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
        public IActionResult BaseBarCodeExportExcel(WMS.ViewModel.BaseData.BaseBarCodeVMs.BaseBarCodeListVM vm)
        {
            return vm.GetExportData();
        }
        
    }
}


