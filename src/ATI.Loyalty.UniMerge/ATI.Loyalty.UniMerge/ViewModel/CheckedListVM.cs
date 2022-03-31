using QuickMerge.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuickMerge.ViewModel
{
    public class CheckedListVM : ViewModelBase
    {
        #region Private Variables
        private bool _isChecked;
        #endregion

        #region Public Events
        /// <summary>
        /// Occurs when [CheckBox checked].
        /// </summary>
        public event EventHandler CheckBoxChecked;
        #endregion

        #region Public Properties
        /// <summary>
        /// Gets or sets a value indicating whether this instance is checked.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is checked; otherwise, <c>false</c>.
        /// </value>
        public bool IsChecked
        {
            get { return _isChecked; }
            set
            {
                _isChecked = value;
                NotifyPropertyChanged("IsChecked");

                if (CheckBoxChecked != null)
                    CheckBoxChecked(this, null);
            }
        }

        /// <summary>
        /// Gets the name of the item.
        /// </summary>
        /// <value>
        /// The name of the item.
        /// </value>
        public string ItemName
        {
            get;
            private set;
        }
        #endregion

        #region Constructor
        /// <summary>
        /// Initializes a new instance of the <see cref="CheckedListVM"/> class.
        /// </summary>
        /// <param name="itemName">Name of the item.</param>
        public CheckedListVM(string itemName)
        {
            ItemName = itemName;
        } 
        #endregion
    }
}
