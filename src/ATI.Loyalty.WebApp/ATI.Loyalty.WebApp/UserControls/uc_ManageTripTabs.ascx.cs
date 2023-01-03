using ATI.Loyalty.WebApp;
using ATI.Loyalty.WebApp.CommonBase;
using ATI.Loyalty.WebApp.UserControls;
using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web;
using ATI.Loyalty.WebApp.App_Constants;

namespace ATI.Loyalty.WebApp.UserControls
{
    public partial class uc_ManageTripTabs : BaseUserControl
    {
        #region " Variable, Properties and View State "           

        public string Trip_Action
        {
            get
            {
                return (ViewState[TripAction] != null) ? (string)ViewState[TripAction] : null;
            }
            set
            {
                ViewState[TripAction] = value;
            }
        }

        private const string TripAction = "Trip_Action";
        private const string BtnTrip = "btnTrip";
        private const string BtnTripType = "btnTripType";
        private const string BtnTripCriteria = "btnTripCriteria";
        private const string BtnTripStart = "btnTripStart";
        private const string BtnTripViews = "btnTripViews";
        private const string BtnTripsDetailView = "btnTripsDetailView";
        private const string BtnTripPropertyGroup = "btnTripPropertyGroup";

        #endregion

        #region " TripTabEnum "

        enum TripTabEnum
        {
            TripDefinition = 1,
            TripType = 2,
            TripCriteria = 3,
            TripStart = 4,
            TripPropertyGroup = 5,
            TripViews = 6,
            TripDetailView = 7,
        }

        #endregion

        protected void Page_Load(object sender, EventArgs e)
        {
            HighlightTab();
        }

        public void HighlightTab()
        {
            int? tabId = Request.QueryString["tab"] != null ? Convert.ToInt16(Request.QueryString["tab"].ToString()) : 0;
            btnTrip.CssClass = "nav-link";
            btnTripCriteria.CssClass = "nav-link";
            btnTripPropertyGroup.CssClass = "nav-link";
            btnTripStart.CssClass = "nav-link";
            btnTripType.CssClass = "nav-link";
            btnTripViews.CssClass = "nav-link";
            btnTripsDetailView.CssClass = "nav-link";
            switch (tabId)
            {
                case 1:
                    btnTrip.AddCssClass("active");
                    break;

                case 2:
                    btnTripType.AddCssClass("active");
                    break;

                case 3:
                    btnTripCriteria.AddCssClass("active");
                    break;

                case 4:
                    btnTripStart.AddCssClass("active");
                    break;

                case 5:
                    btnTripPropertyGroup.AddCssClass("active");
                    break;

                case 6:
                    btnTripViews.AddCssClass("active");
                    break;

                case 7:
                    btnTripsDetailView.AddCssClass("active");
                    break;

                default:
                    btnTrip.AddCssClass("active");
                    break;
            }
        }

