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
namespace WMS.ViewModel.KnifeManagement.KnifeTransferOutVMs
{
    public partial class KnifeTransferOutVM : BaseCRUDVM<KnifeTransferOut>
    {
        
        public List<string> KnifeManagementKnifeTransferOutFTempSelected { get; set; }

        public KnifeTransferOutVM()
        {
            
        }

        protected override void InitVM()
        {
            
        }

        public override DuplicatedInfo<KnifeTransferOut> SetDuplicatedCheck()
        {
            var rv = CreateFieldsInfo(SimpleField(x => x.DocNo));
            return rv;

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

        public void DoInitByInfo(KnifeTransferOutInputInfo info, IDbContextTransaction tran)
        {
            try
            {
                //校验
                //1.仓管员当前登录状态
                if (!Wtm.LoginUserInfo.Attributes.HasKey("WarehouseId") || Wtm.LoginUserInfo.Attributes["WarehouseId"] == null)
                {
                    MSD.AddModelError("", "登录信息已过期，请重新登录");
                    return;
                }
                Guid whid;//当前pda持有者(仓管员)的存储地点
                Guid.TryParse(Wtm.LoginUserInfo.Attributes["WarehouseId"].ToString(), out whid);
                //2.info非空检验
                if (string.IsNullOrEmpty(info.ToWhId) 
                    || info.Knifes is null || info.Knifes.Count == 0
                    )
                {
                    MSD.AddModelError("", "输入参数不足 请检查");
                    return;
                }
                //3.调出单的目标调入存储地点和和当前登录用户的所在存储地点不一致    一致的属于移库操作 在一步式的初始化中实现 这里是单独的调出操作
                var ToWh = DC.Set<BaseWareHouse>().FirstOrDefault(x => x.ID.ToString() == info.ToWhId);
                if (ToWh.ID == whid)
                {
                    MSD.AddModelError("", "调出单的目标调入存储地点不可与当前登录的存储地点一致");
                    return;

                }
                //给调出单vm赋值
                var handledBy = DC.Set<FrameworkUser>().FirstOrDefault(x => x.Name == LoginUserInfo.Name);//经办人
                var DocNoVm = Wtm.CreateVM<BaseSequenceDefineVM>();//单号vm
                var KnifeTransferOutDocNo = DocNoVm.GetSequence("KnifeTransferOutRule", tran);//生成调出单单号


                Entity.HandledById = handledBy.ID.ToString();


            }
            catch (Exception e)
            {
                MSD.AddModelError("捕获到异常:", e.Message);
                return;
            }
        }

        public void DoApproved()
        {
            throw new NotImplementedException();
        }
    }
}
