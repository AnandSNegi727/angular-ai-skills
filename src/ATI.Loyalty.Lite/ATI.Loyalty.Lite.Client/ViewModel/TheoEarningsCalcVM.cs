using System;
using System.Collections.Generic;
using System.Linq;
using ATI.Loyalty.Lite.Entity;
using System.ComponentModel;
using ATI.Loyalty.Lite.Client.Manager;
using System.Windows;

namespace ATI.Loyalty.Lite.Client.ViewModel
{
    public class TheoEarningsCalcVM : INotifyPropertyChanged
    {
        ClientManager clientManager = new ClientManager();
        /// <summary>
        /// Initializes a new instance of the <see cref="TheoEarningsCalcVM"/> class.
        /// </summary>
        /// <param name="theoreticalEarnings">The theoretical earnings.</param>
        public TheoEarningsCalcVM(List<TheoreticalEarnings> theoreticalEarnings)
        {
            SpendCategories = new List<SpendCategory>();

            foreach (TheoreticalEarnings theoEarningItem in theoreticalEarnings)
            {
                if (!SpendCategories.Any(x => x.SpendCategoryID == theoEarningItem.SpendCategoryID))
                {
                    SpendCategory category = new SpendCategory();
                    category.SpendCategoryID = theoEarningItem.SpendCategoryID;
                    category.SpendCategoryName = theoEarningItem.SpendCategoryName;
                    SpendCategories.Add(category);
                }

                SpendCategory spendCategory = SpendCategories.Where(x => x.SpendCategoryID == theoEarningItem.SpendCategoryID).FirstOrDefault();

                if (spendCategory != null) // This should always be not null
                {
                    EarningCategory earningOnSpending = new EarningCategory();

                    earningOnSpending.SpendCategoryRatioID = theoEarningItem.SpendCategoryRatioID;
                    earningOnSpending.BucketTypeID = theoEarningItem.BucketTypeID;
                    earningOnSpending.Ratio = theoEarningItem.Ratio;
                    earningOnSpending.BucketTypeName = theoEarningItem.BucketTypeName;
                    earningOnSpending.BucketTypeDesc = theoEarningItem.BucketTypeDesc;
                    earningOnSpending.Presentation = theoEarningItem.Presentation;
                    earningOnSpending.Rounding = theoEarningItem.Rounding;
                    earningOnSpending.Precision = theoEarningItem.Precision;
                    earningOnSpending.AdjustmentLimit = theoEarningItem.AdjustmentLimit;
                    spendCategory.EarningCategory.Add(earningOnSpending);
                    spendCategory.PropertyChanged += new PropertyChangedEventHandler(spendCategory_PropertyChanged);
                }
            }

            BtnCreditEarningVisible = Visibility.Collapsed;
            LblExceedLimitVisible = Visibility.Collapsed;
        }

        void spendCategory_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            RaisePropertyChanged("SpendTotal");
            RaisePropertyChanged("EarningCategories");
        }

        List<SpendCategory> _SpendCategories;
        public List<SpendCategory> SpendCategories
        {
            get
            {
                return _SpendCategories;
            }
            set
            {
                _SpendCategories = value;
                RaisePropertyChanged("SpendCategories");
            }
        }
               
        public decimal SpendTotal
        {
            get
            {
                return SpendCategories.Sum(x => x.SpendValue);
            }
        }

        public List<EarningCategory> EarningCategories
        {
            get
            {
                List<EarningCategory> earningCat = new List<EarningCategory>();

                foreach (var s in SpendCategories)
                {
                    if (s.SpendValue > 0)
                    {
                        foreach (var e in s.EarningCategory)
                        {
                            if (!earningCat.Any(x => x.BucketTypeID == e.BucketTypeID))
                            {
                                EarningCategory cat = new EarningCategory();
                                cat.BucketTypeID = e.BucketTypeID;
                                cat.BucketTypeName = e.BucketTypeName;
                                cat.BucketTypeDesc = e.BucketTypeDesc;
                                cat.Presentation = e.Presentation;
                                cat.Rounding = e.Rounding;
                                cat.Precision = e.Precision;
                                cat.AdjustmentLimit = e.AdjustmentLimit;
                                earningCat.Add(cat);
                            }

                            EarningCategory earningCategory = earningCat.Where(x => x.BucketTypeID == e.BucketTypeID).FirstOrDefault();
                            earningCategory.CreditValue += s.SpendValue * e.Ratio;
                        }
                    }
                }

                BtnCreditEarningVisible = earningCat.Any(x => x.IsLimitExceed == true) ? Visibility.Collapsed : Visibility.Visible;
                LblExceedLimitVisible = earningCat.Any(x => x.IsLimitExceed == true) ? Visibility.Visible : Visibility.Collapsed;

                return earningCat;
            }

        }

        Visibility _BtnCreditEarningVisible;
        public Visibility BtnCreditEarningVisible
        {
            get
            {
                return _BtnCreditEarningVisible;
            }
            set
            {
                _BtnCreditEarningVisible = value;
                RaisePropertyChanged("BtnCreditEarningVisible");
            }
        }

        Visibility _LblExceedLimitVisible;
        public Visibility LblExceedLimitVisible
        {
            get
            {
                return _LblExceedLimitVisible;
            }
            set
            {
                _LblExceedLimitVisible = value;
                RaisePropertyChanged("LblExceedLimitVisible");
            }
        }


