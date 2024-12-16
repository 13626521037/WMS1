using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using WalkingTec.Mvvm.Core;
using System.Text.Json.Serialization;
using WMS.Model;

namespace WMS.Model._Admin
{
    /// <summary>
    /// 外部数据基类
    /// </summary>
	[Table("BaseExternals")]

    [Display(Name = "_Model.BaseExternal")]
    public abstract class BaseExternal : BasePoco,IPersistPoco
    {
        [Display(Name = "_Model._BaseExternal._SourceSystemId")]
        [StringLength(50, ErrorMessage = "Validate.{0}stringmax{1}")]
        [Comment("来源系统主键")]
        [Required(ErrorMessage = "Validate.{0}required")]
        public string SourceSystemId { get; set; }
        [Display(Name = "_Model._BaseExternal._LastUpdateTime")]
        [Comment("最后修改时间")]
        [Required(ErrorMessage = "Validate.{0}required")]
        public DateTime? LastUpdateTime { get; set; }
        [Display(Name = "_Model._BaseExternal._IsValid")]
        [Comment("是否有效")]
        [Required(ErrorMessage = "Validate.{0}required")]
        public bool IsValid { get; set; } = true;

	}

}
