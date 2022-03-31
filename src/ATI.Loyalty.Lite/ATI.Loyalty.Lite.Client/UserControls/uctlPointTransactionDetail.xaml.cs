using HALo.SideCar.Client.Interfaces;
using System.Windows.Controls;

namespace HALo.SideCar.Client.UserControls
{
    /// <summary>
    /// Interaction logic for uctlPointTransactionDetail.xaml
    /// </summary>
    public partial class uctlPointTransactionDetail : UserControl, IPointTransactionDetailView
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="uctlPointTransactionDetail"/> class.
        /// </summary>
        public uctlPointTransactionDetail()
        {
            InitializeComponent();
        }
    }
}
