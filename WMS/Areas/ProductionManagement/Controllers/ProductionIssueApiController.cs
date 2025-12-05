using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using WalkingTec.Mvvm.Core;
using WalkingTec.Mvvm.Core.Extensions;
using WalkingTec.Mvvm.Mvc;
using WMS.ViewModel.ProductionManagement.ProductionIssueVMs;
using WMS.Model.ProductionManagement;
using WMS.Model.BaseData;
using WMS.Model;
using WMS.Util;


namespace WMS.Controllers
{
    [Area("ProductionManagement")]
    [AuthorizeJwtWithCookie]
    [ActionDescription("生产领料单")]
    [ApiController]
    [Route("api/ProductionIssue")]
    public partial class ProductionIssueApiController : BaseApiController
    {
        [ActionDescription("创建单据（ERP调用）")]
        [HttpPost("Create")]
        public IActionResult Create(ProductionIssue entity)
        {
            ReturnResult rr = new ReturnResult();
            if (entity == null)
            {
                rr.SetFail("参数不能为空");
                return Ok(rr);
            }
            ProductionIssueApiVM vm = Wtm.CreateVM<ProductionIssueApiVM>();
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
            ProductionIssueApiVM vm = Wtm.CreateVM<ProductionIssueApiVM>();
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
