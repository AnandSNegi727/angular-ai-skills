


//using System;
//using System.ComponentModel;
//using System.Linq;

//namespace ATI.Loyalty.Doorman.Data123
//{




//    /// <summary>
//    /// A class which represents the UC_X_Config table in the TestDoorman Database.
//    /// This class is queryable through TestDoormanDB.UC_X_Config 
//    /// </summary>

//    public partial class UC_X_Config1 : INotifyPropertyChanging, INotifyPropertyChanged
//    {
//        partial void OnLoaded();
//        partial void OnCreated();

//        public UC_X_Config1()
//        {
//            OnCreated();
//        }

//        #region Properties

//        partial void OnConfigIDChanging(long value);
//        partial void OnConfigIDChanged();

//        private long _ConfigID;
//        public long ConfigID
//        {
//            get
//            {
//                return _ConfigID;
//            }
//            set
//            {
//                this.OnConfigIDChanging(value);
//                this.SendPropertyChanging();
//                this._ConfigID = value;
//                this.SendPropertyChanged("ConfigID");
//                this.OnConfigIDChanged();
//            }
//        }

//        partial void OnConfigCodeChanging(string value);
//        partial void OnConfigCodeChanged();

//        private string _ConfigCode;
//        public string ConfigCode
//        {
//            get
//            {
//                return _ConfigCode;
//            }
//            set
//            {
//                this.OnConfigCodeChanging(value);
//                this.SendPropertyChanging();
//                this._ConfigCode = value;
//                this.SendPropertyChanged("ConfigCode");
//                this.OnConfigCodeChanged();
//            }
//        }

//        partial void OnConfigDescriptionChanging(string value);
//        partial void OnConfigDescriptionChanged();

//        private string _ConfigDescription;
//        public string ConfigDescription
//        {
//            get
//            {
//                return _ConfigDescription;
//            }
//            set
//            {
//                this.OnConfigDescriptionChanging(value);
//                this.SendPropertyChanging();
//                this._ConfigDescription = value;
//                this.SendPropertyChanged("ConfigDescription");
//                this.OnConfigDescriptionChanged();
//            }
//        }

//        partial void OnConfigValue1Changing(string value);
//        partial void OnConfigValue1Changed();

//        private string _ConfigValue1;
//        public string ConfigValue1
//        {
//            get
//            {
//                return _ConfigValue1;
//            }
//            set
//            {
//                this.OnConfigValue1Changing(value);
//                this.SendPropertyChanging();
//                this._ConfigValue1 = value;
//                this.SendPropertyChanged("ConfigValue1");
//                this.OnConfigValue1Changed();
//            }
//        }

//        partial void OnConfigValue2Changing(string value);
//        partial void OnConfigValue2Changed();

//        private string _ConfigValue2;
//        public string ConfigValue2
//        {
//            get
//            {
//                return _ConfigValue2;
//            }
//            set
//            {
//                this.OnConfigValue2Changing(value);
//                this.SendPropertyChanging();
//                this._ConfigValue2 = value;
//                this.SendPropertyChanged("ConfigValue2");
//                this.OnConfigValue2Changed();
//            }
//        }

//        partial void OnGroupFlagChanging(bool? value);
//        partial void OnGroupFlagChanged();

//        private bool? _GroupFlag;
//        public bool? GroupFlag
//        {
//            get
//            {
//                return _GroupFlag;
//            }
//            set
//            {
//                this.OnGroupFlagChanging(value);
//                this.SendPropertyChanging();
//                this._GroupFlag = value;
//                this.SendPropertyChanged("GroupFlag");
//                this.OnGroupFlagChanged();
//            }
//        }

//        partial void OnGroupDictionaryChanging(string value);
//        partial void OnGroupDictionaryChanged();

//        private string _GroupDictionary;
//        public string GroupDictionary
//        {
//            get
//            {
//                return _GroupDictionary;
//            }
//            set
//            {
//                this.OnGroupDictionaryChanging(value);
//                this.SendPropertyChanging();
//                this._GroupDictionary = value;
//                this.SendPropertyChanged("GroupDictionary");
//                this.OnGroupDictionaryChanged();
//            }
//        }

//        partial void OnUpdatedDateChanging(DateTime? value);
//        partial void OnUpdatedDateChanged();

//        private DateTime? _UpdatedDate;
//        public DateTime? UpdatedDate
//        {
//            get
//            {
//                return _UpdatedDate;
//            }
//            set
//            {
//                this.OnUpdatedDateChanging(value);
//                this.SendPropertyChanging();
//                this._UpdatedDate = value;
//                this.SendPropertyChanged("UpdatedDate");
//                this.OnUpdatedDateChanged();
//            }
//        }

//        partial void OnUpdatedByChanging(string value);
//        partial void OnUpdatedByChanged();

//        private string _UpdatedBy;
//        public string UpdatedBy
//        {
//            get
//            {
//                return _UpdatedBy;
//            }
//            set
//            {
//                this.OnUpdatedByChanging(value);
//                this.SendPropertyChanging();
//                this._UpdatedBy = value;
//                this.SendPropertyChanged("UpdatedBy");
//                this.OnUpdatedByChanged();
//            }
//        }

//        partial void OnVisibleChanging(bool? value);
//        partial void OnVisibleChanged();

//        private bool? _Visible;
//        public bool? Visible
//        {
//            get
//            {
//                return _Visible;
//            }
//            set
//            {
//                this.OnVisibleChanging(value);
//                this.SendPropertyChanging();
//                this._Visible = value;
//                this.SendPropertyChanged("Visible");
//                this.OnVisibleChanged();
//            }
//        }

//        partial void OnEditableChanging(bool? value);
//        partial void OnEditableChanged();

//        private bool? _Editable;
//        public bool? Editable
//        {
//            get
//            {
//                return _Editable;
//            }
//            set
//            {
//                this.OnEditableChanging(value);
//                this.SendPropertyChanging();
//                this._Editable = value;
//                this.SendPropertyChanged("Editable");
//                this.OnEditableChanged();
//            }
//        }


//        #endregion

//        private static PropertyChangingEventArgs emptyChangingEventArgs = new PropertyChangingEventArgs(String.Empty);
//        public event PropertyChangingEventHandler PropertyChanging;
//        public event PropertyChangedEventHandler PropertyChanged;
//        protected virtual void SendPropertyChanging()
//        {
//            var handler = PropertyChanging;
//            if (handler != null)
//                handler(this, emptyChangingEventArgs);
//        }

//        protected virtual void SendPropertyChanged(String propertyName)
//        {
//            var handler = PropertyChanged;
//            if (handler != null)
//                handler(this, new PropertyChangedEventArgs(propertyName));
//        }

//    }

//    /// <summary>
//    /// A class which represents the UC_X_ConfigDetail table in the TestDoorman Database.
//    /// This class is queryable through TestDoormanDB.UC_X_ConfigDetail 
//    /// </summary>

//    public partial class UC_X_ConfigDetail1 : INotifyPropertyChanging, INotifyPropertyChanged
//    {
//        partial void OnLoaded();
        
//        partial void OnCreated();

//        public UC_X_ConfigDetail1()
//        {
//            OnCreated();
//        }

//        #region Properties

//        partial void OnConfigDetailIDChanging(long value);
//        partial void OnConfigDetailIDChanged();

//        private long _ConfigDetailID;
//        public long ConfigDetailID
//        {
//            get
//            {
//                return _ConfigDetailID;
//            }
//            set
//            {
//                this.OnConfigDetailIDChanging(value);
//                this.SendPropertyChanging();
//                this._ConfigDetailID = value;
//                this.SendPropertyChanged("ConfigDetailID");
//                this.OnConfigDetailIDChanged();
//            }
//        }

//        partial void OnConfigIDChanging(long value);
//        partial void OnConfigIDChanged();

//        private long _ConfigID;
//        public long ConfigID
//        {
//            get
//            {
//                return _ConfigID;
//            }
//            set
//            {
//                this.OnConfigIDChanging(value);
//                this.SendPropertyChanging();
//                this._ConfigID = value;
//                this.SendPropertyChanged("ConfigID");
//                this.OnConfigIDChanged();
//            }
//        }

//        partial void OnActiveFlagChanging(bool value);
//        partial void OnActiveFlagChanged();

//        private bool _ActiveFlag;
//        public bool ActiveFlag
//        {
//            get
//            {
//                return _ActiveFlag;
//            }
//            set
//            {
//                this.OnActiveFlagChanging(value);
//                this.SendPropertyChanging();
//                this._ActiveFlag = value;
//                this.SendPropertyChanged("ActiveFlag");
//                this.OnActiveFlagChanged();
//            }
//        }



//        partial void OnConfigValue1Changing(string value);
//        partial void OnConfigValue1Changed();

//        private string _ConfigValue1;
//        public string ConfigValue1
//        {
//            get
//            {
//                return _ConfigValue1;
//            }
//            set
//            {
//                this.OnConfigValue1Changing(value);
//                this.SendPropertyChanging();
//                this._ConfigValue1 = value;
//                this.SendPropertyChanged("ConfigValue1");
//                this.OnConfigValue1Changed();
//            }
//        }

//        partial void OnConfigValue2Changing(string value);
//        partial void OnConfigValue2Changed();

//        private string _ConfigValue2;
//        public string ConfigValue2
//        {
//            get
//            {
//                return _ConfigValue2;
//            }
//            set
//            {
//                this.OnConfigValue2Changing(value);
//                this.SendPropertyChanging();
//                this._ConfigValue2 = value;
//                this.SendPropertyChanged("ConfigValue2");
//                this.OnConfigValue2Changed();
//            }
//        }

//        partial void OnConfigValue3Changing(string value);
//        partial void OnConfigValue3Changed();

//        private string _ConfigValue3;
//        public string ConfigValue3
//        {
//            get
//            {
//                return _ConfigValue3;
//            }
//            set
//            {
//                this.OnConfigValue3Changing(value);
//                this.SendPropertyChanging();
//                this._ConfigValue3 = value;
//                this.SendPropertyChanged("ConfigValue3");
//                this.OnConfigValue3Changed();
//            }
//        }



//        partial void OnConfigValue4Changing(string value);
//        partial void OnConfigValue4Changed();

//        private string _ConfigValue4;
//        public string ConfigValue4
//        {
//            get
//            {
//                return _ConfigValue4;
//            }
//            set
//            {
//                this.OnConfigValue4Changing(value);
//                this.SendPropertyChanging();
//                this._ConfigValue4 = value;
//                this.SendPropertyChanged("ConfigValue4");
//                this.OnConfigValue4Changed();
//            }
//        }

//        partial void OnConfigValue5Changing(string value);
//        partial void OnConfigValue5Changed();

//        private string _ConfigValue5;
//        public string ConfigValue5
//        {
//            get
//            {
//                return _ConfigValue5;
//            }
//            set
//            {
//                this.OnConfigValue5Changing(value);
//                this.SendPropertyChanging();
//                this._ConfigValue5 = value;
//                this.SendPropertyChanged("ConfigValue5");
//                this.OnConfigValue5Changed();
//            }
//        }

//        partial void OnConfigValue6Changing(string value);
//        partial void OnConfigValue6Changed();

//        private string _ConfigValue6;
//        public string ConfigValue6
//        {
//            get
//            {
//                return _ConfigValue6;
//            }
//            set
//            {
//                this.OnConfigValue6Changing(value);
//                this.SendPropertyChanging();
//                this._ConfigValue6 = value;
//                this.SendPropertyChanged("ConfigValue6");
//                this.OnConfigValue6Changed();
//            }
//        }

//        partial void OnCreatedDateChanging(DateTime? value);
//        partial void OnCreatedDateChanged();

//        private DateTime? _CreatedDate;
//        public DateTime? CreatedDate
//        {
//            get
//            {
//                return _CreatedDate;
//            }
//            set
//            {
//                this.OnCreatedDateChanging(value);
//                this.SendPropertyChanging();
//                this._CreatedDate = value;
//                this.SendPropertyChanged("CreatedDate");
//                this.OnCreatedDateChanged();
//            }
//        }

//        partial void OnCreatedByChanging(string value);
//        partial void OnCreatedByChanged();

//        private string _CreatedBy;
//        public string CreatedBy
//        {
//            get
//            {
//                return _CreatedBy;
//            }
//            set
//            {
//                this.OnCreatedByChanging(value);
//                this.SendPropertyChanging();
//                this._CreatedBy = value;
//                this.SendPropertyChanged("CreatedBy");
//                this.OnCreatedByChanged();
//            }
//        }

//        partial void OnUpdatedDateChanging(DateTime? value);
//        partial void OnUpdatedDateChanged();

//        private DateTime? _UpdatedDate;
//        public DateTime? UpdatedDate
//        {
//            get
//            {
//                return _UpdatedDate;
//            }
//            set
//            {
//                this.OnUpdatedDateChanging(value);
//                this.SendPropertyChanging();
//                this._UpdatedDate = value;
//                this.SendPropertyChanged("UpdatedDate");
//                this.OnUpdatedDateChanged();
//            }
//        }

//        partial void OnUpdatedByChanging(string value);
//        partial void OnUpdatedByChanged();

//        private string _UpdatedBy;
//        public string UpdatedBy
//        {
//            get
//            {
//                return _UpdatedBy;
//            }
//            set
//            {
//                this.OnUpdatedByChanging(value);
//                this.SendPropertyChanging();
//                this._UpdatedBy = value;
//                this.SendPropertyChanged("UpdatedBy");
//                this.OnUpdatedByChanged();
//            }
//        }

//        partial void OnConfigValue7Changing(string value);
//        partial void OnConfigValue7Changed();

//        private string _ConfigValue7;
//        public string ConfigValue7
//        {
//            get
//            {
//                return _ConfigValue7;
//            }
//            set
//            {
//                this.OnConfigValue7Changing(value);
//                this.SendPropertyChanging();
//                this._ConfigValue7 = value;
//                this.SendPropertyChanged("ConfigValue7");
//                this.OnConfigValue7Changed();
//            }
//        }

//        partial void OnConfigValue8Changing(string value);
//        partial void OnConfigValue8Changed();

//        private string _ConfigValue8;
//        public string ConfigValue8
//        {
//            get
//            {
//                return _ConfigValue8;
//            }
//            set
//            {
//                this.OnConfigValue8Changing(value);
//                this.SendPropertyChanging();
//                this._ConfigValue8 = value;
//                this.SendPropertyChanged("ConfigValue8");
//                this.OnConfigValue8Changed();
//            }
//        }

//        partial void OnConfigValue9Changing(string value);
//        partial void OnConfigValue9Changed();

//        private string _ConfigValue9;
//        public string ConfigValue9
//        {
//            get
//            {
//                return _ConfigValue9;
//            }
//            set
//            {
//                this.OnConfigValue9Changing(value);
//                this.SendPropertyChanging();
//                this._ConfigValue9 = value;
//                this.SendPropertyChanged("ConfigValue9");
//                this.OnConfigValue9Changed();
//            }
//        }

