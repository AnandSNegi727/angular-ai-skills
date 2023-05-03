using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using ATI.Loyalty.Common.Shared.Utilities;
using Prism.Commands;
using Prism.Mvvm;

namespace ATI.Loyalty.Lite.Client.ViewModel
{
    /// <summary>
    /// MultiSelectComboBoxViewModel class
    /// </summary>
    /// <seealso cref="Prism.Mvvm.BindableBase" />
    public class MultiSelectComboBoxViewModel : BindableBase
    {
        #region Private Fields
        ObservableCollection<MultiSelectComboBoxItemViewModel> _customItemsSourceCollection = new ObservableCollection<MultiSelectComboBoxItemViewModel>();
        DelegateCommand<MultiSelectComboBoxItemViewModel> _selectItemCommand;
        private Visibility _dropDownVisibility;
        private bool avoidSelectAllSelection = false;
        private bool avoidCyclicUpdate = false;
        private bool _isDropDownEnable;
        private string _dropDownText;
        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets a value indicating whether this instance is enable.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is enable; otherwise, <c>false</c>.
        /// </value>
        public bool IsDropDownEnable
        {
            get { return _isDropDownEnable; }
            set { this.SetProperty<bool>(ref this._isDropDownEnable, value); }
        }

        /// <summary>
        /// Converts to oltiptext.
        /// </summary>
        /// <value>
        /// The tool tip text.
        /// </value>
        public string ToolTipText
        {
            get
            {
                return string.Join(",", this.DropDownItems.Where(x => x.ItemId > 0 && x.IsSelected).Select(y => y.ItemDisplay));
            }
        }

        /// <summary>
        /// Gets or sets the drop down visibility.
        /// </summary>
        /// <value>
        /// The drop down visibility.
        /// </value>
        public Visibility DropDownVisibility
        {
            get
            {
                return _dropDownVisibility;
            }
            set
            {
                this.SetProperty<Visibility>(ref this._dropDownVisibility, value);
            }
        }
        /// <summary>
        /// Gets or sets the drop down text.
        /// </summary>
        /// <value>
        /// The drop down text.
        /// </value>
        public string DropDownText
        {
            get
            {
                _dropDownText = "None Selected";
                if (DropDownItems != null && DropDownItems.Any())
                {
                    this.RaisePropertyChanged(nameof(this.ToolTipText));
                    int counts = DropDownItems.Where(u => u.IsSelected).Except(DropDownItems.Where(x => x.ItemId.Equals(0))).ToList().Count;
                    if (counts == 0)
                    {
                        _dropDownText = "None Selected";
                    }
                    else if (counts.Equals(DropDownItems.Where(x => x.ItemId > 0).Count()))
                    {
                        _dropDownText = $"All Selected ({counts})";
                    }
                    else if (counts == 1)
                    {
                        _dropDownText = DropDownItems.FirstOrDefault(u => u.IsSelected).ItemDisplay;
                    }
                    else
                    {
                        _dropDownText = $"{counts} Selected";
                    }
                }

                return _dropDownText;
            }

            set
            {
                this.SetProperty<string>(ref this._dropDownText, value);
            }
        }
        /// <summary>
        /// Gets the select item command.
        /// </summary>
        /// <value>
        /// The select item command.
        /// </value>
        public DelegateCommand<MultiSelectComboBoxItemViewModel> SelectItemCommand
        {
            get
            {
                return _selectItemCommand;
            }
        }

        /// <summary>
        /// Gets the drop down items.
        /// </summary>
        /// <value>
        /// The drop down items.
        /// </value>
        public ObservableCollection<MultiSelectComboBoxItemViewModel> DropDownItems
        {
            get
            {
                return _customItemsSourceCollection;
            }
        }
        #endregion

        #region Constructor
        /// <summary>
        /// Initializes a new instance of the <see cref="MultiSelectComboBoxViewModel"/> class.
        /// </summary>
        /// <param name="items">The items.</param>
        public MultiSelectComboBoxViewModel(ObservableCollection<MultiSelectComboBoxItemViewModel> items)
        {
            this.IsDropDownEnable = !items.IsNullOrEmpty();
            if (this.IsDropDownEnable)
            {
                _selectItemCommand = new DelegateCommand<MultiSelectComboBoxItemViewModel>(this.OnSelect, this.OnCanSelect);
                this.DropDownItems.Add(new MultiSelectComboBoxItemViewModel() { ItemDisplay = "Select All", ItemId = 0, IsSelected = items.All(x => x.IsSelected) });
                this.DropDownItems.AddRange(items);
                foreach (var item in this.DropDownItems)
                {
                    item.PropertyChanged += this.DropDownItem_PropertyChanged;
                }
            }
        }

        private void DropDownItem_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (sender != null)
            {
                var itemSelected = sender as MultiSelectComboBoxItemViewModel;
                if (itemSelected != null && e.PropertyName.Equals(nameof(itemSelected.IsSelected)))
                {
                    if (itemSelected.ItemId.Equals(0))
                    {
                        if (this.avoidSelectAllSelection)
                        {
                            this.avoidSelectAllSelection = false;
                        }
                        else
                        {
                            var toBeChanged = this.DropDownItems.Where(x => x.ItemId > 0 && !x.IsSelected.Equals(itemSelected.IsSelected));
                            if (!toBeChanged.IsNullOrEmpty())
                            {
                                this.avoidCyclicUpdate = true;
                                foreach (var i in toBeChanged)
                                {
                                    i.IsSelected = itemSelected.IsSelected;
                                }

                                this.avoidCyclicUpdate = false;
                            }
                        }
                    }
                    else if (!this.avoidCyclicUpdate)
                    {
                        var selectAllItem = this.DropDownItems.FirstOrDefault(x => x.ItemId.Equals(0));
                        if (this.DropDownItems.Where(x => x.ItemId > 0).All(y => y.IsSelected) && !selectAllItem.IsSelected)
                        {
                            this.avoidSelectAllSelection = true;
                            selectAllItem.IsSelected = true;
                        }

                        if (this.DropDownItems.Count(x => x.ItemId > 0 && !x.IsSelected).Equals(1) && selectAllItem.IsSelected)
                        {
                            this.avoidSelectAllSelection = true;
                            selectAllItem.IsSelected = false;
                        }
                    }
                }

                this.RaisePropertyChanged(nameof(this.DropDownText));
            }
        }
        #endregion

        #region Private Methods
        private void OnSelect(MultiSelectComboBoxItemViewModel itemSelected)
        {
            this.RaisePropertyChanged(nameof(this.DropDownText));
        }

        private bool OnCanSelect(MultiSelectComboBoxItemViewModel itemSelected)
        {
            return true;
        }
        #endregion
    }
}
