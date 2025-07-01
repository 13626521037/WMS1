using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using WalkingTec.Mvvm.Core;
using WalkingTec.Mvvm.Core.Extensions;
using WalkingTec.Mvvm.Mvc;
using WMS.ViewModel.InventoryManagement.InventoryTransferInVMs;
using WMS.Model.InventoryManagement;
using WMS.Model.BaseData;
using WMS.Model;
using WMS.Util;


namespace WMS.Controllers
{
    [Area("InventoryManagement")]
    [AuthorizeJwtWithCookie]
    [ActionDescription("调入单API")]
    [ApiController]
    [Route("api/InventoryTransferIn")]
	public partial class InventoryTransferInApiController : BaseApiController
    {
        [ActionDescription("调入单获取来源调出单")]
        [HttpPost("GetTransferOutForTransferIn")]
        public IActionResult GetTransferOutForTransferIn(string docNo)
        {
            ReturnResult<GetTransferOutForTransferInResult> rr = new ReturnResult<GetTransferOutForTransferInResult>();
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
            InventoryTransferInApiVM vm = Wtm.CreateVM<InventoryTransferInApiVM>();
            rr.Entity = vm.GetTransferOutForTransferIn(docNo);
            if (!ModelState.IsValid)
            {
                rr.Entity = null;
                rr.SetFail(ModelState.GetErrorJson().GetFirstError());
            }
            var ret = Ok(rr);
            return ret;
        }

        [ActionDescription("创建调入单")]
        [HttpPost("CreateTransferIn")]
        public ActionResult CreateTransferIn(CreateTransferInPara para)
        {
            ModelState.Clear();
            ReturnResult rr = new ReturnResult();
            InventoryTransferInApiVM vm = Wtm.CreateVM<InventoryTransferInApiVM>();
            vm.CreateTransferIn(para);
            if (!ModelState.IsValid)
            {
                rr.SetFail(ModelState.GetErrorJson().GetFirstError());
            }
            return Ok(rr);
        }
    }
}
