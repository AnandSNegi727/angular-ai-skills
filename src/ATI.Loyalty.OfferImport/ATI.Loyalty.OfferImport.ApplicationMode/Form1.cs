using System;
using System.IO;
using System.Windows.Forms;

namespace ATI.Loyalty.OfferImport.ApplicationMode
{
    /// <summary>
    /// 
    /// </summary>
    /// <seealso cref="System.Windows.Forms.Form" />
    public partial class frmApplicationMode : Form
    {
        /// <summary>
        /// The form context
        /// </summary>
        System.Configuration.Install.InstallContext formContext;
        /// <summary>
        /// The filepath
        /// </summary>
        string filepath = string.Empty;
        /// <summary>
        /// Initializes a new instance of the <see cref="frmApplicationMode"/> class.
        /// </summary>
        public frmApplicationMode()
        {
            InitializeComponent();
        }
        /// <summary>
        /// Initializes a new instance of the <see cref="frmApplicationMode"/> class.
        /// </summary>
        /// <param name="context">The context.</param>
        /// <param name="_path">The path.</param>
        public frmApplicationMode(System.Configuration.Install.InstallContext context, string _path)
        {
            formContext = context;
            InitializeComponent();
            this.CenterToScreen();
            filepath = _path;
        }

        /// <summary>
        /// Handles the Click event of the btnProcced control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void btnProcced_Click(object sender, EventArgs e)
        {
            string applicationModeType = string.Empty;
            if (optBoyd.Checked)
            {
                applicationModeType = optBoyd.Text;
            }
            else if (optStandard.Checked)
            {
                applicationModeType = optStandard.Text;
            }

            string filename = filepath + "\\ApplicationMode.txt";
            File.WriteAllText(filename, applicationModeType);
            Application.Exit();

        }
    }
}
