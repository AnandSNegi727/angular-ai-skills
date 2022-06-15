using ATI.Loyalty.Lite.Client.Manager;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace ATI.Loyalty.Lite.Client.UserControls
{
    /// <summary>
    /// Interaction logic for uctlGuestPreferencesPreview.xaml
    /// </summary>
    public partial class uctlGuestPreferencesPreview : UserControl
    {
        public uctlGuestPreferencesPreview()
        {
            InitializeComponent();
        }
        public List<ATI.Loyalty.Lite.Entity.CurrentPreferenceDetails> CurrentPreferenceDetails
        {
            get { return (List<ATI.Loyalty.Lite.Entity.CurrentPreferenceDetails>)GetValue(PreferencesEntryProperty); }
            set { SetValue(PreferencesEntryProperty, value); }
        }

        public static readonly DependencyProperty PreferencesEntryProperty =
            DependencyProperty.Register("CurrentPreferenceDetails", typeof(List<ATI.Loyalty.Lite.Entity.CurrentPreferenceDetails>), typeof(uctlGuestPreferencesPreview), new FrameworkPropertyMetadata(OnPreferenceChanged));

        private static void OnPreferenceChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            ((uctlGuestPreferencesPreview)d).LoadItem((List<ATI.Loyalty.Lite.Entity.CurrentPreferenceDetails>)e.NewValue);
        }

        private void LoadItem(List<ATI.Loyalty.Lite.Entity.CurrentPreferenceDetails> entries)
        {
            try
            {
                stkPreviewItem.Children.Clear();

                if (entries != null && entries.Count > 0)
                {
                    if (entries[0].Preference.Length > 20)
                        stkPreviewItem.Children.Add(new TextBlock { Text = entries[0].Preference.Substring(0, 20) + ".." });
                    else
                        stkPreviewItem.Children.Add(new TextBlock { Text = entries[0].Preference });

                    for (int i = 1; i < entries.Count; i++)
                    {
                        if (entries[i].Preference.Length > 20)
                            stkPreviewItem.Children.Add(new TextBlock { Text = entries[i].Preference.Substring(0, 20), Margin = new Thickness(10, 0, 10, 0) });
                        else
                            stkPreviewItem.Children.Add(new TextBlock { Text = entries[i].Preference, Margin = new Thickness(10, 0, 10, 0) });
                    }
                }
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlGuestPreferencesPreview LoadItem -->" + ex.Message);
            }
        }
    }
}
