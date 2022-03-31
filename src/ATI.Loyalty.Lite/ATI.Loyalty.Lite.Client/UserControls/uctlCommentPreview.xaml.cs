using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System;
using HALo.SideCar.Client.Manager;

namespace HALo.SideCar.Client.UserControls
{
    /// <summary>
    /// Interaction logic for uctlCommentPreview.xaml
    /// </summary>
    public partial class uctlCommentPreview : UserControl
    {
        public uctlCommentPreview()
        {
            InitializeComponent();
        }

        public List<Entity.CommentEntry> CommentEntry
        {
            get { return (List<Entity.CommentEntry>)GetValue(CommentEntryProperty); }
            set { SetValue(CommentEntryProperty, value); }
        }

        public static readonly DependencyProperty CommentEntryProperty =
            DependencyProperty.Register("CommentEntry", typeof(List<Entity.CommentEntry>), typeof(uctlCommentPreview), new FrameworkPropertyMetadata(new PropertyChangedCallback(OnCommentEntryChanged)));

        private static void OnCommentEntryChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            ((uctlCommentPreview)d).LoadItem((List<HALo.SideCar.Entity.CommentEntry>)e.NewValue);
        }

        private void LoadItem(List<HALo.SideCar.Entity.CommentEntry> entries)
        {
            try
            {
                stkPreviewItem.Children.Clear();

                if (entries != null && entries.Count > 0)
                {
                    stkPreviewItem.Children.Add(new TextBlock { Text = entries[0].CommentPreview });

                    for (int i = 1; i < entries.Count; i++)
                    {
                        stkPreviewItem.Children.Add(new TextBlock { Text = entries[i].CommentPreview, Margin = new Thickness(10, 0, 10, 0) });
                    }
                }
            }
            catch (Exception ex)
            {
                ClientManager.logEvent(LogLevel.ERROR, "Error in  uctlCommentPreview LoadItem -->" + ex.Message);
            }
        }
    }
}
