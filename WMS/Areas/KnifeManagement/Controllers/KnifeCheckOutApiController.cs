using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using WalkingTec.Mvvm.Core;
using WalkingTec.Mvvm.Core.Extensions;
using WalkingTec.Mvvm.Mvc;
using WMS.ViewModel.KnifeManagement.KnifeCheckOutVMs;
using WMS.Model.KnifeManagement;
using WMS.Model;
using System.Threading.Tasks;
using WMS.Model.BaseData;
using Microsoft.EntityFrameworkCore;
using DotLiquid.Tags;


namespace WMS.Controllers
{
    [Area("KnifeManagement")]
    [AuthorizeJwt]
    [ActionDescription("刀具管理")]
    [ApiController]
    [Route("api/KnifeCheckOut")]
	public partial class KnifeCheckOutApiController : BaseApiController
    {
        #region api接口自带方法
        [ActionDescription("Sys.Search")]
        [HttpPost("Search")]
		public IActionResult Search(KnifeCheckOutApiSearcher searcher)
        {
            if (ModelState.IsValid)
            {
                var vm = Wtm.CreateVM<KnifeCheckOutApiListVM>(passInit: true);
                vm.Searcher = searcher;
                return Content(vm.GetJson());
            }
            else
            {
                return BadRequest(ModelState.GetErrorJson());
            }
        }

        [ActionDescription("Sys.Get")]
        [HttpGet("{id}")]
        public KnifeCheckOutApiVM Get(string id)
        {
            var vm = Wtm.CreateVM<KnifeCheckOutApiVM>(id);
            return vm;
        }

