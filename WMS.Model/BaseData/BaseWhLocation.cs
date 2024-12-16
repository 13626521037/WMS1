using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using WalkingTec.Mvvm.Core;
using System.Text.Json.Serialization;
using WMS.Model;
using WMS.Model.BaseData;

namespace WMS.Model.BaseData
{
    /// <summary>
    /// 库位
    /// </summary>
	[Table("BaseWhLocation")]

    [Display(Name = "_Model.BaseWhLocation")]
    public class BaseWhLocation : BasePoco
    {
        [Display(Name = "_Model._BaseWhLocation._Code")]
        [StringLength(50, ErrorMessage = "Validate.{0}stringmax{1}")]
        [Comment("编码")]
        [Required(ErrorMessage = "Validate.{0}required")]
        public string Code { get; set; }
        [Display(Name = "_Model._BaseWhLocation._Name")]
        [StringLength(50, ErrorMessage = "Validate.{0}stringmax{1}")]
        [Comment("名称")]
        [Required(ErrorMessage = "Validate.{0}required")]
        public string Name { get; set; }
        [Display(Name = "_Model._BaseWhLocation._WhArea")]
        [Comment("库区")]
        public BaseWhArea WhArea { get; set; }
        [Display(Name = "_Model._BaseWhLocation._WhArea")]
        [Required(ErrorMessage = "Validate.{0}required")]
        [Comment("库区")]
        public Guid? WhAreaId { get; set; }
        [Display(Name = "_Model._BaseWhLocation._AreaType")]
        [Comment("库位类型")]
        [Required(ErrorMessage = "Validate.{0}required")]
        public WhLocationEnum? AreaType { get; set; }
        [Display(Name = "_Model._BaseWhLocation._Locked")]
        [Comment("盘点锁定")]
        [Required(ErrorMessage = "Validate.{0}required")]
        public bool? Locked { get; set; }
        [Display(Name = "_Model._BaseWhLocation._IsEffective")]
        [Comment("是否生效")]
        [Required(ErrorMessage = "Validate.{0}required")]
        public EffectiveEnum? IsEffective { get; set; }
        [Display(Name = "_Model._BaseWhLocation._Memo")]
        [StringLength(500, ErrorMessage = "Validate.{0}stringmax{1}")]
        [Comment("描述")]
        public string Memo { get; set; }
        [Display(Name = "_Model._BaseInventory._WhLocation")]
        [InverseProperty("WhLocation")]
        public List<BaseInventory> BaseInventory_WhLocation { get; set; }

	}

}
