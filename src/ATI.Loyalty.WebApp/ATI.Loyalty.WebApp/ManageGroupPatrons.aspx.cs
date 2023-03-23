using ATI.Loyalty.WebApp.Business;
using ATI.Loyalty.WebApp.CommonBase;
using System;

namespace ATI.Loyalty.WebApp
{
    // TODO : work in progres 
    public partial class ManageGroupPatrons : BasePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            BindGroupDetails();
        }

        protected void BtnAddPlayer_Click(object sender, EventArgs e)
        {

        }

        protected void BtnRemovePlayer_Click(object sender, EventArgs e)
        {

        }

        protected void LbDownloadSampleXls_Click(object sender, EventArgs e)
        {
            try
            {
                Response.ContentType = "application/vnd.ms-excel";
                Response.AppendHeader("Content-Disposition", "attachment; filename=GropuPatrons.xlsx");
                Response.TransmitFile(Server.MapPath("~/SampleDownloads/Limits/GropuPatrons.xlsx"));
                Response.Flush();
                Response.Close();
                return;
            }
            catch (Exception ex)
            {
                ErrorLoggerDAL.ErrorLog("lbDownloadSampleXls_Click", "GropuPatrons", ex.Message);
            }
        }

        protected void LnkDownloadErros_Click(object sender, EventArgs e)
        {

        }



        private void BindGroupDetails()
        {

        }
    }
}