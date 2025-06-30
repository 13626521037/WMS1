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
using Microsoft.EntityFrameworkCore.Storage;
using Elsa;
using WMS.Model.BaseData;
using WMS.ViewModel.BaseData.BaseSequenceDefineVMs;
using WMS.ViewModel.KnifeManagement.KnifeTransferInLineVMs;
using Elsa.Models;
using WMS.ViewModel.KnifeManagement.KnifeVMs;
namespace WMS.ViewModel.KnifeManagement.KnifeTransferInVMs
{
    public partial class KnifeTransferInVM : BaseCRUDVM<KnifeTransferIn>
    {
        
        public List<string> KnifeManagementKnifeTransferInFTempSelected { get; set; }

        public KnifeTransferInVM()
        {
            
        }

        protected override void InitVM()
        {
            
        }

        public override DuplicatedInfo<KnifeTransferIn> SetDuplicatedCheck()
        {
            var rv = CreateFieldsInfo(SimpleField(x => x.DocNo));
            return rv;

        }

        public override void DoAdd()
        {
            if (Entity.KnifeTransferInLine_KnifeTransferIn.GroupBy(x => new { x.KnifeTransferInId, x.KnifeId }).Any(x => x.Count() > 1))
            {
                MSD.AddModelError("", "刀具重复");
                return;
            }
            if (Entity.KnifeTransferInLine_KnifeTransferIn.Count == 0)
            {
                MSD.AddModelError("", "请输入刀具");
                return;
            }
            base.DoAdd();

        }

        public override void DoEdit(bool updateAllFields = false)
        {
            if (Entity.Status != KnifeOrderStatusEnum.Open)
            {
                MSD.AddModelError("", "只有开立状态的单据可以修改");
                return;
            }
            //刀具校验
            if (Entity.KnifeTransferInLine_KnifeTransferIn.Count == 0)
            {
                MSD.AddModelError("", "请输入刀具");
                return;
            }
            if (Entity.KnifeTransferInLine_KnifeTransferIn.GroupBy(x => new { x.KnifeTransferInId, x.KnifeId }).Any(x => x.Count() > 1))
            {
                MSD.AddModelError("", "刀具重复");
                return;
            }

            base.DoEdit(updateAllFields);
        }

        public override void DoDelete()
        {
            if (Entity.Status != KnifeOrderStatusEnum.Open)
            {
                MSD.AddModelError("", "只有开立状态的单据可以删除");
                return;
            }
            base.DoDelete();

        }

        public void DoInitForAdd(IDbContextTransaction tran)//新建用的初始化
        {
            try
            {
                //新建  直接调入单赋值
                var handledBy = DC.Set<FrameworkUser>().FirstOrDefault(x => x.Name == LoginUserInfo.Name);//经办人
                var DocNoVm = Wtm.CreateVM<BaseSequenceDefineVM>();//单号vm
                var KnifeTransferInDocNo = DocNoVm.GetSequence("KnifeTransferInRule", tran);//生成调出单单号

                Entity.DocNo = KnifeTransferInDocNo;
                Entity.Status = KnifeOrderStatusEnum.Open;
                Entity.HandledById = handledBy.ID.ToString();
                Entity.KnifeTransferInLine_KnifeTransferIn = new List<KnifeTransferInLine>();
                Entity.CreateBy = handledBy.Name;
                Entity.CreateTime = DateTime.Now;

                DC.SaveChanges();

            }
            catch (Exception e)
            {
                MSD.AddModelError("", "捕获到异常:" + e.Message);
                return;
            }
        }


        public List<KnifeTransferIn> GetList()
        {
            try
            {
                var handledBy = DC.Set<FrameworkUser>().FirstOrDefault(x => x.Name == LoginUserInfo.Name);//经办人
                var result = DC.Set<KnifeTransferIn>()
                    .Where(x => x.Status == KnifeOrderStatusEnum.Open && x.HandledById == handledBy.ID.ToString())
                    .ToList();
                if (result == null&&result.Count==0)
                {
                    MSD.AddModelError("", "列表为空");
                    return null;
                }
                return result;
            }
            catch(Exception e)
            {
                MSD.AddModelError("", "未知错误:"+e.Message);
                return null;
            }
            
        }

        public KnifeTransferIn GetOne(string DocNo)
        {
            try
            {
                var handledBy = DC.Set<FrameworkUser>().FirstOrDefault(x => x.Name == LoginUserInfo.Name);//经办人
                var result = DC.Set<KnifeTransferIn>()
                    .Where(x => x.Status == KnifeOrderStatusEnum.Open && x.HandledById == handledBy.ID.ToString()&&x.DocNo==DocNo)
                    .FirstOrDefault();
                if (result == null)
                {
                    MSD.AddModelError("", "未查询到此单号");
                    return null;
                }
                return result;
            }
            catch (Exception e)
            {
                MSD.AddModelError("", "未知错误:" + e.Message);
                return null;
            }
        }

