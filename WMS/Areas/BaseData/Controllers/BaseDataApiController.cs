using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using WalkingTec.Mvvm.Core;
using WalkingTec.Mvvm.Mvc;
using WMS.Model.BaseData;
using WMS.Util;
using WMS.ViewModel.BaseData.BaseSysParaVMs;

namespace WMS.Areas.BaseData.Controllers
{
    [Area("BaseData")]
    [AuthorizeJwtWithCookie]
    [ActionDescription("基础信息API")]
    [ApiController]
    [Route("api/BaseData")]
    public class BaseDataApiController : BaseApiController
    {
        // 基础信息API类：获取存储地点、库区、库位等信息

        /// <summary>
        /// 获取存储地点列表
        /// </summary>
        /// <returns></returns>
        [HttpPost("GetListWh")]
        [ActionDescription("获取存储地点列表")]
        public ActionResult GetListWh()
        {
            // 进行类型转换，是为了节省流量
            ReturnResult<List<BaseWareHoustReturn>> rr = new ReturnResult<List<BaseWareHoustReturn>>();
            List<BaseWareHouse> whs = DC.Set<BaseWareHouse>()
                .Where(x => x.IsEffective == Model.EffectiveEnum.Effective && x.IsValid)
                .AsNoTracking()
                .Select(x => new BaseWareHouse
                {
                    ID = x.ID,
                    Name = x.Name,
                    Code = x.Code,
                    OrganizationId = x.OrganizationId,
                })
                .ToList();
            List<BaseWareHoustReturn> whrs = new List<BaseWareHoustReturn>();
            foreach (var wh in whs)
            {
                BaseWareHoustReturn whr = new BaseWareHoustReturn();
                whr.ID = wh.ID;
                whr.Name = wh.Name;
                whr.Code = wh.Code;
                whr.OrgId = wh.OrganizationId;
                whrs.Add(whr);
            }
            rr.Entity = whrs;
            return Ok(rr);
        }

        /// <summary>
        /// 获取库区列表
        /// </summary>
        /// <param name="whid">存储地点ID</param>
        /// <returns></returns>
        [HttpPost("GetListWhArea")]
        [ActionDescription("获取库区列表")]
        public ActionResult GetListWhArea(string whId)
        {
            // 进行类型转换，是为了节省流量
            ReturnResult<List<BaseWhAreaReturn>> rr = new ReturnResult<List<BaseWhAreaReturn>>();
            Guid id = Guid.Empty;
            if (!string.IsNullOrEmpty(whId))
            {
                Guid.TryParse(whId, out id);
                if (id == Guid.Empty)
                {
                    rr.SetFail("存储地点ID不正确");
                    return Ok(rr);
                }
            }
            List<BaseWhArea> areas = DC.Set<BaseWhArea>()
                .Where(x => x.IsEffective == Model.EffectiveEnum.Effective && (id == Guid.Empty || x.WareHouseId == id))
                .AsNoTracking()
                .Select(x => new BaseWhArea
                 {
                     ID = x.ID,
                     Name = x.Name,
                     Code = x.Code,
                     WareHouseId = x.WareHouseId
                 })
                .ToList();
            List<BaseWhAreaReturn> arears = new List<BaseWhAreaReturn>();
            foreach (var area in areas)
            {
                BaseWhAreaReturn arear = new BaseWhAreaReturn();
                arear.ID = area.ID;
                arear.Name = area.Name;
                arear.Code = area.Code;
                arear.WareHouseId = area.WareHouseId;
                arears.Add(arear);
            }
            rr.Entity = arears;
            return Ok(rr);
        }

        /// <summary>
        /// 获取库位列表
        /// </summary>
        /// <param name="areaId">库区ID</param>
        /// <returns></returns>
        [HttpPost("GetListWhLocation")]
        [ActionDescription("获取库位列表")]
        public ActionResult GetListWhLocation(string areaId)
        {
            // 进行类型转换，是为了节省流量
            ReturnResult<List<BaseWhLocationReturn>> rr = new ReturnResult<List<BaseWhLocationReturn>>();
            Guid id = Guid.Empty;
            if (!string.IsNullOrEmpty(areaId))
            {
                Guid.TryParse(areaId, out id);
                if (id == Guid.Empty)
                {
                    rr.SetFail("库区ID不正确");
                    return Ok(rr);
                }
            }
            List<BaseWhLocation> locations = DC.Set<BaseWhLocation>()
                .Where(x => x.IsEffective == Model.EffectiveEnum.Effective && (id == Guid.Empty || x.WhAreaId == id))
                .AsNoTracking()
                .Select(x => new BaseWhLocation
                 {
                     ID = x.ID,
                     Name = x.Name,
                     Code = x.Code,
                     WhAreaId = x.WhAreaId
                 })
                .ToList();
            List<BaseWhLocationReturn> locs = new List<BaseWhLocationReturn>();
            foreach (var location in locations)
            {
                BaseWhLocationReturn loc = new BaseWhLocationReturn();
                loc.ID = location.ID;
                loc.Name = location.Name;
                loc.Code = location.Code;
                loc.WhAreaId = location.WhAreaId;
                locs.Add(loc);
            }
            rr.Entity = locs;
            return Ok(rr);
        }

        /// <summary>
        /// 通过编码获取库位信息
        /// </summary>
        /// <param name="code">库位编码</param>
        /// <returns></returns>
        [HttpPost("GetLocationByCode")]
        [ActionDescription("通过编码获取库位信息")]
        public ActionResult GetLocationByCode(string code)
        {
            ReturnResult<BaseWhLocation> rr = new ReturnResult<BaseWhLocation>();
            if (string.IsNullOrEmpty(code))
            {
                rr.SetFail("库位编码不能为空");
                return Ok(rr);
            }
            BaseWhLocation location = DC.Set<BaseWhLocation>()
                .Where(x => x.Code.ToLower().Equals(code.ToLower()))
                .AsNoTracking()
                .FirstOrDefault();
            if (location == null)
            {
                rr.SetFail("库位不存在");
                return Ok(rr);
            }
            if (location.IsEffective != Model.EffectiveEnum.Effective)
            {
                rr.SetFail("库位已失效");
            }
            else
            {
                rr.Entity = location;
            }
            return Ok(rr);
        }

        /// <summary>
        /// 获取APP配置信息
        /// </summary>
        /// <returns></returns>
        [Public]
        [HttpPost("GetAppConfig")]
        [ActionDescription("获取APP配置信息")]
        public ActionResult GetAppConfig()
        {
            ReturnResult<object> rr = new ReturnResult<object>();
            var vm = Wtm.CreateVM<BaseSysParaVM>();
            string Address = vm.GetParaValue("AppAddress");
            string Version = vm.GetParaValue("AppVersion");
            if (string.IsNullOrEmpty(Address) || string.IsNullOrEmpty(Version))
            {
                rr.SetFail("系统配置信息错误。请联系管理员检查参数AppAddress、AppVersion");
            }
            else
            {
                rr.Entity = new { Address, Version };
            }
            return Ok(rr);
        }
    }
}