        [ActionDescription("Sys.Create")]
        [HttpPost("Add")]
        public IActionResult Add(KnifeCheckOutApiVM vm)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState.GetErrorJson());
            }
            else
            {
                vm.DoAdd();
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState.GetErrorJson());
                }
                else
                {
                    return Ok(vm.Entity);
                }
            }

        }

        [ActionDescription("Sys.Edit")]
        [HttpPut("Edit")]
        public IActionResult Edit(KnifeCheckOutApiVM vm)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState.GetErrorJson());
            }
            else
            {
                vm.DoEdit(false);
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState.GetErrorJson());
                }
                else
                {
                    return Ok(vm.Entity);
                }
            }
        }

		[HttpPost("BatchDelete")]
        [ActionDescription("Sys.Delete")]
        public IActionResult BatchDelete(string[] ids)
        {
            var vm = Wtm.CreateVM<KnifeCheckOutApiBatchVM>();
            if (ids != null && ids.Count() > 0)
            {
                vm.Ids = ids;
            }
            else
            {
                return Ok();
            }
            if (!ModelState.IsValid || !vm.DoBatchDelete())
            {
                return BadRequest(ModelState.GetErrorJson());
            }
            else
            {
                return Ok(ids.Count());
            }
        }


        [ActionDescription("Sys.Export")]
        [HttpPost("ExportExcel")]
        public IActionResult ExportExcel(KnifeCheckOutApiSearcher searcher)
        {
            var vm = Wtm.CreateVM<KnifeCheckOutApiListVM>();
            vm.Searcher = searcher;
            vm.SearcherMode = ListVMSearchModeEnum.Export;
            return vm.GetExportData();
        }

        [ActionDescription("Sys.CheckExport")]
        [HttpPost("ExportExcelByIds")]
        public IActionResult ExportExcelByIds(string[] ids)
        {
            var vm = Wtm.CreateVM<KnifeCheckOutApiListVM>();
            if (ids != null && ids.Count() > 0)
            {
                vm.Ids = new List<string>(ids);
                vm.SearcherMode = ListVMSearchModeEnum.CheckExport;
            }
            return vm.GetExportData();
        }

        [ActionDescription("Sys.DownloadTemplate")]
        [HttpGet("GetExcelTemplate")]
        public IActionResult GetExcelTemplate()
        {
            var vm = Wtm.CreateVM<KnifeCheckOutApiImportVM>();
            var qs = new Dictionary<string, string>();
            foreach (var item in Request.Query.Keys)
            {
                qs.Add(item, Request.Query[item]);
            }
            vm.SetParms(qs);
            var data = vm.GenerateTemplate(out string fileName);
            return File(data, "application/vnd.ms-excel", fileName);
        }

        [ActionDescription("Sys.Import")]
        [HttpPost("Import")]
        public ActionResult Import(KnifeCheckOutApiImportVM vm)
        {
            if (vm!=null && (vm.ErrorListVM.EntityList.Count > 0 || !vm.BatchSaveData()))
            {
                return BadRequest(vm.GetErrorJson());
            }
            else
            {
                return Ok(vm?.EntityList?.Count ?? 0);
            }
        }

        #endregion


        #region 刀具领用操作 相关接口
        [ActionDescription("获取所有生产部门")]
        [HttpPost("GetProductDept")]
        public ActionResult GetProductDept()
        {
            var deptsList = DC.Set<BaseDepartment>().AsNoTracking().
                Where(x => x.IsEffective == EffectiveEnum.Effective && x.Organization.Code.Equals("0300")).ToList();
            return Ok(deptsList);
        }
        [ActionDescription("获取指定部门下的业务员")]
        [HttpPost("GetOperatorsByDept")]
        public ActionResult GetOperatorsByDept(string deptID)
        {
            var dept = DC.Set<BaseDepartment>().AsNoTracking().
                FirstOrDefault(x => x.ID.ToString() == deptID);
            if(dept is null)
            {
                return BadRequest("未找到部门 请检查");
            }
            var operatorsList = DC.Set<BaseDepartment>().AsNoTracking().
                Where(x => x.IsEffective == EffectiveEnum.Effective && x.Organization.Code.Equals("0300")).ToList();
            return Ok(operatorsList);
        }
        [ActionDescription("通过条码获取刀具信息")]
        [HttpPost("GetKnifesByBar")]
        public ActionResult GetKnifesByBar(bool isNew, string bar)
        {
            if (isNew)
            {
                //新刀 通过条码找库存表  找到之后获取对应的料品信息 返回
                var knife = DC.Set<BaseInventory>().AsNoTracking().
                    Where(x => x.SerialNumber.Equals(bar)).
                    Select(x => x.ItemMaster).
                    FirstOrDefault( );
                if (knife is null)
                {
                    return BadRequest("库存表中不存在此刀条码 请检查");
                }
                return Ok(knife);
            }
            else if (!isNew)
            {
                //老刀 通过刀id找刀具表  获取对应的料品信息 返回
                var knife = DC.Set<Knife>().AsNoTracking().
                    Select(x=>x).
                    Where(x => x.ID.ToString().Equals(bar)).FirstOrDefault();
                if (knife is null)
                {
                    return BadRequest("台账中中不存在此刀刀号 请检查");
                }
                return Ok(knife);
            }
            return BadRequest("未知错误");
        }




        [ActionDescription("刀具领用")]
        [HttpPost("KnifeCheckOut")]
        public async Task<ActionResult> KnifeCheckOut(KnifeCheckOutInputInfo info)
        {
            //先根据传上来的领用单参数进行初始化操作   将其中的新刀做入库操作 然后构建vm的entity  
            //进行领用单的创建与审核
            var tran = DC.Database.BeginTransaction();
            try
            {
                KnifeCheckOutVM vm = Wtm.CreateVM<KnifeCheckOutVM>();
                InitVMByCheckOutInputInfo(vm, info);
                if (!ModelState.IsValid)
                {
                    await tran.RollbackAsync();
                    return BadRequest(error: $"初始化vm失败 请检查提交参数:{ModelState.GetErrorJson().GetFirstError()}");
                }
                await vm.DoAddAsync();
                if (!vm.MSD.IsValid)
                {
                    await tran.RollbackAsync();
                    return BadRequest(error: $"新增领用单操作失败{ModelState.GetErrorJson().GetFirstError()}");
                }
                //await vm.DoApprovedAsync();
                if (!vm.MSD.IsValid)
                {
                    await tran.RollbackAsync();
                    return BadRequest(error: $"审核领用单操作失败{ModelState.GetErrorJson().GetFirstError()}");
                }
                await DC.SaveChangesAsync();
                await tran.CommitAsync();
                return Ok((true, $"成功领用,影响刀具数:{vm.Entity.KnifeCheckOutLine_KnifeCheckOut.Count}把"));

            }
            catch
            {
                await tran.RollbackAsync();
                return BadRequest((true, "领用失败:" + ModelState.GetErrorJson().GetFirstError()));
            }



        }



        #endregion


        #region 接口自定义参数
        //刀具领用传入参数
        public class KnifeCheckOutInputInfo
        {
            public string HandledBy { get; set; }
            public string CheckOutBy { get; set; }
            public KnifeCheckOutTypeEnum CheckOutType { get; set; }
            public List<InputInfo_Knife> Knifes { get; set; }

        }
        //传入参数_刀具
        public class InputInfo_Knife
        {
            public bool IsNew { get; set; }
            public string KnifeId { get; set; }
            public string Serial { get; set; }


        }
        //领用VM初始化
        [NonAction]
        public void InitVMByCheckOutInputInfo(KnifeCheckOutVM vm, KnifeCheckOutInputInfo info) //只会在接口中被调用 不会单独被调用 无需事务
        {
            //刀具领用数据初始化处理检验   通过后并将其中的新刀入台账变成老刀  和老刀一起写入vm之中
           /* try
            {
                //校验 参数非空 
                if (info is null || string.IsNullOrEmpty(info.CheckOutBy) || string.IsNullOrEmpty(info.HandledBy) || info.Knifes == null || info.Knifes.Count == 0)
                {
                    ModelState.AddModelError("", "传入参数不足 请检查");
                    return;
                }
                //校验通过开始初始化
                DateTime currentTime = DateTime.Now;
                //初始化领用单
                vm.Entity.HandledBy = info.HandledBy;
                vm.Entity.CheckOutBy = info.CheckOutBy;
                vm.Entity.Status = OrderStatusEnum.Open;
                vm.Entity.DocNo = "领用单单号" + currentTime.ToString("MM-dd-HH-mm-ss");
                vm.Entity.DocType = info.CheckOutType;
                vm.Entity.CheckOutLine_CheckOut = new List<CheckOutLine>();
                //遍历刀具
                foreach (var tempKnife in info.Knifes)
                {
                    //老刀  塞list里
                    if (!tempKnife.IsNew)
                    {
                        var tempCheckOutLine = new CheckOutLine();
                        tempCheckOutLine.CheckOutKnifeId = Guid.Parse(tempKnife.KnifeId);
                        vm.Entity.CheckOutLine_CheckOut.Add(tempCheckOutLine);
                    }
                    else if (tempKnife.IsNew)//新刀
                    {
                        //wms库存 序列号 调用  减少库存
                        //u9 创建并审核杂发单
                        //新建刀具 塞到list里

                    }
                }
                if (ModelState.IsValid) // msd校验通过
                {
                    return;
                }
                else
                {
                    ModelState.AddModelError("", "校验不通过 领用单传入参数初始化VM失败");
                    return;
                }

            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"领用单传入参数初始化VM出现异常: {ex.Message} ");
                return;
            }*/
        }

        #endregion

    }
}
