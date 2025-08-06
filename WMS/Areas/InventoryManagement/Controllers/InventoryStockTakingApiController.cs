using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using WalkingTec.Mvvm.Core;
using WalkingTec.Mvvm.Core.Extensions;
using WalkingTec.Mvvm.Mvc;
using WMS.ViewModel.InventoryManagement.InventoryStockTakingVMs;
using WMS.Model.InventoryManagement;
using WMS.Model;
using WMS.Model.BaseData;


namespace WMS.Controllers
{
    [Area("InventoryManagement")]
    [AuthorizeJwtWithCookie]
    [ActionDescription("盘点单API")]
    [ApiController]
    [Route("api/InventoryStockTaking")]
    public partial class InventoryStockTakingApiController : BaseApiController
    {
        

    }
}