        public void DoInitForUpdate(KnifeTransferInInputInfoForUpdate info)
        {
            try
            {
                //存储地点校验
                if (!Wtm.LoginUserInfo.Attributes.HasKey("WarehouseId") || Wtm.LoginUserInfo.Attributes["WarehouseId"] == null)
                {
                    MSD.AddModelError("", "登录信息已过期，请重新登录");
                    return;
                }
                Guid whid;//当前pda持有者(仓管员)的存储地点
                Guid.TryParse(Wtm.LoginUserInfo.Attributes["WarehouseId"].ToString(), out whid);
                //非空检验
                if (string.IsNullOrEmpty(info.DocNo)|| info.Knifes is null || info.Knifes.Count == 0&& string.IsNullOrEmpty(info.WhLocationId))
                {
                    MSD.AddModelError("", "缺少参数 请检查");
                    return;
                }
                //有效性校验 调入单有效   库位有效  刀具有效
                var handledBy = DC.Set<FrameworkUser>().FirstOrDefault(x => x.Name == LoginUserInfo.Name);//经办人
                Entity = DC.Set<KnifeTransferIn>()
                    .Where(x => x.DocNo == info.DocNo && x.Status == KnifeOrderStatusEnum.Open&&x.HandledById ==handledBy.ID.ToString())
                    .FirstOrDefault();
                if(Entity is null)
                {
                    MSD.AddModelError("", "未查询到此单号");
                    return ;
                }
                var whLocation = DC.Set<BaseWhLocation>().Where(x => x.ID.ToString() == info.WhLocationId&&x.WhArea.WareHouseId==whid).FirstOrDefault();
                if (whLocation is null)
                {
                    MSD.AddModelError("", "未查询到此库位");
                    return;
                }
                var knifeIds = info.Knifes.Select(x => x.KnifeId).ToList();
                var knifes = DC.Set<Knife>()
                    .Include(x=>x.WhLocation) 
                        .ThenInclude(x=>x.WhArea)
                            .ThenInclude(x=>x.WareHouse)
                    .CheckIDs(knifeIds).ToList();
                foreach(var knife in knifes)
                {
                    if(knife.Status != KnifeStatusEnum.Transferring )
                    {
                        MSD.AddModelError("", $"{knife.KnifeNo}的状态不为调拨中 无法被调入");
                        return;
                    }
                    if (knife.WhLocation.WhArea.WareHouseId == whid)
                    {
                        MSD.AddModelError("", $"{knife.KnifeNo}已在当前登录存储地点 无法调入");
                        return;
                    }
                }



                //校验通过 先放上原来的值  再修改entity信息  修改时原有的刀具的信息要删除掉然后重新新建进去  不能直接覆盖掉  
                var knifeTransferInlineVM = Wtm.CreateVM<KnifeTransferInLineVM>();
                if (Entity.KnifeTransferInLine_KnifeTransferIn != null)
                {
                    foreach (var line in Entity.KnifeTransferInLine_KnifeTransferIn)
                    {
                        knifeTransferInlineVM.Entity = line;
                        knifeTransferInlineVM.DoDelete();
                    }
                }
                var lines = new List<KnifeTransferInLine>();
                foreach (var knife in info.Knifes)
                {
                    var line = new KnifeTransferInLine { KnifeId = Guid.Parse(knife.KnifeId), KnifeTransferInId = Entity.ID };
                    knifeTransferInlineVM.Entity = line;
                    knifeTransferInlineVM.DoAdd();//这里可以vm doadd新增 也可以组成list给entity save就新增了 .
                    lines.Add(line);
                }
                Entity.KnifeTransferInLine_KnifeTransferIn = lines;
                /*var lines = new List<KnifeTransferInLine>();
                foreach (var knife in info.Knifes)
                {
                    var line = new KnifeTransferInLine { KnifeId = Guid.Parse(knife.KnifeId) };// 
                    lines.Add(line); 
                }
                Entity.KnifeTransferInLine_KnifeTransferIn = lines;*///直接放line也会新增 但原有的不会被删除

                Guid whLocationId_guid = Guid.Parse(info.WhLocationId);
                Entity.WhLocationId = whLocationId_guid;

                Entity.UpdateBy = handledBy.Name;
                Entity.UpdateTime  = DateTime.Now;

                DC.SaveChanges();

            }
            catch (Exception e)
            {
                MSD.AddModelError("", "捕获到异常:" + e.Message);
                return;
            }
        }

