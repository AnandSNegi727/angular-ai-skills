using Ati.Buckets.Models.Messages.Request.Earnings;
using ATI.Loyalty.Common.Data2.DAL.Abstractions;
using ATI.Loyalty.Common.Data2.DAL.Repositories;
using ATI.Loyalty.Common.Data2.Helper;
using ATI.Loyalty.Common.Shared.BusinessObjects.Gateway;
using ATI.Loyalty.Models.BO.Flag;
using ATI.Loyalty.WebApp.CommonBase;
using DocumentFormat.OpenXml.Drawing.Charts;
using System;
using System.Collections.Generic;
using System.Linq;
using ContainerUnity = ATI.Loyalty.Common.Container.Unity;

namespace ATI.Loyalty.WebApp
{
    public partial class TransactionArchiving : BasePage
    {
        private const string Flag = "Transaction Archiving";

        protected void Page_Load(object sender, EventArgs e)
        {
            long playerId = 0;
            if (Session["PlayerId"] != null)
            {
                playerId = Convert.ToInt64(Session["PlayerId"].ToString());
            }

            IPlayerDAL playerDAL = new PlayerDAL(ContainerUnity.Resolve<IRepositoryHelper>());
            List<PlayerFlag> flags = playerDAL.GetPlayerFlags(playerId)?.ToList();

            var transactionArchivingFlag = flags.FirstOrDefault(x => x.FlagTypeName.Equals(Flag, StringComparison.OrdinalIgnoreCase));
            if (transactionArchivingFlag != null)
            {


                DateTimeOffset flagDto = transactionArchivingFlag.UpdatedDate;
                TimeZoneInfo localZone = null;
                DateTime clientDateTime = DateTime.Now;
                if (base.Session["TimeZone"] != null)
                {
                    localZone = TimeZoneInfo.FindSystemTimeZoneById(base.Session["TimeZone"].ToString());
                }
                if (localZone != null)
                {
                    clientDateTime = TimeZoneInfo.ConvertTimeFromUtc(Convert.ToDateTime(flagDto.UtcDateTime), localZone);
                }
                else
                {
                    clientDateTime = flagDto.UtcDateTime.ToLocalTime();
                }
                txtArchivingDate.Text = clientDateTime.ToString();


               
            }
        }
    }
}