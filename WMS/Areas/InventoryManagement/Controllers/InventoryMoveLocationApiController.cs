using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using WalkingTec.Mvvm.Core;
using WalkingTec.Mvvm.Core.Extensions;
using WalkingTec.Mvvm.Mvc;
using WMS.ViewModel.InventoryManagement.InventoryMoveLocationVMs;
using WMS.Model.InventoryManagement;
using WMS.Model.BaseData;


namespace WMS.Controllers
{
    [Area("InventoryManagement")]
    [AuthorizeJwtWithCookie]
    [ActionDescription("移库单API")]
    [ApiController]
    [Route("api/InventoryMoveLocation")]
    public partial class InventoryMoveLocationApiController : BaseApiController
    {
    }
}
