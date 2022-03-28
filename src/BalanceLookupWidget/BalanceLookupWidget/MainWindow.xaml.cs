using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using BalanceLookupWidget.DAL;
using BalanceLookupWidget.Common;

namespace BalanceLookupWidget
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        List<Key> _pressedKeys = new List<Key>();
        readonly string[] _strKeys;
        public MainWindow()
        {
            var objConfig = ConfigDal.Get("OFFER_REDEEM_WIDGET_HOTKEY");
            AddHandler(Keyboard.KeyDownEvent, (KeyEventHandler)HandleKeyDownEvent);
            InitializeComponent();
            if (objConfig != null)
            {
                _strKeys = objConfig.ConfigValue1.Split('+');
                lblHotKey.Content = objConfig.ConfigValue2;
            }
        }

        private void TabSelction_Change(object sender, SelectionChangedEventArgs e)
        {
            int selectedIndex = MainTab.SelectedIndex;
            if (selectedIndex == 1)
            {
                ucRedeemBalance.ResetControl();
            }
        }

        /// <summary>
        /// Handle Hot key event
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void HandleKeyDownEvent(object sender, KeyEventArgs e)
        {
            new Thread(() => { Thread.Sleep(1000); _pressedKeys = new List<Key>(); }).Start();
            _pressedKeys.Add(e.Key);
            var keyPressPassed = true;
            if (_pressedKeys.Count == _strKeys.Count())
            {
                foreach (string items in _strKeys)
                {
                    if (items.Length == 1)
                    {
                        if (_pressedKeys.FirstOrDefault(x => x.ToString().ToUpper() == items.ToUpper()) == Key.None)
                        {
                            keyPressPassed = false;
                            break;
                        }
                    }
                    else
                    {
                        if (_pressedKeys.FirstOrDefault(x => x.ToString().ToUpper().Contains(items.ToUpper())) == Key.None)
                        {
                            keyPressPassed = false;
                            break;
                        }
                    }
                }
                if (keyPressPassed)
                {
                    MainTab.SelectedIndex = MainTab.SelectedIndex == 0 ? 1 : 0;
                    _pressedKeys = new List<Key>();
                }
            }
        }
    }
}