        protected void btnTrip_Click(object sender, EventArgs e)
        {
            var selected = sender as LinkButton;

            if (this.Page.AppRelativeVirtualPath.Equals("~/ManageTripType.aspx", StringComparison.OrdinalIgnoreCase))
            {
                ManageTripType tripTypePage = this.Page as ManageTripType;
                if (tripTypePage != null && !tripTypePage.IsTripTypesUnChanged())
                {
                    Trip_Action = selected.ID;
                    ShowWarningModal();
                }
                else
                {
                    DoLinkActivation(selected.ID);
                }
            }
            else if (this.Page.AppRelativeVirtualPath.Equals("~/ManageTripDefinition.aspx", StringComparison.OrdinalIgnoreCase))
            {
                ManageTripDefinition tripDefinition = this.Page as ManageTripDefinition;
                if (tripDefinition != null && tripDefinition.IsTripDefinitionChanged())
                {
                    Trip_Action = selected.ID;
                    ShowWarningModal();
                }
                else
                {
                    DoLinkActivation(selected.ID);
                }
            }
            else if (this.Page.AppRelativeVirtualPath.Equals("~/ManageTripStartSetup.aspx", StringComparison.OrdinalIgnoreCase))
            {
                ManageTripStartSetup manageTripStart = this.Page as ManageTripStartSetup;
                if (manageTripStart != null && manageTripStart.IsTripStartChanged())
                {
                    Trip_Action = selected.ID;
                    ShowWarningModal();
                }
                else
                {
                    DoLinkActivation(selected.ID);
                }
            }
            else if (this.Page.AppRelativeVirtualPath.Equals("~/ManageTripCriteriaSetup.aspx", StringComparison.OrdinalIgnoreCase))
            {
                var tripCriteriaPage = this.Page as ManageTripCriteriaSetup;
                if (tripCriteriaPage != null && tripCriteriaPage.HasTripCriteriaChanged())
                {
                    Trip_Action = selected.ID;
                    ShowWarningModal();
                }
                else
                {
                    DoLinkActivation(selected.ID);
                }
            }
            else if (this.Page.AppRelativeVirtualPath.Equals("~/TripPropertyGroup.aspx", StringComparison.OrdinalIgnoreCase))
            {
                var tripPropertyGroupPage = this.Page as TripPropertyGroup;
                if (tripPropertyGroupPage != null && !tripPropertyGroupPage.IsPropertyGroupUnChanged())
                {
                    Trip_Action = selected.ID;
                    ShowWarningModal();
                }
                else
                {
                    DoLinkActivation(selected.ID);
                }
            }
            else if (this.Page.AppRelativeVirtualPath.Equals("~/ManageTripDetailedView.aspx", StringComparison.OrdinalIgnoreCase))
            {
                var tripDetailedView = this.Page as ManageTripDetailedView;
                if (tripDetailedView != null && tripDetailedView.IsTripDetailedChanged())
                {
                    Trip_Action = selected.ID;
                    ShowWarningModal();
                }
                else
                {
                    DoLinkActivation(selected.ID);
                }
            }
            else if (this.Page.AppRelativeVirtualPath.Equals("~/TripViewsConfiguration.aspx", StringComparison.OrdinalIgnoreCase))
            {
                var tripViewsConfiguration = this.Page as TripViewsConfiguration;
                if (tripViewsConfiguration != null && tripViewsConfiguration.IsTripConfigurationChanged(tripViewsConfiguration.CreateSummaryView()))
                {
                    Trip_Action = selected.ID;
                    ShowWarningModal();
                }
                else
                {
                    DoLinkActivation(selected.ID);
                }
            }
            else
            {
                DoLinkActivation(selected.ID);
            }
        }

