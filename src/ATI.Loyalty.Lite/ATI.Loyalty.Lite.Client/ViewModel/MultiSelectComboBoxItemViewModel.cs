using Prism.Mvvm;

namespace ATI.Loyalty.Lite.Client.ViewModel
{
    /// <summary>
    /// MultiSelectComboBoxItemViewModel Class
    /// </summary>
    /// <seealso cref="Prism.Mvvm.BindableBase" />
    public class MultiSelectComboBoxItemViewModel : BindableBase
    {
        #region Private Fields

        private bool _isSelected;
        private string _itemDisplay;
        private long _itemId;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the item identifier.
        /// </summary>
        /// <value>
        /// The item identifier.
        /// </value>
        public long ItemId
        {
            get { return _itemId; }
            set
            {
                this.SetProperty<long>(ref _itemId, value);
            }
        }

        /// <summary>
        /// Gets or sets the item display.
        /// </summary>
        /// <value>
        /// The item display.
        /// </value>
        public string ItemDisplay
        {
            get { return _itemDisplay; }
            set
            {
                this.SetProperty<string>(ref _itemDisplay, value);
            }
        }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is selected.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is selected; otherwise, <c>false</c>.
        /// </value>
        public bool IsSelected
        {
            get { return _isSelected; }
            set
            {
                this.SetProperty<bool>(ref _isSelected, value);
            }
        }
        #endregion

        #region Constructors
        /// <summary>
        /// Initializes a new instance of the <see cref="MultiSelectComboBoxItemViewModel"/> class.
        /// </summary>
        public MultiSelectComboBoxItemViewModel()
        {
        }
        #endregion
    }
}
