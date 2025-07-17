using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using WalkingTec.Mvvm.Core;
using WalkingTec.Mvvm.Core.Extensions;
using WMS.Model.PrintManagement;
using WMS.Model;

namespace WMS.ViewModel.PrintManagement.PrintMOVMs
{
    public partial class PrintMOListVM : BasePagedListVM<PrintMO_View, PrintMOSearcher>
    {
        
        protected override List<GridAction> InitGridAction()
        {
            return new List<GridAction>
            {
                //this.MakeAction("PrintMO","Create",@Localizer["Sys.Create"].Value,@Localizer["Sys.Create"].Value,GridActionParameterTypesEnum.SingleIdWithNull,"PrintManagement",800).SetShowInRow(false).SetHideOnToolBar(false).SetIconCls("fa fa-plus"),
                //this.MakeAction("PrintMO","Edit",@Localizer["Sys.Edit"].Value,@Localizer["Sys.Edit"].Value,GridActionParameterTypesEnum.SingleIdWithNull,"PrintManagement",800).SetShowInRow(true).SetHideOnToolBar(true).SetIconCls("fa fa-pencil-square").SetButtonClass("layui-btn-warm"),
                //this.MakeAction("PrintMO","Details",@Localizer["Page.详情"].Value,@Localizer["Page.详情"].Value,GridActionParameterTypesEnum.SingleIdWithNull,"PrintManagement",800).SetShowInRow(true).SetHideOnToolBar(true).SetIconCls("fa fa-info-circle").SetButtonClass("layui-btn-normal"),
                //this.MakeStandardAction("PrintMO", GridActionStandardTypesEnum.SimpleDelete, @Localizer["Sys.Delete"].Value, "PrintManagement", dialogWidth: 800).SetIconCls("fa fa-trash").SetButtonClass("layui-btn-danger"),
                //this.MakeStandardAction("PrintMO", GridActionStandardTypesEnum.SimpleBatchDelete, Localizer["Sys.BatchDelete"].Value, "PrintManagement", dialogWidth: 800).SetIconCls("fa fa-trash").SetButtonClass("layui-btn-danger"),
                //this.MakeAction("PrintMO","BatchEdit",@Localizer["Sys.BatchEdit"].Value,@Localizer["Sys.BatchEdit"].Value,GridActionParameterTypesEnum.MultiIds,"PrintManagement",800).SetShowInRow(false).SetHideOnToolBar(false).SetIconCls("fa fa-pencil-square"),
                //this.MakeAction("PrintMO","Import",@Localizer["Sys.Import"].Value,@Localizer["Sys.Import"].Value,GridActionParameterTypesEnum.SingleIdWithNull,"PrintManagement",800).SetShowInRow(false).SetHideOnToolBar(false).SetIconCls("fa fa-tasks"),
                //this.MakeAction("PrintMO","PrintMOExportExcel",@Localizer["Sys.Export"].Value,@Localizer["Sys.Export"].Value,GridActionParameterTypesEnum.MultiIdWithNull,"PrintManagement").SetShowInRow(false).SetShowDialog(false).SetHideOnToolBar(false).SetIsExport(true).SetIconCls("fa fa-arrow-circle-down"),
            };
        }
 

        protected override IEnumerable<IGridColumn<PrintMO_View>> InitGridHeader()
        {
            return new List<GridColumn<PrintMO_View>>{
                
                this.MakeGridHeader(x => x.PrintMO_CustomerCode).SetTitle(@Localizer["Page.客户编码"].Value),
                this.MakeGridHeader(x => x.PrintMO_OrderWhName).SetTitle(@Localizer["Page.订单存储地点"].Value),
                this.MakeGridHeader(x => x.PrintMO_CustomerSPECS).SetTitle(@Localizer["Page.客户规格型号"].Value),
                this.MakeGridHeader(x => x.PrintMO_Item).SetTitle(@Localizer["Page.料品"].Value),
                this.MakeGridHeader(x => x.PrintMO_Seiban).SetTitle(@Localizer["Page.番号"].Value),
                this.MakeGridHeader(x => x.PrintMO_SeibanRandom).SetTitle(@Localizer["Page.番号随机码"].Value),
                this.MakeGridHeader(x => x.PrintMO_BatchNumber).SetTitle(@Localizer["Page.批号"].Value),
                this.MakeGridHeader(x => x.PrintMO_Qty).SetTitle(@Localizer["Page.数量"].Value),
                this.MakeGridHeader(x => x.PrintMO_DocNo).SetTitle(@Localizer["Page.单号"].Value),
                this.MakeGridHeader(x => x.PrintMO_DocNoChange).SetTitle(@Localizer["Page.单号转换"].Value),
                this.MakeGridHeader(x => x.PrintMO_LocationName).SetTitle(@Localizer["Page.地点"].Value),
                this.MakeGridHeader(x => x.PrintMO_Org).SetTitle(@Localizer["Page.组织"].Value),
                this.MakeGridHeader(x => x.PrintMO_SyncItem).SetTitle(@Localizer["Page.物料同步字段"].Value),
                this.MakeGridHeader(x => x.PrintMO_SyncOrg).SetTitle(@Localizer["Page.组织同步字段"].Value),
                this.MakeGridHeader(x => x.PrintMO_CreateTime).SetTitle(@Localizer["_Admin.CreateTime"].Value),
                this.MakeGridHeader(x => x.PrintMO_UpdateTime).SetTitle(@Localizer["_Admin.UpdateTime"].Value),
                this.MakeGridHeader(x => x.PrintMO_CreateBy).SetTitle(@Localizer["_Admin.CreateBy"].Value),
                this.MakeGridHeader(x => x.PrintMO_UpdateBy).SetTitle(@Localizer["_Admin.UpdateBy"].Value),

                this.MakeGridHeaderAction(width: 200)
            };
        }

        

