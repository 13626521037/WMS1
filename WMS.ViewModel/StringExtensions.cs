using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using WalkingTec.Mvvm.Core;
using WMS.Model._Admin;

namespace WMS.ViewModel
{
    public static class StringExtensions
    {
        /// <summary>
        /// 将Code和Name组合。组合后格式如下：[Code] Name
        /// </summary>
        /// <param name="code"></param>
        /// <param name="name"></param>
        /// <returns></returns>
        public static string CodeCombinName(this string code, string name)
        {
            if(string.IsNullOrEmpty(name))
                return code;
            else
                return $"【{code}】 {name}";
        }

        public static string SetFontSmallSize(this string str)
        {
            return $"<span style='font-size:11px'>{str}</span>";
        }
    }
}
