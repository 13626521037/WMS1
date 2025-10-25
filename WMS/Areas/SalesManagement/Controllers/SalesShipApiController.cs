using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using WalkingTec.Mvvm.Core;
using WalkingTec.Mvvm.Core.Extensions;
using WalkingTec.Mvvm.Mvc;
using WMS.Model;
using WMS.Model.BaseData;
using WMS.Model.SalesManagement;
using WMS.Util;
using WMS.ViewModel.SalesManagement.SalesShipVMs;


namespace WMS.Controllers
{
    [Area("SalesManagement")]
    [AuthorizeJwtWithCookie]
    [ActionDescription("出货单")]
    [ApiController]
    [Route("api/SalesShip")]
    public partial class SalesShipApiController : BaseApiController
    {
        [ActionDescription("创建单据（ERP调用）")]
        [HttpPost("Create")]
        public IActionResult Create(SalesShip entity)
        {
            ReturnResult rr = new ReturnResult();
            if (entity == null)
            {
                rr.SetFail("参数不能为空");
                return Ok(rr);
            }
            SalesShipApiVM vm = Wtm.CreateVM<SalesShipApiVM>();
            vm.Create(entity);
            if (!ModelState.IsValid)
            {
                rr.SetFail(ModelState.GetErrorJson().GetFirstError());
            }
            return Ok(rr);
        }

        [ActionDescription("单据是否存在")]
        [HttpPost("IsDocExist")]
        public IActionResult IsDocExist(string id)
        {
            ReturnResult rr = new ReturnResult();
            SalesShipApiVM vm = Wtm.CreateVM<SalesShipApiVM>();
            if (!vm.IsDocExist(id))
            {
                rr.SetFail("Doc not exist");
            }
            else
            {
                rr.SetSuccess(ModelState.GetErrorJson().GetFirstError());
            }
            return Ok(rr);
        }
    }
}