        public void Delete(string DocNo)
        {
            try
            {
                var handledBy = DC.Set<FrameworkUser>().FirstOrDefault(x => x.Name == LoginUserInfo.Name);//经办人
                var knifeTransferIn = DC.Set<KnifeTransferIn>()
                    .Where(x => x.Status == KnifeOrderStatusEnum.Open && x.HandledById == handledBy.ID.ToString() && x.DocNo == DocNo)
                    .First();
                if (knifeTransferIn == null)
                {
                    MSD.AddModelError("", "单号不存在或已审核 无法删除");
                    return ;
                }
                DoDelete();
                return ;
            }
            catch (Exception e)
            {
                MSD.AddModelError("", "未知错误:" + e.Message);
                return ;
            }
        }
        public void DoInitForApproved(string docNo)
        {
            try
            {
                //存储地点校验
                if (!Wtm.LoginUserInfo.Attributes.HasKey("WarehouseId") || Wtm.LoginUserInfo.Attributes["WarehouseId"] == null)
                {
                    MSD.AddModelError("", "登录信息已过期，请重新登录");
                    return;
                }
                Guid whid;//当前pda持有者(仓管员)的存储地点
                Guid.TryParse(Wtm.LoginUserInfo.Attributes["WarehouseId"].ToString(), out whid);
                //非空检验
                if (string.IsNullOrEmpty(docNo))
                {
                    MSD.AddModelError("", "缺少参数 请检查");
                    return;
                }
                //有效性校验 调入单有效   库位有效  刀具有效
                var handledBy = DC.Set<FrameworkUser>().FirstOrDefault(x => x.Name == LoginUserInfo.Name);//经办人
                var knifeTransferIn = DC.Set<KnifeTransferIn>()
                                .Include(x => x.WhLocation)
                                    .ThenInclude(x => x.WhArea)
                                        .ThenInclude(x => x.WareHouse)
                                .Include(x => x.KnifeTransferInLine_KnifeTransferIn)
                                .Where(x => x.DocNo == docNo && x.Status == KnifeOrderStatusEnum.Open && x.HandledById == handledBy.ID.ToString())
                                .FirstOrDefault();
                if (knifeTransferIn is null)
                {
                    MSD.AddModelError("", "未查询到此单号");
                    return;
                }




                //校验通过 把查到的调入单给当前
                Entity = knifeTransferIn;

                DC.SaveChanges();

            }
            catch (Exception e)
            {
                MSD.AddModelError("", "捕获到异常:" + e.Message);
                return;
            }
        }

        public void DoApproved()
        {
            try
            {
                //校验  非空  有效  刀的对应的调出单的调入地点与当前用户相符  
                Guid whid;//当前pda持有者(仓管员)的存储地点
                Guid.TryParse(Wtm.LoginUserInfo.Attributes["WarehouseId"].ToString(), out whid);
                var handledBy = DC.Set<FrameworkUser>().FirstOrDefault(x => x.Name == LoginUserInfo.Name);//经办人
                //1.仓管员当前登录状态
                if (!Wtm.LoginUserInfo.Attributes.HasKey("WarehouseId") || Wtm.LoginUserInfo.Attributes["WarehouseId"] == null)
                {
                    MSD.AddModelError("", "登录信息已过期，请重新登录");
                    return;
                }
                //根据单号获取当前用户的开立状态的调入单 并且重新加载   加入库位信息 1.单号有效检验

                //2.非空校验
                if (string.IsNullOrEmpty(Entity.DocNo)
                    || Entity.Status!=KnifeOrderStatusEnum.Open
                    || string.IsNullOrEmpty(Entity.HandledById)
                    || Entity.WhLocationId == null || Entity.WhLocationId == Guid.Empty
                    || Entity.KnifeTransferInLine_KnifeTransferIn is null ||Entity.KnifeTransferInLine_KnifeTransferIn.Count ==0
                    )
                {
                    MSD.AddModelError("", "调入单审核缺少参数 请检查");
                    return;
                }
                //3.调入库位有效性校验
                var whLocation_order = DC.Set<BaseWhLocation>()
                    .Where(x=>x.IsEffective == EffectiveEnum.Effective)
                    .Where(x => x.ID == Entity.WhLocationId && x.WhArea.WareHouseId == whid).FirstOrDefault();
                if(whLocation_order is null)
                {
                    MSD.AddModelError("", "未找到有效的库位 请检查登录存储地点");
                    return;
                }
                //4.刀具有效性校验:状态调拨中
                foreach(var inLine in Entity.KnifeTransferInLine_KnifeTransferIn)
                {
                    if (inLine.Knife is null || inLine.Knife.Status != KnifeStatusEnum.Transferring)
                    {
                        MSD.AddModelError("", "库存有效刀具与调入单不一致 检查是否存在已调入刀具");
                        return;
                    }
                }
                


                //审核操作 调入单  刀具 操作
                var currentTime = DateTime.Now;
                Entity.Status = KnifeOrderStatusEnum.Approved;
                Entity.ApprovedTime = currentTime;
                Entity.HandledById = handledBy.ID.ToString();
                Entity.UpdateBy = handledBy.Name;
                Entity.UpdateTime = currentTime;
                foreach(var inLine in Entity.KnifeTransferInLine_KnifeTransferIn)
                {
                    inLine.Knife.Status = KnifeStatusEnum.InStock;
                    inLine.Knife.HandledById = handledBy.ID.ToString();
                    inLine.Knife.LastOperationDate = currentTime;
                    inLine.Knife.WhLocationId = Entity.WhLocationId;
                    DC.Set<KnifeOperation>().Add(new KnifeOperation
                    {
                        KnifeId = inLine.Knife.ID,
                        DocNo = Entity.DocNo,
                        OperationType = KnifeOperationTypeEnum.TransferIn,
                        OperationTime = currentTime,
                        HandledById = handledBy.ID.ToString(),
                        WhLocationId = Entity.WhLocationId,

                        CreateBy = handledBy.Name,
                        CreateTime = currentTime,
                    });
                }
                DC.SaveChanges();
                
            }
            catch (Exception e)
            {
                MSD.AddModelError("", "未知错误:" + e.Message);
                return;
            }
        }