//        partial void OnConfigValue10Changing(string value);
//        partial void OnConfigValue10Changed();

//        private string _ConfigValue10;
//        public string ConfigValue10
//        {
//            get
//            {
//                return _ConfigValue10;
//            }
//            set
//            {
//                this.OnConfigValue10Changing(value);
//                this.SendPropertyChanging();
//                this._ConfigValue10 = value;
//                this.SendPropertyChanged("ConfigValue10");
//                this.OnConfigValue10Changed();
//            }
//        }

//        partial void OnVisibleChanging(bool value);
//        partial void OnVisibleChanged();

//        private bool _Visible;
//        public bool Visible
//        {
//            get
//            {
//                return _Visible;
//            }
//            set
//            {
//                this.OnVisibleChanging(value);
//                this.SendPropertyChanging();
//                this._Visible = value;
//                this.SendPropertyChanged("Visible");
//                this.OnVisibleChanged();
//            }
//        }

//        partial void OnEditableChanging(bool value);
//        partial void OnEditableChanged();

//        private bool _Editable;
//        public bool Editable
//        {
//            get
//            {
//                return _Editable;
//            }
//            set
//            {
//                this.OnEditableChanging(value);
//                this.SendPropertyChanging();
//                this._Editable = value;
//                this.SendPropertyChanged("Editable");
//                this.OnEditableChanged();
//            }
//        }
//        #endregion

//        private static PropertyChangingEventArgs emptyChangingEventArgs = new PropertyChangingEventArgs(String.Empty);
//        public event PropertyChangingEventHandler PropertyChanging;
//        public event PropertyChangedEventHandler PropertyChanged;
//        protected virtual void SendPropertyChanging()
//        {
//            var handler = PropertyChanging;
//            if (handler != null)
//                handler(this, emptyChangingEventArgs);
//        }

//        protected virtual void SendPropertyChanged(String propertyName)
//        {
//            var handler = PropertyChanged;
//            if (handler != null)
//                handler(this, new PropertyChangedEventArgs(propertyName));
//        }

//    }

//    /// <summary>
//    /// A class which represents the UC_PL_Tier table in the TestDoorman Database.
//    /// This class is queryable through TestDoormanDB.UC_PL_Tier 
//    /// </summary>

//    public partial class UC_PL_Tier : INotifyPropertyChanging, INotifyPropertyChanged
//    {
//        partial void OnLoaded();
        
//        partial void OnCreated();

//        public UC_PL_Tier()
//        {
//            OnCreated();
//        }

//        #region Properties

//        partial void OnPlayerTierIDChanging(long value);
//        partial void OnPlayerTierIDChanged();

//        private long _PlayerTierID;
//        public long PlayerTierID
//        {
//            get
//            {
//                return _PlayerTierID;
//            }
//            set
//            {
//                this.OnPlayerTierIDChanging(value);
//                this.SendPropertyChanging();
//                this._PlayerTierID = value;
//                this.SendPropertyChanged("PlayerTierID");
//                this.OnPlayerTierIDChanged();
//            }
//        }

//        partial void OnPlayerIDChanging(long value);
//        partial void OnPlayerIDChanged();

//        private long _PlayerID;
//        public long PlayerID
//        {
//            get
//            {
//                return _PlayerID;
//            }
//            set
//            {
//                this.OnPlayerIDChanging(value);
//                this.SendPropertyChanging();
//                this._PlayerID = value;
//                this.SendPropertyChanged("PlayerID");
//                this.OnPlayerIDChanged();
//            }
//        }

//        partial void OnTierIDChanging(long value);
//        partial void OnTierIDChanged();

//        private long _TierID;
//        public long TierID
//        {
//            get
//            {
//                return _TierID;
//            }
//            set
//            {
//                this.OnTierIDChanging(value);
//                this.SendPropertyChanging();
//                this._TierID = value;
//                this.SendPropertyChanged("TierID");
//                this.OnTierIDChanged();
//            }
//        }

//        partial void OnEarnedDateChanging(DateTime? value);
//        partial void OnEarnedDateChanged();

//        private DateTime? _EarnedDate;
//        public DateTime? EarnedDate
//        {
//            get
//            {
//                return _EarnedDate;
//            }
//            set
//            {
//                this.OnEarnedDateChanging(value);
//                this.SendPropertyChanging();
//                this._EarnedDate = value;
//                this.SendPropertyChanged("EarnedDate");
//                this.OnEarnedDateChanged();
//            }
//        }

//        partial void OnExpirationDateChanging(DateTime? value);
//        partial void OnExpirationDateChanged();

//        private DateTime? _ExpirationDate;
//        public DateTime? ExpirationDate
//        {
//            get
//            {
//                return _ExpirationDate;
//            }
//            set
//            {
//                this.OnExpirationDateChanging(value);
//                this.SendPropertyChanging();
//                this._ExpirationDate = value;
//                this.SendPropertyChanged("ExpirationDate");
//                this.OnExpirationDateChanged();
//            }
//        }

//        partial void OnCreatedByChanging(string value);
//        partial void OnCreatedByChanged();

//        private string _CreatedBy;
//        public string CreatedBy
//        {
//            get
//            {
//                return _CreatedBy;
//            }
//            set
//            {
//                this.OnCreatedByChanging(value);
//                this.SendPropertyChanging();
//                this._CreatedBy = value;
//                this.SendPropertyChanged("CreatedBy");
//                this.OnCreatedByChanged();
//            }
//        }

//        partial void OnCreatedDateChanging(DateTime? value);
//        partial void OnCreatedDateChanged();

//        private DateTime? _CreatedDate;
//        public DateTime? CreatedDate
//        {
//            get
//            {
//                return _CreatedDate;
//            }
//            set
//            {
//                this.OnCreatedDateChanging(value);
//                this.SendPropertyChanging();
//                this._CreatedDate = value;
//                this.SendPropertyChanged("CreatedDate");
//                this.OnCreatedDateChanged();
//            }
//        }

//        partial void OnUpdatedByChanging(string value);
//        partial void OnUpdatedByChanged();

//        private string _UpdatedBy;
//        public string UpdatedBy
//        {
//            get
//            {
//                return _UpdatedBy;
//            }
//            set
//            {
//                this.OnUpdatedByChanging(value);
//                this.SendPropertyChanging();
//                this._UpdatedBy = value;
//                this.SendPropertyChanged("UpdatedBy");
//                this.OnUpdatedByChanged();
//            }
//        }

//        partial void OnUpdatedDateChanging(DateTime? value);
//        partial void OnUpdatedDateChanged();

//        private DateTime? _UpdatedDate;
//        public DateTime? UpdatedDate
//        {
//            get
//            {
//                return _UpdatedDate;
//            }
//            set
//            {
//                this.OnUpdatedDateChanging(value);
//                this.SendPropertyChanging();
//                this._UpdatedDate = value;
//                this.SendPropertyChanged("UpdatedDate");
//                this.OnUpdatedDateChanged();
//            }
//        }


//        #endregion

//        private static PropertyChangingEventArgs emptyChangingEventArgs = new PropertyChangingEventArgs(String.Empty);
//        public event PropertyChangingEventHandler PropertyChanging;
//        public event PropertyChangedEventHandler PropertyChanged;
//        protected virtual void SendPropertyChanging()
//        {
//            var handler = PropertyChanging;
//            if (handler != null)
//                handler(this, emptyChangingEventArgs);
//        }

//        protected virtual void SendPropertyChanged(String propertyName)
//        {
//            var handler = PropertyChanged;
//            if (handler != null)
//                handler(this, new PropertyChangedEventArgs(propertyName));
//        }

//    }



//    /// <summary>
//    /// A class which represents the UC_PL_Player table in the TestDoorman Database.
//    /// This class is queryable through TestDoormanDB.UC_PL_Player 
//    /// </summary>

//    public partial class UC_PL_Player : INotifyPropertyChanging, INotifyPropertyChanged
//    {
//        partial void OnLoaded();
        
//        partial void OnCreated();

//        public UC_PL_Player()
//        {
//            OnCreated();
//        }

//        #region Properties

//        partial void OnPlayerIDChanging(long value);
//        partial void OnPlayerIDChanged();

//        private long _PlayerID;
//        public long PlayerID
//        {
//            get
//            {
//                return _PlayerID;
//            }
//            set
//            {
//                this.OnPlayerIDChanging(value);
//                this.SendPropertyChanging();
//                this._PlayerID = value;
//                this.SendPropertyChanged("PlayerID");
//                this.OnPlayerIDChanged();
//            }
//        }

//        partial void OnUniversalPlayerIDChanging(string value);
//        partial void OnUniversalPlayerIDChanged();

//        private string _UniversalPlayerID;
//        public string UniversalPlayerID
//        {
//            get
//            {
//                return _UniversalPlayerID;
//            }
//            set
//            {
//                this.OnUniversalPlayerIDChanging(value);
//                this.SendPropertyChanging();
//                this._UniversalPlayerID = value;
//                this.SendPropertyChanged("UniversalPlayerID");
//                this.OnUniversalPlayerIDChanged();
//            }
//        }

//        partial void OnFirstNameChanging(string value);
//        partial void OnFirstNameChanged();

//        private string _FirstName;
//        public string FirstName
//        {
//            get
//            {
//                return _FirstName;
//            }
//            set
//            {
//                this.OnFirstNameChanging(value);
//                this.SendPropertyChanging();
//                this._FirstName = value;
//                this.SendPropertyChanged("FirstName");
//                this.OnFirstNameChanged();
//            }
//        }

//        partial void OnMiddleNameChanging(string value);
//        partial void OnMiddleNameChanged();

//        private string _MiddleName;
//        public string MiddleName
//        {
//            get
//            {
//                return _MiddleName;
//            }
//            set
//            {
//                this.OnMiddleNameChanging(value);
//                this.SendPropertyChanging();
//                this._MiddleName = value;
//                this.SendPropertyChanged("MiddleName");
//                this.OnMiddleNameChanged();
//            }
//        }

//        partial void OnLastNameChanging(string value);
//        partial void OnLastNameChanged();

//        private string _LastName;
//        public string LastName
//        {
//            get
//            {
//                return _LastName;
//            }
//            set
//            {
//                this.OnLastNameChanging(value);
//                this.SendPropertyChanging();
//                this._LastName = value;
//                this.SendPropertyChanged("LastName");
//                this.OnLastNameChanged();
//            }
//        }

//        partial void OnSuffixChanging(string value);
//        partial void OnSuffixChanged();

//        private string _Suffix;
//        public string Suffix
//        {
//            get
//            {
//                return _Suffix;
//            }
//            set
//            {
//                this.OnSuffixChanging(value);
//                this.SendPropertyChanging();
//                this._Suffix = value;
//                this.SendPropertyChanged("Suffix");
//                this.OnSuffixChanged();
//            }
//        }

//        partial void OnPreferredNameChanging(string value);
//        partial void OnPreferredNameChanged();

//        private string _PreferredName;
//        public string PreferredName
//        {
//            get
//            {
//                return _PreferredName;
//            }
//            set
//            {
//                this.OnPreferredNameChanging(value);
//                this.SendPropertyChanging();
//                this._PreferredName = value;
//                this.SendPropertyChanged("PreferredName");
//                this.OnPreferredNameChanged();
//            }
//        }

//        partial void OnFullNameChanging(string value);
//        partial void OnFullNameChanged();

//        private string _FullName;
//        public string FullName
//        {
//            get
//            {
//                return _FullName;
//            }
//            set
//            {
//                this.OnFullNameChanging(value);
//                this.SendPropertyChanging();
//                this._FullName = value;
//                this.SendPropertyChanged("FullName");
//                this.OnFullNameChanged();
//            }
//        }

//        partial void OnBirthDateChanging(DateTime? value);
//        partial void OnBirthDateChanged();

//        private DateTime? _BirthDate;
//        public DateTime? BirthDate
//        {
//            get
//            {
//                return _BirthDate;
//            }
//            set
//            {
//                this.OnBirthDateChanging(value);
//                this.SendPropertyChanging();
//                this._BirthDate = value;
//                this.SendPropertyChanged("BirthDate");
//                this.OnBirthDateChanged();
//            }
//        }

//        partial void OnPlayerVIPChanging(bool? value);
//        partial void OnPlayerVIPChanged();

//        private bool? _PlayerVIP;
//        public bool? PlayerVIP
//        {
//            get
//            {
//                return _PlayerVIP;
//            }
//            set
//            {
//                this.OnPlayerVIPChanging(value);
//                this.SendPropertyChanging();
//                this._PlayerVIP = value;
//                this.SendPropertyChanged("PlayerVIP");
//                this.OnPlayerVIPChanged();
//            }
//        }

//        partial void OnHostedChanging(bool? value);
//        partial void OnHostedChanged();

//        private bool? _Hosted;
//        public bool? Hosted
//        {
//            get
//            {
//                return _Hosted;
//            }
//            set
//            {
//                this.OnHostedChanging(value);
//                this.SendPropertyChanging();
//                this._Hosted = value;
//                this.SendPropertyChanged("Hosted");
//                this.OnHostedChanged();
//            }
//        }

//        partial void OnHexValueChanging(string value);
//        partial void OnHexValueChanged();

//        private string _HexValue;
//        public string HexValue
//        {
//            get
//            {
//                return _HexValue;
//            }
//            set
//            {
//                this.OnHexValueChanging(value);
//                this.SendPropertyChanging();
//                this._HexValue = value;
//                this.SendPropertyChanged("HexValue");
//                this.OnHexValueChanged();
//            }
//        }

//        partial void OnTitleIDChanging(long? value);
//        partial void OnTitleIDChanged();

//        private long? _TitleID;
//        public long? TitleID
//        {
//            get
//            {
//                return _TitleID;
//            }
//            set
//            {
//                this.OnTitleIDChanging(value);
//                this.SendPropertyChanging();
//                this._TitleID = value;
//                this.SendPropertyChanged("TitleID");
//                this.OnTitleIDChanged();
//            }
//        }

//        partial void OnCreatedByChanging(string value);
//        partial void OnCreatedByChanged();

//        private string _CreatedBy;
//        public string CreatedBy
//        {
//            get
//            {
//                return _CreatedBy;
//            }
//            set
//            {
//                this.OnCreatedByChanging(value);
//                this.SendPropertyChanging();
//                this._CreatedBy = value;
//                this.SendPropertyChanged("CreatedBy");
//                this.OnCreatedByChanged();
//            }
//        }

//        partial void OnCreatedDateChanging(DateTime value);
//        partial void OnCreatedDateChanged();

