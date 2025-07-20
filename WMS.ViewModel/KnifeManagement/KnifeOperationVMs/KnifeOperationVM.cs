using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using WalkingTec.Mvvm.Core;
using WalkingTec.Mvvm.Core.Extensions;
using Microsoft.EntityFrameworkCore;

using WMS.Model.KnifeManagement;
using WMS.Model;
using WMS.ViewModel.KnifeManagement.KnifeVMs;
using Microsoft.AspNetCore.Http;
namespace WMS.ViewModel.KnifeManagement.KnifeOperationVMs
{
    public partial class KnifeOperationVM : BaseCRUDVM<KnifeOperation>
    {
        
        public List<string> KnifeManagementKnifeOperationFTempSelected { get; set; }

        public KnifeOperationVM()
        {

            SetInclude(x => x.Knife);
            SetInclude(x => x.OperationBy);
            SetInclude(x => x.HandledBy);
            SetInclude(x => x.WhLocation);

        }


        protected override void InitVM()
        {
            
        }

        public override DuplicatedInfo<KnifeOperation> SetDuplicatedCheck()
        {
            return null;

        }

        public override async Task DoAddAsync()        
        {
            
            await base.DoAddAsync();

        }

        public override async Task DoEditAsync(bool updateAllFields = false)
        {
            
            await base.DoEditAsync();

        }

        public override async Task DoDeleteAsync()
        {
            await base.DoDeleteAsync();

        }

