using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows;
using System.Collections.ObjectModel;
using System.Windows.Media;

namespace GiftPointsRedemptionClient.Entities
{
    /// <summary>
    /// Cart Messages Types Enum
    /// </summary>
    public enum AppMessageType
    {
        /// <summary>
        /// The remove manual item from shopping cart
        /// </summary>
        RemoveManualItemFromShoppingCart,
        /// <summary>
        /// The discard current manual item
        /// </summary>
        DiscardCurrentManualItem,
        /// <summary>
        /// The ready to check out
        /// </summary>
        ReadyToCheckOut,
        /// <summary>
        /// The addresss must be available
        /// </summary>
        AddresssMustBeAvailable,
        /// <summary>
        /// The remove the drop ship address
        /// </summary>
        RemoveTheDropShipAddress,
        /// <summary>
        /// The save drop ship address
        /// </summary>
        SaveDropShipAddress,
        /// <summary>
        /// The discard address changes
        /// </summary>
        DiscardAddressChanges,
        /// <summary>
        /// The log out
        /// </summary>
        LogOut,
        /// <summary>
        /// The insufficient balance
        /// </summary>
        InsufficientBalance,
        /// <summary>
        /// The inventory failed
        /// </summary>
        InventoryFailed,
        /// <summary>
        /// The transaction success
        /// </summary>
        TransactionSuccess,
        /// <summary>
        /// The transaction failed
        /// </summary>
        TransactionFailed,
        /// <summary>
        /// The remove selected item from shopping cart
        /// </summary>
        RemoveSelectedItemFromShoppingCart,
        /// <summary>
        /// The invalid qty in shopping cart
        /// </summary>
        InvalidQtyInShoppingCart,
        /// <summary>
        /// The exceptions
        /// </summary>
        Exceptions,
        /// <summary>
        /// The print
        /// </summary>
        Print
    }

    /// <summary>
    /// Class AwardPurchasesDetail.
    /// </summary>
    public class AwardPurchasesDetail : INotifyPropertyChanged
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="AwardPurchasesDetail"/> class.
        /// </summary>
        public AwardPurchasesDetail()
        {
            PlayerInformation = new PlayerInfo();
            ActivePrizeInfo = new PrizeInfo();
            ActiveAppMessages = new AppMessages();
            ShoppingCart = new ObservableCollection<PrizeInfo>();
            ShippingAddressList = new List<ShippingAddress>();
            ActiveShippingAddress = new ShippingAddress();
        }

        /// <summary>
        /// The _is shopping cart redeemed
        /// </summary>
        private Boolean _isShoppingCartRedeemed;
        /// <summary>
        /// Gets or sets the is shopping cart redeemed.
        /// </summary>
        /// <value>The is shopping cart redeemed.</value>
        public Boolean IsShoppingCartRedeemed
        {
            get { return _isShoppingCartRedeemed; }
            set
            {
                _isShoppingCartRedeemed = value;
                RaisePropertyChanged("IsShoppingCartRedeemed");
            }
        }

        /// <summary>
        /// The _view shopping cart button is enable
        /// </summary>
        private Boolean _viewShoppingCartButtonIsEnable;
        /// <summary>
        /// Gets or sets the view shopping cart button is enable.
        /// </summary>
        /// <value>The view shopping cart button is enable.</value>
        public Boolean ViewShoppingCartButtonIsEnable
        {
            get
            {
                return ShoppingCart.Count > 0;
            }
            set
            {
                _viewShoppingCartButtonIsEnable = value;
                RaisePropertyChanged("ViewShoppingCartButtonIsEnable");
            }
        }

        /// <summary>
        /// The _header message
        /// </summary>
        private String _headerMessage;
        /// <summary>
        /// Gets or sets the header message.
        /// </summary>
        /// <value>The header message.</value>
        public String HeaderMessage
        {
            get
            {
                return _headerMessage;
            }
            set
            {
                _headerMessage = value;
                RaisePropertyChanged("HeaderMessage");
            }
        }

        /// <summary>
        /// The _error message
        /// </summary>
        private String _errorMessage;
        /// <summary>
        /// Gets or sets the error message.
        /// </summary>
        /// <value>The error message.</value>
        public String ErrorMessage
        {
            get
            {
                return _errorMessage;
            }
            set
            {
                _errorMessage = value;
                RaisePropertyChanged("ErrorMessage");
            }
        }

