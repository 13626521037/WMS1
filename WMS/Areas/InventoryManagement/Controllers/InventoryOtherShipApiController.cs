using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using WalkingTec.Mvvm.Core;
using WalkingTec.Mvvm.Core.Extensions;
using WalkingTec.Mvvm.Mvc;
using WMS.ViewModel.InventoryManagement.InventoryOtherShipVMs;
using WMS.Model.InventoryManagement;
using WMS.Model.BaseData;
using WMS.Util;


namespace WMS.Controllers
{
    [Area("InventoryManagement")]
    [AuthorizeJwtWithCookie]
    [ActionDescription("其它出库单API")]
    [ApiController]
    [Route("api/InventoryOtherShip")]
	public partial class InventoryOtherShipApiController : BaseApiController
    {
        [ActionDescription("[PDA] 创建WMS其它出库单")]
        [HttpPost("CreateInventoryOtherShip")]
        public ActionResult CreateInventoryOtherShip()//(InventoryInventoryOtherShipCreatePara para)
        {
            ReturnResult rr = new ReturnResult();
            InventoryOtherShipApiVM vm = Wtm.CreateVM<InventoryOtherShipApiVM>();
            //vm.CreateTransferOut(para);
            if (!ModelState.IsValid)
            {
                rr.SetFail(ModelState.GetErrorJson().GetFirstError());
            }
            return Ok(rr);
        }
    }
}