        public override IOrderedQueryable<PrintMO_View> GetSearchQuery()
        {
            var query = DC.Set<PrintMO>()
                
                .CheckContain(Searcher.CustomerCode, x=>x.CustomerCode)
                .CheckContain(Searcher.OrderWhName, x=>x.OrderWhName)
                .CheckContain(Searcher.CustomerSPECS, x=>x.CustomerSPECS)
                .CheckEqual(Searcher.ItemId, x=>x.ItemId)
                .CheckContain(Searcher.Seiban, x=>x.Seiban)
                .CheckContain(Searcher.SeibanRandom, x=>x.SeibanRandom)
                .CheckContain(Searcher.BatchNumber, x=>x.BatchNumber)
                .CheckEqual(Searcher.Qty, x=>x.Qty)
                .CheckContain(Searcher.DocNo, x=>x.DocNo)
                .CheckContain(Searcher.DocNoChange, x=>x.DocNoChange)
                .CheckContain(Searcher.LocationName, x=>x.LocationName)
                .CheckEqual(Searcher.OrgId, x=>x.OrgId)
                .CheckEqual(Searcher.SyncItem, x=>x.SyncItem)
                .CheckEqual(Searcher.SyncOrg, x=>x.SyncOrg)
                .CheckBetween(Searcher.CreateTime?.GetStartTime(), Searcher.CreateTime?.GetEndTime(), x => x.CreateTime, includeMax: false)
                .CheckBetween(Searcher.UpdateTime?.GetStartTime(), Searcher.UpdateTime?.GetEndTime(), x => x.UpdateTime, includeMax: false)
                .CheckContain(Searcher.CreateBy, x=>x.CreateBy)
                .CheckContain(Searcher.UpdateBy, x=>x.UpdateBy)
                .Select(x => new PrintMO_View
                {
				    ID = x.ID,
                    
                    PrintMO_CustomerCode = x.CustomerCode,
                    PrintMO_OrderWhName = x.OrderWhName,
                    PrintMO_CustomerSPECS = x.CustomerSPECS,
                    PrintMO_Item = x.Item.SourceSystemId,
                    PrintMO_Seiban = x.Seiban,
                    PrintMO_SeibanRandom = x.SeibanRandom,
                    PrintMO_BatchNumber = x.BatchNumber,
                    PrintMO_Qty = x.Qty,
                    PrintMO_DocNo = x.DocNo,
                    PrintMO_DocNoChange = x.DocNoChange,
                    PrintMO_LocationName = x.LocationName,
                    PrintMO_Org = x.Org.SourceSystemId,
                    PrintMO_SyncItem = x.SyncItem,
                    PrintMO_SyncOrg = x.SyncOrg,
                    PrintMO_CreateTime = x.CreateTime,
                    PrintMO_UpdateTime = x.UpdateTime,
                    PrintMO_CreateBy = x.CreateBy,
                    PrintMO_UpdateBy = x.UpdateBy,
                })
                .OrderBy(x => x.ID);
            return query;
        }

        
    }
    public class PrintMO_View: PrintMO
    {
        
        public string PrintMO_CustomerCode { get; set; }
        public string PrintMO_OrderWhName { get; set; }
        public string PrintMO_CustomerSPECS { get; set; }
        public string PrintMO_Item { get; set; }
        public string PrintMO_Seiban { get; set; }
        public string PrintMO_SeibanRandom { get; set; }
        public string PrintMO_BatchNumber { get; set; }
        public decimal? PrintMO_Qty { get; set; }
        public string PrintMO_DocNo { get; set; }
        public string PrintMO_DocNoChange { get; set; }
        public string PrintMO_LocationName { get; set; }
        public string PrintMO_Org { get; set; }
        public long? PrintMO_SyncItem { get; set; }
        public long? PrintMO_SyncOrg { get; set; }
        public DateTime? PrintMO_CreateTime { get; set; }
        public DateTime? PrintMO_UpdateTime { get; set; }
        public string PrintMO_CreateBy { get; set; }
        public string PrintMO_UpdateBy { get; set; }

    }

}