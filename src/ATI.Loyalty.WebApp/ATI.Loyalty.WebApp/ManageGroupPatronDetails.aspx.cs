using ATI.Loyalty.WebApp.CommonBase;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ATI.Loyalty.WebApp
{
    // TODO :Work in progress  UI implemented , 
    public partial class ManageGroupPatronDetails : BasePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {



            List<Player> list = new List<Player>();
            list.Add(new Player() { Id = 1, UniversalPlayerId = "UI0001", PlayerName = "Deepak", Earner = "N", Redeemer = "Y" });
            list.Add(new Player() { Id = 2, UniversalPlayerId = "UI0001", PlayerName = "Deepak", Earner = "N", Redeemer = "Y" });
            list.Add(new Player() { Id = 3, UniversalPlayerId = "UI0001", PlayerName = "Deepak", Earner = "N", Redeemer = "Y" });
            list.Add(new Player() { Id = 4, UniversalPlayerId = "UI0001", PlayerName = "Deepak", Earner = "N", Redeemer = "Y" });


            GridView1.DataSource = list;
            GridView1.DataBind();

        }



        // Need to removed 

        public class Player
        {

            public int Id { get; set; }
            public string UniversalPlayerId { get; set; }
            public string PlayerName { get; set; }
            public string Earner { get; set; }
            public string Redeemer { get; set; }
        }
    }
}