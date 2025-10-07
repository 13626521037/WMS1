using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using WalkingTec.Mvvm.Core;
using WalkingTec.Mvvm.Core.Extensions;
using WMS.Model.PurchaseManagement;
using WMS.Model;

namespace WMS.ViewModel.PurchaseManagement.PurchaseOutsourcingIssueVMs
{
    public partial class PurchaseOutsourcingIssueListVM : BasePagedListVM<PurchaseOutsourcingIssue_View, PurchaseOutsourcingIssueSearcher>
    {
        
        protected override List<GridAction> InitGridAction()
        {
            return new List<GridAction>
            {
                this.MakeAction("PurchaseOutsourcingIssue","Create",@Localizer["Sys.Create"].Value,@Localizer["Sys.Create"].Value,GridActionParameterTypesEnum.SingleIdWithNull,"PurchaseManagement",800).SetShowInRow(false).SetHideOnToolBar(false).SetIconCls("fa fa-plus"),
                this.MakeAction("PurchaseOutsourcingIssue","Edit",@Localizer["Sys.Edit"].Value,@Localizer["Sys.Edit"].Value,GridActionParameterTypesEnum.SingleIdWithNull,"PurchaseManagement",800).SetShowInRow(true).SetHideOnToolBar(true).SetIconCls("fa fa-pencil-square").SetButtonClass("layui-btn-warm"),
                this.MakeAction("PurchaseOutsourcingIssue","Details",@Localizer["Page.详情"].Value,@Localizer["Page.详情"].Value,GridActionParameterTypesEnum.SingleIdWithNull,"PurchaseManagement",800).SetShowInRow(true).SetHideOnToolBar(true).SetIconCls("fa fa-info-circle").SetButtonClass("layui-btn-normal"),
                this.MakeStandardAction("PurchaseOutsourcingIssue", GridActionStandardTypesEnum.SimpleDelete, @Localizer["Sys.Delete"].Value, "PurchaseManagement", dialogWidth: 800).SetIconCls("fa fa-trash").SetButtonClass("layui-btn-danger"),
                this.MakeStandardAction("PurchaseOutsourcingIssue", GridActionStandardTypesEnum.SimpleBatchDelete, Localizer["Sys.BatchDelete"].Value, "PurchaseManagement", dialogWidth: 800).SetIconCls("fa fa-trash").SetButtonClass("layui-btn-danger"),
                this.MakeAction("PurchaseOutsourcingIssue","BatchEdit",@Localizer["Sys.BatchEdit"].Value,@Localizer["Sys.BatchEdit"].Value,GridActionParameterTypesEnum.MultiIds,"PurchaseManagement",800).SetShowInRow(false).SetHideOnToolBar(false).SetIconCls("fa fa-pencil-square"),
                this.MakeAction("PurchaseOutsourcingIssue","Import",@Localizer["Sys.Import"].Value,@Localizer["Sys.Import"].Value,GridActionParameterTypesEnum.SingleIdWithNull,"PurchaseManagement",800).SetShowInRow(false).SetHideOnToolBar(false).SetIconCls("fa fa-tasks"),
                this.MakeAction("PurchaseOutsourcingIssue","PurchaseOutsourcingIssueExportExcel",@Localizer["Sys.Export"].Value,@Localizer["Sys.Export"].Value,GridActionParameterTypesEnum.MultiIdWithNull,"PurchaseManagement").SetShowInRow(false).SetShowDialog(false).SetHideOnToolBar(false).SetIsExport(true).SetIconCls("fa fa-arrow-circle-down"),
            };
        }
 