//        private DateTime _CreatedDate;
//        public DateTime CreatedDate
//        {
//            get
//            {
//                return _CreatedDate;
//            }
//            set
//            {
//                this.OnCreatedDateChanging(value);
//                this.SendPropertyChanging();
//                this._CreatedDate = value;
//                this.SendPropertyChanged("CreatedDate");
//                this.OnCreatedDateChanged();
//            }
//        }

//        partial void OnUpdatedByChanging(string value);
//        partial void OnUpdatedByChanged();

//        private string _UpdatedBy;
//        public string UpdatedBy
//        {
//            get
//            {
//                return _UpdatedBy;
//            }
//            set
//            {
//                this.OnUpdatedByChanging(value);
//                this.SendPropertyChanging();
//                this._UpdatedBy = value;
//                this.SendPropertyChanged("UpdatedBy");
//                this.OnUpdatedByChanged();
//            }
//        }

//        partial void OnUpdatedDateChanging(DateTime value);
//        partial void OnUpdatedDateChanged();

//        private DateTime _UpdatedDate;
//        public DateTime UpdatedDate
//        {
//            get
//            {
//                return _UpdatedDate;
//            }
//            set
//            {
//                this.OnUpdatedDateChanging(value);
//                this.SendPropertyChanging();
//                this._UpdatedDate = value;
//                this.SendPropertyChanged("UpdatedDate");
//                this.OnUpdatedDateChanged();
//            }
//        }


//        #endregion

//        private static PropertyChangingEventArgs emptyChangingEventArgs = new PropertyChangingEventArgs(String.Empty);
//        public event PropertyChangingEventHandler PropertyChanging;
//        public event PropertyChangedEventHandler PropertyChanged;
//        protected virtual void SendPropertyChanging()
//        {
//            var handler = PropertyChanging;
//            if (handler != null)
//                handler(this, emptyChangingEventArgs);
//        }

//        protected virtual void SendPropertyChanged(String propertyName)
//        {
//            var handler = PropertyChanged;
//            if (handler != null)
//                handler(this, new PropertyChangedEventArgs(propertyName));
//        }

//    }



//    /// <summary>
//    /// A class which represents the UC_PL_DoormanTierHist table in the TestDoorman Database.
//    /// This class is queryable through TestDoormanDB.UC_PL_DoormanTierHist 
//    /// </summary>

//    public partial class UC_PL_DoormanTierHist : INotifyPropertyChanging, INotifyPropertyChanged
//    {
//        partial void OnLoaded();
        
//        partial void OnCreated();

//        public UC_PL_DoormanTierHist()
//        {
//            OnCreated();
//        }

//        #region Properties

//        partial void OnIDChanging(long value);
//        partial void OnIDChanged();

//        private long _ID;
//        public long ID
//        {
//            get
//            {
//                return _ID;
//            }
//            set
//            {
//                this.OnIDChanging(value);
//                this.SendPropertyChanging();
//                this._ID = value;
//                this.SendPropertyChanged("ID");
//                this.OnIDChanged();
//            }
//        }

//        partial void OnTierIDChanging(long value);
//        partial void OnTierIDChanged();

//        private long _TierID;
//        public long TierID
//        {
//            get
//            {
//                return _TierID;
//            }
//            set
//            {
//                this.OnTierIDChanging(value);
//                this.SendPropertyChanging();
//                this._TierID = value;
//                this.SendPropertyChanged("TierID");
//                this.OnTierIDChanged();
//            }
//        }

//        partial void OnDoormanPriceChanging(decimal? value);
//        partial void OnDoormanPriceChanged();

//        private decimal? _doormanPrice;
//        public decimal? DoormanPrice
//        {
//            get
//            {
//                return _doormanPrice;
//            }
//            set
//            {
//                this.OnDoormanPriceChanging(value);
//                this.SendPropertyChanging();
//                this._doormanPrice = value;
//                this.SendPropertyChanged("DoormanPrice");
//                this.OnDoormanPriceChanged();
//            }
//        }

//        partial void OnEntriesPerDayChanging(int value);
//        partial void OnEntriesPerDayChanged();

//        private int _EntriesPerDay;
//        public int EntriesPerDay
//        {
//            get
//            {
//                return _EntriesPerDay;
//            }
//            set
//            {
//                this.OnEntriesPerDayChanging(value);
//                this.SendPropertyChanging();
//                this._EntriesPerDay = value;
//                this.SendPropertyChanged("EntriesPerDay");
//                this.OnEntriesPerDayChanged();
//            }
//        }

//        partial void OnCreatedByChanging(string value);
//        partial void OnCreatedByChanged();

//        private string _CreatedBy;
//        public string CreatedBy
//        {
//            get
//            {
//                return _CreatedBy;
//            }
//            set
//            {
//                this.OnCreatedByChanging(value);
//                this.SendPropertyChanging();
//                this._CreatedBy = value;
//                this.SendPropertyChanged("CreatedBy");
//                this.OnCreatedByChanged();
//            }
//        }

//        partial void OnCreatedDateChanging(DateTime? value);
//        partial void OnCreatedDateChanged();

//        private DateTime? _CreatedDate;
//        public DateTime? CreatedDate
//        {
//            get
//            {
//                return _CreatedDate;
//            }
//            set
//            {
//                this.OnCreatedDateChanging(value);
//                this.SendPropertyChanging();
//                this._CreatedDate = value;
//                this.SendPropertyChanged("CreatedDate");
//                this.OnCreatedDateChanged();
//            }
//        }

//        partial void OnUpdatedByChanging(string value);
//        partial void OnUpdatedByChanged();

//        private string _UpdatedBy;
//        public string UpdatedBy
//        {
//            get
//            {
//                return _UpdatedBy;
//            }
//            set
//            {
//                this.OnUpdatedByChanging(value);
//                this.SendPropertyChanging();
//                this._UpdatedBy = value;
//                this.SendPropertyChanged("UpdatedBy");
//                this.OnUpdatedByChanged();
//            }
//        }

//        partial void OnUpdatedDateChanging(DateTime? value);
//        partial void OnUpdatedDateChanged();

//        private DateTime? _UpdatedDate;
//        public DateTime? UpdatedDate
//        {
//            get
//            {
//                return _UpdatedDate;
//            }
//            set
//            {
//                this.OnUpdatedDateChanging(value);
//                this.SendPropertyChanging();
//                this._UpdatedDate = value;
//                this.SendPropertyChanged("UpdatedDate");
//                this.OnUpdatedDateChanged();
//            }
//        }


//        #endregion

//        private static PropertyChangingEventArgs emptyChangingEventArgs = new PropertyChangingEventArgs(String.Empty);
//        public event PropertyChangingEventHandler PropertyChanging;
//        public event PropertyChangedEventHandler PropertyChanged;
//        protected virtual void SendPropertyChanging()
//        {
//            var handler = PropertyChanging;
//            if (handler != null)
//                handler(this, emptyChangingEventArgs);
//        }

//        protected virtual void SendPropertyChanged(String propertyName)
//        {
//            var handler = PropertyChanged;
//            if (handler != null)
//                handler(this, new PropertyChangedEventArgs(propertyName));
//        }

//    }



//    /// <summary>
//    /// A class which represents the UC_PL_DoormanTier table in the TestDoorman Database.
//    /// This class is queryable through TestDoormanDB.UC_PL_DoormanTier 
//    /// </summary>

//    public partial class UC_PL_DoormanTier : INotifyPropertyChanging, INotifyPropertyChanged
//    {
//        partial void OnLoaded();
        
//        partial void OnCreated();

//        public UC_PL_DoormanTier()
//        {
//            OnCreated();
//        }

//        #region Properties

//        partial void OnIDChanging(long value);
//        partial void OnIDChanged();

//        private long _ID;
//        public long ID
//        {
//            get
//            {
//                return _ID;
//            }
//            set
//            {
//                this.OnIDChanging(value);
//                this.SendPropertyChanging();
//                this._ID = value;
//                this.SendPropertyChanged("ID");
//                this.OnIDChanged();
//            }
//        }

//        partial void OnTierIDChanging(long value);
//        partial void OnTierIDChanged();

//        private long _TierID;
//        public long TierID
//        {
//            get
//            {
//                return _TierID;
//            }
//            set
//            {
//                this.OnTierIDChanging(value);
//                this.SendPropertyChanging();
//                this._TierID = value;
//                this.SendPropertyChanged("TierID");
//                this.OnTierIDChanged();
//            }
//        }

//        partial void OnFreeEntryChanging(bool value);
//        partial void OnFreeEntryChanged();

//        private bool _FreeEntry;
//        public bool FreeEntry
//        {
//            get
//            {
//                return _FreeEntry;
//            }
//            set
//            {
//                this.OnFreeEntryChanging(value);
//                this.SendPropertyChanging();
//                this._FreeEntry = value;
//                this.SendPropertyChanged("FreeEntry");
//                this.OnFreeEntryChanged();
//            }
//        }

//        partial void OnEntriesPerDayChanging(int value);
//        partial void OnEntriesPerDayChanged();

//        private int _EntriesPerDay;
//        public int EntriesPerDay
//        {
//            get
//            {
//                return _EntriesPerDay;
//            }
//            set
//            {
//                this.OnEntriesPerDayChanging(value);
//                this.SendPropertyChanging();
//                this._EntriesPerDay = value;
//                this.SendPropertyChanged("EntriesPerDay");
//                this.OnEntriesPerDayChanged();
//            }
//        }

//        partial void OnCreatedByChanging(string value);
//        partial void OnCreatedByChanged();

//        private string _CreatedBy;
//        public string CreatedBy
//        {
//            get
//            {
//                return _CreatedBy;
//            }
//            set
//            {
//                this.OnCreatedByChanging(value);
//                this.SendPropertyChanging();
//                this._CreatedBy = value;
//                this.SendPropertyChanged("CreatedBy");
//                this.OnCreatedByChanged();
//            }
//        }

//        partial void OnCreatedDateChanging(DateTime? value);
//        partial void OnCreatedDateChanged();

//        private DateTime? _CreatedDate;
//        public DateTime? CreatedDate
//        {
//            get
//            {
//                return _CreatedDate;
//            }
//            set
//            {
//                this.OnCreatedDateChanging(value);
//                this.SendPropertyChanging();
//                this._CreatedDate = value;
//                this.SendPropertyChanged("CreatedDate");
//                this.OnCreatedDateChanged();
//            }
//        }

//        partial void OnUpdatedByChanging(string value);
//        partial void OnUpdatedByChanged();

//        private string _UpdatedBy;
//        public string UpdatedBy
//        {
//            get
//            {
//                return _UpdatedBy;
//            }
//            set
//            {
//                this.OnUpdatedByChanging(value);
//                this.SendPropertyChanging();
//                this._UpdatedBy = value;
//                this.SendPropertyChanged("UpdatedBy");
//                this.OnUpdatedByChanged();
//            }
//        }

//        partial void OnUpdatedDateChanging(DateTime? value);
//        partial void OnUpdatedDateChanged();

//        private DateTime? _UpdatedDate;
//        public DateTime? UpdatedDate
//        {
//            get
//            {
//                return _UpdatedDate;
//            }
//            set
//            {
//                this.OnUpdatedDateChanging(value);
//                this.SendPropertyChanging();
//                this._UpdatedDate = value;
//                this.SendPropertyChanged("UpdatedDate");
//                this.OnUpdatedDateChanged();
//            }
//        }


//        #endregion

//        private static PropertyChangingEventArgs emptyChangingEventArgs = new PropertyChangingEventArgs(String.Empty);
//        public event PropertyChangingEventHandler PropertyChanging;
//        public event PropertyChangedEventHandler PropertyChanged;
//        protected virtual void SendPropertyChanging()
//        {
//            var handler = PropertyChanging;
//            if (handler != null)
//                handler(this, emptyChangingEventArgs);
//        }

//        protected virtual void SendPropertyChanged(String propertyName)
//        {
//            var handler = PropertyChanged;
//            if (handler != null)
//                handler(this, new PropertyChangedEventArgs(propertyName));
//        }

//    }



//    /// <summary>
//    /// A class which represents the UC_X_DoormanRedemptionType table in the TestDoorman Database.
//    /// This class is queryable through TestDoormanDB.UC_X_DoormanRedemptionType 
//    /// </summary>

//    public partial class UC_X_DoormanRedemptionType : INotifyPropertyChanging, INotifyPropertyChanged
//    {
//        partial void OnLoaded();
        
//        partial void OnCreated();

//        public UC_X_DoormanRedemptionType()
//        {
//            OnCreated();
//        }

//        #region Properties

//        partial void OnIDChanging(int value);
//        partial void OnIDChanged();

//        private int _ID;
//        public int ID
//        {
//            get
//            {
//                return _ID;
//            }
//            set
//            {
//                this.OnIDChanging(value);
//                this.SendPropertyChanging();
//                this._ID = value;
//                this.SendPropertyChanged("ID");
//                this.OnIDChanged();
//            }
//        }

//        partial void OnTypeChanging(string value);
//        partial void OnTypeChanged();

//        private string _Type;
//        public string Type
//        {
//            get
//            {
//                return _Type;
//            }
//            set
//            {
//                this.OnTypeChanging(value);
//                this.SendPropertyChanging();
//                this._Type = value;
//                this.SendPropertyChanged("Type");
//                this.OnTypeChanged();
//            }
//        }

//        partial void OnDescriptionChanging(string value);
//        partial void OnDescriptionChanged();

//        private string _Description;
//        public string Description
//        {
//            get
//            {
//                return _Description;
//            }
//            set
//            {
//                this.OnDescriptionChanging(value);
//                this.SendPropertyChanging();
//                this._Description = value;
//                this.SendPropertyChanged("Description");
//                this.OnDescriptionChanged();
//            }
//        }

//        partial void OnCreatedByChanging(string value);
//        partial void OnCreatedByChanged();

//        private string _CreatedBy;
//        public string CreatedBy
//        {
//            get
//            {
//                return _CreatedBy;
//            }
//            set
//            {
//                this.OnCreatedByChanging(value);
//                this.SendPropertyChanging();
//                this._CreatedBy = value;
//                this.SendPropertyChanged("CreatedBy");
//                this.OnCreatedByChanged();
//            }
//        }

//        partial void OnCreatedDateChanging(DateTime? value);
//        partial void OnCreatedDateChanged();

//        private DateTime? _CreatedDate;
//        public DateTime? CreatedDate
//        {
//            get
//            {
//                return _CreatedDate;
//            }
//            set
//            {
//                this.OnCreatedDateChanging(value);
//                this.SendPropertyChanging();
//                this._CreatedDate = value;
//                this.SendPropertyChanged("CreatedDate");
//                this.OnCreatedDateChanged();
//            }
//        }

//        partial void OnUpdatedByChanging(string value);
//        partial void OnUpdatedByChanged();

