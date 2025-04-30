using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using WalkingTec.Mvvm.Core;
using WalkingTec.Mvvm.Core.Extensions;
using WalkingTec.Mvvm.Mvc;
using WMS.ViewModel.PurchaseManagement.PurchaseReceivementVMs;
using WMS.Model.PurchaseManagement;
using WMS.Model.BaseData;
using WMS.Model;
using WMS.Util;


namespace WMS.Controllers
{
    [Area("PurchaseManagement")]
    [AuthorizeJwtWithCookie]
    [ActionDescription("采购收货单API")]
    [ApiController]
    [Route("api/PurchaseReceivement")]
    public partial class PurchaseReceivementApiController : BaseApiController
    {
        #region 自动生成的代码

        //[ActionDescription("Sys.Search")]
        //[HttpPost("Search")]
        //public IActionResult Search(PurchaseReceivementApiSearcher searcher)
        //{
        //    if (ModelState.IsValid)
        //    {
        //        var vm = Wtm.CreateVM<PurchaseReceivementApiListVM>(passInit: true);
        //        vm.Searcher = searcher;
        //        return Content(vm.GetJson());
        //    }
        //    else
        //    {
        //        return BadRequest(ModelState.GetErrorJson());
        //    }
        //}

        //[ActionDescription("Sys.Get")]
        //[HttpGet("{id}")]
        //public PurchaseReceivementApiVM Get(string id)
        //{
        //    var vm = Wtm.CreateVM<PurchaseReceivementApiVM>(id);
        //    return vm;
        //}

        //[ActionDescription("Sys.Create")]
        //[HttpPost("Add")]
        //public IActionResult Add(PurchaseReceivementApiVM vm)
        //{
        //    if (!ModelState.IsValid)
        //    {
        //        return BadRequest(ModelState.GetErrorJson());
        //    }
        //    else
        //    {
        //        vm.DoAdd();
        //        if (!ModelState.IsValid)
        //        {
        //            return BadRequest(ModelState.GetErrorJson());
        //        }
        //        else
        //        {
        //            return Ok(vm.Entity);
        //        }
        //    }

        //}

        //[ActionDescription("Sys.Edit")]
        //[HttpPut("Edit")]
        //public IActionResult Edit(PurchaseReceivementApiVM vm)
        //{
        //    if (!ModelState.IsValid)
        //    {
        //        return BadRequest(ModelState.GetErrorJson());
        //    }
        //    else
        //    {
        //        vm.DoEdit(false);
        //        if (!ModelState.IsValid)
        //        {
        //            return BadRequest(ModelState.GetErrorJson());
        //        }
        //        else
        //        {
        //            return Ok(vm.Entity);
        //        }
        //    }
        //}

        //[HttpPost("BatchDelete")]
        //[ActionDescription("Sys.Delete")]
        //public IActionResult BatchDelete(string[] ids)
        //{
        //    var vm = Wtm.CreateVM<PurchaseReceivementApiBatchVM>();
        //    if (ids != null && ids.Count() > 0)
        //    {
        //        vm.Ids = ids;
        //    }
        //    else
        //    {
        //        return Ok();
        //    }
        //    if (!ModelState.IsValid || !vm.DoBatchDelete())
        //    {
        //        return BadRequest(ModelState.GetErrorJson());
        //    }
        //    else
        //    {
        //        return Ok(ids.Count());
        //    }
        //}


        //[ActionDescription("Sys.Export")]
        //[HttpPost("ExportExcel")]
        //public IActionResult ExportExcel(PurchaseReceivementApiSearcher searcher)
        //{
        //    var vm = Wtm.CreateVM<PurchaseReceivementApiListVM>();
        //    vm.Searcher = searcher;
        //    vm.SearcherMode = ListVMSearchModeEnum.Export;
        //    return vm.GetExportData();
        //}

        //[ActionDescription("Sys.CheckExport")]
        //[HttpPost("ExportExcelByIds")]
        //public IActionResult ExportExcelByIds(string[] ids)
        //{
        //    var vm = Wtm.CreateVM<PurchaseReceivementApiListVM>();
        //    if (ids != null && ids.Count() > 0)
        //    {
        //        vm.Ids = new List<string>(ids);
        //        vm.SearcherMode = ListVMSearchModeEnum.CheckExport;
        //    }
        //    return vm.GetExportData();
        //}

        //[ActionDescription("Sys.DownloadTemplate")]
        //[HttpGet("GetExcelTemplate")]
        //public IActionResult GetExcelTemplate()
        //{
        //    var vm = Wtm.CreateVM<PurchaseReceivementApiImportVM>();
        //    var qs = new Dictionary<string, string>();
        //    foreach (var item in Request.Query.Keys)
        //    {
        //        qs.Add(item, Request.Query[item]);
        //    }
        //    vm.SetParms(qs);
        //    var data = vm.GenerateTemplate(out string fileName);
        //    return File(data, "application/vnd.ms-excel", fileName);
        //}

        //[ActionDescription("Sys.Import")]
        //[HttpPost("Import")]
        //public ActionResult Import(PurchaseReceivementApiImportVM vm)
        //{
        //    if (vm != null && (vm.ErrorListVM.EntityList.Count > 0 || !vm.BatchSaveData()))
        //    {
        //        return BadRequest(vm.GetErrorJson());
        //    }
        //    else
        //    {
        //        return Ok(vm?.EntityList?.Count ?? 0);
        //    }
        //}


        //[HttpGet("GetBaseOrganizations")]
        //public ActionResult GetBaseOrganizations()
        //{
        //    return Ok(DC.Set<BaseOrganization>().GetSelectListItems(Wtm, x => x.Name));
        //}

        //[HttpGet("GetBaseSuppliers")]
        //public ActionResult GetBaseSuppliers()
        //{
        //    return Ok(DC.Set<BaseSupplier>().GetSelectListItems(Wtm, x => x.Name));
        //}

        #endregion

        [ActionDescription("扫码获取单据")]
        [HttpPost("GetDoc")]
        public IActionResult GetDoc(string docNo)
        {
            ReturnResult<PurchaseReceivementReturn> rr = new ReturnResult<PurchaseReceivementReturn>();
            if (!ModelState.IsValid)
            {
                rr.SetFail(ModelState.GetErrorJson().GetFirstError());
                return Ok(rr);
            }
            if (string.IsNullOrEmpty(docNo))
            {
                rr.SetFail("单据号不能为空");
                return Ok(rr);
            }
            PurchaseReceivementApiVM vm = Wtm.CreateVM<PurchaseReceivementApiVM>();
            rr.Entity = vm.GetDoc(docNo);
            if (!ModelState.IsValid)
            {
                rr.Entity = null;
                rr.SetFail(ModelState.GetErrorJson().GetFirstError());
            }
            return Ok(rr);
        }

        [ActionDescription("单据是否存在")]
        [HttpPost("IsDocExist")]
        public IActionResult IsDocExist(string id)
        {
            ReturnResult rr = new ReturnResult();
            PurchaseReceivementApiVM vm = Wtm.CreateVM<PurchaseReceivementApiVM>();
            if (!vm.IsDocExist(id))
            {
                rr.SetFail("Doc not exist");
            }
            else
            {
                rr.SetSuccess("Doc exist");
            }
            return Ok(rr);
        }
    }
}