        public void DoInitByInfo(KnifeTransferInInputInfo info, IDbContextTransaction tran)
        {
            try
            {
                //校验info的信息
                var handledBy = DC.Set<FrameworkUser>().FirstOrDefault(x => x.Name == LoginUserInfo.Name);//经办人
                Guid whid;
                Guid.TryParse(Wtm.LoginUserInfo.Attributes["WarehouseId"].ToString(), out whid);//当前pda持有者(仓管员)的存储地点
                //1.仓管员当前登录状态
                if (!Wtm.LoginUserInfo.Attributes.HasKey("WarehouseId") || Wtm.LoginUserInfo.Attributes["WarehouseId"] == null)
                {
                    MSD.AddModelError("", "登录信息已过期，请重新登录");
                    return;
                }
                //2.info非空校验
                if (string.IsNullOrEmpty(info.TransferOutDocNo) || string.IsNullOrEmpty(info.WhLocationId))
                {
                    MSD.AddModelError("", "输入参数不足 请检查");
                    return;
                }
                //3.调入库位有效性校验
                var whLocation = DC.Set<BaseWhLocation>()
                    .Where(x => x.IsEffective == EffectiveEnum.Effective)
                    .Where(x => x.ID.ToString() == info.WhLocationId && x.WhArea.WareHouseId == whid).FirstOrDefault();
                if (whLocation is null)
                {
                    MSD.AddModelError("", "未找到有效的库位 请检查登录存储地点");
                    return;
                }
                //4.调出单有效性校验
                var transferOut = DC.Set<KnifeTransferOut>()
                    .Include(x=>x.KnifeTransferOutLine_KnifeTransferOut)
                        .ThenInclude(x=>x.Knife)
                   .Where(x => x.Status == KnifeOrderStatusEnum.Approved)
                   .Where(x => x.DocNo == info.TransferOutDocNo && x.ToWhId == whid).FirstOrDefault();
                if (transferOut is null|| transferOut.KnifeTransferOutLine_KnifeTransferOut.Count==0)//防止调出单没有填刀具  有必要吗?
                {
                    MSD.AddModelError("", "未找到有效的调出单");
                    return;
                }
                var transferIn = DC.Set<KnifeTransferIn>()
                  .Where(x => x.ID == transferOut.ID).FirstOrDefault();//调入与调出同id保证1对1
                if (transferIn is not null)
                {
                    MSD.AddModelError("", "此调出单已被使用");
                    return;
                }
                //校验无误就初始化vm信息
                var DocNoVm = Wtm.CreateVM<BaseSequenceDefineVM>();//单号vm
                var KnifeTransferInDocNo = DocNoVm.GetSequence("KnifeTransferInRule", tran);//生成调入单单号
                Entity.ID = transferOut.ID;     //同id保证1对1
                Entity.DocNo = KnifeTransferInDocNo;
                Entity.Status = KnifeOrderStatusEnum.Open;
                Entity.HandledById = handledBy.ID.ToString();
                Entity.WhLocationId = whLocation.ID;
                Entity.KnifeTransferInLine_KnifeTransferIn = new List<KnifeTransferInLine>();
                foreach(var outline in transferOut.KnifeTransferOutLine_KnifeTransferOut)
                {
                    Entity.KnifeTransferInLine_KnifeTransferIn.Add(new KnifeTransferInLine
                    {
                        KnifeId = outline.KnifeId,Knife= outline.Knife
                    });
                }
                DC.SaveChanges();

            }
            catch (Exception e)
            {
                MSD.AddModelError("", "未知错误:" + e.Message);
                return;
            }
        }
    }
}