//        private string _UpdatedBy;
//        public string UpdatedBy
//        {
//            get
//            {
//                return _UpdatedBy;
//            }
//            set
//            {
//                this.OnUpdatedByChanging(value);
//                this.SendPropertyChanging();
//                this._UpdatedBy = value;
//                this.SendPropertyChanged("UpdatedBy");
//                this.OnUpdatedByChanged();
//            }
//        }

//        partial void OnUpdatedDateChanging(DateTime? value);
//        partial void OnUpdatedDateChanged();

//        private DateTime? _UpdatedDate;
//        public DateTime? UpdatedDate
//        {
//            get
//            {
//                return _UpdatedDate;
//            }
//            set
//            {
//                this.OnUpdatedDateChanging(value);
//                this.SendPropertyChanging();
//                this._UpdatedDate = value;
//                this.SendPropertyChanged("UpdatedDate");
//                this.OnUpdatedDateChanged();
//            }
//        }


//        #endregion

//        private static PropertyChangingEventArgs emptyChangingEventArgs = new PropertyChangingEventArgs(String.Empty);
//        public event PropertyChangingEventHandler PropertyChanging;
//        public event PropertyChangedEventHandler PropertyChanged;
//        protected virtual void SendPropertyChanging()
//        {
//            var handler = PropertyChanging;
//            if (handler != null)
//                handler(this, emptyChangingEventArgs);
//        }

//        protected virtual void SendPropertyChanged(String propertyName)
//        {
//            var handler = PropertyChanged;
//            if (handler != null)
//                handler(this, new PropertyChangedEventArgs(propertyName));
//        }

//    }



//    /// <summary>
//    /// A class which represents the UC_X_DoormanOverrideScheduleHist table in the TestDoorman Database.
//    /// This class is queryable through TestDoormanDB.UC_X_DoormanOverrideScheduleHist 
//    /// </summary>

//    public partial class UC_X_DoormanOverrideScheduleHist : INotifyPropertyChanging, INotifyPropertyChanged
//    {
//        partial void OnLoaded();
        
//        partial void OnCreated();

//        public UC_X_DoormanOverrideScheduleHist()
//        {
//            OnCreated();
//        }

//        #region Properties

//        partial void OnIDChanging(long value);
//        partial void OnIDChanged();

//        private long _ID;
//        public long ID
//        {
//            get
//            {
//                return _ID;
//            }
//            set
//            {
//                this.OnIDChanging(value);
//                this.SendPropertyChanging();
//                this._ID = value;
//                this.SendPropertyChanged("ID");
//                this.OnIDChanged();
//            }
//        }

//        partial void OnNameChanging(string value);
//        partial void OnNameChanged();

//        private string _Name;
//        public string Name
//        {
//            get
//            {
//                return _Name;
//            }
//            set
//            {
//                this.OnNameChanging(value);
//                this.SendPropertyChanging();
//                this._Name = value;
//                this.SendPropertyChanged("Name");
//                this.OnNameChanged();
//            }
//        }

//        partial void OnDescriptionChanging(string value);
//        partial void OnDescriptionChanged();

//        private string _Description;
//        public string Description
//        {
//            get
//            {
//                return _Description;
//            }
//            set
//            {
//                this.OnDescriptionChanging(value);
//                this.SendPropertyChanging();
//                this._Description = value;
//                this.SendPropertyChanged("Description");
//                this.OnDescriptionChanged();
//            }
//        }

//        partial void OnDoormanIDChanging(long value);
//        partial void OnDoormanIDChanged();

//        private long _doormanID;
//        public long DoormanID
//        {
//            get
//            {
//                return _doormanID;
//            }
//            set
//            {
//                this.OnDoormanIDChanging(value);
//                this.SendPropertyChanging();
//                this._doormanID = value;
//                this.SendPropertyChanged("DoormanID");
//                this.OnDoormanIDChanged();
//            }
//        }

//        partial void OnPriceChanging(decimal value);
//        partial void OnPriceChanged();

//        private decimal _Price;
//        public decimal Price
//        {
//            get
//            {
//                return _Price;
//            }
//            set
//            {
//                this.OnPriceChanging(value);
//                this.SendPropertyChanging();
//                this._Price = value;
//                this.SendPropertyChanged("Price");
//                this.OnPriceChanged();
//            }
//        }

//        partial void OnStartTimeChanging(DateTime value);
//        partial void OnStartTimeChanged();

//        private DateTime _StartTime;
//        public DateTime StartTime
//        {
//            get
//            {
//                return _StartTime;
//            }
//            set
//            {
//                this.OnStartTimeChanging(value);
//                this.SendPropertyChanging();
//                this._StartTime = value;
//                this.SendPropertyChanged("StartTime");
//                this.OnStartTimeChanged();
//            }
//        }

//        partial void OnEndTimeChanging(DateTime value);
//        partial void OnEndTimeChanged();

//        private DateTime _EndTime;
//        public DateTime EndTime
//        {
//            get
//            {
//                return _EndTime;
//            }
//            set
//            {
//                this.OnEndTimeChanging(value);
//                this.SendPropertyChanging();
//                this._EndTime = value;
//                this.SendPropertyChanged("EndTime");
//                this.OnEndTimeChanged();
//            }
//        }

//        partial void OnActiveChanging(bool value);
//        partial void OnActiveChanged();

//        private bool _Active;
//        public bool Active
//        {
//            get
//            {
//                return _Active;
//            }
//            set
//            {
//                this.OnActiveChanging(value);
//                this.SendPropertyChanging();
//                this._Active = value;
//                this.SendPropertyChanged("Active");
//                this.OnActiveChanged();
//            }
//        }

//        partial void OnCreatedByChanging(string value);
//        partial void OnCreatedByChanged();

//        private string _CreatedBy;
//        public string CreatedBy
//        {
//            get
//            {
//                return _CreatedBy;
//            }
//            set
//            {
//                this.OnCreatedByChanging(value);
//                this.SendPropertyChanging();
//                this._CreatedBy = value;
//                this.SendPropertyChanged("CreatedBy");
//                this.OnCreatedByChanged();
//            }
//        }

//        partial void OnCreatedDateChanging(DateTime? value);
//        partial void OnCreatedDateChanged();

//        private DateTime? _CreatedDate;
//        public DateTime? CreatedDate
//        {
//            get
//            {
//                return _CreatedDate;
//            }
//            set
//            {
//                this.OnCreatedDateChanging(value);
//                this.SendPropertyChanging();
//                this._CreatedDate = value;
//                this.SendPropertyChanged("CreatedDate");
//                this.OnCreatedDateChanged();
//            }
//        }

//        partial void OnUpdatedByChanging(string value);
//        partial void OnUpdatedByChanged();

//        private string _UpdatedBy;
//        public string UpdatedBy
//        {
//            get
//            {
//                return _UpdatedBy;
//            }
//            set
//            {
//                this.OnUpdatedByChanging(value);
//                this.SendPropertyChanging();
//                this._UpdatedBy = value;
//                this.SendPropertyChanged("UpdatedBy");
//                this.OnUpdatedByChanged();
//            }
//        }

//        partial void OnUpdatedDateChanging(DateTime? value);
//        partial void OnUpdatedDateChanged();

//        private DateTime? _UpdatedDate;
//        public DateTime? UpdatedDate
//        {
//            get
//            {
//                return _UpdatedDate;
//            }
//            set
//            {
//                this.OnUpdatedDateChanging(value);
//                this.SendPropertyChanging();
//                this._UpdatedDate = value;
//                this.SendPropertyChanged("UpdatedDate");
//                this.OnUpdatedDateChanged();
//            }
//        }


//        #endregion

//        private static PropertyChangingEventArgs emptyChangingEventArgs = new PropertyChangingEventArgs(String.Empty);
//        public event PropertyChangingEventHandler PropertyChanging;
//        public event PropertyChangedEventHandler PropertyChanged;
//        protected virtual void SendPropertyChanging()
//        {
//            var handler = PropertyChanging;
//            if (handler != null)
//                handler(this, emptyChangingEventArgs);
//        }

//        protected virtual void SendPropertyChanged(String propertyName)
//        {
//            var handler = PropertyChanged;
//            if (handler != null)
//                handler(this, new PropertyChangedEventArgs(propertyName));
//        }

//    }



//    /// <summary>
//    /// A class which represents the UC_X_Tier table in the TestDoorman Database.
//    /// This class is queryable through TestDoormanDB.UC_X_Tier 
//    /// </summary>

//    public partial class UC_X_Tier : INotifyPropertyChanging, INotifyPropertyChanged
//    {
//        partial void OnLoaded();
        
//        partial void OnCreated();

//        public UC_X_Tier()
//        {
//            OnCreated();
//        }

//        #region Properties

//        partial void OnTierIDChanging(long value);
//        partial void OnTierIDChanged();

//        private long _TierID;
//        public long TierID
//        {
//            get
//            {
//                return _TierID;
//            }
//            set
//            {
//                this.OnTierIDChanging(value);
//                this.SendPropertyChanging();
//                this._TierID = value;
//                this.SendPropertyChanged("TierID");
//                this.OnTierIDChanged();
//            }
//        }

//        partial void OnTierNameChanging(string value);
//        partial void OnTierNameChanged();

//        private string _TierName;
//        public string TierName
//        {
//            get
//            {
//                return _TierName;
//            }
//            set
//            {
//                this.OnTierNameChanging(value);
//                this.SendPropertyChanging();
//                this._TierName = value;
//                this.SendPropertyChanged("TierName");
//                this.OnTierNameChanged();
//            }
//        }

//        partial void OnTierThresholdChanging(decimal? value);
//        partial void OnTierThresholdChanged();

//        private decimal? _TierThreshold;
//        public decimal? TierThreshold
//        {
//            get
//            {
//                return _TierThreshold;
//            }
//            set
//            {
//                this.OnTierThresholdChanging(value);
//                this.SendPropertyChanging();
//                this._TierThreshold = value;
//                this.SendPropertyChanged("TierThreshold");
//                this.OnTierThresholdChanged();
//            }
//        }

//        partial void OnAutoPromoteChanging(bool? value);
//        partial void OnAutoPromoteChanged();

//        private bool? _AutoPromote;
//        public bool? AutoPromote
//        {
//            get
//            {
//                return _AutoPromote;
//            }
//            set
//            {
//                this.OnAutoPromoteChanging(value);
//                this.SendPropertyChanging();
//                this._AutoPromote = value;
//                this.SendPropertyChanged("AutoPromote");
//                this.OnAutoPromoteChanged();
//            }
//        }

//        partial void OnAutoDemoteChanging(bool? value);
//        partial void OnAutoDemoteChanged();

//        private bool? _AutoDemote;
//        public bool? AutoDemote
//        {
//            get
//            {
//                return _AutoDemote;
//            }
//            set
//            {
//                this.OnAutoDemoteChanging(value);
//                this.SendPropertyChanging();
//                this._AutoDemote = value;
//                this.SendPropertyChanged("AutoDemote");
//                this.OnAutoDemoteChanged();
//            }
//        }

//        partial void OnInvitationOnlyChanging(bool? value);
//        partial void OnInvitationOnlyChanged();

//        private bool? _InvitationOnly;
//        public bool? InvitationOnly
//        {
//            get
//            {
//                return _InvitationOnly;
//            }
//            set
//            {
//                this.OnInvitationOnlyChanging(value);
//                this.SendPropertyChanging();
//                this._InvitationOnly = value;
//                this.SendPropertyChanged("InvitationOnly");
//                this.OnInvitationOnlyChanged();
//            }
//        }

//        partial void OnVisibleChanging(bool? value);
//        partial void OnVisibleChanged();

//        private bool? _Visible;
//        public bool? Visible
//        {
//            get
//            {
//                return _Visible;
//            }
//            set
//            {
//                this.OnVisibleChanging(value);
//                this.SendPropertyChanging();
//                this._Visible = value;
//                this.SendPropertyChanged("Visible");
//                this.OnVisibleChanged();
//            }
//        }

//        partial void OnActiveChanging(bool? value);
//        partial void OnActiveChanged();

//        private bool? _Active;
//        public bool? Active
//        {
//            get
//            {
//                return _Active;
//            }
//            set
//            {
//                this.OnActiveChanging(value);
//                this.SendPropertyChanging();
//                this._Active = value;
//                this.SendPropertyChanged("Active");
//                this.OnActiveChanged();
//            }
//        }

//        partial void OnSortOrderChanging(int? value);
//        partial void OnSortOrderChanged();

//        private int? _SortOrder;
//        public int? SortOrder
//        {
//            get
//            {
//                return _SortOrder;
//            }
//            set
//            {
//                this.OnSortOrderChanging(value);
//                this.SendPropertyChanging();
//                this._SortOrder = value;
//                this.SendPropertyChanged("SortOrder");
//                this.OnSortOrderChanged();
//            }
//        }

//        partial void OnCreatedDateChanging(DateTime? value);
//        partial void OnCreatedDateChanged();

//        private DateTime? _CreatedDate;
//        public DateTime? CreatedDate
//        {
//            get
//            {
//                return _CreatedDate;
//            }
//            set
//            {
//                this.OnCreatedDateChanging(value);
//                this.SendPropertyChanging();
//                this._CreatedDate = value;
//                this.SendPropertyChanged("CreatedDate");
//                this.OnCreatedDateChanged();
//            }
//        }

//        partial void OnCreatedByChanging(string value);
//        partial void OnCreatedByChanged();

//        private string _CreatedBy;
//        public string CreatedBy
//        {
//            get
//            {
//                return _CreatedBy;
//            }
//            set
//            {
//                this.OnCreatedByChanging(value);
//                this.SendPropertyChanging();
//                this._CreatedBy = value;
//                this.SendPropertyChanged("CreatedBy");
//                this.OnCreatedByChanged();
//            }
//        }

//        partial void OnUpdatedDateChanging(DateTime? value);
//        partial void OnUpdatedDateChanged();

//        private DateTime? _UpdatedDate;
//        public DateTime? UpdatedDate
//        {
//            get
//            {
//                return _UpdatedDate;
//            }
//            set
//            {
//                this.OnUpdatedDateChanging(value);
//                this.SendPropertyChanging();
//                this._UpdatedDate = value;
//                this.SendPropertyChanged("UpdatedDate");
//                this.OnUpdatedDateChanged();
//            }
//        }

//        partial void OnUpdatedByChanging(string value);
//        partial void OnUpdatedByChanged();

//        private string _UpdatedBy;
//        public string UpdatedBy
//        {
//            get
//            {
//                return _UpdatedBy;
//            }
//            set
//            {
//                this.OnUpdatedByChanging(value);
//                this.SendPropertyChanging();
//                this._UpdatedBy = value;
//                this.SendPropertyChanged("UpdatedBy");
//                this.OnUpdatedByChanged();
//            }
//        }

//        partial void OnATITierIDChanging(string value);
//        partial void OnATITierIDChanged();

