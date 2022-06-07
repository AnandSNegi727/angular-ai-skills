using ATI.Loyalty.WebApp.Enums;
using System;
using System.Web.UI;

namespace ATI.Loyalty.WebApp.MessageControls
{
    public partial class ucMessage : System.Web.UI.UserControl
    {
        #region Variable Declaration

        /// <summary>
        /// Gets or sets a value indicating whether [show close icon].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [show close icon]; otherwise, <c>false</c>.
        /// </value>
        internal bool ShowCloseIcon = true;
        /// <summary>
        /// Gets or sets a value indicating whether [show close buctton].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [show close buctton]; otherwise, <c>false</c>.
        /// </value>
        internal bool ShowCloseButton { get; set; }
        /// <summary>
        /// Gets or sets a value indicating whether [show proceed buctton].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [show proceed buctton]; otherwise, <c>false</c>.
        /// </value>
        internal bool ShowProceedButton { get; set; }
        /// <summary>
        /// Gets or sets the header text.
        /// </summary>
        /// <value>
        /// The header text.
        /// </value>
        internal string HeaderText { get; set; }
        /// <summary>
        /// Gets or sets the body text.
        /// </summary>
        /// <value>
        /// The body text.
        /// </value>
        internal string BodyText { get; set; }
        /// <summary>
        /// Gets or sets the type of the modal.
        /// </summary>
        /// <value>
        /// The type of the modal.
        /// </value>
        internal ModalType ModalType { get; set; }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        public delegate void ProceedEventHandler(object sender, EventArgs e);
        /// <summary>
        /// Occurs when [proceed].
        /// </summary>
        public event ProceedEventHandler Proceed;

        /// <summary>
        /// Occurs when [cancel].
        /// </summary>
        public event ProceedEventHandler Cancel;

        /// <summary>
        /// Gets or sets the close button text.
        /// </summary>
        /// <value>
        /// The close button text.
        /// </value>
        internal string CloseButtonText { get; set; } = "Close";

        /// <summary>
        /// Gets or sets the proceed button text.
        /// </summary>
        /// <value>
        /// The proceed button text.
        /// </value>
        internal string ProceedButtonText { get; set; } = "Proceed";
        #endregion


        #region Method Declaration
        /// <summary>
        /// Handles the Load event of the Page control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        /// <summary>
        /// Handles the Click event of the btnWarningProceed control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnWarningProceed_Click(object sender, EventArgs e)
        {
            RaiseProceedEvent(this, e);
        }

        /// <summary>
        /// Handles the Click event of the btnWarningCancel control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnWarningCancel_Click(object sender, EventArgs e)
        {
            RaiseCancelEvent(this, e);
        }

        /// <summary>
        /// Handles the Click event of the btnSuccessProceed control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnSuccessProceed_Click(object sender, EventArgs e)
        {
            RaiseProceedEvent(this, e);
        }

        /// <summary>
        /// Handles the Click event of the btnSuccessCancel control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnSuccessCancel_Click(object sender, EventArgs e)
        {
            RaiseCancelEvent(this, e);
        }

        /// <summary>
        /// Handles the Click event of the btnErrorProceed control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnErrorProceed_Click(object sender, EventArgs e)
        {
            RaiseProceedEvent(this, e);
        }

        /// <summary>
        /// Handles the Click event of the btnErrorCancel control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        protected void btnErrorCancel_Click(object sender, EventArgs e)
        {
            RaiseCancelEvent(this, e);
        }

        /// <summary>
        /// Raises the proceed event.
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void RaiseProceedEvent(object sender, EventArgs e)
        {
            if (Proceed != null)
            {
                Proceed(this, e);
            }
        }

        /// <summary>
        /// Raises the cancel event.
        /// </summary>
        /// <param name="sender">The sender.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void RaiseCancelEvent(object sender, EventArgs e)
        {
            if (Cancel != null)
            {
                Cancel(this, e);
            }
            else
            {
                this.Visible = false;
            }
        }

        /// <summary>
        /// Shows the message box.
        /// </summary>
        internal void ShowMessageBox()
        {
            SetUiComponents();

            //Show the Message Box.
            Page.ClientScript.RegisterStartupScript(this.GetType(), "Popup", "ShowModalWindow('" + ModalType.ToString() + "', '" + HeaderText + "', '" + BodyText + "');", true);
        }

        /// <summary>
        /// Shows the message box.
        /// </summary>
        internal void ShowMessageBox(bool isOnMasterPage)
        {
            this.SetUiComponents();

            if (isOnMasterPage)
            {
                //Show the Message Box.
                Page.ClientScript.RegisterStartupScript(this.GetType(), "Popup", "ShowModalWindow('" + ModalType.ToString() + "', '" + HeaderText + "', '" + BodyText + "');", true);
            }
            else
            {
                ScriptManager.RegisterStartupScript(this.Page, GetType(), "Popup", "ShowModalWindow('" + ModalType.ToString() + "', '" + HeaderText + "', '" + BodyText + "');", true);
            }
        }

        internal void ShowMessageBox_AsyncPostback()
        {
            SetUiComponents();
            //Show the Message Box.            
            ScriptManager.RegisterStartupScript(this.Page, GetType(), "Popup", "ShowModalWindow('" + ModalType.ToString() + "', '" + HeaderText + "', '" + BodyText + "');", true);
        }
        internal void SetUiComponents()
        {
            this.Visible = true;
            btnCloseWarningModal.Visible = ShowCloseButton;
            btnCloseErrorModal.Visible = ShowCloseButton;
            btnCloseSuccessModal.Visible = ShowCloseButton;

            btnErrorProceed.Visible = ShowProceedButton;
            btnWarningProceed.Visible = ShowProceedButton;
            btnSuccessProceed.Visible = ShowProceedButton;

            btnCloseWarningModal.Text = CloseButtonText;
            btnCloseSuccessModal.Text = CloseButtonText;
            btnCloseErrorModal.Text = CloseButtonText;

            btnErrorProceed.Text = ProceedButtonText;
            btnWarningProceed.Text = ProceedButtonText;
            btnSuccessProceed.Text = ProceedButtonText;

            btnCloseIcon.Visible = ShowCloseIcon;
        }
        #endregion
    }
}