        /// <summary>
        /// The _playerinfo
        /// </summary>
        PlayerInfo _playerinfo;
        /// <summary>
        /// Gets or sets the player information.
        /// </summary>
        /// <value>The player information.</value>
        public PlayerInfo PlayerInformation
        {
            get
            {
                return _playerinfo;
            }
            set
            {
                _playerinfo = value;
                RaisePropertyChanged("PlayerInformation");
                RaisePropertyChanged("IsEnable");
            }
        }

        /// <summary>
        /// The _shopping cart
        /// </summary>
        ObservableCollection<PrizeInfo> _shoppingCart;
        /// <summary>
        /// Gets or sets the shopping cart.
        /// </summary>
        /// <value>The shopping cart.</value>
        public ObservableCollection<PrizeInfo> ShoppingCart
        {
            get
            {
                return _shoppingCart;
            }
            set
            {
                _shoppingCart = value;
                RaisePropertyChanged("ShoppingCart");
                RaisePropertyChanged("ViewShoppingCartButtonIsEnable");
            }
        }

        /// <summary>
        /// The _shipping address list
        /// </summary>
        List<ShippingAddress> _shippingAddressList;
        /// <summary>
        /// Gets or sets the shipping address list.
        /// </summary>
        /// <value>The shipping address list.</value>
        public List<ShippingAddress> ShippingAddressList
        {
            get
            {
                return _shippingAddressList;
            }
            set
            {
                _shippingAddressList = value;
                RaisePropertyChanged("ShippingAddressList");
            }
        }

        /// <summary>
        /// The _shipping address
        /// </summary>
        ShippingAddress _shippingAddress;
        /// <summary>
        /// Gets or sets the active shipping address.
        /// </summary>
        /// <value>The active shipping address.</value>
        public ShippingAddress ActiveShippingAddress
        {
            get
            {
                return _shippingAddress;
            }
            set
            {
                _shippingAddress = value;
                RaisePropertyChanged("ShippingAddress");
            }
        }

        /// <summary>
        /// The _prizeinfo
        /// </summary>
        PrizeInfo _prizeinfo;
        /// <summary>
        /// Gets or sets the active prize information.
        /// </summary>
        /// <value>The active prize information.</value>
        public PrizeInfo ActivePrizeInfo
        {
            get
            {
                return _prizeinfo;
            }
            set
            {
                _prizeinfo = value;
                RaisePropertyChanged("ActivePrizeInfo");
            }
        }

        /// <summary>
        /// The _active application messages
        /// </summary>
        AppMessages _activeAppMessages;
        /// <summary>
        /// Gets or sets the active application messages.
        /// </summary>
        /// <value>The active application messages.</value>
        public AppMessages ActiveAppMessages
        {
            get
            {
                return _activeAppMessages;
            }
            set
            {
                _activeAppMessages = value;
                RaisePropertyChanged("ActiveAppMessages");
            }
        }

        /// <summary>
        /// Gets or sets PropertyChanged handler
        /// </summary>
        public event PropertyChangedEventHandler PropertyChanged;