//        private string _ATITierID;
//        public string ATITierID
//        {
//            get
//            {
//                return _ATITierID;
//            }
//            set
//            {
//                this.OnATITierIDChanging(value);
//                this.SendPropertyChanging();
//                this._ATITierID = value;
//                this.SendPropertyChanged("ATITierID");
//                this.OnATITierIDChanged();
//            }
//        }

//        partial void OnBallyTierIDChanging(string value);
//        partial void OnBallyTierIDChanged();

//        private string _BallyTierID;
//        public string BallyTierID
//        {
//            get
//            {
//                return _BallyTierID;
//            }
//            set
//            {
//                this.OnBallyTierIDChanging(value);
//                this.SendPropertyChanging();
//                this._BallyTierID = value;
//                this.SendPropertyChanged("BallyTierID");
//                this.OnBallyTierIDChanged();
//            }
//        }

//        partial void OnBallyTierID2Changing(string value);
//        partial void OnBallyTierID2Changed();

//        private string _BallyTierID2;
//        public string BallyTierID2
//        {
//            get
//            {
//                return _BallyTierID2;
//            }
//            set
//            {
//                this.OnBallyTierID2Changing(value);
//                this.SendPropertyChanging();
//                this._BallyTierID2 = value;
//                this.SendPropertyChanged("BallyTierID2");
//                this.OnBallyTierID2Changed();
//            }
//        }


//        #endregion

//        private static PropertyChangingEventArgs emptyChangingEventArgs = new PropertyChangingEventArgs(String.Empty);
//        public event PropertyChangingEventHandler PropertyChanging;
//        public event PropertyChangedEventHandler PropertyChanged;
//        protected virtual void SendPropertyChanging()
//        {
//            var handler = PropertyChanging;
//            if (handler != null)
//                handler(this, emptyChangingEventArgs);
//        }

//        protected virtual void SendPropertyChanged(String propertyName)
//        {
//            var handler = PropertyChanged;
//            if (handler != null)
//                handler(this, new PropertyChangedEventArgs(propertyName));
//        }

//    }



//    /// <summary>
//    /// A class which represents the UC_X_ReasonCodeHist table in the TestDoorman Database.
//    /// This class is queryable through TestDoormanDB.UC_X_ReasonCodeHist 
//    /// </summary>

//    public partial class UC_X_ReasonCodeHist : INotifyPropertyChanging, INotifyPropertyChanged
//    {
//        partial void OnLoaded();
        
//        partial void OnCreated();

//        public UC_X_ReasonCodeHist()
//        {
//            OnCreated();
//        }

//        #region Properties

//        partial void OnIDChanging(long value);
//        partial void OnIDChanged();

//        private long _ID;
//        public long ID
//        {
//            get
//            {
//                return _ID;
//            }
//            set
//            {
//                this.OnIDChanging(value);
//                this.SendPropertyChanging();
//                this._ID = value;
//                this.SendPropertyChanged("ID");
//                this.OnIDChanged();
//            }
//        }

//        partial void OnCodeChanging(string value);
//        partial void OnCodeChanged();

//        private string _Code;
//        public string Code
//        {
//            get
//            {
//                return _Code;
//            }
//            set
//            {
//                this.OnCodeChanging(value);
//                this.SendPropertyChanging();
//                this._Code = value;
//                this.SendPropertyChanged("Code");
//                this.OnCodeChanged();
//            }
//        }

//        partial void OnDescriptionChanging(string value);
//        partial void OnDescriptionChanged();

//        private string _Description;
//        public string Description
//        {
//            get
//            {
//                return _Description;
//            }
//            set
//            {
//                this.OnDescriptionChanging(value);
//                this.SendPropertyChanging();
//                this._Description = value;
//                this.SendPropertyChanged("Description");
//                this.OnDescriptionChanged();
//            }
//        }

//        partial void OnActiveChanging(bool value);
//        partial void OnActiveChanged();

//        private bool _Active;
//        public bool Active
//        {
//            get
//            {
//                return _Active;
//            }
//            set
//            {
//                this.OnActiveChanging(value);
//                this.SendPropertyChanging();
//                this._Active = value;
//                this.SendPropertyChanged("Active");
//                this.OnActiveChanged();
//            }
//        }

//        partial void OnCreatedByChanging(string value);
//        partial void OnCreatedByChanged();

//        private string _CreatedBy;
//        public string CreatedBy
//        {
//            get
//            {
//                return _CreatedBy;
//            }
//            set
//            {
//                this.OnCreatedByChanging(value);
//                this.SendPropertyChanging();
//                this._CreatedBy = value;
//                this.SendPropertyChanged("CreatedBy");
//                this.OnCreatedByChanged();
//            }
//        }

//        partial void OnCreatedDateChanging(DateTime? value);
//        partial void OnCreatedDateChanged();

//        private DateTime? _CreatedDate;
//        public DateTime? CreatedDate
//        {
//            get
//            {
//                return _CreatedDate;
//            }
//            set
//            {
//                this.OnCreatedDateChanging(value);
//                this.SendPropertyChanging();
//                this._CreatedDate = value;
//                this.SendPropertyChanged("CreatedDate");
//                this.OnCreatedDateChanged();
//            }
//        }

//        partial void OnUpdatedByChanging(string value);
//        partial void OnUpdatedByChanged();

//        private string _UpdatedBy;
//        public string UpdatedBy
//        {
//            get
//            {
//                return _UpdatedBy;
//            }
//            set
//            {
//                this.OnUpdatedByChanging(value);
//                this.SendPropertyChanging();
//                this._UpdatedBy = value;
//                this.SendPropertyChanged("UpdatedBy");
//                this.OnUpdatedByChanged();
//            }
//        }

//        partial void OnUpdatedDateChanging(DateTime? value);
//        partial void OnUpdatedDateChanged();

//        private DateTime? _UpdatedDate;
//        public DateTime? UpdatedDate
//        {
//            get
//            {
//                return _UpdatedDate;
//            }
//            set
//            {
//                this.OnUpdatedDateChanging(value);
//                this.SendPropertyChanging();
//                this._UpdatedDate = value;
//                this.SendPropertyChanged("UpdatedDate");
//                this.OnUpdatedDateChanged();
//            }
//        }


//        #endregion

//        private static PropertyChangingEventArgs emptyChangingEventArgs = new PropertyChangingEventArgs(String.Empty);
//        public event PropertyChangingEventHandler PropertyChanging;
//        public event PropertyChangedEventHandler PropertyChanged;
//        protected virtual void SendPropertyChanging()
//        {
//            var handler = PropertyChanging;
//            if (handler != null)
//                handler(this, emptyChangingEventArgs);
//        }

//        protected virtual void SendPropertyChanged(String propertyName)
//        {
//            var handler = PropertyChanged;
//            if (handler != null)
//                handler(this, new PropertyChangedEventArgs(propertyName));
//        }

//    }



//    /// <summary>
//    /// A class which represents the UC_X_ReasonCode table in the TestDoorman Database.
//    /// This class is queryable through TestDoormanDB.UC_X_ReasonCode 
//    /// </summary>

//    public partial class UC_X_ReasonCode : INotifyPropertyChanging, INotifyPropertyChanged
//    {
//        partial void OnLoaded();
        
//        partial void OnCreated();

//        public UC_X_ReasonCode()
//        {
//            OnCreated();
//        }

//        #region Properties

//        partial void OnIDChanging(long value);
//        partial void OnIDChanged();

//        private long _ID;
//        public long ID
//        {
//            get
//            {
//                return _ID;
//            }
//            set
//            {
//                this.OnIDChanging(value);
//                this.SendPropertyChanging();
//                this._ID = value;
//                this.SendPropertyChanged("ID");
//                this.OnIDChanged();
//            }
//        }

//        partial void OnCodeChanging(string value);
//        partial void OnCodeChanged();

//        private string _Code;
//        public string Code
//        {
//            get
//            {
//                return _Code;
//            }
//            set
//            {
//                this.OnCodeChanging(value);
//                this.SendPropertyChanging();
//                this._Code = value;
//                this.SendPropertyChanged("Code");
//                this.OnCodeChanged();
//            }
//        }

//        partial void OnDescriptionChanging(string value);
//        partial void OnDescriptionChanged();

//        private string _Description;
//        public string Description
//        {
//            get
//            {
//                return _Description;
//            }
//            set
//            {
//                this.OnDescriptionChanging(value);
//                this.SendPropertyChanging();
//                this._Description = value;
//                this.SendPropertyChanged("Description");
//                this.OnDescriptionChanged();
//            }
//        }

//        partial void OnActiveChanging(bool value);
//        partial void OnActiveChanged();

//        private bool _Active;
//        public bool Active
//        {
//            get
//            {
//                return _Active;
//            }
//            set
//            {
//                this.OnActiveChanging(value);
//                this.SendPropertyChanging();
//                this._Active = value;
//                this.SendPropertyChanged("Active");
//                this.OnActiveChanged();
//            }
//        }

//        partial void OnCreatedByChanging(string value);
//        partial void OnCreatedByChanged();

//        private string _CreatedBy;
//        public string CreatedBy
//        {
//            get
//            {
//                return _CreatedBy;
//            }
//            set
//            {
//                this.OnCreatedByChanging(value);
//                this.SendPropertyChanging();
//                this._CreatedBy = value;
//                this.SendPropertyChanged("CreatedBy");
//                this.OnCreatedByChanged();
//            }
//        }

//        partial void OnCreatedDateChanging(DateTime? value);
//        partial void OnCreatedDateChanged();

//        private DateTime? _CreatedDate;
//        public DateTime? CreatedDate
//        {
//            get
//            {
//                return _CreatedDate;
//            }
//            set
//            {
//                this.OnCreatedDateChanging(value);
//                this.SendPropertyChanging();
//                this._CreatedDate = value;
//                this.SendPropertyChanged("CreatedDate");
//                this.OnCreatedDateChanged();
//            }
//        }

//        partial void OnUpdatedByChanging(string value);
//        partial void OnUpdatedByChanged();

//        private string _UpdatedBy;
//        public string UpdatedBy
//        {
//            get
//            {
//                return _UpdatedBy;
//            }
//            set
//            {
//                this.OnUpdatedByChanging(value);
//                this.SendPropertyChanging();
//                this._UpdatedBy = value;
//                this.SendPropertyChanged("UpdatedBy");
//                this.OnUpdatedByChanged();
//            }
//        }

//        partial void OnUpdatedDateChanging(DateTime? value);
//        partial void OnUpdatedDateChanged();

//        private DateTime? _UpdatedDate;
//        public DateTime? UpdatedDate
//        {
//            get
//            {
//                return _UpdatedDate;
//            }
//            set
//            {
//                this.OnUpdatedDateChanging(value);
//                this.SendPropertyChanging();
//                this._UpdatedDate = value;
//                this.SendPropertyChanged("UpdatedDate");
//                this.OnUpdatedDateChanged();
//            }
//        }


//        #endregion

//        private static PropertyChangingEventArgs emptyChangingEventArgs = new PropertyChangingEventArgs(String.Empty);
//        public event PropertyChangingEventHandler PropertyChanging;
//        public event PropertyChangedEventHandler PropertyChanged;
//        protected virtual void SendPropertyChanging()
//        {
//            var handler = PropertyChanging;
//            if (handler != null)
//                handler(this, emptyChangingEventArgs);
//        }

//        protected virtual void SendPropertyChanged(String propertyName)
//        {
//            var handler = PropertyChanged;
//            if (handler != null)
//                handler(this, new PropertyChangedEventArgs(propertyName));
//        }

//    }



//    /// <summary>
//    /// A class which represents the UC_X_DoormanScheduleHist table in the TestDoorman Database.
//    /// This class is queryable through TestDoormanDB.UC_X_DoormanScheduleHist 
//    /// </summary>

//    public partial class UC_X_DoormanScheduleHist : INotifyPropertyChanging, INotifyPropertyChanged
//    {
//        partial void OnLoaded();
        
//        partial void OnCreated();

//        public UC_X_DoormanScheduleHist()
//        {
//            OnCreated();
//        }

//        #region Properties

//        partial void OnIDChanging(long value);
//        partial void OnIDChanged();

//        private long _ID;
//        public long ID
//        {
//            get
//            {
//                return _ID;
//            }
//            set
//            {
//                this.OnIDChanging(value);
//                this.SendPropertyChanging();
//                this._ID = value;
//                this.SendPropertyChanged("ID");
//                this.OnIDChanged();
//            }
//        }

//        partial void OnDoormanIDChanging(long value);
//        partial void OnDoormanIDChanged();

//        private long _doormanID;
//        public long DoormanID
//        {
//            get
//            {
//                return _doormanID;
//            }
//            set
//            {
//                this.OnDoormanIDChanging(value);
//                this.SendPropertyChanging();
//                this._doormanID = value;
//                this.SendPropertyChanged("DoormanID");
//                this.OnDoormanIDChanged();
//            }
//        }

//        partial void OnNameChanging(string value);
//        partial void OnNameChanged();

//        private string _Name;
//        public string Name
//        {
//            get
//            {
//                return _Name;
//            }
//            set
//            {
//                this.OnNameChanging(value);
//                this.SendPropertyChanging();
//                this._Name = value;
//                this.SendPropertyChanged("Name");
//                this.OnNameChanged();
//            }
//        }

//        partial void OnDescriptionChanging(string value);
//        partial void OnDescriptionChanged();

//        private string _Description;
//        public string Description
//        {
//            get
//            {
//                return _Description;
//            }
//            set
//            {
//                this.OnDescriptionChanging(value);
//                this.SendPropertyChanging();
//                this._Description = value;
//                this.SendPropertyChanged("Description");
//                this.OnDescriptionChanged();
//            }
//        }

//        partial void OnOffPeakPriceChanging(decimal value);
//        partial void OnOffPeakPriceChanged();

//        private decimal _OffPeakPrice;
//        public decimal OffPeakPrice
//        {
//            get
//            {
//                return _OffPeakPrice;
//            }
//            set
//            {
//                this.OnOffPeakPriceChanging(value);
//                this.SendPropertyChanging();
//                this._OffPeakPrice = value;
//                this.SendPropertyChanged("OffPeakPrice");
//                this.OnOffPeakPriceChanged();
//            }
//        }

//        partial void OnPeakPriceChanging(decimal value);
//        partial void OnPeakPriceChanged();

//        private decimal _PeakPrice;
//        public decimal PeakPrice
//        {
//            get
//            {
//                return _PeakPrice;
//            }
//            set
//            {
//                this.OnPeakPriceChanging(value);
//                this.SendPropertyChanging();
//                this._PeakPrice = value;
//                this.SendPropertyChanged("PeakPrice");
//                this.OnPeakPriceChanged();
//            }
//        }

//        partial void OnMondayChanging(bool value);
//        partial void OnMondayChanged();

