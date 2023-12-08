using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace UniMerge.Entities
{
    public class DisplayNames : INotifyPropertyChanged
    {

        #region Constants
        private const string TIER = "Tier";
        private const string TIERPOINTSVISIBLE = "TierPointsVisible";
        private const string TIERPOINTS = "TierPoints";
        private const string COMPSVISIBLE = "CompsVisible";
        private const string COMPS = "Comps";
        private const string CASHBACKPOINTS = "CashbackPoints";
        private const string CASHBACKPOINTSVISIBLE = "CashbackPointsVisible";
        private const string CHOICECREDITS = "ChoiceCredits";
        private const string CHOICECREDITSVISIBLE = "ChoiceCreditsVisible";
        private const string DEFERREDCASHBACKVISIBLE = "DeferredCashbackVisible";
        private const string DEFERREDCASHBACK = "DeferredCashback";
        private const string INVENTORYCASHVISIBLE = "InventoryCashVisible";
        private const string INVENTORYCASH = "InventoryCash";
        private const string PROMOVISIBLE = "PromoVisible";
        private const string PROMO = "Promo";
        #endregion
        string _Tier;
        /// <summary>
        /// Gets or sets the tier.
        /// </summary>
        /// <value>
        /// The tier.
        /// </value>
        public string Tier
        {
            get
            {
                return _Tier;
            }
            set
            {
                _Tier = value;
                RaisePropertyChanged(TIER);
            }
        }

        bool _ShowTierPoints;
        /// <summary>
        /// Sets a value indicating whether [show tier points].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [show tier points]; otherwise, <c>false</c>.
        /// </value>
        public bool ShowTierPoints
        {
            set
            {
                _ShowTierPoints = value;
                RaisePropertyChanged(TIERPOINTSVISIBLE);
            }
            get
            {
                return _ShowTierPoints;
            }
        }

        /// <summary>
        /// Gets the tier points visible.
        /// </summary>
        /// <value>
        /// The tier points visible.
        /// </value>
        public Visibility TierPointsVisible
        {
            get
            {
                return _ShowTierPoints ? Visibility.Visible : Visibility.Collapsed;
            }
        }

        string _TierPoints;
        /// <summary>
        /// Gets or sets the tier points.
        /// </summary>
        /// <value>
        /// The tier points.
        /// </value>
        public string TierPoints
        {
            get
            {
                return _TierPoints;
            }
            set
            {
                _TierPoints = value;
                RaisePropertyChanged(TIERPOINTS);
            }
        }

        bool _ShowComps;
        /// <summary>
        /// Sets a value indicating whether [show comps].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [show comps]; otherwise, <c>false</c>.
        /// </value>
        public bool ShowComps
        {
            set
            {
                _ShowComps = value;
                RaisePropertyChanged(COMPSVISIBLE);
            }
            get
            {
                return _ShowComps;
            }
        }

        /// <summary>
        /// Gets the comps visible.
        /// </summary>
        /// <value>
        /// The comps visible.
        /// </value>
        public Visibility CompsVisible
        {
            get
            {
                return _ShowComps ? Visibility.Visible : Visibility.Collapsed;
            }
        }

        string _Comps;
        /// <summary>
        /// Gets or sets the comps.
        /// </summary>
        /// <value>
        /// The comps.
        /// </value>
        public string Comps
        {
            get
            {
                return _Comps;
            }
            set
            {
                _Comps = value;
                RaisePropertyChanged(COMPS);
            }
        }

        bool _ShowCashbackPoints;
        /// <summary>
        /// Sets a value indicating whether [show cashback points].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [show cashback points]; otherwise, <c>false</c>.
        /// </value>
        public bool ShowCashbackPoints
        {
            set
            {
                _ShowCashbackPoints = value;
                RaisePropertyChanged(CASHBACKPOINTSVISIBLE);
            }
            get
            {
                return _ShowCashbackPoints;
            }
        }

        /// <summary>
        /// Gets the cashback points visible.
        /// </summary>
        /// <value>
        /// The cashback points visible.
        /// </value>
        public Visibility CashbackPointsVisible
        {
            get
            {
                return _ShowCashbackPoints ? Visibility.Visible : Visibility.Collapsed;
            }
        }

        string _CashbackPoints;
        /// <summary>
        /// Gets or sets the cashback points.
        /// </summary>
        /// <value>
        /// The cashback points.
        /// </value>
        public string CashbackPoints
        {
            get
            {
                return _CashbackPoints;
            }
            set
            {
                _CashbackPoints = value;
                RaisePropertyChanged(CASHBACKPOINTS);
            }
        }

        bool _ShowChoiceCredits;
        /// <summary>
        /// Sets a value indicating whether [show choice credits].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [show choice credits]; otherwise, <c>false</c>.
        /// </value>
        public bool ShowChoiceCredits
        {
            set
            {
                _ShowChoiceCredits = value;
                RaisePropertyChanged(CHOICECREDITSVISIBLE);
            }
            get
            {
                return _ShowChoiceCredits;
            }
        }

        /// <summary>
        /// Gets the choice credits visible.
        /// </summary>
        /// <value>
        /// The choice credits visible.
        /// </value>
        public Visibility ChoiceCreditsVisible
        {
            get
            {
                return _ShowChoiceCredits ? Visibility.Visible : Visibility.Collapsed;
            }
        }

        string _ChoiceCredits;
        /// <summary>
        /// Gets or sets the choice credits.
        /// </summary>
        /// <value>
        /// The choice credits.
        /// </value>
        public string ChoiceCredits
        {
            get
            {
                return _ChoiceCredits;
            }
            set
            {
                _ChoiceCredits = value;
                RaisePropertyChanged(CHOICECREDITS);
            }
        }

        bool _ShowDeferredCashback;
        /// <summary>
        /// Sets a value indicating whether [show deferred cashback].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [show deferred cashback]; otherwise, <c>false</c>.
        /// </value>
        public bool ShowDeferredCashback
        {
            set
            {
                _ShowDeferredCashback = value;
                RaisePropertyChanged(DEFERREDCASHBACKVISIBLE);
            }
            get
            {
                return _ShowDeferredCashback;
            }
        }

        /// <summary>
        /// Gets the deferred cashback visible.
        /// </summary>
        /// <value>
        /// The deferred cashback visible.
        /// </value>
        public Visibility DeferredCashbackVisible
        {
            get
            {
                return _ShowDeferredCashback ? Visibility.Visible : Visibility.Collapsed;
            }
        }

        string _DeferredCashback;
        /// <summary>
        /// Gets or sets the deferred cashback.
        /// </summary>
        /// <value>
        /// The deferred cashback.
        /// </value>
        public string DeferredCashback
        {
            get
            {
                return _DeferredCashback;
            }
            set
            {
                _DeferredCashback = value;
                RaisePropertyChanged(DEFERREDCASHBACK);
            }
        }

        bool _showInventoryCash;
        /// <summary>
        /// Sets a value indicating whether [show inventory cash].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [show inventory cash]; otherwise, <c>false</c>.
        /// </value>
        public bool ShowInventoryCash
        {
            set
            {
                _showInventoryCash = value;
                RaisePropertyChanged(INVENTORYCASHVISIBLE);
            }
            get
            {
                return _showInventoryCash;
            }
        }

        /// <summary>
        /// Gets the inventory cash visible.
        /// </summary>
        /// <value>
        /// The inventory cash visible.
        /// </value>
        public Visibility InventoryCashVisible
        {
            get
            {
                return _showInventoryCash ? Visibility.Visible : Visibility.Collapsed;
            }
        }

        string _inventoryCash;
        /// <summary>
        /// Gets or sets the inventory cash.
        /// </summary>
        /// <value>
        /// The inventory cash.
        /// </value>
        public string InventoryCash
        {
            get
            {
                return _inventoryCash;
            }
            set
            {
                _inventoryCash = value;
                RaisePropertyChanged(INVENTORYCASH);
            }
        }

        bool _showPromo;
        /// <summary>
        /// Sets a value indicating whether [show promo].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [show promo]; otherwise, <c>false</c>.
        /// </value>
        public bool ShowPromo
        {
            set
            {
                _showPromo = value;
                RaisePropertyChanged(PROMOVISIBLE);
            }
            get
            {
                return _showPromo;
            }
        }

        /// <summary>
        /// Gets the promo visible.
        /// </summary>
        /// <value>
        /// The promo visible.
        /// </value>
        public Visibility PromoVisible
        {
            get
            {
                return _showPromo ? Visibility.Visible : Visibility.Collapsed;
            }
        }

        string _promo;
        /// <summary>
        /// Gets or sets the promo.
        /// </summary>
        /// <value>
        /// The promo.
        /// </value>
        public string Promo
        {
            get
            {
                return _promo;
            }
            set
            {
                _promo = value;
                RaisePropertyChanged(PROMO);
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

        /// <summary>
        /// This method is written to cast/convert server DisplayNames entity into client end entity,as .netstandard2.0 does not support WPF libraries.
        /// </summary>
        /// <param name="displayNames"></param>
        /// <returns></returns>
        public static DisplayNames CastDisplayNamesToClientInstance(ATI.Loyalty.UniMergeService.Shared.Entities.DisplayNames displayNames)
        {
            DisplayNames bucketNames = new DisplayNames();            
            bucketNames.Tier = displayNames.Tier;
            bucketNames.TierPoints = displayNames.TierPoints;
            bucketNames.ShowTierPoints = displayNames.ShowTierPoints;
            bucketNames.Comps = displayNames.Comps;
            bucketNames.ShowComps = displayNames.ShowComps;
            bucketNames.CashbackPoints = displayNames.CashbackPoints;
            bucketNames.ShowCashbackPoints = displayNames.ShowCashbackPoints;
            bucketNames.ChoiceCredits = displayNames.ChoiceCredits;
            bucketNames.ShowChoiceCredits = displayNames.ShowChoiceCredits;
            bucketNames.DeferredCashback = displayNames.DeferredCashback;
            bucketNames.ShowDeferredCashback = displayNames.ShowDeferredCashback;
            bucketNames.InventoryCash = displayNames.InventoryCash;
            bucketNames.ShowInventoryCash = displayNames.ShowInventoryCash;
            bucketNames.Promo = displayNames.Promo;
            bucketNames.ShowPromo = displayNames.ShowPromo;

            return bucketNames;
        }
    }
}
