using ATI.Loyalty.Lite.Client.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace ATI.Loyalty.Lite.Client.UserControls
{
    /// <summary>
    /// Interaction logic for uctlEventTicketPickUp.xaml
    /// </summary>
    public partial class uctlEventTicketPickUp : UserControl
    {
        public uctlEventTicketPickUp()
        {
            InitializeComponent();

            //User Control, Authorix=zation box is not following MVVM Pattern
            //So this is the heck to Call ICommand on Auth Success.
            this.AuthorizationBox.AuthorizationConfirmed += new uctlAuthorizationBox.authorizationconfirmed(AuthorizationSubmit_Click);

            Dispatcher.BeginInvoke(new System.Action(() => { Keyboard.Focus(txtAllocationCount); }),
                               System.Windows.Threading.DispatcherPriority.Loaded);
        }

        /// <summary>
        /// Authorizations the submit click.
        /// </summary>
        private void AuthorizationSubmit_Click()
        {
            EventTicketPickUpVM eventPickUpVM = (EventTicketPickUpVM)DataContext;
            if (eventPickUpVM.Authorization.CanExecute(null))
                eventPickUpVM.Authorization.Execute(null);
        }


        /// <summary>
        /// Handles the IsVisibleChanged event of the AuthorizationBox control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="DependencyPropertyChangedEventArgs"/> instance containing the event data.</param>
        private void AuthorizationBox_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            if (!AuthorizationBox.IsVisible)
            {
                Dispatcher.BeginInvoke(new System.Action(() => { Keyboard.Focus(txtAllocationCount); }),
                               System.Windows.Threading.DispatcherPriority.Loaded);
            }
        }
    }
}