        /// <summary>
        /// Raises the property changed.
        /// </summary>
        /// <param name="prop">The property.</param>
        private void RaisePropertyChanged(string prop)
        {
            if (PropertyChanged != null)
            {
                PropertyChanged(this, new PropertyChangedEventArgs(prop));
            }
        }
    }

    /// <summary>
    /// Class PlayerInfo.
    /// </summary>
    public class PlayerInfo : INotifyPropertyChanged
    {
        /// <summary>
        /// The _player identifier
        /// </summary>
        long _playerId;
        /// <summary>
        /// Gets or sets the player identifier.
        /// </summary>
        /// <value>The player identifier.</value>
        public long PlayerId
        {
            get
            {
                return _playerId;
            }
            set
            {
                _playerId = value;
                RaisePropertyChanged("PlayerID");
            }
        }

        /// <summary>
        /// The _universal player identifier
        /// </summary>
        string _universalPlayerId;
        /// <summary>
        /// Gets or sets the universal player identifier.
        /// </summary>
        /// <value>The universal player identifier.</value>
        public string UniversalPlayerId
        {
            get
            {
                return (_universalPlayerId ?? string.Empty).ToUpper();
            }
            set
            {
                _universalPlayerId = value;
                RaisePropertyChanged("UniversalPlayerId");
            }
        }

        /// <summary>
        /// The _player name
        /// </summary>
        string _playerName;
        /// <summary>
        /// Gets or sets the name of the player.
        /// </summary>
        /// <value>The name of the player.</value>
        public string PlayerName
        {
            get
            {
                return _playerName;
            }
            set
            {
                _playerName = value;
                RaisePropertyChanged("PlayerName");
            }
        }

        /// <summary>
        /// The _gift point balance
        /// </summary>
        long _giftPointBalance;
        /// <summary>
        /// Gets or sets the gift point balance.
        /// </summary>
        /// <value>The gift point balance.</value>
        public long GiftPointBalance
        {
            get
            {
                return _giftPointBalance;
            }
            set
            {
                _giftPointBalance = value;
                RaisePropertyChanged("GiftPointBalance");
            }
        }

        /// <summary>
        /// The _is player excluded
        /// </summary>
        bool _isPlayerExcluded;
        /// <summary>
        /// Gets or sets a value indicating whether this instance is player exclued.
        /// </summary>
        /// <value><c>true</c> if this instance is player exclued; otherwise, <c>false</c>.</value>
        public bool IsPlayerExclued
        {
            get
            {
                return _isPlayerExcluded;
            }
            set
            {
                _isPlayerExcluded = value;
                RaisePropertyChanged("IsPlayerExclued");
            }
        }

        /// <summary>
        /// The _is player loaded
        /// </summary>
        bool _isPlayerLoaded;
        /// <summary>
        /// Gets or sets a value indicating whether this instance is player loaded.
        /// </summary>
        /// <value><c>true</c> if this instance is player loaded; otherwise, <c>false</c>.</value>
        public bool IsPlayerLoaded
        {
            get
            {
                return _isPlayerLoaded;
            }
            set
            {
                _isPlayerLoaded = value;
                RaisePropertyChanged("IsPlayerLoaded");
            }
        }

        /// <summary>
        /// The _is player qualified
        /// </summary>
        bool _isPlayerQualified;
        /// <summary>
        /// Gets or sets a value indicating whether this instance is player qualified.
        /// </summary>
        /// <value><c>true</c> if this instance is player qualified; otherwise, <c>false</c>.</value>
        public bool IsPlayerQualified
        {
            get
            {
                return _isPlayerQualified;
            }
            set
            {
                _isPlayerQualified = value;
                RaisePropertyChanged("IsPlayerQualified");
            }
        }

        /// <summary>
        /// PropertyChanged handler
        /// </summary>
        public event PropertyChangedEventHandler PropertyChanged;

        /// <summary>
        /// Raises the property changed.
        /// </summary>
        /// <param name="prop">The property.</param>
        private void RaisePropertyChanged(string prop)
        {
            if (PropertyChanged != null)
            {
                PropertyChanged(this, new PropertyChangedEventArgs(prop));
            }
        }

        private long _propertyId;
        public long PropertyID
        {
            get { return _propertyId; }
            set { _propertyId = value; }
        }
    }

    /// <summary>
    /// Class PrizeInfo.
    /// </summary>
    public class PrizeInfo : INotifyPropertyChanged
    {
        /// <summary>
        /// The _cart index
        /// </summary>
        int _cartIndex;
        /// <summary>
        /// Gets or sets the index of the cart.
        /// </summary>
        /// <value>The index of the cart.</value>
        public int CartIndex
        {
            get
            {
                return _cartIndex;
            }
            set
            {
                _cartIndex = value;
                RaisePropertyChanged("CartIndex");
            }
        }

        /// <summary>
        /// The _event definition identifier
        /// </summary>
        long _eventDefinitionId;
        /// <summary>
        /// Gets or sets the event definition identifier.
        /// </summary>
        /// <value>The event definition identifier.</value>
        public long EventDefinitionId
        {
            get
            {
                return _eventDefinitionId;
            }
            set
            {
                _eventDefinitionId = value;
                RaisePropertyChanged("EventDefinitionId");
            }
        }

        /// <summary>
        /// The _event definition prize identifier
        /// </summary>
        long _eventDefinitionPrizeId;
        /// <summary>
        /// Gets or sets the event definition prize identifier.
        /// </summary>
        /// <value>The event definition prize identifier.</value>
        public long EventDefinitionPrizeId
        {
            get
            {
                return _eventDefinitionPrizeId;
            }
            set
            {
                _eventDefinitionPrizeId = value;
                RaisePropertyChanged("EventDefinitionPrizeID");
            }
        }

        /// <summary>
        /// The _prize redemption identifier
        /// </summary>
        long _prizeRedemptionId;
        /// <summary>
        /// Gets or sets the prize redemption identifier.
        /// </summary>
        /// <value>The prize redemption identifier.</value>
        public long PrizeRedemptionId
        {
            get
            {
                return _prizeRedemptionId;
            }
            set
            {
                _prizeRedemptionId = value;
                RaisePropertyChanged("PrizeRedemptionID");
            }
        }

        /// <summary>
        /// The _prize identifier
        /// </summary>
        long _prizeId;
        /// <summary>
        /// Gets or sets the prize identifier.
        /// </summary>
        /// <value>The prize identifier.</value>
        public long PrizeId
        {
            get
            {
                return _prizeId;
            }
            set
            {
                _prizeId = value;
                RaisePropertyChanged("PrizeId");
            }
        }

        /// <summary>
        /// The _prize name
        /// </summary>
        string _prizeName;
        /// <summary>
        /// Gets or sets the name of the prize.
        /// </summary>
        /// <value>The name of the prize.</value>
        public string PrizeName
        {
            get
            {
                return _prizeName;
            }
            set
            {
                _prizeName = value;
                RaisePropertyChanged("PrizeName");
            }
        }

        /// <summary>
        /// Gets the log prize.
        /// </summary>
        /// <value>The log prize.</value>
        public string LogPrize
        {
            get
            {
                return PrizeName + "(" + PrizeId.ToString() + ")";
            }
        }

        /// <summary>
        /// The _prize cost
        /// </summary>
        decimal _prizeCost;
        /// <summary>
        /// Gets or sets the prize cost.
        /// </summary>
        /// <value>The prize cost.</value>
        public decimal PrizeCost
        {
            get
            {
                return _prizeCost;
            }
            set
            {
                _prizeCost = value;
                RaisePropertyChanged("PrizeCost");
            }
        }       

        /// <summary>
        /// The _bucket identifier
        /// </summary>
        long _bucketId;

        short _bucketViewId;

        string _bucketViewName;
        /// <summary>
        /// Gets or sets the bucket identifier.
        /// </summary>
        /// <value>The bucket identifier.</value>
        public long BucketId
        {
            get
            {
                return _bucketId;
            }
            set
            {
                _bucketId = value;
                RaisePropertyChanged("BucketId");
            }
        }

        public short BucketViewId
        {
            get
            {
                return _bucketViewId;
            }
            set
            {
                _bucketViewId = value;
                RaisePropertyChanged("BucketViewId");
            }
        }

        public string BucketViewName
        {
            get
            {
                return _bucketViewName;
            }
            set
            {
                _bucketViewName = value;
                RaisePropertyChanged("BucketViewName");
            }
        }
        /// <summary>
        /// The _max redeem per event
        /// </summary>
        long _maxRedeemPerEvent;
        /// <summary>
        /// Gets or sets the maximum redeem per event.
        /// </summary>
        /// <value>The maximum redeem per event.</value>
        public long MaxRedeemPerEvent
        {
            get
            {
                return _maxRedeemPerEvent - App.ObjAwardPurchasesDetail.ShoppingCart.Where(
                    m => m.PrizeId == App.ObjAwardPurchasesDetail.ActivePrizeInfo.PrizeId)
                    .Sum(m => Int32.Parse(m.Quantity));

            }
            set
            {
                _maxRedeemPerEvent = value;
                RaisePropertyChanged("MaxRedeemPerEvent");
            }
        }

        /// <summary>
        /// The _full fillment type
        /// </summary>
        long _fullFillmentType;
        /// <summary>
        /// Gets or sets the full type of the fillment.
        /// </summary>
        /// <value>The full type of the fillment.</value>
        public long FullFillmentType
        {
            get
            {
                return _fullFillmentType;
            }
            set
            {
                _fullFillmentType = value;
                RaisePropertyChanged("_FullFillmentType");
            }
        }

        /// <summary>
        /// The _ignore address
        /// </summary>
        private bool _ignoreAddress;
        /// <summary>
        /// Gets or sets a value indicating whether [ignore address].
        /// </summary>
        /// <value><c>true</c> if [ignore address]; otherwise, <c>false</c>.</value>
        public bool IgnoreAddress
        {
            get { return _ignoreAddress; }
            set { _ignoreAddress = value; }
        }

        /// <summary>
        /// The _is prize loaded
        /// </summary>
        bool _isPrizeLoaded;
        /// <summary>
        /// Gets or sets a value indicating whether this instance is prize loaded.
        /// </summary>
        /// <value><c>true</c> if this instance is prize loaded; otherwise, <c>false</c>.</value>
        public bool IsPrizeLoaded
        {
            get
            {
                return _isPrizeLoaded;
            }
            set
            {
                _isPrizeLoaded = value;
                RaisePropertyChanged("IsPrizeLoaded");
            }
        }

        /// <summary>
        /// The _is bar code exists
        /// </summary>
        bool _isBarCodeExists;
        /// <summary>
        /// Gets or sets a value indicating whether this instance is bar code exists.
        /// </summary>
        /// <value><c>true</c> if this instance is bar code exists; otherwise, <c>false</c>.</value>
        public bool IsBarCodeExists
        {
            get
            {
                return _isBarCodeExists;
            }
            set
            {
                _isBarCodeExists = value;
                RaisePropertyChanged("IsBarCodeExists");
            }
        }

        /// <summary>
        /// The _qty
        /// </summary>
        string _qty;
        /// <summary>
        /// Gets or sets the quantity.
        /// </summary>
        /// <value>The quantity.</value>
        public string Quantity
        {
            get
            {
                return !string.IsNullOrEmpty(_qty) ? _qty : "0";
            }
            set
            {
                _qty = value;
                RaisePropertyChanged("Quantity");
                RaisePropertyChanged("CostOfPurchase");
                RaisePropertyChanged("RemainedBalance");
            }
        }

        /// <summary>
        /// The _BTN colr
        /// </summary>
        string _btnColr;
        /// <summary>
        /// Gets or sets the color of the BTN.
        /// </summary>
        /// <value>The color of the BTN.</value>
        public string BtnColor
        {
            get
            {
                return _btnColr;
            }
            set
            {
                _btnColr = value;
                RaisePropertyChanged("BtnColor");

            }
        }

        /// <summary>
        /// The _BTN visible
        /// </summary>
        string _btnVisible;
        /// <summary>
        /// Gets or sets the BTN visible.
        /// </summary>
        /// <value>The BTN visible.</value>
        public string BtnVisible
        {
            get
            {
                return _btnVisible;
            }
            set
            {
                _btnVisible = value;
                RaisePropertyChanged("BtnVisible");
            }
        }

        /// <summary>
        /// The _on hand no limit
        /// </summary>
        bool _onHandNoLimit;
        /// <summary>
        /// Gets or sets a value indicating whether [on hand no limit].
        /// </summary>
        /// <value><c>true</c> if [on hand no limit]; otherwise, <c>false</c>.</value>
        public bool OnHandNoLimit
        {
            get
            {
                return _onHandNoLimit;
            }
            set
            {
                _onHandNoLimit = value;
                RaisePropertyChanged("OnHandNoLimit");
            }
        }

        /// <summary>
        /// The _on hand count
        /// </summary>
        long _onHandCount;
        /// <summary>
        /// Gets or sets the on hand count.
        /// </summary>
        /// <value>The on hand count.</value>
        public long OnHandCount
        {
            get
            {
                return _onHandCount;
            }
            set
            {
                _onHandCount = value;
                RaisePropertyChanged("OnHandCount");
            }
        }

        /// <summary>
        /// The _drop ship no limit
        /// </summary>
        bool _dropShipNoLimit;
        /// <summary>
        /// Gets or sets a value indicating whether [drop ship no limit].
        /// </summary>
        /// <value><c>true</c> if [drop ship no limit]; otherwise, <c>false</c>.</value>
        public bool DropShipNoLimit
        {
            get { return _dropShipNoLimit; }
            set
            {
                _dropShipNoLimit = value;
                RaisePropertyChanged("DropShipNoLimit");
            }
        }

        /// <summary>
        /// The _drop ship count
        /// </summary>
        long _dropShipCount;
        /// <summary>
        /// Gets or sets the drop ship count.
        /// </summary>
        /// <value>The drop ship count.</value>
        public long DropShipCount
        {
            get { return _dropShipCount; }
            set
            {
                _dropShipCount = value;
                RaisePropertyChanged("DropShipCount");
            }
        }

        /// <summary>
        /// The _is cart reduced
        /// </summary>
        bool _isCartReduced;
        /// <summary>
        /// Gets or sets a value indicating whether this instance is cart reduced.
        /// </summary>
        /// <value><c>true</c> if this instance is cart reduced; otherwise, <c>false</c>.</value>
        public bool IsCartReduced
        {
            get
            {
                return _isCartReduced;
            }
            set
            {
                _isCartReduced = value;
                RaisePropertyChanged("IsCartReduced");
            }
        }

        /// <summary>
        /// Gets the color of the fore.
        /// </summary>
        /// <value>The color of the fore.</value>
        public SolidColorBrush ForeColor
        {
            get { return IsCartReduced ? Application.Current.Resources["ErrorMessage"] as SolidColorBrush : Application.Current.Resources["ButtonDefaultBackground"] as SolidColorBrush; }
        }

        /// <summary>
        /// The _cost of purchase
        /// </summary>
        decimal _costOfPurchase;
        /// <summary>
        /// Gets or sets the cost of purchase.
        /// </summary>
        /// <value>The cost of purchase.</value>
        public decimal CostOfPurchase
        {
            get { return Quantity == "0" ? 0 : Convert.ToInt64(Math.Floor(Convert.ToDecimal(Convert.ToInt64(Quantity) * PrizeCost))); }
            set
            {
                _costOfPurchase = value;
                RaisePropertyChanged("CostOfPurchase");

            }
        }

        /// <summary>
        /// The _remained balance
        /// </summary>
        decimal _remainedBalance;
        /// <summary>
        /// Gets or sets the remained balance.
        /// </summary>
        /// <value>The remained balance.</value>
        public decimal RemainedBalance
        {
            get
            {
                return CalculatingBucketBalance - CostOfPurchase;
            }
            set
            {
                _remainedBalance = value;
                RaisePropertyChanged("RemainedBalance");
                RaisePropertyChanged("CalculatingBucketBalance");
            }
        }        

        private decimal _calculatingBucketBalance;

        public decimal CalculatingBucketBalance
        {            
            get
            {
                _calculatingBucketBalance = App.objBucketBalances.Where(x => x.BucketViewId == _bucketViewId).Select(x => x.PropertiesBucketBalanceInfoList.Select( y => y.TotalBalance).FirstOrDefault()).FirstOrDefault();                
                return _calculatingBucketBalance - App.ObjAwardPurchasesDetail.ShoppingCart.Where(x => x.CartIndex != App.ObjAwardPurchasesDetail.ActivePrizeInfo.CartIndex && x.BucketViewId == _bucketViewId).Select(m => m.CostOfPurchase).Sum();
            }
            set
            {
                _calculatingBucketBalance = value;
                RaisePropertyChanged("CalculatingBucketBalance");
            }
        }


        /// <summary>
        /// The _shipping address
        /// </summary>
        private ShippingAddress _shippingAddress;
        /// <summary>
        /// Gets or sets the prize shipping address.
        /// </summary>
        /// <value>The prize shipping address.</value>
        public ShippingAddress PrizeShippingAddress
        {
            get { return _shippingAddress; }
            set
            {
                _shippingAddress = value;
                RaisePropertyChanged("PrizeShippingAddress");
            }
        }
        /// <summary>
        /// The _groupMasterId
        /// </summary>
        private int? _groupMasterId;
        /// <summary>
        /// Gets or sets the GroupMasterId.
        /// </summary>
        /// <value>The GroupMasterId.</value>
        public int? GroupMasterId
        {
            get { return _groupMasterId; }
            set
            {
                _groupMasterId = value;
                RaisePropertyChanged("GroupMasterId");
            }
        }

        /// <summary>
        /// PropertyChanged Handler
        /// </summary>
        public event PropertyChangedEventHandler PropertyChanged;

        /// <summary>
        /// Raises the property changed.
        /// </summary>
        /// <param name="prop">The property.</param>
        private void RaisePropertyChanged(string prop)
        {
            if (PropertyChanged != null)
            {
                PropertyChanged(this, new PropertyChangedEventArgs(prop));
            }
        }
    }

    /// <summary>
    /// Class ShippingAddress.
    /// </summary>
    public class ShippingAddress : INotifyPropertyChanged
    {
        /// <summary>
        /// The _id
        /// </summary>
        private long _id;
        /// <summary>
        /// Gets or sets the identifier.
        /// </summary>
        /// <value>The identifier.</value>
        public long Id
        {
            get { return _id; }
            set
            {
                _id = value;
                RaisePropertyChanged("Id");
            }
        }

        /// <summary>
        /// The _player identifier
        /// </summary>
        private long _playerId;
        /// <summary>
        /// Gets or sets the player identifier.
        /// </summary>
        /// <value>The player identifier.</value>
        public long PlayerId
        {
            get { return _playerId; }
            set
            {
                _playerId = value;
                RaisePropertyChanged("PlayerId");
            }
        }

        /// <summary>
        /// The _address1
        /// </summary>
        private string _address1;
        /// <summary>
        /// Gets or sets the address1.
        /// </summary>
        /// <value>The address1.</value>
        public string Address1
        {
            get { return _address1; }
            set
            {
                _address1 = value;
                RaisePropertyChanged("Address1");
                RaisePropertyChanged("CompleteAddress");
                RaisePropertyChanged("EnableSave");
            }
        }

        /// <summary>
        /// The _address2
        /// </summary>
        private string _address2;
        /// <summary>
        /// Gets or sets the address2.
        /// </summary>
        /// <value>The address2.</value>
        public string Address2
        {
            get { return _address2; }
            set
            {
                _address2 = value;
                RaisePropertyChanged("Address2");
            }
        }

        /// <summary>
        /// The _address3
        /// </summary>
        private string _address3;
        /// <summary>
        /// Gets or sets the address3.
        /// </summary>
        /// <value>The address3.</value>
        public string Address3
        {
            get { return _address3; }
            set
            {
                _address3 = value;
                RaisePropertyChanged("Address3");
            }
        }

        /// <summary>
        /// The _city
        /// </summary>
        private string _city;
        /// <summary>
        /// Gets or sets the city.
        /// </summary>
        /// <value>The city.</value>
        public string City
        {
            get { return _city; }
            set
            {
                _city = value;
                RaisePropertyChanged("City");
                RaisePropertyChanged("CompleteAddress");
                RaisePropertyChanged("EnableSave");
            }
        }

        /// <summary>
        /// The _state
        /// </summary>
        private string _state;
        /// <summary>
        /// Gets or sets the state.
        /// </summary>
        /// <value>The state.</value>
        public string State
        {
            get { return _state; }
            set
            {
                _state = value;
                RaisePropertyChanged("State");
                RaisePropertyChanged("EnableSave");
            }
        }

        /// <summary>
        /// The _postal code
        /// </summary>
        private string _postalCode;
        /// <summary>
        /// Gets or sets the postal code.
        /// </summary>
        /// <value>The postal code.</value>
        public string PostalCode
        {
            get { return _postalCode; }
            set
            {
                _postalCode = value;
                RaisePropertyChanged("PostalCode");
                RaisePropertyChanged("EnableSave");
            }
        }

        /// <summary>
        /// The _country
        /// </summary>
        private string _country;
        /// <summary>
        /// Gets or sets the country.
        /// </summary>
        /// <value>The country.</value>
        public string Country
        {
            get { return _country; }
            set
            {
                _country = value;
                RaisePropertyChanged("Country");
                RaisePropertyChanged("CompleteAddress");
                RaisePropertyChanged("EnableSave");
            }
        }

        /// <summary>
        /// The _phone number
        /// </summary>
        private string _phoneNumber;
        /// <summary>
        /// Gets or sets the phone number.
        /// </summary>
        /// <value>The phone number.</value>
        public string PhoneNumber
        {
            get { return _phoneNumber; }
            set
            {
                _phoneNumber = value;
                RaisePropertyChanged("PhoneNumber");
                RaisePropertyChanged("EnableSave");
            }
        }

        /// <summary>
        /// The _email
        /// </summary>
        private string _email;
        /// <summary>
        /// Gets or sets the email.
        /// </summary>
        /// <value>The email.</value>
        public string Email
        {
            get { return _email; }
            set
            {
                _email = value;
                RaisePropertyChanged("Email");
                RaisePropertyChanged("EnableSave");
            }
        }

        /// <summary>
        /// The _complete address
        /// </summary>
        private string _completeAddress;
        /// <summary>
        /// Gets or sets the complete address.
        /// </summary>
        /// <value>The complete address.</value>
        public string CompleteAddress
        {
            get { return !string.IsNullOrEmpty(Address1) ? Address1 + ", " + _city + ", " + _country : string.Empty; }
            set
            {
                _completeAddress = value;
                RaisePropertyChanged("CompleteAddress");
            }
        }

        /// <summary>
        /// The _use address
        /// </summary>
        private bool _useAddress;
        /// <summary>
        /// Gets or sets a value indicating whether [use address].
        /// </summary>
        /// <value><c>true</c> if [use address]; otherwise, <c>false</c>.</value>
        public bool UseAddress
        {
            get { return _useAddress; }
            set { _useAddress = value; }
        }

        /// <summary>
        /// The _delete address
        /// </summary>
        private bool _deleteAddress;
        /// <summary>
        /// Gets or sets a value indicating whether [delete address].
        /// </summary>
        /// <value><c>true</c> if [delete address]; otherwise, <c>false</c>.</value>
        public bool DeleteAddress
        {
            get { return _deleteAddress; }
            set { _deleteAddress = value; }
        }

        /// <summary>
        /// The _active
        /// </summary>
        private bool _active;
        /// <summary>
        /// Gets or sets a value indicating whether this <see cref="ShippingAddress"/> is active.
        /// </summary>
        /// <value><c>true</c> if active; otherwise, <c>false</c>.</value>
        public bool Active
        {
            get { return _active; }
            set
            {
                _active = value;
                RaisePropertyChanged("Active");
            }
        }

        /// <summary>
        /// The _enable save
        /// </summary>
        private bool _enableSave;
        /// <summary>
        /// Gets or sets a value indicating whether [enable save].
        /// </summary>
        /// <value><c>true</c> if [enable save]; otherwise, <c>false</c>.</value>
        public bool EnableSave
        {
            get
            {
                return (!string.IsNullOrEmpty(Address1) && !string.IsNullOrEmpty(City) && !string.IsNullOrEmpty(State) &&
                        !string.IsNullOrEmpty(PostalCode) && !string.IsNullOrEmpty(Country) &&
                        !string.IsNullOrEmpty(PhoneNumber) && !string.IsNullOrEmpty(Email) && Regex.IsMatch(Email, @"^[a-zA-Z][\w\.-]*[a-zA-Z0-9]@[a-zA-Z0-9][\w\.-]*[a-zA-Z0-9]\.[a-zA-Z][a-zA-Z\.]*[a-zA-Z]$"));
            }
            set
            {
                _enableSave = value;
                RaisePropertyChanged("EnableSave");
            }
        }

        /// <summary>
        /// The _created by
        /// </summary>
        private string _createdBy;
        /// <summary>
        /// Gets or sets the created by.
        /// </summary>
        /// <value>The created by.</value>
        public string CreatedBy
        {
            get { return _createdBy; }
            set { _createdBy = value; }
        }

        /// <summary>
        /// The _created date
        /// </summary>
        private DateTime? _createdDate;
        /// <summary>
        /// Gets or sets the created date.
        /// </summary>
        /// <value>The created date.</value>
        public DateTime? CreatedDate
        {
            get { return _createdDate; }
            set { _createdDate = value; }
        }

        /// <summary>
        /// The _updatedby
        /// </summary>
        private string _updatedby;
        /// <summary>
        /// Gets or sets the updatedby.
        /// </summary>
        /// <value>The updatedby.</value>
        public string Updatedby
        {
            get { return _updatedby; }
            set { _updatedby = value; }
        }

        /// <summary>
        /// The _updated date
        /// </summary>
        private DateTime? _updatedDate;
        /// <summary>
        /// Gets or sets the updated date.
        /// </summary>
        /// <value>The updated date.</value>
        public DateTime? UpdatedDate
        {
            get { return _updatedDate; }
            set { _updatedDate = value; }
        }

        /// <summary>
        /// PropertyChanged Handler
        /// </summary>
        public event PropertyChangedEventHandler PropertyChanged;

        /// <summary>
        /// Raises the property changed.
        /// </summary>
        /// <param name="prop">The property.</param>
        private void RaisePropertyChanged(string prop)
        {
            if (PropertyChanged != null)
            {
                PropertyChanged(this, new PropertyChangedEventArgs(prop));
            }
        }
    }

    /// <summary>
    /// Class AppMessages.
    /// </summary>
    public class AppMessages : INotifyPropertyChanged
    {
        /// <summary>
        /// The _message
        /// </summary>
        string _message;
        /// <summary>
        /// Gets or sets the message.
        /// </summary>
        /// <value>The message.</value>
        public string Message
        {
            get
            {
                return (_message ?? string.Empty).ToUpper();
            }
            set
            {
                _message = value;
                RaisePropertyChanged("Message");
            }
        }

        /// <summary>
        /// The _message type
        /// </summary>
        AppMessageType _messageType;
        /// <summary>
        /// Gets or sets the type of the message.
        /// </summary>
        /// <value>The type of the message.</value>
        public AppMessageType MessageType
        {
            get
            {
                return _messageType;
            }
            set
            {
                _messageType = value;
                RaisePropertyChanged("MessageType");
            }
        }

        /// <summary>
        /// PropertyChanged handler
        /// </summary>
        public event PropertyChangedEventHandler PropertyChanged;

        /// <summary>
        /// Raises the property changed.
        /// </summary>
        /// <param name="prop">The property.</param>
        private void RaisePropertyChanged(string prop)
        {
            if (PropertyChanged != null)
            {
                PropertyChanged(this, new PropertyChangedEventArgs(prop));
            }
        }
    }
}