//        private bool _Monday;
//        public bool Monday
//        {
//            get
//            {
//                return _Monday;
//            }
//            set
//            {
//                this.OnMondayChanging(value);
//                this.SendPropertyChanging();
//                this._Monday = value;
//                this.SendPropertyChanged("Monday");
//                this.OnMondayChanged();
//            }
//        }

//        partial void OnTuesdayChanging(bool value);
//        partial void OnTuesdayChanged();

//        private bool _Tuesday;
//        public bool Tuesday
//        {
//            get
//            {
//                return _Tuesday;
//            }
//            set
//            {
//                this.OnTuesdayChanging(value);
//                this.SendPropertyChanging();
//                this._Tuesday = value;
//                this.SendPropertyChanged("Tuesday");
//                this.OnTuesdayChanged();
//            }
//        }

//        partial void OnWednesdayChanging(bool value);
//        partial void OnWednesdayChanged();

//        private bool _Wednesday;
//        public bool Wednesday
//        {
//            get
//            {
//                return _Wednesday;
//            }
//            set
//            {
//                this.OnWednesdayChanging(value);
//                this.SendPropertyChanging();
//                this._Wednesday = value;
//                this.SendPropertyChanged("Wednesday");
//                this.OnWednesdayChanged();
//            }
//        }

//        partial void OnThursdayChanging(bool value);
//        partial void OnThursdayChanged();

//        private bool _Thursday;
//        public bool Thursday
//        {
//            get
//            {
//                return _Thursday;
//            }
//            set
//            {
//                this.OnThursdayChanging(value);
//                this.SendPropertyChanging();
//                this._Thursday = value;
//                this.SendPropertyChanged("Thursday");
//                this.OnThursdayChanged();
//            }
//        }

//        partial void OnFridayChanging(bool value);
//        partial void OnFridayChanged();

//        private bool _Friday;
//        public bool Friday
//        {
//            get
//            {
//                return _Friday;
//            }
//            set
//            {
//                this.OnFridayChanging(value);
//                this.SendPropertyChanging();
//                this._Friday = value;
//                this.SendPropertyChanged("Friday");
//                this.OnFridayChanged();
//            }
//        }

//        partial void OnSaturdayChanging(bool value);
//        partial void OnSaturdayChanged();

//        private bool _Saturday;
//        public bool Saturday
//        {
//            get
//            {
//                return _Saturday;
//            }
//            set
//            {
//                this.OnSaturdayChanging(value);
//                this.SendPropertyChanging();
//                this._Saturday = value;
//                this.SendPropertyChanged("Saturday");
//                this.OnSaturdayChanged();
//            }
//        }

//        partial void OnSundayChanging(bool value);
//        partial void OnSundayChanged();

//        private bool _Sunday;
//        public bool Sunday
//        {
//            get
//            {
//                return _Sunday;
//            }
//            set
//            {
//                this.OnSundayChanging(value);
//                this.SendPropertyChanging();
//                this._Sunday = value;
//                this.SendPropertyChanged("Sunday");
//                this.OnSundayChanged();
//            }
//        }

//        partial void OnActiveChanging(bool value);
//        partial void OnActiveChanged();

//        private bool _Active;
//        public bool Active
//        {
//            get
//            {
//                return _Active;
//            }
//            set
//            {
//                this.OnActiveChanging(value);
//                this.SendPropertyChanging();
//                this._Active = value;
//                this.SendPropertyChanged("Active");
//                this.OnActiveChanged();
//            }
//        }

//        partial void OnCreatedByChanging(string value);
//        partial void OnCreatedByChanged();

//        private string _CreatedBy;
//        public string CreatedBy
//        {
//            get
//            {
//                return _CreatedBy;
//            }
//            set
//            {
//                this.OnCreatedByChanging(value);
//                this.SendPropertyChanging();
//                this._CreatedBy = value;
//                this.SendPropertyChanged("CreatedBy");
//                this.OnCreatedByChanged();
//            }
//        }

//        partial void OnCreatedDateChanging(DateTime? value);
//        partial void OnCreatedDateChanged();

//        private DateTime? _CreatedDate;
//        public DateTime? CreatedDate
//        {
//            get
//            {
//                return _CreatedDate;
//            }
//            set
//            {
//                this.OnCreatedDateChanging(value);
//                this.SendPropertyChanging();
//                this._CreatedDate = value;
//                this.SendPropertyChanged("CreatedDate");
//                this.OnCreatedDateChanged();
//            }
//        }

//        partial void OnUpdatedByChanging(string value);
//        partial void OnUpdatedByChanged();

//        private string _UpdatedBy;
//        public string UpdatedBy
//        {
//            get
//            {
//                return _UpdatedBy;
//            }
//            set
//            {
//                this.OnUpdatedByChanging(value);
//                this.SendPropertyChanging();
//                this._UpdatedBy = value;
//                this.SendPropertyChanged("UpdatedBy");
//                this.OnUpdatedByChanged();
//            }
//        }

//        partial void OnUpdatedDateChanging(DateTime? value);
//        partial void OnUpdatedDateChanged();

//        private DateTime? _UpdatedDate;
//        public DateTime? UpdatedDate
//        {
//            get
//            {
//                return _UpdatedDate;
//            }
//            set
//            {
//                this.OnUpdatedDateChanging(value);
//                this.SendPropertyChanging();
//                this._UpdatedDate = value;
//                this.SendPropertyChanged("UpdatedDate");
//                this.OnUpdatedDateChanged();
//            }
//        }


//        #endregion

//        private static PropertyChangingEventArgs emptyChangingEventArgs = new PropertyChangingEventArgs(String.Empty);
//        public event PropertyChangingEventHandler PropertyChanging;
//        public event PropertyChangedEventHandler PropertyChanged;
//        protected virtual void SendPropertyChanging()
//        {
//            var handler = PropertyChanging;
//            if (handler != null)
//                handler(this, emptyChangingEventArgs);
//        }

//        protected virtual void SendPropertyChanged(String propertyName)
//        {
//            var handler = PropertyChanged;
//            if (handler != null)
//                handler(this, new PropertyChangedEventArgs(propertyName));
//        }

//    }



//    /// <summary>
//    /// A class which represents the UC_X_DoormanSchedule table in the TestDoorman Database.
//    /// This class is queryable through TestDoormanDB.UC_X_DoormanSchedule 
//    /// </summary>

//    public partial class UC_X_DoormanSchedule : INotifyPropertyChanging, INotifyPropertyChanged
//    {
//        partial void OnLoaded();
        
//        partial void OnCreated();

//        public UC_X_DoormanSchedule()
//        {
//            OnCreated();
//        }

//        #region Properties

//        partial void OnIDChanging(long value);
//        partial void OnIDChanged();

//        private long _ID;
//        public long ID
//        {
//            get
//            {
//                return _ID;
//            }
//            set
//            {
//                this.OnIDChanging(value);
//                this.SendPropertyChanging();
//                this._ID = value;
//                this.SendPropertyChanged("ID");
//                this.OnIDChanged();
//            }
//        }

//        partial void OnDoormanIDChanging(long value);
//        partial void OnDoormanIDChanged();

//        private long _doormanID;
//        public long DoormanID
//        {
//            get
//            {
//                return _doormanID;
//            }
//            set
//            {
//                this.OnDoormanIDChanging(value);
//                this.SendPropertyChanging();
//                this._doormanID = value;
//                this.SendPropertyChanged("DoormanID");
//                this.OnDoormanIDChanged();
//            }
//        }

//        partial void OnNameChanging(string value);
//        partial void OnNameChanged();

//        private string _Name;
//        public string Name
//        {
//            get
//            {
//                return _Name;
//            }
//            set
//            {
//                this.OnNameChanging(value);
//                this.SendPropertyChanging();
//                this._Name = value;
//                this.SendPropertyChanged("Name");
//                this.OnNameChanged();
//            }
//        }

//        partial void OnDescriptionChanging(string value);
//        partial void OnDescriptionChanged();

//        private string _Description;
//        public string Description
//        {
//            get
//            {
//                return _Description;
//            }
//            set
//            {
//                this.OnDescriptionChanging(value);
//                this.SendPropertyChanging();
//                this._Description = value;
//                this.SendPropertyChanged("Description");
//                this.OnDescriptionChanged();
//            }
//        }

//        partial void OnOffPeakPriceChanging(decimal value);
//        partial void OnOffPeakPriceChanged();

//        private decimal _OffPeakPrice;
//        public decimal OffPeakPrice
//        {
//            get
//            {
//                return _OffPeakPrice;
//            }
//            set
//            {
//                this.OnOffPeakPriceChanging(value);
//                this.SendPropertyChanging();
//                this._OffPeakPrice = value;
//                this.SendPropertyChanged("OffPeakPrice");
//                this.OnOffPeakPriceChanged();
//            }
//        }

//        partial void OnPeakPriceChanging(decimal value);
//        partial void OnPeakPriceChanged();

//        private decimal _PeakPrice;
//        public decimal PeakPrice
//        {
//            get
//            {
//                return _PeakPrice;
//            }
//            set
//            {
//                this.OnPeakPriceChanging(value);
//                this.SendPropertyChanging();
//                this._PeakPrice = value;
//                this.SendPropertyChanged("PeakPrice");
//                this.OnPeakPriceChanged();
//            }
//        }

//        partial void OnMondayChanging(bool value);
//        partial void OnMondayChanged();

//        private bool _Monday;
//        public bool Monday
//        {
//            get
//            {
//                return _Monday;
//            }
//            set
//            {
//                this.OnMondayChanging(value);
//                this.SendPropertyChanging();
//                this._Monday = value;
//                this.SendPropertyChanged("Monday");
//                this.OnMondayChanged();
//            }
//        }

//        partial void OnTuesdayChanging(bool value);
//        partial void OnTuesdayChanged();

//        private bool _Tuesday;
//        public bool Tuesday
//        {
//            get
//            {
//                return _Tuesday;
//            }
//            set
//            {
//                this.OnTuesdayChanging(value);
//                this.SendPropertyChanging();
//                this._Tuesday = value;
//                this.SendPropertyChanged("Tuesday");
//                this.OnTuesdayChanged();
//            }
//        }

//        partial void OnWednesdayChanging(bool value);
//        partial void OnWednesdayChanged();

//        private bool _Wednesday;
//        public bool Wednesday
//        {
//            get
//            {
//                return _Wednesday;
//            }
//            set
//            {
//                this.OnWednesdayChanging(value);
//                this.SendPropertyChanging();
//                this._Wednesday = value;
//                this.SendPropertyChanged("Wednesday");
//                this.OnWednesdayChanged();
//            }
//        }

//        partial void OnThursdayChanging(bool value);
//        partial void OnThursdayChanged();

//        private bool _Thursday;
//        public bool Thursday
//        {
//            get
//            {
//                return _Thursday;
//            }
//            set
//            {
//                this.OnThursdayChanging(value);
//                this.SendPropertyChanging();
//                this._Thursday = value;
//                this.SendPropertyChanged("Thursday");
//                this.OnThursdayChanged();
//            }
//        }

//        partial void OnFridayChanging(bool value);
//        partial void OnFridayChanged();

//        private bool _Friday;
//        public bool Friday
//        {
//            get
//            {
//                return _Friday;
//            }
//            set
//            {
//                this.OnFridayChanging(value);
//                this.SendPropertyChanging();
//                this._Friday = value;
//                this.SendPropertyChanged("Friday");
//                this.OnFridayChanged();
//            }
//        }

//        partial void OnSaturdayChanging(bool value);
//        partial void OnSaturdayChanged();

//        private bool _Saturday;
//        public bool Saturday
//        {
//            get
//            {
//                return _Saturday;
//            }
//            set
//            {
//                this.OnSaturdayChanging(value);
//                this.SendPropertyChanging();
//                this._Saturday = value;
//                this.SendPropertyChanged("Saturday");
//                this.OnSaturdayChanged();
//            }
//        }

//        partial void OnSundayChanging(bool value);
//        partial void OnSundayChanged();

//        private bool _Sunday;
//        public bool Sunday
//        {
//            get
//            {
//                return _Sunday;
//            }
//            set
//            {
//                this.OnSundayChanging(value);
//                this.SendPropertyChanging();
//                this._Sunday = value;
//                this.SendPropertyChanged("Sunday");
//                this.OnSundayChanged();
//            }
//        }

//        partial void OnActiveChanging(bool value);
//        partial void OnActiveChanged();

//        private bool _Active;
//        public bool Active
//        {
//            get
//            {
//                return _Active;
//            }
//            set
//            {
//                this.OnActiveChanging(value);
//                this.SendPropertyChanging();
//                this._Active = value;
//                this.SendPropertyChanged("Active");
//                this.OnActiveChanged();
//            }
//        }

//        partial void OnCreatedByChanging(string value);
//        partial void OnCreatedByChanged();

//        private string _CreatedBy;
//        public string CreatedBy
//        {
//            get
//            {
//                return _CreatedBy;
//            }
//            set
//            {
//                this.OnCreatedByChanging(value);
//                this.SendPropertyChanging();
//                this._CreatedBy = value;
//                this.SendPropertyChanged("CreatedBy");
//                this.OnCreatedByChanged();
//            }
//        }

//        partial void OnCreatedDateChanging(DateTime? value);
//        partial void OnCreatedDateChanged();

//        private DateTime? _CreatedDate;
//        public DateTime? CreatedDate
//        {
//            get
//            {
//                return _CreatedDate;
//            }
//            set
//            {
//                this.OnCreatedDateChanging(value);
//                this.SendPropertyChanging();
//                this._CreatedDate = value;
//                this.SendPropertyChanged("CreatedDate");
//                this.OnCreatedDateChanged();
//            }
//        }

//        partial void OnUpdatedByChanging(string value);
//        partial void OnUpdatedByChanged();

//        private string _UpdatedBy;
//        public string UpdatedBy
//        {
//            get
//            {
//                return _UpdatedBy;
//            }
//            set
//            {
//                this.OnUpdatedByChanging(value);
//                this.SendPropertyChanging();
//                this._UpdatedBy = value;
//                this.SendPropertyChanged("UpdatedBy");
//                this.OnUpdatedByChanged();
//            }
//        }

//        partial void OnUpdatedDateChanging(DateTime? value);
//        partial void OnUpdatedDateChanged();

//        private DateTime? _UpdatedDate;
//        public DateTime? UpdatedDate
//        {
//            get
//            {
//                return _UpdatedDate;
//            }
//            set
//            {
//                this.OnUpdatedDateChanging(value);
//                this.SendPropertyChanging();
//                this._UpdatedDate = value;
//                this.SendPropertyChanged("UpdatedDate");
//                this.OnUpdatedDateChanged();
//            }
//        }


//        #endregion

//        private static PropertyChangingEventArgs emptyChangingEventArgs = new PropertyChangingEventArgs(String.Empty);
//        public event PropertyChangingEventHandler PropertyChanging;
//        public event PropertyChangedEventHandler PropertyChanged;
//        protected virtual void SendPropertyChanging()
//        {
//            var handler = PropertyChanging;
//            if (handler != null)
//                handler(this, emptyChangingEventArgs);
//        }

