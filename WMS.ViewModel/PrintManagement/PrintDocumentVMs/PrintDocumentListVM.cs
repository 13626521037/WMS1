using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using WalkingTec.Mvvm.Core;
using WalkingTec.Mvvm.Core.Extensions;
using WMS.Model.PrintManagement;
using WMS.Model;

namespace WMS.ViewModel.PrintManagement.PrintDocumentVMs
{
    public partial class PrintDocumentListVM : BasePagedListVM<PrintDocument_View, PrintDocumentSearcher>
    {
        
        protected override List<GridAction> InitGridAction()
        {
            return new List<GridAction>
            {
                //this.MakeAction("PrintDocument","Create",@Localizer["Sys.Create"].Value,@Localizer["Sys.Create"].Value,GridActionParameterTypesEnum.SingleIdWithNull,"PrintManagement",800).SetShowInRow(false).SetHideOnToolBar(false).SetIconCls("fa fa-plus"),
                //this.MakeAction("PrintDocument","Edit",@Localizer["Sys.Edit"].Value,@Localizer["Sys.Edit"].Value,GridActionParameterTypesEnum.SingleIdWithNull,"PrintManagement",800).SetShowInRow(true).SetHideOnToolBar(true).SetIconCls("fa fa-pencil-square").SetButtonClass("layui-btn-warm"),
                //this.MakeAction("PrintDocument","Details",@Localizer["Page.详情"].Value,@Localizer["Page.详情"].Value,GridActionParameterTypesEnum.SingleIdWithNull,"PrintManagement",800).SetShowInRow(true).SetHideOnToolBar(true).SetIconCls("fa fa-info-circle").SetButtonClass("layui-btn-normal"),
                //this.MakeStandardAction("PrintDocument", GridActionStandardTypesEnum.SimpleDelete, @Localizer["Sys.Delete"].Value, "PrintManagement", dialogWidth: 800).SetIconCls("fa fa-trash").SetButtonClass("layui-btn-danger"),
                //this.MakeStandardAction("PrintDocument", GridActionStandardTypesEnum.SimpleBatchDelete, Localizer["Sys.BatchDelete"].Value, "PrintManagement", dialogWidth: 800).SetIconCls("fa fa-trash").SetButtonClass("layui-btn-danger"),
                //this.MakeAction("PrintDocument","BatchEdit",@Localizer["Sys.BatchEdit"].Value,@Localizer["Sys.BatchEdit"].Value,GridActionParameterTypesEnum.MultiIds,"PrintManagement",800).SetShowInRow(false).SetHideOnToolBar(false).SetIconCls("fa fa-pencil-square"),
                //this.MakeAction("PrintDocument","Import",@Localizer["Sys.Import"].Value,@Localizer["Sys.Import"].Value,GridActionParameterTypesEnum.SingleIdWithNull,"PrintManagement",800).SetShowInRow(false).SetHideOnToolBar(false).SetIconCls("fa fa-tasks"),
                //this.MakeAction("PrintDocument","PrintDocumentExportExcel",@Localizer["Sys.Export"].Value,@Localizer["Sys.Export"].Value,GridActionParameterTypesEnum.MultiIdWithNull,"PrintManagement").SetShowInRow(false).SetShowDialog(false).SetHideOnToolBar(false).SetIsExport(true).SetIconCls("fa fa-arrow-circle-down"),
            };
        }
 

        protected override IEnumerable<IGridColumn<PrintDocument_View>> InitGridHeader()
        {
            return new List<GridColumn<PrintDocument_View>>{
                
                this.MakeGridHeader(x => x.PrintDocument_DocNo, width: 120).SetTitle(@Localizer["Page.单号"].Value),
                this.MakeGridHeader(x => x.PrintDocument_DocLineNo, width: 80).SetTitle(@Localizer["Sys.RowIndex"].Value),
                this.MakeGridHeader(x => x.PrintDocument_ItemID).SetTitle(@Localizer["Page.料品ID"].Value).SetHide(),
                this.MakeGridHeader(x => x.PrintDocument_ItemCode, width: 120).SetTitle(@Localizer["Page.料号"].Value),
                this.MakeGridHeader(x => x.PrintDocument_ItemName, width: 140).SetTitle(@Localizer["Page.品名"].Value),
                this.MakeGridHeader(x => x.PrintDocument_SPECS, width: 140).SetTitle(@Localizer["Page.规格"].Value),
                this.MakeGridHeader(x => x.PrintDocument_Description).SetTitle(@Localizer["Page.描述"].Value),
                this.MakeGridHeader(x => x.PrintDocument_UnitName, width: 80).SetTitle(@Localizer["Page.单位"].Value),
                this.MakeGridHeader(x => x.PrintDocument_Qty, width: 90).SetTitle(@Localizer["Page.数量"].Value),
                this.MakeGridHeader(x => x.PrintDocument_ReceivedQty, width: 90).SetTitle(@Localizer["Page.已收数量"].Value),
                this.MakeGridHeader(x => x.PrintDocument_ValidQty, width: 90).SetTitle(@Localizer["Page.可操作数"].Value),
                this.MakeGridHeader(x => x.PrintDocument_Seiban, width: 110).SetTitle(@Localizer["Page.番号"].Value),
                this.MakeGridHeader(x => x.PrintDocument_SeibanRandom, width: 110).SetTitle(@Localizer["Page.番号随机码"].Value),
                //this.MakeGridHeader(x => x.PrintDocument_CreateTime).SetTitle(@Localizer["_Admin.CreateTime"].Value),
                //this.MakeGridHeader(x => x.PrintDocument_UpdateTime).SetTitle(@Localizer["_Admin.UpdateTime"].Value),
                //this.MakeGridHeader(x => x.PrintDocument_CreateBy).SetTitle(@Localizer["_Admin.CreateBy"].Value),
                //this.MakeGridHeader(x => x.PrintDocument_UpdateBy).SetTitle(@Localizer["_Admin.UpdateBy"].Value),

                this.MakeGridHeaderAction(width: 100)
            };
        }

        