        public event PropertyChangedEventHandler PropertyChanged;

        private void RaisePropertyChanged(String propertyName)
        {
            if (PropertyChanged != null)
            {
                PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
            }
        }
    }


    public class SpendCategory : INotifyPropertyChanged
    {
        public SpendCategory()
        {
            EarningCategory = new List<EarningCategory>();
        }

        long _SpendCategoryID;
        public long SpendCategoryID
        {
            get
            {
                return _SpendCategoryID;
            }
            set
            {
                _SpendCategoryID = value;
                RaisePropertyChanged("SpendCategoryID");
            }
        }

        string _SpendCategoryName;
        public string SpendCategoryName
        {
            get
            {
                return _SpendCategoryName;
            }
            set
            {
                _SpendCategoryName = value;
                RaisePropertyChanged("SpendCategoryName");
            }
        }

        string _DisplayValue;
        public string DisplayValue
        {
            get
            {
                return _DisplayValue;
            }
            set
            {
                _DisplayValue = value;
                RaisePropertyChanged("DisplayValue");
            }
        }

        decimal _SpendValue;
        public decimal SpendValue
        {
            get
            {
                return _SpendValue;
            }
            set
            {
                _SpendValue = value;
                RaisePropertyChanged("SpendValue");
            }
        }

        List<EarningCategory> _EarningCategory;
        public List<EarningCategory> EarningCategory
        {
            get
            {
                return _EarningCategory;
            }
            set
            {
                _EarningCategory = value;
                RaisePropertyChanged("EarningCategory");
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        private void RaisePropertyChanged(String propertyName)
        {
            if (PropertyChanged != null)
            {
                PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
            }
        }
    }

    public class EarningCategory : INotifyPropertyChanged
    {
        long _SpendCategoryRatioID;
        public long SpendCategoryRatioID
        {
            get
            {
                return _SpendCategoryRatioID;
            }
            set
            {
                _SpendCategoryRatioID = value;
                RaisePropertyChanged("SpendCategoryRatioID");
            }
        }

        long _BucketTypeID;
        public long BucketTypeID
        {
            get
            {
                return _BucketTypeID;
            }
            set
            {
                _BucketTypeID = value;
                RaisePropertyChanged("BucketTypeID");
            }
        }
                
        public bool IsLimitExceed
        {
            get
            {
                return (CreditValue > AdjustmentLimit);
            }            
        }

        decimal _Ratio;
        public decimal Ratio
        {
            get
            {
                return _Ratio;
            }
            set
            {
                _Ratio = value;
                RaisePropertyChanged("Ratio");
            }
        }

        string _BucketTypeName;
        public string BucketTypeName
        {
            get
            {
                return _BucketTypeName;
            }
            set
            {
                _BucketTypeName = value;
                RaisePropertyChanged("BucketTypeName");
            }
        }

        string _BucketTypeDesc;
        public string BucketTypeDesc
        {
            get
            {
                return _BucketTypeDesc;
            }
            set
            {
                _BucketTypeDesc = value;
                RaisePropertyChanged("BucketTypeDesc");
            }
        }


        string _Presentation;
        public string Presentation
        {
            get
            {
                return _Presentation;
            }
            set
            {
                _Presentation = value;
                RaisePropertyChanged("Presentation");
            }
        }

        string _Rounding;
        public string Rounding
        {
            get
            {
                return _Rounding;
            }
            set
            {
                _Rounding = value;
                RaisePropertyChanged("Rounding");
            }
        }

        int _Precision;
        public int Precision
        {
            get
            {
                return _Precision;
            }
            set
            {
                _Precision = value;
                RaisePropertyChanged("Precision");
            }
        }

        decimal _CreditValue;
        public decimal CreditValue
        {
            get
            {
                return _CreditValue;
            }
            set
            {
                _CreditValue = value;
                RaisePropertyChanged("CreditValue");
                RaisePropertyChanged("CreditDisplayValue");
                RaisePropertyChanged("IsLimitExceed");
            }
        }

        decimal _AdjustmentLimit;
        public decimal AdjustmentLimit
        {
            get
            {
                return _AdjustmentLimit;
            }
            set
            {
                _AdjustmentLimit = value;
                RaisePropertyChanged("AdjustmentLimit");
                RaisePropertyChanged("IsLimitExceed");
            }
        }

        public string CreditDisplayValue
        {
            get
            {
                string format = string.Format("{{0:{0}{1}}}", Presentation == "C" ? "C" : "N", Precision);

                if (Rounding == "T")
                {
                    return string.Format(format, Truncate(_CreditValue, Precision));
                }
                else
                {
                    return string.Format(format, _CreditValue);
                }
            }
        }

        public double Truncate(decimal value, int digits)
        {
            double mult = System.Math.Pow(10.0, digits);
            return System.Math.Truncate((double)value * mult) / mult;
        }

        string _CreditStatus;
        public string CreditStatus
        {
            get
            {
                return _CreditStatus;
            }
            set
            {
                _CreditStatus = value;
                RaisePropertyChanged("CreditStatus");
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        private void RaisePropertyChanged(String propertyName)
        {
            if (PropertyChanged != null)
            {
                PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
            }
        }
    }
}