//        protected virtual void SendPropertyChanged(String propertyName)
//        {
//            var handler = PropertyChanged;
//            if (handler != null)
//                handler(this, new PropertyChangedEventArgs(propertyName));
//        }

//    }



//    /// <summary>
//    /// A class which represents the UC_X_DoormanOverrideSchedule table in the TestDoorman Database.
//    /// This class is queryable through TestDoormanDB.UC_X_DoormanOverrideSchedule 
//    /// </summary>

//    public partial class UC_X_DoormanOverrideSchedule : INotifyPropertyChanging, INotifyPropertyChanged
//    {
//        partial void OnLoaded();
        
//        partial void OnCreated();

//        public UC_X_DoormanOverrideSchedule()
//        {
//            OnCreated();
//        }

//        #region Properties

//        partial void OnIDChanging(long value);
//        partial void OnIDChanged();

//        private long _ID;
//        public long ID
//        {
//            get
//            {
//                return _ID;
//            }
//            set
//            {
//                this.OnIDChanging(value);
//                this.SendPropertyChanging();
//                this._ID = value;
//                this.SendPropertyChanged("ID");
//                this.OnIDChanged();
//            }
//        }

//        partial void OnNameChanging(string value);
//        partial void OnNameChanged();

//        private string _Name;
//        public string Name
//        {
//            get
//            {
//                return _Name;
//            }
//            set
//            {
//                this.OnNameChanging(value);
//                this.SendPropertyChanging();
//                this._Name = value;
//                this.SendPropertyChanged("Name");
//                this.OnNameChanged();
//            }
//        }

//        partial void OnDescriptionChanging(string value);
//        partial void OnDescriptionChanged();

//        private string _Description;
//        public string Description
//        {
//            get
//            {
//                return _Description;
//            }
//            set
//            {
//                this.OnDescriptionChanging(value);
//                this.SendPropertyChanging();
//                this._Description = value;
//                this.SendPropertyChanged("Description");
//                this.OnDescriptionChanged();
//            }
//        }

//        partial void OnDoormanIDChanging(long value);
//        partial void OnDoormanIDChanged();

//        private long _doormanID;
//        public long DoormanID
//        {
//            get
//            {
//                return _doormanID;
//            }
//            set
//            {
//                this.OnDoormanIDChanging(value);
//                this.SendPropertyChanging();
//                this._doormanID = value;
//                this.SendPropertyChanged("DoormanID");
//                this.OnDoormanIDChanged();
//            }
//        }

//        partial void OnPriceChanging(decimal value);
//        partial void OnPriceChanged();

//        private decimal _Price;
//        public decimal Price
//        {
//            get
//            {
//                return _Price;
//            }
//            set
//            {
//                this.OnPriceChanging(value);
//                this.SendPropertyChanging();
//                this._Price = value;
//                this.SendPropertyChanged("Price");
//                this.OnPriceChanged();
//            }
//        }

//        partial void OnStartTimeChanging(DateTime value);
//        partial void OnStartTimeChanged();

//        private DateTime _StartTime;
//        public DateTime StartTime
//        {
//            get
//            {
//                return _StartTime;
//            }
//            set
//            {
//                this.OnStartTimeChanging(value);
//                this.SendPropertyChanging();
//                this._StartTime = value;
//                this.SendPropertyChanged("StartTime");
//                this.OnStartTimeChanged();
//            }
//        }

//        partial void OnEndTimeChanging(DateTime value);
//        partial void OnEndTimeChanged();

//        private DateTime _EndTime;
//        public DateTime EndTime
//        {
//            get
//            {
//                return _EndTime;
//            }
//            set
//            {
//                this.OnEndTimeChanging(value);
//                this.SendPropertyChanging();
//                this._EndTime = value;
//                this.SendPropertyChanged("EndTime");
//                this.OnEndTimeChanged();
//            }
//        }

//        partial void OnActiveChanging(bool value);
//        partial void OnActiveChanged();

//        private bool _Active;
//        public bool Active
//        {
//            get
//            {
//                return _Active;
//            }
//            set
//            {
//                this.OnActiveChanging(value);
//                this.SendPropertyChanging();
//                this._Active = value;
//                this.SendPropertyChanged("Active");
//                this.OnActiveChanged();
//            }
//        }

//        partial void OnCreatedByChanging(string value);
//        partial void OnCreatedByChanged();

//        private string _CreatedBy;
//        public string CreatedBy
//        {
//            get
//            {
//                return _CreatedBy;
//            }
//            set
//            {
//                this.OnCreatedByChanging(value);
//                this.SendPropertyChanging();
//                this._CreatedBy = value;
//                this.SendPropertyChanged("CreatedBy");
//                this.OnCreatedByChanged();
//            }
//        }

//        partial void OnCreatedDateChanging(DateTime? value);
//        partial void OnCreatedDateChanged();

//        private DateTime? _CreatedDate;
//        public DateTime? CreatedDate
//        {
//            get
//            {
//                return _CreatedDate;
//            }
//            set
//            {
//                this.OnCreatedDateChanging(value);
//                this.SendPropertyChanging();
//                this._CreatedDate = value;
//                this.SendPropertyChanged("CreatedDate");
//                this.OnCreatedDateChanged();
//            }
//        }

//        partial void OnUpdatedByChanging(string value);
//        partial void OnUpdatedByChanged();

//        private string _UpdatedBy;
//        public string UpdatedBy
//        {
//            get
//            {
//                return _UpdatedBy;
//            }
//            set
//            {
//                this.OnUpdatedByChanging(value);
//                this.SendPropertyChanging();
//                this._UpdatedBy = value;
//                this.SendPropertyChanged("UpdatedBy");
//                this.OnUpdatedByChanged();
//            }
//        }

//        partial void OnUpdatedDateChanging(DateTime? value);
//        partial void OnUpdatedDateChanged();

//        private DateTime? _UpdatedDate;
//        public DateTime? UpdatedDate
//        {
//            get
//            {
//                return _UpdatedDate;
//            }
//            set
//            {
//                this.OnUpdatedDateChanging(value);
//                this.SendPropertyChanging();
//                this._UpdatedDate = value;
//                this.SendPropertyChanged("UpdatedDate");
//                this.OnUpdatedDateChanged();
//            }
//        }


//        #endregion

//        private static PropertyChangingEventArgs emptyChangingEventArgs = new PropertyChangingEventArgs(String.Empty);
//        public event PropertyChangingEventHandler PropertyChanging;
//        public event PropertyChangedEventHandler PropertyChanged;
//        protected virtual void SendPropertyChanging()
//        {
//            var handler = PropertyChanging;
//            if (handler != null)
//                handler(this, emptyChangingEventArgs);
//        }

//        protected virtual void SendPropertyChanged(String propertyName)
//        {
//            var handler = PropertyChanged;
//            if (handler != null)
//                handler(this, new PropertyChangedEventArgs(propertyName));
//        }

//    }



//    /// <summary>
//    /// A class which represents the UC_PL_DoormanRedemption table in the TestDoorman Database.
//    /// This class is queryable through TestDoormanDB.UC_PL_DoormanRedemption 
//    /// </summary>

//    public partial class UC_PL_DoormanRedemption : INotifyPropertyChanging, INotifyPropertyChanged
//    {
//        partial void OnLoaded();
        
//        partial void OnCreated();

//        public UC_PL_DoormanRedemption()
//        {
//            OnCreated();
//        }

//        #region Properties

//        partial void OnIDChanging(long value);
//        partial void OnIDChanged();

//        private long _ID;
//        public long ID
//        {
//            get
//            {
//                return _ID;
//            }
//            set
//            {
//                this.OnIDChanging(value);
//                this.SendPropertyChanging();
//                this._ID = value;
//                this.SendPropertyChanged("ID");
//                this.OnIDChanged();
//            }
//        }

//        partial void OnPlayerIDChanging(long? value);
//        partial void OnPlayerIDChanged();

//        private long? _PlayerID;
//        public long? PlayerID
//        {
//            get
//            {
//                return _PlayerID;
//            }
//            set
//            {
//                this.OnPlayerIDChanging(value);
//                this.SendPropertyChanging();
//                this._PlayerID = value;
//                this.SendPropertyChanged("PlayerID");
//                this.OnPlayerIDChanged();
//            }
//        }

//        partial void OnUserIDChanging(string value);
//        partial void OnUserIDChanged();

//        private string _UserID;
//        public string UserID
//        {
//            get
//            {
//                return _UserID;
//            }
//            set
//            {
//                this.OnUserIDChanging(value);
//                this.SendPropertyChanging();
//                this._UserID = value;
//                this.SendPropertyChanged("UserID");
//                this.OnUserIDChanged();
//            }
//        }

//        partial void OnDoormanIDChanging(long value);
//        partial void OnDoormanIDChanged();

//        private long _doormanID;
//        public long DoormanID
//        {
//            get
//            {
//                return _doormanID;
//            }
//            set
//            {
//                this.OnDoormanIDChanging(value);
//                this.SendPropertyChanging();
//                this._doormanID = value;
//                this.SendPropertyChanged("DoormanID");
//                this.OnDoormanIDChanged();
//            }
//        }

//        partial void OnRedemptionTypeChanging(int? value);
//        partial void OnRedemptionTypeChanged();

//        private int? _RedemptionType;
//        public int? RedemptionType
//        {
//            get
//            {
//                return _RedemptionType;
//            }
//            set
//            {
//                this.OnRedemptionTypeChanging(value);
//                this.SendPropertyChanging();
//                this._RedemptionType = value;
//                this.SendPropertyChanged("RedemptionType");
//                this.OnRedemptionTypeChanged();
//            }
//        }

//        partial void OnEntryAmountChanging(decimal value);
//        partial void OnEntryAmountChanged();

//        private decimal _EntryAmount;
//        public decimal EntryAmount
//        {
//            get
//            {
//                return _EntryAmount;
//            }
//            set
//            {
//                this.OnEntryAmountChanging(value);
//                this.SendPropertyChanging();
//                this._EntryAmount = value;
//                this.SendPropertyChanged("EntryAmount");
//                this.OnEntryAmountChanged();
//            }
//        }

//        partial void OnEntryCountChanging(int value);
//        partial void OnEntryCountChanged();

//        private int _EntryCount;
//        public int EntryCount
//        {
//            get
//            {
//                return _EntryCount;
//            }
//            set
//            {
//                this.OnEntryCountChanging(value);
//                this.SendPropertyChanging();
//                this._EntryCount = value;
//                this.SendPropertyChanged("EntryCount");
//                this.OnEntryCountChanged();
//            }
//        }

//        partial void OnDateChanging(DateTime value);
//        partial void OnDateChanged();

//        private DateTime _Date;
//        public DateTime Date
//        {
//            get
//            {
//                return _Date;
//            }
//            set
//            {
//                this.OnDateChanging(value);
//                this.SendPropertyChanging();
//                this._Date = value;
//                this.SendPropertyChanged("Date");
//                this.OnDateChanged();
//            }
//        }

//        partial void OnReasonCodeIDChanging(long? value);
//        partial void OnReasonCodeIDChanged();

//        private long? _ReasonCodeID;
//        public long? ReasonCodeID
//        {
//            get
//            {
//                return _ReasonCodeID;
//            }
//            set
//            {
//                this.OnReasonCodeIDChanging(value);
//                this.SendPropertyChanging();
//                this._ReasonCodeID = value;
//                this.SendPropertyChanged("ReasonCodeID");
//                this.OnReasonCodeIDChanged();
//            }
//        }

//        partial void OnComporIDChanging(string value);
//        partial void OnComporIDChanged();

//        private string _ComporID;
//        public string ComporID
//        {
//            get
//            {
//                return _ComporID;
//            }
//            set
//            {
//                this.OnComporIDChanging(value);
//                this.SendPropertyChanging();
//                this._ComporID = value;
//                this.SendPropertyChanged("ComporID");
//                this.OnComporIDChanged();
//            }
//        }

//        partial void OnRefIDChanging(long? value);
//        partial void OnRefIDChanged();

//        private long? _RefID;
//        public long? RefID
//        {
//            get
//            {
//                return _RefID;
//            }
//            set
//            {
//                this.OnRefIDChanging(value);
//                this.SendPropertyChanging();
//                this._RefID = value;
//                this.SendPropertyChanged("RefID");
//                this.OnRefIDChanged();
//            }
//        }


//        #endregion

//        private static PropertyChangingEventArgs emptyChangingEventArgs = new PropertyChangingEventArgs(String.Empty);
//        public event PropertyChangingEventHandler PropertyChanging;
//        public event PropertyChangedEventHandler PropertyChanged;
//        protected virtual void SendPropertyChanging()
//        {
//            var handler = PropertyChanging;
//            if (handler != null)
//                handler(this, emptyChangingEventArgs);
//        }

//        protected virtual void SendPropertyChanged(String propertyName)
//        {
//            var handler = PropertyChanged;
//            if (handler != null)
//                handler(this, new PropertyChangedEventArgs(propertyName));
//        }

//    }



//    /// <summary>
//    /// A class which represents the UC_PL_DoormanRedemptionOverride table in the TestDoorman Database.
//    /// This class is queryable through TestDoormanDB.UC_PL_DoormanRedemptionOverride 
//    /// </summary>

//    public partial class UC_PL_DoormanRedemptionOverride : INotifyPropertyChanging, INotifyPropertyChanged
//    {
//        partial void OnLoaded();
        
//        partial void OnCreated();

//        public UC_PL_DoormanRedemptionOverride()
//        {
//            OnCreated();
//        }

//        #region Properties

//        partial void OnIDChanging(long value);
//        partial void OnIDChanged();

//        private long _ID;
//        public long ID
//        {
//            get
//            {
//                return _ID;
//            }
//            set
//            {
//                this.OnIDChanging(value);
//                this.SendPropertyChanging();
//                this._ID = value;
//                this.SendPropertyChanged("ID");
//                this.OnIDChanged();
//            }
//        }

//        partial void OnRedemptionIDChanging(long value);
//        partial void OnRedemptionIDChanged();

//        private long _RedemptionID;
//        public long RedemptionID
//        {
//            get
//            {
//                return _RedemptionID;
//            }
//            set
//            {
//                this.OnRedemptionIDChanging(value);
//                this.SendPropertyChanging();
//                this._RedemptionID = value;
//                this.SendPropertyChanged("RedemptionID");
//                this.OnRedemptionIDChanged();
//            }
//        }

//        partial void OnOverrideUserIDChanging(string value);
//        partial void OnOverrideUserIDChanged();