        public List<KnifeOperationsReturn> getKnifeOperations(GetKnifeOperationsInputInfo info)
        {
            var result = new List<KnifeOperationsReturn>();
            try
            {
                var users = DC.Set<FrameworkUser>().ToList();
                DateTime begin= new DateTime();
                DateTime end = new DateTime();
                string knifeNo = info.KnifeNo;

                if(string.IsNullOrEmpty(info.Begin)!= string.IsNullOrEmpty(info.End))//两个都填或者都不填
                {
                    MSD.AddModelError("", "时间参数缺失");
                    return null;
                }
                if (!string.IsNullOrEmpty(info.Begin)&&!DateTime.TryParse(info.Begin, out begin))//填了要校验
                {
                    MSD.AddModelError("", "开始时间格式无效");
                    return null;
                }
                if (!string.IsNullOrEmpty(info.End) && !DateTime.TryParse(info.End, out end))
                {
                    MSD.AddModelError("", "结束时间格式无效");
                    return null;
                }
                if (!string.IsNullOrEmpty(info.KnifeNo) &&!DC.Set<Knife>().Any(x => x.KnifeNo == info.KnifeNo))
                {
                    MSD.AddModelError("", "无效刀号");
                    return null;
                }


                if (string.IsNullOrEmpty(knifeNo) && begin == DateTime.MinValue && end == DateTime.MinValue)
                {
                    MSD.AddModelError("", "请输入参数" );
                    return null;
                }
                if (!string.IsNullOrEmpty(knifeNo) && begin == DateTime.MinValue && end == DateTime.MinValue)
                {
                    result = DC.Set<KnifeOperation>()
                    .Include(x => x.Knife).ThenInclude(x=>x.ItemMaster)
                    .Include(x => x.WhLocation).ThenInclude(x=>x.WhArea).ThenInclude(x=>x.WareHouse)
                    .Include(x => x.OperationBy).ThenInclude(x => x.Department)
                    .Where(x => x.Knife.KnifeNo == knifeNo)
                    .Select(x => new KnifeOperationsReturn()
                    {
                        Id = x.ID.ToString(),
                        KnifeNo = x.Knife.KnifeNo,
                        OperationType = (KnifeOperationTypeEnum)x.OperationType,
                        OperationType_Trl = x.OperationType.GetEnumDisplayName(),
                        OperationTime = ((DateTime)x.OperationTime).ToString("yyyy-MM-dd HH:mm:ss"),
                        OperationBy = x.OperationBy.Name,
                        HandledBy = x.HandledById,
                        UsedDays = x.UsedDays,
                        TotalUsedDays=x.TotalUsedDays,
                        CurrentLife=x.CurrentLife,
                        WhLocation = x.WhLocation ==null?"":x.WhLocation.Name,
                        WareHouseId = x.WhLocation.WhArea.WareHouse.SourceSystemId,
                        WareHouseCode = x.WhLocation.WhArea.WareHouse.Code,
                        WareHouseName = x.WhLocation.WhArea.WareHouse.Name,
                        GrindNum = x.GrindNum ==null?0:(decimal)x.GrindNum,//
                        U9SourceLineID = x.U9SourceLineID,
                        U9SourceLineType = x.OperationType == KnifeOperationTypeEnum.GrindRequest ? "请购" : ((x.OperationType == KnifeOperationTypeEnum.GrindingIn || x.OperationType == KnifeOperationTypeEnum.Created) ? "收货" : null),
                        MsicShipLineID = x.Knife.MiscShipLineID,
                        ItemCode = x.Knife.ItemMaster.Code,
                        ItemId = x.Knife.ItemMaster.SourceSystemId,
                        DocNo = x.DocNo,
                        OperationDeptId = x.OperationBy.Department.SourceSystemId,
                        OperationDeptCode = x.OperationBy.Department.Code,
                        OperationDeptName = x.OperationBy.Department.Name,

                    })
                    .AsNoTracking()
                    .ToList();
                }
                if (string.IsNullOrEmpty(knifeNo) && begin != DateTime.MinValue && end != DateTime.MinValue)
                {
                    result = DC.Set<KnifeOperation>()
                   .Include(x => x.Knife).ThenInclude(x => x.ItemMaster)
                    .Include(x => x.WhLocation).ThenInclude(x => x.WhArea).ThenInclude(x => x.WareHouse)
                   .Include(x=>x.OperationBy).ThenInclude(x=>x.Department)
                   .Where(x => x.OperationTime>=begin && x.OperationTime <= end)
                   .Select(x => new KnifeOperationsReturn()
                   {
                       Id = x.ID.ToString(),
                       KnifeNo = x.Knife.KnifeNo,
                       OperationType = (KnifeOperationTypeEnum)x.OperationType,
                       OperationType_Trl = x.OperationType.GetEnumDisplayName(),
                       OperationTime = ((DateTime)x.OperationTime).ToString("yyyy-MM-dd HH:mm:ss"),
                       OperationBy = x.OperationBy.Name,
                       HandledBy = x.HandledById,
                       TotalUsedDays = x.TotalUsedDays,
                       CurrentLife = x.CurrentLife,
                       UsedDays = x.UsedDays,
                       WhLocation = x.WhLocation == null ? "" : x.WhLocation.Name,
                       WareHouseId = x.WhLocation.WhArea.WareHouse.SourceSystemId,
                       WareHouseCode = x.WhLocation.WhArea.WareHouse.Code,
                       WareHouseName = x.WhLocation.WhArea.WareHouse.Name,
                       GrindNum = x.GrindNum == null ? 0 : (decimal)x.GrindNum,//
                       U9SourceLineID = x.U9SourceLineID,
                       U9SourceLineType = x.OperationType == KnifeOperationTypeEnum.GrindRequest ? "请购" : ((x.OperationType == KnifeOperationTypeEnum.GrindingIn || x.OperationType == KnifeOperationTypeEnum.Created) ? "收货" : null),
                       MsicShipLineID = x.Knife.MiscShipLineID,
                       ItemCode = x.Knife.ItemMaster.Code,
                       ItemId = x.Knife.ItemMaster.SourceSystemId,
                       DocNo = x.DocNo,
                       OperationDeptId = x.OperationBy.Department.SourceSystemId,
                       OperationDeptCode = x.OperationBy.Department.Code,
                       OperationDeptName = x.OperationBy.Department.Name,


                   })
                    .ToList();
                }
                if (!string.IsNullOrEmpty(knifeNo) && begin != DateTime.MinValue && end != DateTime.MinValue)
                {
                    result = DC.Set<KnifeOperation>()
                   .Include(x => x.Knife).ThenInclude(x => x.ItemMaster)
                    .Include(x => x.WhLocation).ThenInclude(x => x.WhArea).ThenInclude(x => x.WareHouse)
                   .Include(x => x.OperationBy).ThenInclude(x => x.Department)

                   .Where(x => x.Knife.KnifeNo == knifeNo)
                   .Where(x => x.OperationTime >= begin && x.OperationTime <= end)
                   .Select(x => new KnifeOperationsReturn()
                   {
                       Id = x.ID.ToString(),
                       KnifeNo = x.Knife.KnifeNo,
                       OperationType = (KnifeOperationTypeEnum)x.OperationType,
                       OperationType_Trl = x.OperationType.GetEnumDisplayName(),
                       OperationTime = ((DateTime)x.OperationTime).ToString("yyyy-MM-dd HH:mm:ss"),
                       OperationBy = x.OperationBy.Name,
                       HandledBy = x.HandledById,
                       UsedDays = x.UsedDays,
                       TotalUsedDays = x.TotalUsedDays,
                       CurrentLife = x.CurrentLife,
                       WhLocation = x.WhLocation == null ? "" : x.WhLocation.Name,
                       WareHouseId = x.WhLocation.WhArea.WareHouse.SourceSystemId,
                       WareHouseCode = x.WhLocation.WhArea.WareHouse.Code,
                       WareHouseName = x.WhLocation.WhArea.WareHouse.Name,
                       GrindNum = x.GrindNum == null ? 0 : (decimal)x.GrindNum,//
                       U9SourceLineID = x.U9SourceLineID,
                       U9SourceLineType = x.OperationType == KnifeOperationTypeEnum.GrindRequest ? "请购" : ((x.OperationType == KnifeOperationTypeEnum.GrindingIn|| x.OperationType == KnifeOperationTypeEnum.Created) ? "收货" : null),
                       MsicShipLineID = x.Knife.MiscShipLineID,
                       ItemCode = x.Knife.ItemMaster.Code,
                       ItemId = x.Knife.ItemMaster.SourceSystemId,
                       DocNo = x.DocNo,
                       OperationDeptId = x.OperationBy.Department.SourceSystemId,
                       OperationDeptCode = x.OperationBy.Department.Code,
                       OperationDeptName = x.OperationBy.Department.Name,
                   })
                    .ToList();
                }
                foreach (var l in result)
                {
                    var tempId = l.HandledBy;
                    var tempName = users.Where(x => x.ID.ToString().ToUpper() == tempId.ToUpper()).Select(x => x.Name).FirstOrDefault();
                    l.HandledBy = tempName;
                }


            }
            catch (Exception e)
            {
                MSD.AddModelError("", "异常" + e.Message);
                return null;
            }
            return result;//

        }

