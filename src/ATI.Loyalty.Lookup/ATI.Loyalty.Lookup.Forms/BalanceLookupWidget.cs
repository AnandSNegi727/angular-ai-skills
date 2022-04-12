using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using BalanceLookupWidgetForms.DAL;
using BalanceLookupWidgetForms.Entity;
using BalanceLookupWidgetForms.svcOpen;
using System.Threading;
using ATI.Loyalty.Lookup.Forms.Properties;

namespace BalanceLookupWidgetForms
{
    public partial class BalanceLookupWidget : Form
    {

        public BalanceLookupWidget()
        {
            InitializeComponent();

            string[] corp = new string[5];
            var settings = new Settings();

            for (int i = 0; i < 5; i++)
            {
                if (i < 5 - settings.CorpCode.Count)
                    corp[i] = "";
                else
                    corp[i] = settings.CorpCode[i + settings.CorpCode.Count - 5];
            }
            buttonA.Visible = corp[0] == "" ? false : true;
            buttonB.Visible = corp[1] == "" ? false : true;
            buttonC.Visible = corp[2] == "" ? false : true;
            buttonD.Visible = corp[3] == "" ? false : true;
            buttonE.Visible = corp[4] == "" ? false : true;

            buttonA.Text = corp[0];
            buttonB.Text = corp[1];
            buttonC.Text = corp[2];
            buttonD.Text = corp[3];
            buttonE.Text = corp[4];
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button0_Click(object sender, EventArgs e)
        {
            txtPlayerID.Text += "0";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            txtPlayerID.Text += "1";
        }

        private void button2_Click(object sender, EventArgs e)
        {
            txtPlayerID.Text += "2";
        }

        private void button3_Click(object sender, EventArgs e)
        {
            txtPlayerID.Text += "3";
        }

        private void button4_Click(object sender, EventArgs e)
        {
            txtPlayerID.Text += "4";
        }

        private void button5_Click(object sender, EventArgs e)
        {
            txtPlayerID.Text += "5";
        }

        private void button6_Click(object sender, EventArgs e)
        {
            txtPlayerID.Text += "6";
        }

        private void button7_Click(object sender, EventArgs e)
        {
            txtPlayerID.Text += "7";
        }

        private void button8_Click(object sender, EventArgs e)
        {
            txtPlayerID.Text += "8";
        }

        private void button9_Click(object sender, EventArgs e)
        {
            txtPlayerID.Text += "9";
        }

        private void buttonReset_Click(object sender, EventArgs e)
        {
            txtPlayerID.Text = "";
        }

        private void buttonBack_Click(object sender, EventArgs e)
        {
            if (txtPlayerID.Text != string.Empty)
                txtPlayerID.Text = txtPlayerID.Text.Substring(0, txtPlayerID.Text.Length - 1);
        }

        private void buttonA_Click(object sender, EventArgs e)
        {
            txtPlayerID.Text += buttonA.Text;
        }

        private void buttonB_Click(object sender, EventArgs e)
        {
            txtPlayerID.Text += buttonB.Text;
        }

        private void buttonC_Click(object sender, EventArgs e)
        {
            txtPlayerID.Text += buttonC.Text;
        }

        private void buttonD_Click(object sender, EventArgs e)
        {
            txtPlayerID.Text += buttonD.Text;
        }

        private void buttonE_Click(object sender, EventArgs e)
        {
            txtPlayerID.Text += buttonE.Text;
        }

        private void buttonExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void buttonEnter_Click(object sender, EventArgs e)
        {
            LookupPlayer();
        }

        private void GetPlayerBalance(string sessionid, string playerid)
        {

        }

        private void LookupPlayer()
        {
            var settings = new Settings();

            string uPlayerID = "";
            string localPlayerID = "";

            if (!string.IsNullOrEmpty(txtPlayerID.Text))
            {
                txtPlayerID.Text = txtPlayerID.Text.Trim();
            }

            bool corpCodeFound = false;

            foreach (string corp in settings.CorpCode)
            {
                if (!string.IsNullOrEmpty(txtPlayerID.Text) && txtPlayerID.Text.Substring(0, 1).ToUpper() == corp.Substring(0, 1).ToUpper())
                {
                    corpCodeFound = true;
                }
            }

            if (txtPlayerID.Text.Length == 11 && corpCodeFound)
            {
                uPlayerID = txtPlayerID.Text.ToUpper();

                var id = ATIDAL.usp_PlayerIDByExternalID_sel(uPlayerID);
                if (id > 0)
                    localPlayerID = id.ToString();
                else
                    localPlayerID = "(none found)";
            }
            else
            {
                localPlayerID = txtPlayerID.Text;

                int playerid;
                if (int.TryParse(localPlayerID, out playerid))
                {
                    try
                    {
                        List<ExternalIDName> list = ATIDAL.usp_ExternalIDNameByPlayerID_sel(playerid);
                        if (list.Count > 0)
                        {
                            uPlayerID = list[0].ExternalID;
                        }
                        else
                        {
                            MessageBox.Show(settings.MsgPlayerNotFount);
                            return;
                        }
                    }
                    catch
                    {
                        MessageBox.Show(settings.MsgDatabaseError);
                        return;
                    }

                }
                else
                {
                    MessageBox.Show(settings.MsgInvalidPlayerID);
                    return;
                }
            }


            try
            {

                using (OpenGatewayMessage client = new svcOpen.OpenGatewayMessage())
                {
                    bool error;
                    bool errorSpecified;
                    string errmsg;
                    string clientid = System.Configuration.ConfigurationManager.AppSettings["Client"].ToString(); // "Jon";
                    string authorzationcode = System.Configuration.ConfigurationManager.AppSettings["AuthorizationKey"].ToString(); // "Wolfe";
                    string sessionid = client.OpenSession(clientid, authorzationcode, out error, out errorSpecified, out errmsg);  //client.OpenSession(out error, out errmsg, clientid, authorzationcode);
                    if (error)
                    {
                        MessageBox.Show(errmsg);
                    }
                    else
                    {
                        PlayerBalanceResponse one = null;
                        GetPlayerInfoResponse one1 = null;
                        List<Thread> threads = new List<Thread>();
                        threads.Add(new Thread(() => one = client.GetPlayerBalance(sessionid, new PlayerBalanceRequest() { playerId = uPlayerID, includeAll = true, includeAllSpecified = true, requestSource = settings.PlayerBalanceRequestSource })));
                        threads.Add(new Thread(() => one1 = client.GetPlayerInfo(sessionid, new GetPlayerInfoRequest() { playerId = uPlayerID })));
                        foreach (var thread in threads)
                            thread.Start();
                        foreach (var thread in threads)
                            thread.Join();

                        if (one.errorCode != null)
                        {
                            MessageBox.Show(one.errorText);
                        }
                        else
                        {
                            StringBuilder sb = new StringBuilder();
                            //sb.AppendFormat("{0}\t{1}\n", one1.playerProfile.fullName, "");
                            //sb.AppendFormat("{0}\t{1}\n", list[0].ExternalID, "");
                            if (one != null && one.playerBalanceList != null)
                            {
                                foreach (var row in one.playerBalanceList)
                                {
                                    decimal balance = row.accountBalance;
                                    if (settings.BucketFilter.Contains(row.accountId))
                                    {
                                        if (settings.CurrencyBuckets.Contains(row.accountId))
                                        {
                                            balance = row.accountBalance / (decimal)settings.CurrencyConversion;
                                            sb.AppendFormat("{0}{1:C}\n", settings.BucketName.PadRight(25, ' '), balance);
                                        }
                                        else
                                        {
                                            sb.AppendFormat("{0}{1}\n", settings.BucketName.PadRight(25, ' '), balance);
                                        }
                                    }
                                }
                            }
                            //MessageBox.Show(sb.ToString());

                            BalancePopup popup = new BalancePopup(one1.playerProfile.fullName, uPlayerID, localPlayerID, sb.ToString());
                            popup.ShowDialog();

                            txtPlayerID.Clear();
                        }
                    }
                    //MessageBox.Show(list[0].ExternalID, list[0].Name);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(Settings.Default.MsgGatewayError + ex.Message);
            }
        }

        private void txtPlayerID_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                LookupPlayer();
            }
        }



    }
}
