using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ATI.Loyalty.WebApp.UCConfig
{
    public partial class ucHtmlEditor : System.Web.UI.UserControl
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }
        public void ResetControl()
        {
            WebHtmlEditor1.Text = string.Empty;
        }
        public void InsertString(string token)
        {
            Page.ClientScript.RegisterClientScriptBlock(this.GetType(), "scriptInsertString", "insertObject();", true);
        }
        public string HtmlText
        {
            get
            {
                return WebHtmlEditor1.Text;
            }
            set
            {
                WebHtmlEditor1.Text = value;
            }
        }
        public string TextPlain
        {
            get
            {
                return WebHtmlEditor1.TextPlain;
            }
            set
            {
                WebHtmlEditor1.Text = value;
            }
        }
        public bool Enabled
        {
            get
            {
                return WebHtmlEditor1.Enabled;
            }
            set
            {
                WebHtmlEditor1.Enabled = value;
            }
        }
    }
}