        public List<KnifeItemLivesReturn> GetKnifeItemLives()
        {
            try
            {
                // 1. 获取所有刀具操作记录
                var allOperations = DC.Set<KnifeOperation>()
                    .Include(o => o.Knife).ThenInclude(x=>x.ItemMaster)
                    .ToList();

                var result =  allOperations
                    .GroupBy(o => o.Knife.ItemMaster.Code)
                    .Where(g => g.Key != null)
                    .Select(itemGroup => CalculateMaterialLife(itemGroup.Key, itemGroup))
                    .ToList();

                return result;

            }
            catch (Exception ex)
            {
                MSD.AddModelError("", "异常:"+ ex.Message);
                return null;
            }
        }

        private KnifeItemLivesReturn CalculateMaterialLife(string itemCode, IGrouping<string, KnifeOperation> itemGroup)
        {
            var knifeGroups = itemGroup.GroupBy(o => o.Knife.KnifeNo);
            var result = new KnifeItemLivesReturn { ItemCode = itemCode };
            var initialLives = new List<decimal>();
            var grindingLifeDict = new Dictionary<int, List<decimal>>();

            foreach (var knifeGroup in knifeGroups)
            {
                var operations = knifeGroup.OrderBy(o => o.OperationTime).ToList();//排序 不排好像也行

               
                // 4. 计算初始寿命
                var initialLifeRecord = operations.FirstOrDefault(o =>
                    (o.GrindNum == 0 && o.OperationType == KnifeOperationTypeEnum.Scrap && o.IsAccident == false) || 
                    (o.GrindNum == 1 && o.OperationType == KnifeOperationTypeEnum.GrindingIn));

                if (initialLifeRecord != null)
                {
                    initialLives.Add((decimal)initialLifeRecord.TotalUsedDays);
                }

                // 5. 计算各次修磨寿命
                for (int i = 1; i <= 100; i++) // 最大100次修磨
                {
                    var grindingIn = operations.FirstOrDefault(o =>
                        o.GrindNum == (i) && o.OperationType == KnifeOperationTypeEnum.GrindingIn);

                    var grindingEnd = operations.FirstOrDefault(o =>
                        (o.GrindNum == (i ) && o.OperationType == KnifeOperationTypeEnum.Scrap && o.IsAccident == false) ||
                        (o.GrindNum == (i + 1) && o.OperationType == KnifeOperationTypeEnum.GrindingIn));

                    if (grindingIn != null && grindingEnd != null)//&& grindingEnd.TotalUsedDays - grindingIn.TotalUsedDays!=0
                    {
                        if (!grindingLifeDict.ContainsKey(i))
                        {
                            grindingLifeDict[i] = new List<decimal>();
                        }
                        grindingLifeDict[i].Add((decimal)(grindingEnd.TotalUsedDays - grindingIn.TotalUsedDays));
                    }
                }
            }

            // 6. 设置返回结果
            result.InitialLife = initialLives.Any() ? Math.Round(initialLives.Average(), 2).ToString("0.00") : "0.00";
            result.GrindLivePairs = grindingLifeDict
                .OrderBy(kv => kv.Key)
                .Where(kv => kv.Value.Any())
                .Select(kv => new GrindLifePair(
                    grindNum: $"{kv.Key}",
                    //grindNum: $"第{kv.Key}次修磨",
                    grindLife: Math.Round((decimal)kv.Value.Average(), 2) // 保留2位小数
                ))
                .ToList();
            
            return result;
        }
    }
}
