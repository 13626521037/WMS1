using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using WalkingTec.Mvvm.Core;
using WalkingTec.Mvvm.Core.Extensions;
using WMS.Model.InventoryManagement;
using WMS.Model.BaseData;
using WMS.Util;
using Elsa;
using Microsoft.EntityFrameworkCore;
using WMS.ViewModel.BaseData.BaseWareHouseVMs;
using static System.Runtime.InteropServices.JavaScript.JSType;
using Microsoft.IdentityModel.Tokens;
using WMS.Model;
using WMS.DataAccess;
using EFCore.BulkExtensions;
using Microsoft.AspNetCore.Components.Web;


namespace WMS.ViewModel.InventoryManagement.InventoryTransferInVMs
{
    public partial class InventoryTransferInApiVM : BaseCRUDVM<InventoryTransferIn>
    {

        public InventoryTransferInApiVM()
        {
            SetInclude(x => x.TransInOrganization);
            SetInclude(x => x.TransInWh);
        }

        protected override void InitVM()
        {
        }

        public override void DoAdd()
        {
            base.DoAdd();
        }

        public override void DoEdit(bool updateAllFields = false)
        {
            base.DoEdit(updateAllFields);
        }

        public override void DoDelete()
        {
            base.DoDelete();
        }

        /// <summary>
        /// 获取调出单（用于生成调入单）
        /// </summary>
        /// <param name="docNo">调出单单号</param>
        /// <returns></returns>
        public GetTransferOutForTransferInResult GetTransferOutForTransferIn(string docNo)
        {
            if (!LoginUserInfo.Attributes.HasKey("WarehouseId") || LoginUserInfo.Attributes["WarehouseId"] == null)
            {
                MSD.AddModelError("", "登录信息已过期，请重新登录");
                return null;
            }
            Guid whid;
            Guid.TryParse(LoginUserInfo.Attributes["WarehouseId"].ToString(), out whid);
            var whVm = Wtm.CreateVM<BaseWareHouseVM>();
            BaseWareHouse loginWh = whVm.GetEntityById(whid);
            if (loginWh == null)
            {
                MSD.AddModelError("", "存储地点信息无效，请尝试重新登录");
                return null;
            }

            string u9Url = Wtm.ConfigInfo.AppSettings["U9Url"];
            string entCode = Wtm.ConfigInfo.AppSettings["EntCode"];
            U9ApiHelper apiHelper = new U9ApiHelper(u9Url, entCode);
            U9Return<GetTransferOutForTransferInResult> u9Return = apiHelper.GetTransferOutForTransferIn(docNo);
            if (u9Return.Success)
            {
                string temp = this.GetIdBySourceSystemId<InventoryTransferIn, BaseOrganization>(u9Return.Entity.TransferInOrg)?.ToString();   // 转换组织
                if (string.IsNullOrEmpty(temp))
                {
                    MSD.AddModelError("", $"本系统中调入组织({u9Return.Entity.TransferInOrg})不存在，请尝试同步组织信息");
                    return null;
                }
                u9Return.Entity.TransferInOrg = temp;
                temp = this.GetIdBySourceSystemId<InventoryTransferIn, BaseWareHouse>(u9Return.Entity.TransferInWh)?.ToString();   // 转换存储地点
                if (string.IsNullOrEmpty(temp))
                {
                    MSD.AddModelError("", $"本系统中调入存储地点({u9Return.Entity.TransferInWh})不存在，请尝试同步存储地点信息");
                    return null;
                }
                u9Return.Entity.TransferInWh = temp;
                var transInWh = DC.Set<BaseWareHouse>().Where(x => x.ID == Guid.Parse(u9Return.Entity.TransferInWh)).FirstOrDefault();
                if (transInWh == null)
                {
                    MSD.AddModelError("", $"调入存储地点({u9Return.Entity.TransferInWh})不存在");
                    return null;
                }

                foreach (var line in u9Return.Entity.Lines)
                {
                    temp = this.GetIdBySourceSystemId<InventoryTransferIn, BaseItemMaster>(line.ItemID)?.ToString();   // 转换料品
                    if (string.IsNullOrEmpty(temp))
                    {
                        MSD.AddModelError("", $"本系统中料号({line.ItemCode})不存在，请尝试同步料号信息");
                        return null;
                    }
                    line.ItemID = temp;
                }
                // 判断调入存储地点是否匹配（转换完了才能进行匹配，不然没有值）
                if (u9Return.Entity.TransferInWh != whid.ToString())
                {
                    MSD.AddModelError("", $"单据{docNo}的调入存储地点{transInWh.Code}与当前登录用户的存储地点{loginWh.Code}不匹配");
                    return null;
                }
                return u9Return.Entity;
            }
            else
            {
                MSD.AddModelError("", u9Return.Msg);
                return null;
            }
        }