//        private string _OverrideUserID;
//        public string OverrideUserID
//        {
//            get
//            {
//                return _OverrideUserID;
//            }
//            set
//            {
//                this.OnOverrideUserIDChanging(value);
//                this.SendPropertyChanging();
//                this._OverrideUserID = value;
//                this.SendPropertyChanged("OverrideUserID");
//                this.OnOverrideUserIDChanged();
//            }
//        }

//        partial void OnOverrideAmountChanging(decimal? value);
//        partial void OnOverrideAmountChanged();

//        private decimal? _OverrideAmount;
//        public decimal? OverrideAmount
//        {
//            get
//            {
//                return _OverrideAmount;
//            }
//            set
//            {
//                this.OnOverrideAmountChanging(value);
//                this.SendPropertyChanging();
//                this._OverrideAmount = value;
//                this.SendPropertyChanged("OverrideAmount");
//                this.OnOverrideAmountChanged();
//            }
//        }

//        partial void OnReasonCodeIDChanging(long value);
//        partial void OnReasonCodeIDChanged();

//        private long _ReasonCodeID;
//        public long ReasonCodeID
//        {
//            get
//            {
//                return _ReasonCodeID;
//            }
//            set
//            {
//                this.OnReasonCodeIDChanging(value);
//                this.SendPropertyChanging();
//                this._ReasonCodeID = value;
//                this.SendPropertyChanged("ReasonCodeID");
//                this.OnReasonCodeIDChanged();
//            }
//        }


//        #endregion

//        private static PropertyChangingEventArgs emptyChangingEventArgs = new PropertyChangingEventArgs(String.Empty);
//        public event PropertyChangingEventHandler PropertyChanging;
//        public event PropertyChangedEventHandler PropertyChanged;
//        protected virtual void SendPropertyChanging()
//        {
//            var handler = PropertyChanging;
//            if (handler != null)
//                handler(this, emptyChangingEventArgs);
//        }

//        protected virtual void SendPropertyChanged(String propertyName)
//        {
//            var handler = PropertyChanged;
//            if (handler != null)
//                handler(this, new PropertyChangedEventArgs(propertyName));
//        }

//    }



//    /// <summary>
//    /// A class which represents the UC_X_StoredProcReturnType table in the TestDoorman Database.
//    /// This class is queryable through TestDoormanDB.UC_X_StoredProcReturnType 
//    /// </summary>

//    public partial class UC_X_StoredProcReturnType : INotifyPropertyChanging, INotifyPropertyChanged
//    {
//        partial void OnLoaded();
        
//        partial void OnCreated();

//        public UC_X_StoredProcReturnType()
//        {
//            OnCreated();
//        }

//        #region Properties

//        partial void OnSTOREDPROCEDURENAMEChanging(string value);
//        partial void OnSTOREDPROCEDURENAMEChanged();

//        private string _STOREDPROCEDURENAME;
//        public string STOREDPROCEDURENAME
//        {
//            get
//            {
//                return _STOREDPROCEDURENAME;
//            }
//            set
//            {
//                this.OnSTOREDPROCEDURENAMEChanging(value);
//                this.SendPropertyChanging();
//                this._STOREDPROCEDURENAME = value;
//                this.SendPropertyChanged("STOREDPROCEDURENAME");
//                this.OnSTOREDPROCEDURENAMEChanged();
//            }
//        }

//        partial void OnRETURNTYPENAMEChanging(string value);
//        partial void OnRETURNTYPENAMEChanged();

//        private string _RETURNTYPENAME;
//        public string RETURNTYPENAME
//        {
//            get
//            {
//                return _RETURNTYPENAME;
//            }
//            set
//            {
//                this.OnRETURNTYPENAMEChanging(value);
//                this.SendPropertyChanging();
//                this._RETURNTYPENAME = value;
//                this.SendPropertyChanged("RETURNTYPENAME");
//                this.OnRETURNTYPENAMEChanged();
//            }
//        }


//        #endregion

//        private static PropertyChangingEventArgs emptyChangingEventArgs = new PropertyChangingEventArgs(String.Empty);
//        public event PropertyChangingEventHandler PropertyChanging;
//        public event PropertyChangedEventHandler PropertyChanged;
//        protected virtual void SendPropertyChanging()
//        {
//            var handler = PropertyChanging;
//            if (handler != null)
//                handler(this, emptyChangingEventArgs);
//        }

//        protected virtual void SendPropertyChanged(String propertyName)
//        {
//            var handler = PropertyChanged;
//            if (handler != null)
//                handler(this, new PropertyChangedEventArgs(propertyName));
//        }

//    }



//    /// <summary>
//    /// A class which represents the UC_X_DoormanHist table in the TestDoorman Database.
//    /// This class is queryable through TestDoormanDB.UC_X_DoormanHist 
//    /// </summary>

//    public partial class UC_X_DoormanHist : INotifyPropertyChanging, INotifyPropertyChanged
//    {
//        partial void OnLoaded();
        
//        partial void OnCreated();

//        public UC_X_DoormanHist()
//        {
//            OnCreated();
//        }

//        #region Properties

//        partial void OnIDChanging(long value);
//        partial void OnIDChanged();

//        private long _ID;
//        public long ID
//        {
//            get
//            {
//                return _ID;
//            }
//            set
//            {
//                this.OnIDChanging(value);
//                this.SendPropertyChanging();
//                this._ID = value;
//                this.SendPropertyChanged("ID");
//                this.OnIDChanged();
//            }
//        }

//        partial void OnNameChanging(string value);
//        partial void OnNameChanged();

//        private string _Name;
//        public string Name
//        {
//            get
//            {
//                return _Name;
//            }
//            set
//            {
//                this.OnNameChanging(value);
//                this.SendPropertyChanging();
//                this._Name = value;
//                this.SendPropertyChanged("Name");
//                this.OnNameChanged();
//            }
//        }

//        partial void OnDescriptionChanging(string value);
//        partial void OnDescriptionChanged();

//        private string _Description;
//        public string Description
//        {
//            get
//            {
//                return _Description;
//            }
//            set
//            {
//                this.OnDescriptionChanging(value);
//                this.SendPropertyChanging();
//                this._Description = value;
//                this.SendPropertyChanged("Description");
//                this.OnDescriptionChanged();
//            }
//        }

//        partial void OnActiveChanging(bool value);
//        partial void OnActiveChanged();

//        private bool _Active;
//        public bool Active
//        {
//            get
//            {
//                return _Active;
//            }
//            set
//            {
//                this.OnActiveChanging(value);
//                this.SendPropertyChanging();
//                this._Active = value;
//                this.SendPropertyChanged("Active");
//                this.OnActiveChanged();
//            }
//        }

//        partial void OnCreatedByChanging(string value);
//        partial void OnCreatedByChanged();

//        private string _CreatedBy;
//        public string CreatedBy
//        {
//            get
//            {
//                return _CreatedBy;
//            }
//            set
//            {
//                this.OnCreatedByChanging(value);
//                this.SendPropertyChanging();
//                this._CreatedBy = value;
//                this.SendPropertyChanged("CreatedBy");
//                this.OnCreatedByChanged();
//            }
//        }

//        partial void OnCreatedDateChanging(DateTime? value);
//        partial void OnCreatedDateChanged();

//        private DateTime? _CreatedDate;
//        public DateTime? CreatedDate
//        {
//            get
//            {
//                return _CreatedDate;
//            }
//            set
//            {
//                this.OnCreatedDateChanging(value);
//                this.SendPropertyChanging();
//                this._CreatedDate = value;
//                this.SendPropertyChanged("CreatedDate");
//                this.OnCreatedDateChanged();
//            }
//        }

//        partial void OnUpdatedByChanging(string value);
//        partial void OnUpdatedByChanged();

//        private string _UpdatedBy;
//        public string UpdatedBy
//        {
//            get
//            {
//                return _UpdatedBy;
//            }
//            set
//            {
//                this.OnUpdatedByChanging(value);
//                this.SendPropertyChanging();
//                this._UpdatedBy = value;
//                this.SendPropertyChanged("UpdatedBy");
//                this.OnUpdatedByChanged();
//            }
//        }

//        partial void OnUpdatedDateChanging(DateTime? value);
//        partial void OnUpdatedDateChanged();

//        private DateTime? _UpdatedDate;
//        public DateTime? UpdatedDate
//        {
//            get
//            {
//                return _UpdatedDate;
//            }
//            set
//            {
//                this.OnUpdatedDateChanging(value);
//                this.SendPropertyChanging();
//                this._UpdatedDate = value;
//                this.SendPropertyChanged("UpdatedDate");
//                this.OnUpdatedDateChanged();
//            }
//        }


//        #endregion

//        private static PropertyChangingEventArgs emptyChangingEventArgs = new PropertyChangingEventArgs(String.Empty);
//        public event PropertyChangingEventHandler PropertyChanging;
//        public event PropertyChangedEventHandler PropertyChanged;
//        protected virtual void SendPropertyChanging()
//        {
//            var handler = PropertyChanging;
//            if (handler != null)
//                handler(this, emptyChangingEventArgs);
//        }

//        protected virtual void SendPropertyChanged(String propertyName)
//        {
//            var handler = PropertyChanged;
//            if (handler != null)
//                handler(this, new PropertyChangedEventArgs(propertyName));
//        }

//    }



//    /// <summary>
//    /// A class which represents the UC_X_Doorman table in the TestDoorman Database.
//    /// This class is queryable through TestDoormanDB.UC_X_Doorman 
//    /// </summary>

//    public partial class UC_X_Doorman : INotifyPropertyChanging, INotifyPropertyChanged
//    {
//        partial void OnLoaded();
        
//        partial void OnCreated();

//        public UC_X_Doorman()
//        {
//            OnCreated();
//        }

//        #region Properties

//        partial void OnIDChanging(long value);
//        partial void OnIDChanged();

//        private long _ID;
//        public long ID
//        {
//            get
//            {
//                return _ID;
//            }
//            set
//            {
//                this.OnIDChanging(value);
//                this.SendPropertyChanging();
//                this._ID = value;
//                this.SendPropertyChanged("ID");
//                this.OnIDChanged();
//            }
//        }

//        partial void OnNameChanging(string value);
//        partial void OnNameChanged();

//        private string _Name;
//        public string Name
//        {
//            get
//            {
//                return _Name;
//            }
//            set
//            {
//                this.OnNameChanging(value);
//                this.SendPropertyChanging();
//                this._Name = value;
//                this.SendPropertyChanged("Name");
//                this.OnNameChanged();
//            }
//        }

//        partial void OnDescriptionChanging(string value);
//        partial void OnDescriptionChanged();

//        private string _Description;
//        public string Description
//        {
//            get
//            {
//                return _Description;
//            }
//            set
//            {
//                this.OnDescriptionChanging(value);
//                this.SendPropertyChanging();
//                this._Description = value;
//                this.SendPropertyChanged("Description");
//                this.OnDescriptionChanged();
//            }
//        }

//        partial void OnActiveChanging(bool value);
//        partial void OnActiveChanged();

//        private bool _Active;
//        public bool Active
//        {
//            get
//            {
//                return _Active;
//            }
//            set
//            {
//                this.OnActiveChanging(value);
//                this.SendPropertyChanging();
//                this._Active = value;
//                this.SendPropertyChanged("Active");
//                this.OnActiveChanged();
//            }
//        }

//        partial void OnNonGamingCompPriceChanging(decimal? value);
//        partial void OnNonGamingCompPriceChanged();

//        private decimal? _NonGamingCompPrice;
//        public decimal? NonGamingCompPrice
//        {
//            get
//            {
//                return _NonGamingCompPrice;
//            }
//            set
//            {
//                this.OnNonGamingCompPriceChanging(value);
//                this.SendPropertyChanging();
//                this._NonGamingCompPrice = value;
//                this.SendPropertyChanged("NonGamingCompPrice");
//                this.OnNonGamingCompPriceChanged();
//            }
//        }

//        partial void OnRevenueCenterChanging(string value);
//        partial void OnRevenueCenterChanged();

//        private string _RevenueCenter;
//        public string RevenueCenter
//        {
//            get
//            {
//                return _RevenueCenter;
//            }
//            set
//            {
//                this.OnRevenueCenterChanging(value);
//                this.SendPropertyChanging();
//                this._RevenueCenter = value;
//                this.SendPropertyChanged("RevenueCenter");
//                this.OnRevenueCenterChanged();
//            }
//        }

//        partial void OnCreatedByChanging(string value);
//        partial void OnCreatedByChanged();

//        private string _CreatedBy;
//        public string CreatedBy
//        {
//            get
//            {
//                return _CreatedBy;
//            }
//            set
//            {
//                this.OnCreatedByChanging(value);
//                this.SendPropertyChanging();
//                this._CreatedBy = value;
//                this.SendPropertyChanged("CreatedBy");
//                this.OnCreatedByChanged();
//            }
//        }

//        partial void OnCreatedDateChanging(DateTime? value);
//        partial void OnCreatedDateChanged();

//        private DateTime? _CreatedDate;
//        public DateTime? CreatedDate
//        {
//            get
//            {
//                return _CreatedDate;
//            }
//            set
//            {
//                this.OnCreatedDateChanging(value);
//                this.SendPropertyChanging();
//                this._CreatedDate = value;
//                this.SendPropertyChanged("CreatedDate");
//                this.OnCreatedDateChanged();
//            }
//        }

//        partial void OnUpdatedByChanging(string value);
//        partial void OnUpdatedByChanged();

//        private string _UpdatedBy;
//        public string UpdatedBy
//        {
//            get
//            {
//                return _UpdatedBy;
//            }
//            set
//            {
//                this.OnUpdatedByChanging(value);
//                this.SendPropertyChanging();
//                this._UpdatedBy = value;
//                this.SendPropertyChanged("UpdatedBy");
//                this.OnUpdatedByChanged();
//            }
//        }

//        partial void OnUpdatedDateChanging(DateTime? value);
//        partial void OnUpdatedDateChanged();

//        private DateTime? _UpdatedDate;
//        public DateTime? UpdatedDate
//        {
//            get
//            {
//                return _UpdatedDate;
//            }
//            set
//            {
//                this.OnUpdatedDateChanging(value);
//                this.SendPropertyChanging();
//                this._UpdatedDate = value;
//                this.SendPropertyChanged("UpdatedDate");
//                this.OnUpdatedDateChanged();
//            }
//        }


//        #endregion

//        private static PropertyChangingEventArgs emptyChangingEventArgs = new PropertyChangingEventArgs(String.Empty);
//        public event PropertyChangingEventHandler PropertyChanging;
//        public event PropertyChangedEventHandler PropertyChanged;
//        protected virtual void SendPropertyChanging()
//        {
//            var handler = PropertyChanging;
//            if (handler != null)
//                handler(this, emptyChangingEventArgs);
//        }

//        protected virtual void SendPropertyChanged(String propertyName)
//        {
//            var handler = PropertyChanged;
//            if (handler != null)
//                handler(this, new PropertyChangedEventArgs(propertyName));
//        }

//    }

//}