using System;
using System.Collections;
using System.Web.UI.WebControls;

namespace ATI.Loyalty.WebApp.Controls
{
    public class DataPagerGridView : GridView, IPageableItemContainer
    {
        private static readonly object EventTotalRowCountAvailable = new object();

        public DataPagerGridView()
            : base()
        {
            PagerSettings.Visible = false;
        }

        public int MaximumRows
        {
            get { return PageSize; }
        }

        public int StartRowIndex
        {
            get { return PageSize * PageIndex; }
        }

        public void SetPageProperties(int startRowIndex, int maximumRows, bool databind)
        {
            int newPageIndex = (startRowIndex / maximumRows);
            PageSize = maximumRows;
            if (PageIndex != newPageIndex)
            {
                bool isCanceled = false;
                if (databind)
                {
                    var args = new GridViewPageEventArgs(newPageIndex);
                    OnPageIndexChanging(args);
                    isCanceled = args.Cancel;
                    newPageIndex = args.NewPageIndex;
                }
                if (!isCanceled)
                {
                    PageIndex = newPageIndex;
                    if (databind)
                        OnPageIndexChanged(EventArgs.Empty);
                }
                if (databind)
                    RequiresDataBinding = true;
            }
        }

        protected override int CreateChildControls(IEnumerable dataSource, bool dataBinding)
        {
            int rows = base.CreateChildControls(dataSource, dataBinding);
            if (AllowPaging)
            {
                var collection = (ICollection)dataSource;
                if (collection != null)
                {
                    int totalRowCount = dataBinding ? rows : collection.Count;
                    var pageableItemContainer = this as IPageableItemContainer;
                    OnTotalRowCountAvailable(new PageEventArgs
                        (pageableItemContainer.StartRowIndex, pageableItemContainer.MaximumRows, totalRowCount));
                }
                if (TopPagerRow != null)
                    TopPagerRow.Visible = false;

                if (BottomPagerRow != null)
                    BottomPagerRow.Visible = false;
            }
            return rows;
        }

        public event EventHandler<PageEventArgs> TotalRowCountAvailable
        {
            add { Events.AddHandler(EventTotalRowCountAvailable, value); }
            remove { Events.RemoveHandler(EventTotalRowCountAvailable, value); }
        }

        private void OnTotalRowCountAvailable(PageEventArgs e)
        {
            var handler = (EventHandler<PageEventArgs>)Events[EventTotalRowCountAvailable];
            if (handler != null)
            {
                handler(this, e);
            }
        }
    }
}