using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using BUSINESS.Manager;
using System.Data;

namespace ATI.Loyalty.WebApp
{
    public partial class ConfigurationTiersSliceOff : System.Web.UI.Page
    {
        DataSet dsTierSliceOff = new DataSet();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindTierSliceDataGrid();
            }
          
        }
        private void BindTierSliceDataGrid()
        {
            try
            {
                TierConfigManager objTierConfigManager = new TierConfigManager();
               // dsTierSliceOff = objTierConfigManager.
                if (dsTierSliceOff.Tables[0].Rows.Count > 0)
                {
                    wdgConfigTierSliceOff.DataSource = dsTierSliceOff;
                    wdgConfigTierSliceOff.DataBind();

                }

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

    }
}
