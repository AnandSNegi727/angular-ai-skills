using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using ATI.Loyalty.Rewards.DAL;
using ATI.Loyalty.Doorman.Common;
using ATI.Loyalty.Rewards.Data.ChoiceCredit;

namespace ATI.Loyalty.WebApp
{
    public partial class ucExchangeFreeTableBet : System.Web.UI.UserControl
    {
        ChoiceCreditDAL dal = new ChoiceCreditDAL();

        #region initilize UI, Data
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                BindLookUpTypeExpire();
                Reset();
            }
            lblMessage.Text = " ";
        }
        public void Reset()
        {
            BindList();
            lstObject_SelectedIndexChanged(null, null);
        }
        protected void Page_Init(object sender, EventArgs e)
        {
            BindCalendar();
        }
        private void BindCalendar()
        {
            Page.ClientScript.RegisterClientScriptBlock(this.GetType(), "scriptEXFrom", ATI.Loyalty.Doorman.Common.Utility.addcalendar(txtEXFromDate), true);
            Page.ClientScript.RegisterClientScriptBlock(this.GetType(), "scriptEXTo", ATI.Loyalty.Doorman.Common.Utility.addcalendar(txtEXToDate), true);
        }
        private void BindList()
        {
            lstObject.DataSource = dal.ExFreeTableBetGet(null);
            lstObject.DataTextField = "Name";
            lstObject.DataValueField = "ID";
            lstObject.DataBind();
        }
        private void BindLookUpTypeExpire()
        {
            ddlExpire.DataSource = dal.LookUpTypeExpireGet();
            ddlExpire.DataTextField = "Name";
            ddlExpire.DataValueField = "ID";
            ddlExpire.DataBind();
        }
        #endregion

        #region UI Display and Event
        private void Display(ExFreeTableBet one)
        {
            hidID.Value = one.ID.ToString();
            txtName.Text = one.Name;
            txtEXFromDate.Text = string.Format("{0:MM/dd/yyyy}", one.FromDate);
            txtEXFromTime.Text = string.Format("{0:hh:mm tt}", one.FromDate);
            txtEXToDate.Text = string.Format("{0:MM/dd/yyyy}", one.ToDate);
            txtEXToTime.Text = string.Format("{0:hh:mm tt}", one.ToDate);
            txtCode.Text = one.Code;
            txtChoiceCredit.Text = one.ChoiceCreditValue.ToString();
            txtExchange.Text = one.ExchangeValue.ToString();
            txtExpire.Text = one.Expire.ToString();
            ddlExpire.SelectedValue = one.ExpireTypeID.ToString();
            if (one.OnIcon == null)
            {
                imgbtnOn.ImageUrl = "~/Images/NoImage.png";
            }
            else
            {
                Session["OnIconBytes"] = one.OnIcon;
                imgbtnOn.ImageUrl = "~/UCConfig/pngOnViewer.ashx";
            }
            if (one.OffIcon == null)
            {
                imgbtnOff.ImageUrl = "~/Images/NoImage.png";
            }
            else
            {
                Session["OffIconBytes"] = one.OffIcon;
                imgbtnOff.ImageUrl = "~/UCConfig/pngOffViewer.ashx";
            }
        }
        protected void lstObject_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstObject.SelectedIndex != -1)
            {
                ExFreeTableBet one = dal.ExFreeTableBetGet(Convert.ToInt64(lstObject.SelectedValue))[0];
                Display(one);
                pnlObjectDetail.Enabled = true;
            }
            else
            {
                btnAddObject_Click(null, null);
                txtEXFromDate.Text = "";
                txtEXToDate.Text = "";
                pnlObjectDetail.Enabled = false;
            }
        }
        protected void btnAddObject_Click(object sender, ImageClickEventArgs e)
        {
            ExFreeTableBet one = new ExFreeTableBet();
            one.Name = "";
            one.FromDate = DateTime.Now.Date;
            one.ToDate = DateTime.Now.Date;
            one.ExpireTypeID = 1;
            Display(one);
            lstObject.SelectedIndex = -1;
            pnlObjectDetail.Enabled = true;
        }
        #endregion

        #region Add/Edit/Save/Delete
        /// <summary>
        /// Valids the configuration.
        /// </summary>
        /// <returns></returns>
        private bool ValidConfig()
        {
            if (ATI.Loyalty.Doorman.Common.Utility.IsRequired(txtName, "Description", lblMessage)) return false;
            if (ATI.Loyalty.Doorman.Common.Utility.IsValidInt(txtExchange, "Free Table Bet Value", lblMessage)) return false;
            if (ATI.Loyalty.Doorman.Common.Utility.IsValidInt(txtExpire, "Expire", lblMessage)) return false;
            if (ATI.Loyalty.Doorman.Common.Utility.IsValidFromTo(txtEXFromDate, txtEXFromTime, txtEXToDate, txtEXToTime, "Exchange Datetime", lblMessage)) return false;
            return true;
        }
        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (ValidConfig())
            {
                ExFreeTableBet one = new ExFreeTableBet();
                one.Name = txtName.Text;
                one.FromDate = ATI.Loyalty.Doorman.Common.Utility.CombineDateAndTime(txtEXFromDate.Text, txtEXFromTime.Text);
                one.ToDate = ATI.Loyalty.Doorman.Common.Utility.CombineDateAndTime(txtEXToDate.Text, txtEXToTime.Text);
                one.Code = txtCode.Text;
                one.ChoiceCreditValue = Convert.ToInt32(txtChoiceCredit.Text);
                one.ExchangeValue = Convert.ToInt32(txtExchange.Text);
                one.Expire = Convert.ToInt32(txtExpire.Text);
                one.ExpireTypeID = Convert.ToInt32(ddlExpire.SelectedValue);
                one.OnIcon = Session["OnIconBytes"] as byte[];
                one.OffIcon = Session["OffIconBytes"] as byte[];
                one.Active = true;
                one.UpdatedBy = Session["LoginName"].ToString();
                if (Convert.ToInt64(hidID.Value) > 0)
                {
                    one.ID = Convert.ToInt64(hidID.Value);
                    one = dal.ExFreeTableBetUpdate(one);
                    lblMessage.Text = "Configuration Saved";
                }
                else
                {
                    one = dal.ExFreeTableBetInsert(one);
                    BindList();
                    lstObject_SelectedIndexChanged(null, null);
                    lblMessage.Text = "Configuration Added";
                }
            }
        }
        protected void btnCancel_Click(object sender, EventArgs e)
        {
            Reset();
        }
        protected void btnDelete_Click(object sender, EventArgs e)
        {
            ExFreeTableBet one = new ExFreeTableBet();
            if (Convert.ToInt64(hidID.Value) > 0)
            {
                one.ID = Convert.ToInt64(hidID.Value);
                dal.ExFreeTableBetDelete(one);
                lblMessage.Text = "Configuration Deleted";
                BindList();
                lstObject_SelectedIndexChanged(null, null);
            }
            else
            {
                lblMessage.Text = "You cannot delete an unsaved confiugration";
            }
        }
        #endregion

        #region Icon On/Off Upload, Clear
        protected void imgbtnOn_Click(object sender, ImageClickEventArgs e)
        {
            hidIcon.Value = "On";
            wdwOnIcon.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Normal;
        }

        protected void imgbtnOff_Click(object sender, ImageClickEventArgs e)
        {
            hidIcon.Value = "Off";
            wdwOnIcon.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Normal;
        }

        protected void btnOnClear_Click(object sender, ImageClickEventArgs e)
        {
            Session["OnIconBytes"] = null;
            imgbtnOn.ImageUrl = "~/Images/NoImage.png";
        }

        protected void btnOffClear_Click(object sender, ImageClickEventArgs e)
        {
            Session["OffIconBytes"] = null;
            imgbtnOff.ImageUrl = "~/Images/NoImage.png";

        }

        protected void btnUploadImage_Click(object sender, ImageClickEventArgs e)
        {
            if (FileUpload1.PostedFile != null && FileUpload1.PostedFile.FileName != "")
            {
                byte[] imageSize = new byte[FileUpload1.PostedFile.ContentLength];
                HttpPostedFile uploadedImage = FileUpload1.PostedFile;
                uploadedImage.InputStream.Read(imageSize, 0, (int)FileUpload1.PostedFile.ContentLength);
                if (hidIcon.Value == "On")
                {
                    Session["OnIconBytes"] = imageSize;
                    imgbtnOn.ImageUrl = "~/UCConfig/pngOnViewer.ashx";
                }
                else
                {
                    Session["OffIconBytes"] = imageSize;
                    imgbtnOff.ImageUrl = "~/UCConfig/pngOffViewer.ashx";
                }
            }
            wdwOnIcon.WindowState = Infragistics.Web.UI.LayoutControls.DialogWindowState.Hidden;
        }
        #endregion

    }

}