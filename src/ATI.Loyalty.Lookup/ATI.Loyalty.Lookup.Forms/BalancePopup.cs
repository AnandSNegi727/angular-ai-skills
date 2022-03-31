using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace BalanceLookupWidgetForms
{
    public partial class BalancePopup : Form
    {
        public BalancePopup(String name, String univId, String localId, String balances)
        {
            InitializeComponent();

            lblName.Text = name;
            lblPlayerID.Text = localId;
            lblUnivId.Text = univId;
            lblBalance.Text = balances;
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