        public void DoLinkActivation(string selectedLinkButtonId, bool isSaveRedirect = false)
        {
            btnTrip.CssClass = "nav-link";
            btnTripCriteria.CssClass = "nav-link";
            btnTripPropertyGroup.CssClass = "nav-link";
            btnTripStart.CssClass = "nav-link";
            btnTripType.CssClass = "nav-link";
            btnTripViews.CssClass = "nav-link";
            btnTripsDetailView.CssClass = "nav-link";
            switch (selectedLinkButtonId)
            {
                case BtnTrip:
                    btnTrip.AddCssClass("active");
                    Response.Redirect($"ManageTripDefinition.aspx?tab={(int)TripTabEnum.TripDefinition}", false);
                    break;

                case BtnTripType:
                    btnTripType.AddCssClass("active");
                    Response.Redirect($"ManageTripType.aspx?tab={(int)TripTabEnum.TripType}", false);
                    break;

                case BtnTripCriteria:
                    btnTripCriteria.AddCssClass("active");                    
                    string selectedTripId = "0";
                    if ((this.Parent.FindControl("hdnSelectedTripId") as HiddenField) != null)
                    {                        
                        selectedTripId = (this.Parent.FindControl("hdnSelectedTripId") as HiddenField).Value;                       
                    }
                    Response.Redirect($"ManageTripCriteriaSetup.aspx?tab={(int)TripTabEnum.TripCriteria}&trpId={selectedTripId}&" + AppConstants.IS_CREATE_MODE + "=" + isSaveRedirect.ToString(), false);
                    break;

                case BtnTripStart:
                    btnTripStart.AddCssClass("active");
                    string tripId = "0";
                    if ((this.Parent.FindControl("hdnSelectedTripId") as HiddenField) != null)
                    {
                        tripId = (this.Parent.FindControl("hdnSelectedTripId") as HiddenField).Value;
                    }
                    Response.Redirect($"ManageTripStartSetup.aspx?tab={(int)TripTabEnum.TripStart}&trpId={tripId}", false);
                    break;

                case BtnTripPropertyGroup:
                    btnTripPropertyGroup.AddCssClass("active");
                    Response.Redirect($"TripPropertyGroup.aspx?tab={(int)TripTabEnum.TripPropertyGroup}");
                    break;

                case BtnTripViews:
                    btnTripViews.AddCssClass("active");
                    Response.Redirect($"TripViewsConfiguration.aspx?tab={(int)TripTabEnum.TripViews}", false);
                    break;

                case BtnTripsDetailView:
                    Response.Redirect($"ManageTripDetailedView.aspx?tab={(int)TripTabEnum.TripDetailView}", false);
                    btnTripsDetailView.AddCssClass("active");
                    break;

                default:
                    Response.Redirect($"ManageTripDefinition.aspx?tab={(int)TripTabEnum.TripDefinition}", false);
                    btnTrip.AddCssClass("active");
                    break;
            }
        }

        protected void btnDialogOK_Click(object sender, EventArgs e)
        {
            switch (Trip_Action)
            {
                case BtnTrip:
                    Response.Redirect($"ManageTripDefinition.aspx?tab={(int)TripTabEnum.TripDefinition}");
                    break;

                case BtnTripType:
                    Response.Redirect($"ManageTripType.aspx?tab={(int)TripTabEnum.TripType}");
                    break;

                case BtnTripCriteria:
                    string selectedTripId = "0";
                    if ((this.Parent.FindControl("hdnSelectedTripId") as HiddenField) != null)
                    {
                        selectedTripId = (this.Parent.FindControl("hdnSelectedTripId") as HiddenField).Value;
                    }
                    Response.Redirect($"ManageTripCriteriaSetup.aspx?tab={(int)TripTabEnum.TripCriteria}&trpId={selectedTripId}");
                    break;

                case BtnTripStart:
                    string tripId = "0";
                    if ((this.Parent.FindControl("hdnSelectedTripId") as HiddenField) != null)
                    {
                        tripId = (this.Parent.FindControl("hdnSelectedTripId") as HiddenField).Value;
                    }
                    Response.Redirect($"ManageTripStartSetup.aspx?tab={(int)TripTabEnum.TripStart}&trpId={tripId}");
                    break;

                case BtnTripPropertyGroup:
                    Response.Redirect($"TripPropertyGroup.aspx?tab={(int)TripTabEnum.TripPropertyGroup}");
                    break;

                case BtnTripViews:
                    Response.Redirect($"TripViewsConfiguration.aspx?tab={(int)TripTabEnum.TripViews}");
                    break;

                case BtnTripsDetailView:
                    Response.Redirect($"ManageTripDetailedView.aspx?tab={(int)TripTabEnum.TripDetailView}");
                    break;

                default:
                    Response.Redirect($"ManageTripDefinition.aspx?tab={(int)TripTabEnum.TripDefinition}");
                    break;

            }
            ScriptManager.RegisterStartupScript(this.Page, GetType(), "ExclusionPopup", "HideWarningModal();", true);
        }

        private void ShowWarningModal()
        {
            ScriptManager.RegisterStartupScript(this.Page, GetType(), "ExclusionPopup", "ShowWarningModal();", true);
        }

    }
}