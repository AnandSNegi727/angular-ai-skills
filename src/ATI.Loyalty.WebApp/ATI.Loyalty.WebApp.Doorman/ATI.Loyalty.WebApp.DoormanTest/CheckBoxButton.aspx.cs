using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace DoormanTest
{
    public partial class CheckboxButton : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            BindMonth();
        }

        private void BindMonth() {
            //for (int i=0; i<28; i++) {
            //    rblDays.Items.Add(new ListItem("", i.ToString()));
            //}
            //rblDays.SelectedValue = "10";
        }
    }
}