using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media;
using ATI.Loyalty.Common.Shared;
using ATI.Loyalty.Common.Shared.WPFCommonSupport.Converters;
using ATI.Loyalty.Lite.Client.Manager;
using ATI.Loyalty.Lite.Client.ViewModel;
using Infragistics.Controls.Grids;

namespace ATI.Loyalty.Lite.Client.UserControls
{
    /// <summary>
    /// Interaction logic for uctlBucketBalance_PopUp.xaml
    /// </summary>
    public partial class uctlBucketBalance_PopUp : UserControl
    {
        public uctlBucketBalance_PopUp()
        {
            InitializeComponent();
            this.ViewModel.AfterLoadingBalanceByProperty += ViewModel_AfterLoadingBalanceByProperty;
        }

        private void ViewModel_AfterLoadingBalanceByProperty(Dictionary<string, string> propertyAndHeaderNames)
        {
            BalanceByPropertyHost.Children.Clear();
            XamGrid balanceByPropertyGrid = new XamGrid
            {
                Background = new SolidColorBrush(Colors.GhostWhite),
                IsAlternateRowsEnabled = false,
                AutoGenerateColumns = false,
                ColumnWidth = new ColumnWidth(1, true)
            };

            this.BuildColumns(propertyAndHeaderNames, balanceByPropertyGrid);
            this.ConfigureSettings(balanceByPropertyGrid);
            try
            {
                balanceByPropertyGrid.ItemsSource = (dynamic)this.ViewModel.BalanceByProperty;
            }
            catch (System.Exception e)
            {
                ClientManager.logEvent(LogLevel.ERROR, $"Error in  {this.GetType().Name}.{System.Reflection.MethodBase.GetCurrentMethod().Name} : {e.ToString()}");
            }

            BalanceByPropertyHost.Children.Add(balanceByPropertyGrid);
        }

        private void ConfigureSettings(XamGrid xamGrid)
        {
            xamGrid.FilteringSettings = new FilteringSettings() { AllowFiltering = FilterUIType.None };
            xamGrid.SortingSettings = new SortingSettings() { AllowSorting = false, ShowSortIndicator = false };
            xamGrid.PagerSettings = new PagerSettings() { AllowPaging = PagingLocation.Bottom, PageSize = 10 };
            xamGrid.SelectionSettings = new SelectionSettings() { CellClickAction = CellSelectionAction.SelectCell, RowSelection = SelectionType.None, CellSelection = SelectionType.None, ColumnSelection = SelectionType.None };
        }

        private void BuildColumns(Dictionary<string, string> propertyAndHeaderNames, XamGrid xamGrid)
        {
            var toSkip = propertyAndHeaderNames.Where(x => x.Key.Equals(GlobalConstants.TruncatedName));
            foreach (var itemMap in propertyAndHeaderNames.Except(toSkip))
            {
                Style headerStyle = this.FindResource("ColumnHeaderStyle") as Style;
                TemplateColumn templateColumn = new TemplateColumn
                {
                    IsReadOnly = true,
                    HeaderStyle = headerStyle,
                    HeaderTextHorizontalAlignment = HorizontalAlignment.Center,
                    HeaderTextVerticalAlignment = VerticalAlignment.Center,
                    Key = itemMap.Key,
                    HeaderText = itemMap.Value,
                    HorizontalContentAlignment = HorizontalAlignment.Stretch
                };
                if (GlobalConstants.Property.Equals(itemMap.Key))
                {
                    DataTemplate dataTemplate1 = this.FindResource("PropertyColumn") as DataTemplate;
                    templateColumn.ItemTemplate = dataTemplate1;
                }
                else
                {
                    this.SetDataTemplateForAmountColumn(itemMap, templateColumn);
                }

                xamGrid.Columns.Add(templateColumn);
            }
        }

        private void SetDataTemplateForAmountColumn(KeyValuePair<string, string> itemMap, TemplateColumn templateColumn)
        {
            Binding textBinding = new Binding(itemMap.Key);
            Style amountStyle = new Style();
            NegativeNumberSignToBoolConvertor negativeToBoolConverter = this.FindResource("negativeToBoolConvertor") as NegativeNumberSignToBoolConvertor;
            Binding triggerBinding = new Binding(itemMap.Key);
            triggerBinding.Converter = negativeToBoolConverter;
            var amountFontTrigger = new DataTrigger()
            {
                Binding = triggerBinding,
                Value = true
            };
            amountFontTrigger.Setters.Add(new Setter(System.Windows.Documents.TextElement.ForegroundProperty, new SolidColorBrush(Colors.Red)));
            amountStyle.Triggers.Add(amountFontTrigger);
            DataTemplate dataTemplate = new DataTemplate() { DataType = typeof(string) };
            FrameworkElementFactory gridFactory = new FrameworkElementFactory(typeof(Grid));
            FrameworkElementFactory textBlockFactory = new FrameworkElementFactory(typeof(TextBlock));
            textBlockFactory.SetValue(TextBlock.TextAlignmentProperty, TextAlignment.Center);
            textBlockFactory.SetBinding(TextBlock.TextProperty, textBinding);
            textBlockFactory.SetValue(TextBlock.StyleProperty, amountStyle);
            gridFactory.AppendChild(textBlockFactory);
            dataTemplate.VisualTree = gridFactory;
            dataTemplate.Seal();
            templateColumn.ItemTemplate = dataTemplate;
        }

        private BucketBalance_PopUpViewModel ViewModel
        {
            get
            {
                return this.DataContext as BucketBalance_PopUpViewModel;
            }
        }
    }
}
