<%@ Page Title="" Language="C#" MasterPageFile="~/HA.HALo.WebApp.Master" AutoEventWireup="true" CodeBehind="TripViewsConfiguration.aspx.cs" Inherits="ATI.Loyalty.WebApp.TripViewsConfiguration" %>
<%@ Register Src="~/UserControls/uc_ComparisonPeriods.ascx" TagName="ucComparisonPeriods" TagPrefix="uc1" %>
<%@ Register Src="~/UserControls/uc_TripDataPoints.ascx" TagName="ucTripDataPoints" TagPrefix="uc1" %>

<asp:Content ID="ManageTripViewsConfiguration" ContentPlaceHolderID="head" runat="server">
     <link href="Themes/plugins/tempusdominus-bootstrap-4/css/tempusdominus-bootstrap-4.min.css" rel="stylesheet" />
    <link href="Themes/plugins/select2-bootstrap4-theme/select2-bootstrap4.min.css" rel="stylesheet" />


       <!-- jQuery/ jQuery UI 1.11.4 -->
    <script type="text/javascript" src="Themes/plugins/jquery/jquery.min.js"></script>
    <script type="text/javascript" src="Themes/plugins/jquery-ui/jquery-ui.min.js"></script>
    <script type="text/javascript"></script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
        <div class="row">
        <div class="col-12 col-md-12 col-sm-12">
            <div class="card card-outline card-info">
                <div class="row form-group">
                    <div class="col-12">
                        <div class="card">
                            <div class="card-header">
                              
                            </div>

                            <div class="card-body">
                                <div class="row form-group">
                                    <div class="col-12 col-md-12">
                                        <div id="divPeriods" runat="server">
                                            <uc1:ucComparisonPeriods ID="ucComparisonPeriods" runat="server" />
                                        </div>
                                    </div>
                                        <div class="col-12 col-md-12">
                                        <div id="divDataPoints" runat="server">
                                            <uc1:ucTripDataPoints ID="ucTripDataPoints" runat="server" />
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>