        public override IOrderedQueryable<PrintDocument_View> GetSearchQuery()
        {
            var query = DC.Set<PrintDocument>()
                
                .CheckContain(Searcher.DocNo, x=>x.DocNo)
                .CheckEqual(Searcher.DocLineNo, x=>x.DocLineNo)
                .CheckEqual(Searcher.ItemID, x=>x.ItemID)
                .CheckContain(Searcher.ItemCode, x=>x.ItemCode)
                .CheckContain(Searcher.UnitName, x=>x.UnitName)
                .CheckEqual(Searcher.Qty, x=>x.Qty)
                .CheckEqual(Searcher.ReceivedQty, x=>x.ReceivedQty)
                .CheckEqual(Searcher.ValidQty, x=>x.ValidQty)
                .CheckContain(Searcher.Seiban, x=>x.Seiban)
                .CheckContain(Searcher.SeibanRandom, x=>x.SeibanRandom)
                .CheckBetween(Searcher.CreateTime?.GetStartTime(), Searcher.CreateTime?.GetEndTime(), x => x.CreateTime, includeMax: false)
                .CheckBetween(Searcher.UpdateTime?.GetStartTime(), Searcher.UpdateTime?.GetEndTime(), x => x.UpdateTime, includeMax: false)
                .CheckContain(Searcher.CreateBy, x=>x.CreateBy)
                .CheckContain(Searcher.UpdateBy, x=>x.UpdateBy)
                .Select(x => new PrintDocument_View
                {
				    ID = x.ID,
                    
                    PrintDocument_DocNo = x.DocNo,
                    PrintDocument_DocLineNo = x.DocLineNo,
                    PrintDocument_ItemID = x.ItemID,
                    PrintDocument_ItemCode = x.ItemCode,
                    PrintDocument_ItemName = x.ItemName,
                    PrintDocument_SPECS = x.SPECS,
                    PrintDocument_Description = x.Description,
                    PrintDocument_UnitName = x.UnitName,
                    PrintDocument_Qty = x.Qty,
                    PrintDocument_ReceivedQty = x.ReceivedQty,
                    PrintDocument_ValidQty = x.ValidQty,
                    PrintDocument_Seiban = x.Seiban,
                    PrintDocument_SeibanRandom = x.SeibanRandom,
                    PrintDocument_CreateTime = x.CreateTime,
                    PrintDocument_UpdateTime = x.UpdateTime,
                    PrintDocument_CreateBy = x.CreateBy,
                    PrintDocument_UpdateBy = x.UpdateBy,
                })
                .OrderBy(x => x.ID);
            return query;
        }

        
    }
    public class PrintDocument_View: PrintDocument
    {
        
        public string PrintDocument_DocNo { get; set; }
        public int? PrintDocument_DocLineNo { get; set; }
        public long? PrintDocument_ItemID { get; set; }
        public string PrintDocument_ItemCode { get; set; }
        public string PrintDocument_ItemName { get; set; }
        public string PrintDocument_SPECS { get; set; }
        public string PrintDocument_Description { get; set; }
        public string PrintDocument_UnitName { get; set; }
        public decimal? PrintDocument_Qty { get; set; }
        public decimal? PrintDocument_ReceivedQty { get; set; }
        public decimal? PrintDocument_ValidQty { get; set; }
        public string PrintDocument_Seiban { get; set; }
        public string PrintDocument_SeibanRandom { get; set; }
        public DateTime? PrintDocument_CreateTime { get; set; }
        public DateTime? PrintDocument_UpdateTime { get; set; }
        public string PrintDocument_CreateBy { get; set; }
        public string PrintDocument_UpdateBy { get; set; }

    }

}