        protected override IEnumerable<IGridColumn<PurchaseOutsourcingIssue_View>> InitGridHeader()
        {
            return new List<GridColumn<PurchaseOutsourcingIssue_View>>{
                
                this.MakeGridHeader(x => x.PurchaseOutsourcingIssue_CreatePerson).SetTitle(@Localizer["Page.ERP提交人"].Value),
                this.MakeGridHeader(x => x.PurchaseOutsourcingIssue_Organization).SetTitle(@Localizer["Page.组织"].Value),
                this.MakeGridHeader(x => x.PurchaseOutsourcingIssue_BusinessDate).SetTitle(@Localizer["Page.业务日期"].Value),
                this.MakeGridHeader(x => x.PurchaseOutsourcingIssue_SubmitDate).SetTitle(@Localizer["_Admin.CreateTime"].Value),
                this.MakeGridHeader(x => x.PurchaseOutsourcingIssue_DocNo).SetTitle(@Localizer["Page.单号"].Value),
                this.MakeGridHeader(x => x.PurchaseOutsourcingIssue_DocType).SetTitle(@Localizer["Page.单据类型"].Value),
                this.MakeGridHeader(x => x.PurchaseOutsourcingIssue_Supplier).SetTitle(@Localizer["Page.供应商"].Value),
                this.MakeGridHeader(x => x.PurchaseOutsourcingIssue_Status).SetTitle(@Localizer["Page.状态"].Value),
                this.MakeGridHeader(x => x.PurchaseOutsourcingIssue_Memo).SetTitle(@Localizer["_Admin.Remark"].Value),
                this.MakeGridHeader(x => x.PurchaseOutsourcingIssue_SourceSystemId).SetTitle(@Localizer["Page.来源系统主键"].Value),
                this.MakeGridHeader(x => x.PurchaseOutsourcingIssue_LastUpdateTime).SetTitle(@Localizer["Page.最后修改时间"].Value),

                this.MakeGridHeaderAction(width: 200)
            };
        }

        

        public override IOrderedQueryable<PurchaseOutsourcingIssue_View> GetSearchQuery()
        {
            var query = DC.Set<PurchaseOutsourcingIssue>()
                
                .CheckContain(Searcher.CreatePerson, x=>x.CreatePerson)
                .CheckEqual(Searcher.OrganizationId, x=>x.OrganizationId)
                .CheckBetween(Searcher.BusinessDate?.GetStartTime(), Searcher.BusinessDate?.GetEndTime(), x => x.BusinessDate, includeMax: false)
                .CheckBetween(Searcher.SubmitDate?.GetStartTime(), Searcher.SubmitDate?.GetEndTime(), x => x.SubmitDate, includeMax: false)
                .CheckContain(Searcher.DocNo, x=>x.DocNo)
                .CheckContain(Searcher.DocType, x=>x.DocType)
                .CheckEqual(Searcher.SupplierId, x=>x.SupplierId)
                .CheckEqual(Searcher.Status, x=>x.Status)
                .CheckContain(Searcher.SourceSystemId, x=>x.SourceSystemId)
                .Select(x => new PurchaseOutsourcingIssue_View
                {
				    ID = x.ID,
                    
                    PurchaseOutsourcingIssue_CreatePerson = x.CreatePerson,
                    PurchaseOutsourcingIssue_Organization = x.Organization.SourceSystemId,
                    PurchaseOutsourcingIssue_BusinessDate = x.BusinessDate,
                    PurchaseOutsourcingIssue_SubmitDate = x.SubmitDate,
                    PurchaseOutsourcingIssue_DocNo = x.DocNo,
                    PurchaseOutsourcingIssue_DocType = x.DocType,
                    PurchaseOutsourcingIssue_Supplier = x.Supplier.SourceSystemId,
                    PurchaseOutsourcingIssue_Status = x.Status,
                    PurchaseOutsourcingIssue_Memo = x.Memo,
                    PurchaseOutsourcingIssue_SourceSystemId = x.SourceSystemId,
                    PurchaseOutsourcingIssue_LastUpdateTime = x.LastUpdateTime,
                })
                .OrderBy(x => x.ID);
            return query;
        }

        
    }
    public class PurchaseOutsourcingIssue_View: PurchaseOutsourcingIssue
    {
        
        public string PurchaseOutsourcingIssue_CreatePerson { get; set; }
        public string PurchaseOutsourcingIssue_Organization { get; set; }
        public DateTime? PurchaseOutsourcingIssue_BusinessDate { get; set; }
        public DateTime? PurchaseOutsourcingIssue_SubmitDate { get; set; }
        public string PurchaseOutsourcingIssue_DocNo { get; set; }
        public string PurchaseOutsourcingIssue_DocType { get; set; }
        public string PurchaseOutsourcingIssue_Supplier { get; set; }
        public PurchaseOutsourcingIssueStatusEnum? PurchaseOutsourcingIssue_Status { get; set; }
        public string PurchaseOutsourcingIssue_Memo { get; set; }
        public string PurchaseOutsourcingIssue_SourceSystemId { get; set; }
        public DateTime? PurchaseOutsourcingIssue_LastUpdateTime { get; set; }

    }

}