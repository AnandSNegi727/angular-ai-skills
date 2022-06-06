using System.Collections.Generic;
using System.Windows.Controls;
using System.Windows;
using System.Windows.Controls.Primitives;
using System.ComponentModel;
using HALo.SideCar.Client;

namespace ATI.Loyalty.Lite.Client.UserControls
{
    [TemplatePart(Name = "LeftPanel", Type = typeof(Grid))]
    [TemplatePart(Name = "RightPanel", Type = typeof(Grid))]
    public class DockableContainer : ContentControl
    {
        private ColumnDefinition colDef;
        private Grid LeftPanel;
        private Grid RightPanel;
        private Button BtnCollapse;
        private Thumb PlayerSelected;
        private Thumb LoggedOut;
        private Thumb LoggedIn;
        private Thumb AppLocked;
        private Thumb AppUnlocked;
        private StackPanel ControlPanel;
        private Canvas SliderPanel;
        private static DelayTimer _timer = null;

        static DockableContainer()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(DockableContainer), new FrameworkPropertyMetadata(typeof(DockableContainer)));
            _timer = new DelayTimer();
        }

        public UIElement LeftPanelContent
        {
            get { return (UIElement)GetValue(LeftPanelContentProperty); }
            set { SetValue(LeftPanelContentProperty, value); }
        }

        // Using a DependencyProperty as the backing store for LeftPanelContent.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty LeftPanelContentProperty =
            DependencyProperty.Register("LeftPanelContent", typeof(UIElement), typeof(DockableContainer), new PropertyMetadata(null));


        public UIElement RightPanelContent
        {
            get { return (UIElement)GetValue(RightPanelContentProperty); }
            set { SetValue(RightPanelContentProperty, value); }
        }

        // Using a DependencyProperty as the backing store for RightPanelContent.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty RightPanelContentProperty =
            DependencyProperty.Register("RightPanelContent", typeof(UIElement), typeof(DockableContainer), new PropertyMetadata(null));



        public bool IsPlayerSelected
        {
            get { return (bool)GetValue(IsPlayerIconVisbleProperty); }
            set { SetValue(IsPlayerIconVisbleProperty, value); }
        }

        // Using a DependencyProperty as the backing store for IsPlayerIconVisble.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty IsPlayerIconVisbleProperty =
            DependencyProperty.Register("IsPlayerSelected", typeof(bool), typeof(DockableContainer), new PropertyMetadata(null));



        public bool IsAppLocked
        {
            get { return (bool)GetValue(IsAppLockedProperty); }
            set { SetValue(IsAppLockedProperty, value); }
        }

        // Using a DependencyProperty as the backing store for IsAppLocked.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty IsAppLockedProperty =
            DependencyProperty.Register("IsAppLocked", typeof(bool), typeof(DockableContainer), new PropertyMetadata(null));


        public bool IsUserLocked
        {
            get { return (bool)GetValue(IsUserLockedProperty); }
            set { SetValue(IsUserLockedProperty, value); }
        }

        // Using a DependencyProperty as the backing store for IsUserLocked.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty IsUserLockedProperty =
            DependencyProperty.Register("IsUserLocked", typeof(bool), typeof(DockableContainer), new PropertyMetadata(null));


        public bool IsLoggedIn
        {
            get { return (bool)GetValue(IsLoggedInProperty); }
            set { SetValue(IsLoggedInProperty, value); }
        }

        // Using a DependencyProperty as the backing store for IsLoggedIn.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty IsLoggedInProperty =
            DependencyProperty.Register("IsLoggedIn", typeof(bool), typeof(DockableContainer), new PropertyMetadata(null));



        public AppMode ApplicationMode
        {
            get { return (AppMode)GetValue(ApplicationModeProperty); }
            set { SetValue(ApplicationModeProperty, value); }
        }

        // Using a DependencyProperty as the backing store for ApplicationMode.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty ApplicationModeProperty =
            DependencyProperty.Register("ApplicationMode", typeof(AppMode), typeof(DockableContainer), new PropertyMetadata(null));

        public void Minimize(bool IsMinimized)
        {
            if (IsMinimized)
            {
                SetPanelWidth(0, false);
            }
            else
            {
                SetPanelWidth(236, false);
            }
        }

        protected override void OnMouseEnter(System.Windows.Input.MouseEventArgs e)
        {
            if (ApplicationMode == AppMode.Docked && !IsAppLocked)
            {
                SetPanelWidth(236, false);
                e.Handled = true;

                _timer.Stop();  // stop any delayed retract timer that may currently be active
            }
            base.OnMouseEnter(e);
        }

        protected override void OnMouseLeave(System.Windows.Input.MouseEventArgs e)
        {
            if (ApplicationMode == AppMode.Docked && !IsAppLocked)
            {
                var settings = new HALo.SideCar.Client.Properties.Settings();

                _timer.Start(settings.ServiceWindowCloseDelay, this, new DelayTimer.timerDelegate(RetractWindow));
                //SetPanelWidth(0, false);
                e.Handled = true;
            }
            base.OnMouseEnter(e);
        }

        public override void OnApplyTemplate()
        {
            base.OnApplyTemplate();

            LeftPanel = GetTemplateChild("LeftPanel") as Grid;
            RightPanel = GetTemplateChild("RightPanel") as Grid;
            BtnCollapse = GetTemplateChild("BtnCollapse") as Button;
            colDef = GetTemplateChild("colDef") as ColumnDefinition;

            ControlPanel = GetTemplateChild("ControlPanel") as StackPanel;
            SliderPanel = GetTemplateChild("SliderPanel") as Canvas;

            PlayerSelected = GetTemplateChild("PlayerSelected") as Thumb;
            LoggedOut = GetTemplateChild("LoggedOut") as Thumb;
            LoggedIn = GetTemplateChild("LoggedIn") as Thumb;
            AppLocked = GetTemplateChild("AppLocked") as Thumb;
            AppUnlocked = GetTemplateChild("AppUnlocked") as Thumb;

            LeftPanel.Children.Clear();
            RightPanel.Children.Clear();
            LeftPanel.Children.Add(LeftPanelContent);
            RightPanel.Children.Add(RightPanelContent);

            BtnCollapse.Click += (o, e) =>
            {
                SetPanelWidth(colDef.Width.Value > 10 ? 0 : 236, false);
            };

            PlayerSelected.DragDelta += new DragDeltaEventHandler(Thumb_DragDelta);
            LoggedIn.DragDelta += new DragDeltaEventHandler(Thumb_DragDelta);
            LoggedOut.DragDelta += new DragDeltaEventHandler(Thumb_DragDelta);
            AppLocked.DragDelta += new DragDeltaEventHandler(Thumb_DragDelta);
            AppUnlocked.DragDelta += new DragDeltaEventHandler(Thumb_DragDelta);

            if (!DesignerProperties.GetIsInDesignMode(this))
            {
                if (App.EnableClickDocking == ClickDocking.ON)
                    BtnCollapse.Visibility = System.Windows.Visibility.Visible;
                else
                    BtnCollapse.Visibility = System.Windows.Visibility.Hidden; 
            }
        }

        void Thumb_DragDelta(object sender, DragDeltaEventArgs e)
        {
            //SetPanelWidth(e.HorizontalChange * -1);
            double top = Canvas.GetTop(ControlPanel) + e.VerticalChange;
            double bottom = Canvas.GetTop(ControlPanel) + ControlPanel.ActualHeight + e.VerticalChange;

            if (top > 0 && bottom < this.ActualHeight)
            {
                Canvas.SetTop(ControlPanel, Canvas.GetTop(ControlPanel) + e.VerticalChange);
            }
            e.Handled = true;
        }

        private void SetPanelWidth(double w, bool IsRelativeWidth = true)
        {
            if ((colDef.Width.Value + w) > 0 && (colDef.Width.Value + w) < (this.ActualWidth - 16))
            {
                GridLength l = new GridLength(IsRelativeWidth ? colDef.Width.Value + w : w, GridUnitType.Pixel);
                colDef.SetValue(ColumnDefinition.WidthProperty, l);

                //if (!IsRelativeWidth && w == 0) { IsAppLocked = false; }
                //var desktopWorkingArea = System.Windows.SystemParameters.WorkArea;
                //WindowController.INSTANCE().NotifyNewWindowPos(this.Width - l.Value - 12, 0, desktopWorkingArea.Width - l.Value, this.Height);
            }
        }

        private delegate void setPanelWidthDelegate(double width, bool rel);
        private void RetractWindow(object data)
        {
            List<object> param = new List<object>();
            param.Add((double)0.0);
            param.Add(false);

            this.Dispatcher.Invoke(new setPanelWidthDelegate(SetPanelWidth), param.ToArray());
        }
    }
}
