using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace UniMerge.Entities
{
    /// <summary>
    /// 
    /// </summary>
    /// <seealso cref="System.ComponentModel.INotifyPropertyChanged" />
    public class SingleMergeDetail : INotifyPropertyChanged
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="SingleMergeDetail" /> class.
        /// </summary>
        public SingleMergeDetail()
        {
            VictimPlayer = new PlayerInfo();
            SurvivorPlayer = new PlayerInfo();
            ProgressBar = new ProgressBar();
            PushPlayer = new PushPlayer();
        }

        /// <summary>
        /// The current step
        /// </summary>
        int _currentStep;
        /// <summary>
        /// Sets the current step.
        /// </summary>
        /// <value>
        /// The current step.
        /// </value>
        public int CurrentStep
        {
            set
            {
                _currentStep = value;
                ProgressBar.ScreenIndex = _currentStep;
            }
        }

        bool _isUnMerge;

        public bool IsUnMerge
        {
            set
            {
                _isUnMerge = value;
                ProgressBar.Unmerge = _isUnMerge;
            }
        }



        /// <summary>
        /// Gets the job label.
        /// </summary>
        /// <value>
        /// The job label.
        /// </value>
        public string JobLabel
        {
            get
            {
                return string.Format("Job #{0}", _mergeEnquirySessionId);
            }
        }

        /// <summary>
        /// Gets the is enable.
        /// </summary>
        /// <value>
        /// The is enable.
        /// </value>
        public Visibility IsEnable
        {
            get
            {
                if (_victimPlayer.IsPlayerLoaded && _survivorPlayer.IsPlayerLoaded)
                {
                    return Visibility.Visible;
                }
                _currentStep = 0;
                return Visibility.Collapsed;
            }
        }

        /// <summary>
        /// The merge enquiry session identifier
        /// </summary>
        long _mergeEnquirySessionId;
        /// <summary>
        /// Gets or sets the merge enquiry session identifier.
        /// </summary>
        /// <value>
        /// The merge enquiry session identifier.
        /// </value>
        public long MergeEnquirySessionId
        {
            get { return _mergeEnquirySessionId; }
            set
            {
                _mergeEnquirySessionId = value;
                RaisePropertyChanged("JobLabel");
            }
        }

        /// <summary>
        /// The mass merge identifier
        /// </summary>
        long _massMergeID;

        /// <summary>
        /// Gets or sets the massmerge identifier.
        /// </summary>
        /// <value>
        /// The massmerge identifier.
        /// </value>
        public long MassmergeID
        {
            get {return _massMergeID; }
            set
            {
                _massMergeID = value;
            }
        }

        /// <summary>
        /// The pb
        /// </summary>
        ProgressBar _pb;
        /// <summary>
        /// Gets or sets the progress bar.
        /// </summary>
        /// <value>
        /// The progress bar.
        /// </value>
        public ProgressBar ProgressBar
        {
            get
            {
                return _pb;
            }
            set
            {
                _pb = value;
                RaisePropertyChanged("ProgressBar");
            }
        }

        /// <summary>
        /// The victim player
        /// </summary>
        PlayerInfo _victimPlayer;
        /// <summary>
        /// Gets or sets the victim player.
        /// </summary>
        /// <value>
        /// The victim player.
        /// </value>
        public PlayerInfo VictimPlayer
        {
            get
            {
                return _victimPlayer;
            }
            set
            {
                _victimPlayer = value;
                RaisePropertyChanged("VictimPlayer");
                RaisePropertyChanged("IsEnable");
            }
        }

        /// <summary>
        /// The survivor player
        /// </summary>
        PlayerInfo _survivorPlayer;
        /// <summary>
        /// Gets or sets the survivor player.
        /// </summary>
        /// <value>
        /// The survivor player.
        /// </value>
        public PlayerInfo SurvivorPlayer
        {
            get
            {
                return _survivorPlayer;
            }
            set
            {
                _survivorPlayer = value;
                RaisePropertyChanged("SurvivorPlayer");
                RaisePropertyChanged("IsEnable");
            }
        }

        /// <summary>
        /// The push player
        /// </summary>
        PushPlayer _pushPlayer;
        /// <summary>
        /// Gets or sets the push player.
        /// </summary>
        /// <value>
        /// The push player.
        /// </value>
        public PushPlayer PushPlayer
        {
            get
            {
                return _pushPlayer;
            }
            set
            {
                _pushPlayer = value;
                RaisePropertyChanged("PushPlayer");
                RaisePropertyChanged("IsEnable");
            }
        }

        /// <summary>
        /// Gets the property list for merge.
        /// </summary>
        /// <value>
        /// The property list for merge.
        /// </value>
        public List<PropertyInfo> PropertyListForMerge
        {
            get
            {
                List<PropertyInfo> properties = new List<PropertyInfo>();
                if (VictimPlayer.IsPlayerLoaded && SurvivorPlayer.IsPlayerLoaded)
                {
                    foreach (var item in VictimPlayer.PlayerProperties)
                    {
                        if (!properties.Exists(x => x.PropertyId == item.PropertyId))
                        {
                            properties.Add(item);
                        }
                    }
                    foreach (var item in SurvivorPlayer.PlayerProperties)
                    {
                        if (!properties.Exists(x => x.PropertyId == item.PropertyId))
                        {
                            properties.Add(item);
                        }
                    }


                }

                return properties;
            }
        }

        /// <summary>
        /// Occurs when a property value changes.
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
    /// 
    /// </summary>
    /// <seealso cref="System.ComponentModel.INotifyPropertyChanged" />
    public class PlayerInfo : INotifyPropertyChanged
    {

        /// <summary>
        /// Initializes a new instance of the <see cref="PlayerInfo" /> class.
        /// </summary>
        public PlayerInfo()
        {
            //TierImage = new BitmapImage(new Uri("pack://application:,,,/Images/player-clubcard-default.png"));
            //PlayerImage = new BitmapImage(new Uri("pack://application:,,,/Images/profileimage-default.png"));
        }

        /// <summary>
        /// The player identifier
        /// </summary>
        long _playerId;
        /// <summary>
        /// Gets or sets the player identifier.
        /// </summary>
        /// <value>
        /// The player identifier.
        /// </value>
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
        /// The enrollment type master identifier
        /// </summary>
        long _enrollmentTypeMasterID;
        /// <summary>
        /// Gets or sets the enrollment type master identifier.
        /// </summary>
        /// <value>
        /// The enrollment type master identifier.
        /// </value>
        public long EnrollmentTypeMasterID
        {
            get
            {
                return _enrollmentTypeMasterID;
            }
            set
            {
                _enrollmentTypeMasterID = value;
                RaisePropertyChanged("AccountTypeMasterID");
            }
        }

        /// <summary>
        /// The enrollment type identifier
        /// </summary>
        long _enrollmentTypeID;
        /// <summary>
        /// Gets or sets the enrollment type identifier.
        /// </summary>
        /// <value>
        /// The enrollment type identifier.
        /// </value>
        public long EnrollmentTypeID
        {
            get
            {
                return _enrollmentTypeID;
            }
            set
            {
                _enrollmentTypeID = value;
                RaisePropertyChanged("AccountTypeID");
            }
        }

        /// <summary>
        /// The is credit
        /// </summary>
        bool _isCredit;
        /// <summary>
        /// Gets or sets a value indicating whether this instance is credit.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is credit; otherwise, <c>false</c>.
        /// </value>
        public bool IsCredit
        {
            get
            {
                return _isCredit;
            }
            set
            {
                _isCredit = value;
                RaisePropertyChanged("Credit");
            }
        }

        /// <summary>
        /// The is limited
        /// </summary>
        bool _isLimited;
        /// <summary>
        /// Gets or sets a value indicating whether this instance is limited.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is limited; otherwise, <c>false</c>.
        /// </value>
        public bool IsLimited
        {
            get
            {
                return _isLimited;
            }
            set
            {
                _isLimited = value;
                RaisePropertyChanged("Limited");
            }
        }

        /// <summary>
        /// The universal player identifier
        /// </summary>
        string _universalPlayerId;
        /// <summary>
        /// Gets or sets the universal player identifier.
        /// </summary>
        /// <value>
        /// The universal player identifier.
        /// </value>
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
        /// The player name
        /// </summary>
        string _playerName;
        /// <summary>
        /// Gets or sets the name of the player.
        /// </summary>
        /// <value>
        /// The name of the player.
        /// </value>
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
        /// The player birth date
        /// </summary>
        string _playerBirthDate;
        /// <summary>
        /// Gets or sets the player birth date.
        /// </summary>
        /// <value>
        /// The player birth date.
        /// </value>
        public string PlayerBirthDate
        {
            get
            {
                return _playerBirthDate;
            }
            set
            {
                _playerBirthDate = value;
                RaisePropertyChanged("PlayerBirthDate");
            }
        }

        /// <summary>
        /// The current tier
        /// </summary>
        string _currentTier;
        /// <summary>
        /// Gets or sets the current tier.
        /// </summary>
        /// <value>
        /// The current tier.
        /// </value>
        public string CurrentTier
        {
            get
            {
                return _currentTier;
            }
            set
            {
                _currentTier = value;
                RaisePropertyChanged("CurrentTier");
            }
        }

        /// <summary>
        /// The tier image
        /// </summary>
        BitmapImage _tierImage;
        /// <summary>
        /// Gets or sets the tier image.
        /// </summary>
        /// <value>
        /// The tier image.
        /// </value>
        public BitmapImage TierImage
        {
            get
            {
                return _tierImage;
            }
            set
            {
                _tierImage = value;
                RaisePropertyChanged("TierImage");
            }
        }

        /// <summary>
        /// The primary address
        /// </summary>
        string _primaryAddress;
        /// <summary>
        /// Gets or sets the primary address.
        /// </summary>
        /// <value>
        /// The primary address.
        /// </value>
        public string PrimaryAddress
        {
            get
            {
                return _primaryAddress;
            }
            set
            {
                _primaryAddress = value;
                RaisePropertyChanged("PrimaryAddress");
            }
        }

        /// <summary>
        /// The play at
        /// </summary>
        string _playAt;
        /// <summary>
        /// Gets or sets the play at.
        /// </summary>
        /// <value>
        /// The play at.
        /// </value>
        public string PlayAt
        {
            get
            {
                return _playAt;
            }
            set
            {
                _playAt = value;
                RaisePropertyChanged("PlayAt");
            }
        }

        /// <summary>
        /// The player image
        /// </summary>
        BitmapImage _playerImage;
        /// <summary>
        /// Gets or sets the player image.
        /// </summary>
        /// <value>
        /// The player image.
        /// </value>
        public BitmapImage PlayerImage
        {
            get
            {
                return _playerImage;
            }
            set
            {
                _playerImage = value;
                RaisePropertyChanged("PlayerImage");
            }
        }

        /// <summary>
        /// The is player loaded
        /// </summary>
        bool _isPlayerLoaded;
        /// <summary>
        /// Gets or sets a value indicating whether this instance is player loaded.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is player loaded; otherwise, <c>false</c>.
        /// </value>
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
                RaisePropertyChanged("IsEnabledLabelColor");
                RaisePropertyChanged("SearchStatusVisiblity");
            }
        }

        /// <summary>
        /// The is search failed
        /// </summary>
        bool _IsSearchFailed;
        /// <summary>
        /// Gets or sets a value indicating whether this instance is search failed.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is search failed; otherwise, <c>false</c>.
        /// </value>
        public bool IsSearchFailed
        {
            get
            {
                return _IsSearchFailed;
            }
            set
            {
                _IsSearchFailed = value;
                RaisePropertyChanged("IsSearchFailed");
                RaisePropertyChanged("SearchErrorPanelVisiblity");
                RaisePropertyChanged("SearchPanelVisiblity");
            }
        }

        /// <summary>
        /// The is player victim
        /// </summary>
        bool _isPlayerVictim;
        /// <summary>
        /// Gets or sets a value indicating whether this instance is player victim.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is player victim; otherwise, <c>false</c>.
        /// </value>
        public bool IsPlayerVictim
        {
            get
            {
                return _isPlayerVictim;
            }
            set
            {
                _isPlayerVictim = value;
                RaisePropertyChanged("IsPlayerVictim");
            }
        }

        /// <summary>
        /// Gets the search error panel visiblity.
        /// </summary>
        /// <value>
        /// The search error panel visiblity.
        /// </value>
        public Visibility SearchErrorPanelVisiblity
        {
            get
            {
                if (_IsSearchFailed)
                {
                    return Visibility.Visible;
                }

                return Visibility.Collapsed;
            }
        }

        /// <summary>
        /// Gets the search panel visiblity.
        /// </summary>
        /// <value>
        /// The search panel visiblity.
        /// </value>
        public Visibility SearchPanelVisiblity
        {
            get
            {
                if (_IsSearchFailed)
                {
                    return Visibility.Collapsed;
                }

                return Visibility.Visible;
            }
        }

        /// <summary>
        /// Gets the color of the is enabled label.
        /// </summary>
        /// <value>
        /// The color of the is enabled label.
        /// </value>
        public string IsEnabledLabelColor
        {
            get
            {
                return (IsPlayerLoaded ? "#333333" : "#8E8E8E");
            }
        }

        /// <summary>
        /// The player properties
        /// </summary>
        List<PropertyInfo> _playerProperties;
        /// <summary>
        /// Gets or sets the player properties.
        /// </summary>
        /// <value>
        /// The player properties.
        /// </value>
        public List<PropertyInfo> PlayerProperties
        {
            get
            {
                return _playerProperties;
            }
            set
            {
                _playerProperties = value;
                RaisePropertyChanged("PlayerProperties");
            }
        }

        /// <summary>
        /// The is promo account locked
        /// </summary>
        private bool _IsPromoAccountLocked;

        /// <summary>
        /// Gets or sets a value indicating whether this instance is promo account locked.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is promo account locked; otherwise, <c>false</c>.
        /// </value>
        public bool IsPromoAccountLocked
        {
            get { return _IsPromoAccountLocked; }
            set
            {
                _IsPromoAccountLocked = value;
                RaisePropertyChanged("IsPromoAccountLocked");
            }
        }

        /// <summary>
        /// Occurs when a property value changes.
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
    /// 
    /// </summary>
    /// <seealso cref="System.ComponentModel.INotifyPropertyChanged" />
    public class PropertyInfo : INotifyPropertyChanged
    {
        /// <summary>
        /// The property identifier
        /// </summary>
        long _propertyId;
        /// <summary>
        /// Gets or sets the property identifier.
        /// </summary>
        /// <value>
        /// The property identifier.
        /// </value>
        public long PropertyId
        {
            get
            {
                return _propertyId;
            }
            set
            {
                _propertyId = value;
                RaisePropertyChanged("PropertyID");
            }
        }

        /// <summary>
        /// The property name
        /// </summary>
        string _propertyName;
        /// <summary>
        /// Gets or sets the name of the property.
        /// </summary>
        /// <value>
        /// The name of the property.
        /// </value>
        public string PropertyName
        {
            get
            {
                return _propertyName;
            }
            set
            {
                _propertyName = value;
                RaisePropertyChanged("PropertyName");
            }
        }

        /// <summary>
        /// The last played date
        /// </summary>
        DateTime _lastPlayedDate;
        /// <summary>
        /// Gets or sets the last played date.
        /// </summary>
        /// <value>
        /// The last played date.
        /// </value>
        public DateTime LastPlayedDate
        {
            get
            {
                return _lastPlayedDate;
            }
            set
            {
                _lastPlayedDate = value;
                PropertyStatusType = StatusType.Message;
                RaisePropertyChanged("LastPlayedDate");
            }
        }

        /// <summary>
        /// The property status
        /// </summary>
        string propertyStatus;
        /// <summary>
        /// Gets or sets the property status.
        /// </summary>
        /// <value>
        /// The property status.
        /// </value>
        public string PropertyStatus
        {
            get
            {
                return propertyStatus;
            }
            set
            {
                propertyStatus = value;
                RaisePropertyChanged("PropertyStatus");
            }
        }

        /// <summary>
        /// The property status type
        /// </summary>
        StatusType propertyStatusType;
        /// <summary>
        /// Gets or sets the type of the property status.
        /// </summary>
        /// <value>
        /// The type of the property status.
        /// </value>
        public StatusType PropertyStatusType
        {
            get
            {
                return propertyStatusType;
            }
            set
            {
                propertyStatusType = value;
                RaisePropertyChanged("PropertyStatusForeColor");
            }
        }

        /// <summary>
        /// Gets the color of the property status fore.
        /// </summary>
        /// <value>
        /// The color of the property status fore.
        /// </value>
        public Brush PropertyStatusForeColor
        {
            get
            {
                Color forecolor = Colors.Gray;
                switch (PropertyStatusType)
                {
                    case StatusType.Error:
                        forecolor = Colors.Red;
                        break;
                    case StatusType.Success:
                        forecolor = Colors.Green;
                        break;
                    case StatusType.Message:
                    case StatusType.InProgress:
                    default: forecolor = Colors.Gray; break;
                }

                return new SolidColorBrush(forecolor);
            }

        }

        /// <summary>
        /// The property image
        /// </summary>
        BitmapImage _propertyImage;
        /// <summary>
        /// Gets or sets the property image.
        /// </summary>
        /// <value>
        /// The property image.
        /// </value>
        public BitmapImage PropertyImage
        {
            get
            {
                return _propertyImage;
            }
            set
            {
                _propertyImage = value;
                RaisePropertyChanged("PropertyImage");
            }
        }

        /// <summary>
        /// Gets or sets the property image bytes.
        /// </summary>
        /// <value>
        /// The property image bytes.
        /// </value>
        public byte[] PropertyImageBytes { get; set; }

        /// <summary>
        /// Occurs when a property value changes.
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

        /// <summary>
        /// This method is written to cast/convert server PropertyInfo entity into client end entity,as .netstandard2.0 does not support WPF libraries.
        /// </summary>
        /// <returns></returns>
        public static List<PropertyInfo> CastPropertyInfoListToClientInstance(List<ATI.Loyalty.UniMergeService.Shared.Entities.PropertyInfo> propertyInfos)
        {
            List<PropertyInfo> propertyInfosReturn = new List<PropertyInfo>();
            foreach (var propinfo in propertyInfos)
            {
                PropertyInfo propertyInfo = new PropertyInfo();
                propertyInfo.PropertyName = propinfo.PropertyName;
                propertyInfo.PropertyId = propinfo.PropertyId;
                propertyInfo.PropertyImageBytes = propinfo.PropertyImageBytes;
                propertyInfo.LastPlayedDate = propinfo.LastPlayedDate;
                propertyInfo.PropertyStatus = propinfo.PropertyStatus;
                propertyInfosReturn.Add(propertyInfo);
            }
            return propertyInfosReturn;
        }

    }

    /// <summary>
    /// 
    /// </summary>
    public enum StatusType
    {
        /// <summary>
        /// The message
        /// </summary>
        Message,
        /// <summary>
        /// The in progress
        /// </summary>
        InProgress,
        /// <summary>
        /// The error
        /// </summary>
        Error,
        /// <summary>
        /// The success
        /// </summary>
        Success
    }

    /// <summary>
    /// 
    /// </summary>
    /// <seealso cref="System.ComponentModel.INotifyPropertyChanged" />
    public class ProgressBar : INotifyPropertyChanged
    {
        #region Private Constants
        private const string SPECIFY_PLAYER_RECORDS = "Specify Player Records";
        private const string PLAYER_NOT_FOUND = "Player Not Found";
        private const string PLAYERID_VERIFIED = "Player ID's Verified in Oasis Loyalty";
        private const string FOREIGN_ENROLLMENT = "Foreign Enrollment";
        private const string PROPERTY_MERGE = "Property Merge";
        private const string MERGE_SUCCESS = "Merge Successful";
        private const string MERGE_RUNNING = "Merge Running";
        #endregion

        int _screenIndex;
        /// <summary>
        /// Gets or sets the index of the screen.
        /// </summary>
        /// <value>
        /// The index of the screen.
        /// </value>
        public int ScreenIndex
        {
            get
            {
                return _screenIndex;
            }
            set
            {
                _screenIndex = value;
                RaisePropertyChanged("ScreenIndex");
                RaisePropertyChanged("ProgressBarValue");
                RaisePropertyChanged("ParentMessage");
                RaisePropertyChanged("SubMessage");
            }
        }

        bool _unmerge;

        public bool Unmerge
        {
            get
            {
                return _unmerge;
            }
            set
            {
                _unmerge = value;
                RaisePropertyChanged("SubMessage");
            }
        }

        /// <summary>
        /// The player not found MSG
        /// </summary>
        string _playerNotFoundMsg;
        /// <summary>
        /// Gets or sets the player not found MSG.
        /// </summary>
        /// <value>
        /// The player not found MSG.
        /// </value>
        public string PlayerNotFoundMsg
        {
            get
            {
                return _playerNotFoundMsg;
            }
            set
            {
                _playerNotFoundMsg = value;
                RaisePropertyChanged("PlayerNotFoundMsg");
                RaisePropertyChanged("ProgressBarValue");
                RaisePropertyChanged("ParentMessage");
                RaisePropertyChanged("SubMessage");
            }
        }

        /// <summary>
        /// Gets the progress bar value.
        /// </summary>
        /// <value>
        /// The progress bar value.
        /// </value>
        public int ProgressBarValue
        {
            get
            {
                return ScreenIndex * 25;
            }
        }

        /// <summary>
        /// Gets the parent message.
        /// </summary>
        /// <value>
        /// The parent message.
        /// </value>
        public string ParentMessage
        {
            get
            {
                if (!string.IsNullOrEmpty(PlayerNotFoundMsg))
                    return String.Format("Step {0} of 4 failed", Convert.ToString(ScreenIndex));
                else
                    return String.Format("Step {0} of 4", Convert.ToString(ScreenIndex));
            }
        }

        /// <summary>
        /// Gets the sub message.
        /// </summary>
        /// <value>
        /// The sub message.
        /// </value>
        public string SubMessage
        {
            get
            {
                string message = string.Empty;

                if (!string.IsNullOrEmpty(PlayerNotFoundMsg))
                    return message = PLAYER_NOT_FOUND;

                switch (ScreenIndex)
                {
                    case 0: message = SPECIFY_PLAYER_RECORDS; break;
                    case 1: message = Unmerge? "Initiate UnMerge" :PLAYERID_VERIFIED; break;
                    case 2: message = Unmerge? "Property UnMerge" :FOREIGN_ENROLLMENT; break;
                    case 3: message = Unmerge? "UnMerge Running" : PROPERTY_MERGE; break;
                    case 4: message = Unmerge ? "UnMerge Success" : MERGE_RUNNING; break;
                    case 5: message = Unmerge ? "" : MERGE_SUCCESS; break;
                    default:
                        break;
                }

                return message;
            }
        }

        /// <summary>
        /// Occurs when a property value changes.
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
    /// 
    /// </summary>
    /// <seealso cref="System.ComponentModel.INotifyPropertyChanged" />
    public class PushPlayer : INotifyPropertyChanged
    {
        /// <summary>
        /// The push player account
        /// </summary>
        List<PushPlayerAccount> _pushPlayerAccount;

        /// <summary>
        /// Gets or sets the push player account.
        /// </summary>
        /// <value>
        /// The push player account.
        /// </value>
        public List<PushPlayerAccount> PushPlayerAccount
        {
            get
            {
                return _pushPlayerAccount;
            }
            set
            {
                _pushPlayerAccount = value;
                RaisePropertyChanged("PushPlayerAccount");
            }
        }

        /// <summary>
        /// Occurs when a property value changes.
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
    /// 
    /// </summary>
    /// <seealso cref="System.ComponentModel.INotifyPropertyChanged" />
    public class PushPlayerAccount : INotifyPropertyChanged
    {
        /// <summary>
        /// The player identifier
        /// </summary>
        long _playerID;
        /// <summary>
        /// Gets or sets the player identifier.
        /// </summary>
        /// <value>
        /// The player identifier.
        /// </value>
        public long PlayerID
        {
            get
            {
                return _playerID;
            }
            set
            {
                _playerID = value;
                RaisePropertyChanged("PlayerID");
            }
        }

        /// <summary>
        /// The universal player identifier
        /// </summary>
        string _universalPlayerID;
        /// <summary>
        /// Gets or sets the universal player identifier.
        /// </summary>
        /// <value>
        /// The universal player identifier.
        /// </value>
        public string UniversalPlayerID
        {
            get
            {
                return _universalPlayerID;
            }
            set
            {
                _universalPlayerID = value;
                RaisePropertyChanged("UniversalPlayerID");
            }
        }

        /// <summary>
        /// The property identifier
        /// </summary>
        long _propertyId;
        /// <summary>
        /// Gets or sets the property identifier.
        /// </summary>
        /// <value>
        /// The property identifier.
        /// </value>
        public long PropertyID
        {
            get
            {
                return _propertyId;
            }
            set
            {
                _propertyId = value;
                RaisePropertyChanged("PropertyID");
            }
        }

        /// <summary>
        /// The property
        /// </summary>
        string _property;
        /// <summary>
        /// Gets or sets the property.
        /// </summary>
        /// <value>
        /// The property.
        /// </value>
        public string Property
        {
            get
            {
                return _property;
            }
            set
            {
                _property = value;
                RaisePropertyChanged("Property");
            }

        }
        /// <summary>
        /// The status
        /// </summary>
        string _status;
        /// <summary>
        /// Gets or sets the status.
        /// </summary>
        /// <value>
        /// The status.
        /// </value>
        public string Status
        {
            get
            {
                return _status;
            }
            set
            {
                _status = value;
                RaisePropertyChanged("Status");
            }
        }

        /// <summary>
        /// The transaction identifier
        /// </summary>
        long _transactionID;
        /// <summary>
        /// Gets or sets the transaction identifier.
        /// </summary>
        /// <value>
        /// The transaction identifier.
        /// </value>
        public long TransactionID
        {
            get
            {
                return _transactionID;
            }
            set
            {
                _transactionID = value;
                RaisePropertyChanged("TransactionID");
            }
        }

        /// <summary>
        /// The property status type
        /// </summary>
        StatusType propertyStatusType;
        /// <summary>
        /// Gets or sets the type of the property status.
        /// </summary>
        /// <value>
        /// The type of the property status.
        /// </value>
        public StatusType PropertyStatusType
        {
            get
            {
                return propertyStatusType;
            }
            set
            {
                propertyStatusType = value;
                RaisePropertyChanged("PropertyStatusForeColor");
            }
        }

        /// <summary>
        /// Occurs when a property value changes.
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