        /// <summary>
        /// 创建调入单
        /// </summary>
        /// <param name="para"></param>
        public void CreateTransferIn(CreateTransferInPara data)
        {
            if (!LoginUserInfo.Attributes.HasKey("WarehouseId") || LoginUserInfo.Attributes["WarehouseId"] == null)
            {
                MSD.AddModelError("", "登录信息已过期，请重新登录");
                return;
            }
            Guid whid;
            Guid.TryParse(LoginUserInfo.Attributes["WarehouseId"].ToString(), out whid);
            // 验证数据有效性
            if (data == null || data.transferInDTOList == null)
            {
                MSD.AddModelError("", "参数不能为空");
                return;
            }
            if (data.transferInDTOList.TransferInLineDTOList == null || data.transferInDTOList.TransferInLineDTOList.Count == 0)
            {
                MSD.AddModelError("", "参数行数据不能为空");
                return;
            }
            data.transferInDTOList.BusinessDate = DateTime.Now.ToString("yyyy-MM-dd");
            data.transferInDTOList.SrcDocType = 1;  //分公司调拨两步式
            if (data.transferInDTOList.OrgId == null || data.transferInDTOList.OrgId == Guid.Empty)
            {
                MSD.AddModelError("", "请选择调入组织");
                return;
            }
            BaseOrganization org = DC.Set<BaseOrganization>().Where(x => x.ID == data.transferInDTOList.OrgId).AsNoTracking().FirstOrDefault();
            if (org == null)
            {
                MSD.AddModelError("", "调入组织不存在");
                return;
            }
            if (!org.IsValid || org.IsEffective == EffectiveEnum.Ineffective)
            {
                MSD.AddModelError("", "调入组织已失效");
                return;
            }
            data.transferInDTOList.OrgCode = org.Code;
            BaseWareHouse wareHouse = DC.Set<BaseWareHouse>().Where(x => x.ID == data.transferInDTOList.TransferInLineDTOList[0].TransInWhId).AsNoTracking().FirstOrDefault();
            if (wareHouse == null)
            {
                MSD.AddModelError("", "调入存储地点不存在");
                return;
            }
            if (!wareHouse.IsValid || wareHouse.IsEffective == EffectiveEnum.Ineffective)
            {
                MSD.AddModelError("", "调入存储地点已失效");
                return;
            }
            // 调入存储地点与当前登录用户的存储地点不匹配
            if (wareHouse.ID != whid)
            {
                MSD.AddModelError("", "单据的调入存储地点与当前登录用户的存储地点不匹配");
                return;
            }
            foreach (var line in data.transferInDTOList.TransferInLineDTOList)
            {
                if (line.StoreUOMQty <= 0)
                {
                    MSD.AddModelError("", $"行上的数量必须大于0");
                    return;
                }
                if (line.TransInWhId != wareHouse.ID)
                {
                    MSD.AddModelError("", $"行上的调入存储地点不一致"); // 前端存储地点字段属于头，不会出现
                    return;
                }
                if (string.IsNullOrEmpty(line.SrcDocNo))
                {
                    MSD.AddModelError("", $"行上的来源单号不能为空");
                    return;
                }
                if (line.SrcDocLineNo == null)
                {
                    MSD.AddModelError("", $"行上的来源行号不能为空");
                    return;
                }
                if (line.SubLines == null || line.SubLines.Count == 0)
                {
                    MSD.AddModelError("", $"行上的子行数据不能为空");
                    return;
                }
            }
            using (var trans = DC.BeginTransaction())
            {
                // 获取当前存储地点的待收库位
                BaseWhLocation location = DC.Set<BaseWhLocation>()
                    .Where(x => x.WhArea.WareHouseId == whid && x.AreaType == Model.WhLocationEnum.WaitForReceive && x.IsEffective == EffectiveEnum.Effective)
                    .AsNoTracking()
                    .FirstOrDefault();
                if (location == null)
                {
                    MSD.AddModelError("", "当前存储地点未配置待收库位，无法进行收货操作");
                    return;
                }
                if (location.Locked == true)
                {
                    MSD.AddModelError("", "当前库位已被盘点锁定，无法进行收货操作");
                    return;
                }
                // 新增的库存信息集合（后面统一插入数据库）
                List<BaseInventory> newInventoryList = new List<BaseInventory>();
                Dictionary<string, (decimal, decimal)> barcodeOccupyQtyDict = new Dictionary<string, (decimal, decimal)>();  // 条码库存占用（第一个数字是库存数量，第二个数字是本次占用数量）
                List<(Guid, Guid, decimal)> lineIdToInvIdDict = new List<(Guid, Guid, decimal)>();  // 行ID与库存ID的对应关系（第一个Guid是行ID，第二个Guid是库存ID，第三个数字是本次收货数量）
                InventoryTransferIn entity = new InventoryTransferIn
                {
                    ID = Guid.NewGuid(),
                    BusinessDate = DateTime.Now.Date,
                    TransInOrganizationId = data.transferInDTOList.OrgId,
                    TransInWhId = data.transferInDTOList.TransferInLineDTOList[0].TransInWhId,
                    Status = InventoryTransferInStatusEnum.AllReceive,
                    InventoryTransferInLine_InventoryTransferIn = new List<InventoryTransferInLine>()
                };
                // 循环调入行参数
                foreach (var dataLine in data.transferInDTOList.TransferInLineDTOList)
                {
                    BaseItemMaster item = DC.Set<BaseItemMaster>().Where(x => x.Code == dataLine.ItemCode && x.OrganizationId == org.ID).AsNoTracking().FirstOrDefault();
                    if (item == null)
                    {
                        MSD.AddModelError("", $"料号“{dataLine.ItemCode}”在调入组织中不存在，可尝试同步料号信息");
                        return;
                    }
                    InventoryTransferInLine line = new InventoryTransferInLine
                    {
                        ID = Guid.NewGuid(),
                        ItemMasterId = item.ID,
                        Qty = dataLine.StoreUOMQty,
                        Status = InventoryTransferInLineStatusEnum.AllReceive,
                    };
                    entity.InventoryTransferInLine_InventoryTransferIn.Add(line);
                    decimal receiveQty = 0; // 本次收货数量
                    // 循环收货子行参数
                    int i = 0;
                    foreach (var dataSubLine in dataLine.SubLines)
                    {
                        i++;
                        if (string.IsNullOrEmpty(dataSubLine.BarCode))
                        {
                            MSD.AddModelError("", $"“参数条码不能为空");  // 前端传参错误
                            return;
                        }
                        string[] splits = dataSubLine.BarCode.Split('@');
                        if(splits.Length != 4)
                        {
                            MSD.AddModelError("", $"“{dataSubLine.BarCode}”条码格式不正确，请检查");
                            return;
                        }
                        dataSubLine.SerialNumber = splits[3];
                        dataSubLine.Qty = decimal.Parse(splits[2]);
                        if (splits[1] != item.Code)
                        {
                            MSD.AddModelError("", $"“{dataSubLine.BarCode}”条码与料号“{item.Code}”不匹配");
                            return;
                        }
                        if (dataSubLine.Qty <= 0)
                        {
                            MSD.AddModelError("", $"“{dataSubLine.BarCode}”条码数量必须大于0");
                            return;
                        }
                        //if (dataSubLine.SerialNumber != splits[3])
                        //{
                        //    MSD.AddModelError("", $"“{dataSubLine.BarCode}”条码与序列号“{dataSubLine.SerialNumber}”不匹配");
                        //    return;
                        //}
                        // 使用字典对条码库存占用进行累加
                        if (barcodeOccupyQtyDict.ContainsKey(dataSubLine.SerialNumber))
                        {
                            if (barcodeOccupyQtyDict.TryGetValue(dataSubLine.SerialNumber, out (decimal, decimal) v))
                            {
                                if (barcodeOccupyQtyDict[dataSubLine.SerialNumber].Item1 != v.Item1) // 同一个条码在不同行的条码总数量不一致
                                {
                                    MSD.AddModelError("", $"条码“{dataSubLine.SerialNumber}”在不同行中传参数量不一致，请联系管理员");    // 如果出现，是前端代码有问题
                                    return;
                                }
                                barcodeOccupyQtyDict[dataSubLine.SerialNumber] = (v.Item1, v.Item2 + dataSubLine.BarcodeOccupyQty);
                            }
                        }
                        else
                        {
                            // 判断条码是否已被使用
                            if (!this.IsSNNotUsed(dataSubLine.SerialNumber))
                            {
                                MSD.AddModelError("", $"当前条码“{dataSubLine.SerialNumber}”在系统中已有库存，无法进行调入操作");    // 正常不会出现
                                return;
                            }

                            barcodeOccupyQtyDict.Add(dataSubLine.SerialNumber, ((decimal)dataSubLine.Qty, dataSubLine.BarcodeOccupyQty));
                        }
                        if (barcodeOccupyQtyDict[dataSubLine.SerialNumber].Item1 < barcodeOccupyQtyDict[dataSubLine.SerialNumber].Item2)
                        {
                            MSD.AddModelError("", $"“{dataSubLine.SerialNumber}”条码数量“{barcodeOccupyQtyDict[dataSubLine.SerialNumber].Item1}”不能满足截止当前行(第{i}行)的总需求数量“{barcodeOccupyQtyDict[dataSubLine.SerialNumber].Item2}”");
                            return;
                        }
                        receiveQty += dataSubLine.BarcodeOccupyQty;
                        // 待收库位增加库存
                        if (newInventoryList.Any(x => x.SerialNumber == dataSubLine.SerialNumber))
                        {
                            var inventory = newInventoryList.Find(x => x.SerialNumber == dataSubLine.SerialNumber);
                            inventory.Qty += dataSubLine.BarcodeOccupyQty;
                            lineIdToInvIdDict.Add((line.ID, inventory.ID, dataSubLine.BarcodeOccupyQty));
                        }
                        else
                        {
                            newInventoryList.Add(new BaseInventory
                            {
                                ID = Guid.NewGuid(),
                                ItemMasterId = item.ID,
                                WhLocationId = location.ID,
                                BatchNumber = dataSubLine.BatchNumber,
                                SerialNumber = dataSubLine.SerialNumber,
                                Seiban = dataSubLine.Seiban,
                                Qty = dataSubLine.BarcodeOccupyQty,
                                IsAbandoned = false,
                                ItemSourceType = splits[0] == "1" ? ItemSourceTypeEnum.Buy : ItemSourceTypeEnum.Make,
                                FrozenStatus = FrozenStatusEnum.Normal,
                                CreateBy = LoginUserInfo.ITCode,
                                CreateTime = DateTime.Now
                            });
                            lineIdToInvIdDict.Add((line.ID, newInventoryList.Last().ID, dataSubLine.BarcodeOccupyQty));
                        }
                    }

                    if (receiveQty > line.Qty)   // 本次总收货数量大于行数量
                    {
                        MSD.AddModelError("", $"行“{line.DocLineNo}”，总收货数量“{receiveQty}”大于行上的数量“{line.Qty}”");
                    }
                    else if (receiveQty < line.Qty)   // 本次总收货数量小于行数量
                    {
                        MSD.AddModelError("", $"行“{line.DocLineNo}”，总收货数量“{receiveQty}”小于行上的数量“{line.Qty}”。单行必须全部收货，请检查");
                    }
                }
                // 验证所有条码均被完全使用
                foreach (var item in barcodeOccupyQtyDict)
                {
                    if (item.Value.Item1 < item.Value.Item2)
                    {
                        MSD.AddModelError("", $"“{item.Key}”条码数量“{item.Value.Item1}”不能满足总需求数量“{item.Value.Item2}”");
                        return;
                    }
                    else if (item.Value.Item1 > item.Value.Item2)
                    {
                        MSD.AddModelError("", $"“{item.Key}”条码数量“{item.Value.Item1}”，总需求数量“{item.Value.Item2}”，条码数量必须被完全收货");
                        return;
                    }
                }

                Entity = entity;
                DoAdd();
                if (!MSD.IsValid)
                {
                    return;
                }
                // 重新获取过来，下面要修改用
                var doc = DC.Set<InventoryTransferIn>().Include(x => x.InventoryTransferInLine_InventoryTransferIn).Where(x => x.ID == entity.ID).FirstOrDefault();
                if (doc == null)
                {
                    MSD.AddModelError("", "创建调入单失败");
                    return;
                }

                ((DataContext)DC).BulkInsert(newInventoryList);

                if (!MSD.IsValid)
                {
                    return;
                }

                // 创建U9单据
                string u9Url = Wtm.ConfigInfo.AppSettings["U9Url"];
                string entCode = Wtm.ConfigInfo.AppSettings["EntCode"];
                U9ApiHelper apiHelper = new U9ApiHelper(u9Url, entCode, org.Code, LoginUserInfo.Name);
                U9Return<CreateTransferInResult> u9Return = apiHelper.CreateTransferIn(data);
                if (!u9Return.Success)
                {
                    MSD.AddModelError("", u9Return.Msg);
                    return;
                }
                else
                {
                    if (DC.Set<InventoryTransferIn>().Any(x => x.ErpID == u9Return.Entity.ErpID))
                    {
                        MSD.AddModelError("", $"重复操作，请查看调入单据：{u9Return.Entity.DocNo}");
                        return;
                    }
                    doc.ErpID = u9Return.Entity.ErpID;
                    doc.DocType = u9Return.Entity.DocType;
                    doc.DocNo = u9Return.Entity.DocNo;
                    for (int i = 0; i < doc.InventoryTransferInLine_InventoryTransferIn.Count; i++)
                    {
                        doc.InventoryTransferInLine_InventoryTransferIn[i].ErpID = u9Return.Entity.Lines[i].ErpID;
                        doc.InventoryTransferInLine_InventoryTransferIn[i].DocLineNo = u9Return.Entity.Lines[i].DocLineNo;
                    }
                }

                foreach (var inventory in newInventoryList)
                {
                    // 创建库存流水
                    if (!this.CreateInvLog(OperationTypeEnum.InventoryTransferInCreate, doc.DocNo, null, inventory.ID, null, inventory.Qty))
                    {
                        return;
                    }
                }
                foreach (var item in lineIdToInvIdDict)
                {
                    // 创建单据库存关联关系
                    if (!this.CreateInvRelation(DocTypeEnum.InventoryTransferIn, item.Item2, doc.ID, item.Item1, item.Item3)) 
                    {
                        return;
                    }
                }

                DC.SaveChanges();

                trans.Commit();
            }
        }
    }
}
