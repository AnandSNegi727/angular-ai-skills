<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="uc_TripDataPoints.ascx.cs" Inherits="ATI.Loyalty.WebApp.uc_TripDataPoints" %>
<div id="dvProgress" style="position: absolute; top: 50%; left: 35%; width: 127px; height: auto; z-index: 500; display: none;">
    <table style="height: 53px; width: 36px;">
        <tr>
            <td>
                <img src="Images/ajax-loader-black.gif" />
            </td>
        </tr>
    </table>
</div>
<script type="text/javascript">
    function SearchMechanism(sender) {
        debugger;
        var selectionEl;
        var tb;

        if (sender == 'TripViewsIncluded') {
            selectionEl = document.getElementById('<%= lstDisplay.ClientID %>');
            tb = document.getElementById('<%= txtDisplay.ClientID %>');
            }
            else if (sender == 'TripViewsNotIncluded') {
                selectionEl = document.getElementById('<%= lstDoNotDisplay.ClientID %>');
            tb = document.getElementById('<%= txtDoNotDisplay.ClientID %>');
        }
        var str = tb.value;
        str = str.toLowerCase();
        // cache the jQuery object of the <select> element
        var $el = $(selectionEl);
        if (!$el.data("options")) {
            // cache all the options inside the <select> element for easy recover
            $el.data("options", $el.find("option").clone());
        }
        var newOptions = $el.data("options").filter(function () {
            var text = $(this).text();
            text = text.toLowerCase();
            return text.match(str);
        });
        $el.empty().append(newOptions);
    };
</script>
<div class="row">
    <div class="col-12 col-md-12 col-sm-12">
        <div>
            <div class="row pt-2">
                <div class="col-12 col-md-12">
                    <asp:Label ID="lblTripData" runat="server" Text="Trip Data" Font-Bold="true"></asp:Label>
                </div>
            </div>
            <div class="row">
                <div class="col-4 col-md-4">
                    <asp:Label ID="lblDoNotDisplay" runat="server" Text="Do Not Display"></asp:Label>
                </div>
                <div class="col-2 col-md-2">
                </div>
                <div class="col-5 col-md-5">
                    <asp:Label ID="lblDisplay" runat="server" Text="Display"></asp:Label>
                </div>
            </div>
            <div class="row">
                <div class="col-4 col-md-4">
                    <asp:TextBox ID="txtDoNotDisplay" TextMode="Search" CssClass="form-control form-control-sm"
                        MaxLength="80" runat="server" onsearch="SearchMechanism('TripViewsNotIncluded')" onkeyup="SearchMechanism('TripViewsNotIncluded')" placeholder="Search"></asp:TextBox>
                    <asp:ListBox ID="lstDoNotDisplay" runat="server" Height="200px" CssClass="form-control form-control-sm border-top-0" DataTextField="Name" DataValueField="Id" SelectionMode="Multiple"></asp:ListBox>
                </div>
                <div class="col-2 col-md-2 pt-4">
                    <div class="form-group text-center">
                        <asp:LinkButton ID="btnAddOneDisplay" runat="server" CommandArgument="TripViews" OnCommand="imgAddOne_Command" CssClass="btn btn-sm">
                                                            <i class="fa fa-2x fa-angle-right text-info"></i> </asp:LinkButton>
                    </div>
                    <div class="form-group text-center">
                        <asp:LinkButton ID="btnAddAllDisplay" runat="server" CommandArgument="TripViews" OnCommand="imgAddAll_Command" CssClass="btn btn-sm">
                                                            <i class="fa fa-2x fa-angle-double-right text-info"></i>        
                        </asp:LinkButton>
                    </div>
                    <div class="form-group text-center">
                        <asp:LinkButton ID="btnRemoveAllDisplay" runat="server" CommandArgument="TripViews" OnCommand="imgRemoveAll_Command" CssClass="btn btn-sm">
                                                            <i class="fa fa-2x fa-angle-double-left text-info"></i>
                        </asp:LinkButton>
                    </div>
                    <div class="form-group text-center">
                        <asp:LinkButton ID="btnRemoveOneDisplay" runat="server" CommandArgument="TripViews" OnCommand="imgRemoveOne_Command" CssClass="btn btn-sm">
                                                             <i class="fa fa-2x fa-angle-left text-info"></i>
                        </asp:LinkButton>
                    </div>
                </div>
                <div class="col-4 col-md-4">
                    <asp:TextBox ID="txtDisplay" onsearch="SearchMechanism('TripViewsIncluded')" onkeyup="SearchMechanism('TripViewsIncluded')" TextMode="Search" CssClass="form-control form-control-sm" MaxLength="80"
                        runat="server" placeholder="Search"></asp:TextBox>
                    <asp:ListBox ID="lstDisplay" runat="server" Height="200px" CssClass="form-control form-control-sm border-top-0" SelectionMode="Multiple" DataTextField="Name" DataValueField="Id"></asp:ListBox>
                </div>
                <div class="col-2 col-md-2">
                    <div class="row text-center">
                        <asp:LinkButton runat="server" ID="lnkMoveTripsSummaryUp" CssClass="btn btn-sm" OnClick="btnExtUp_Click" >
                                                        <i class="fa fa-2x fa-chevron-circle-up text-info"></i>
                        </asp:LinkButton>
                    </div>
                    <div class="row text-center">
                        <asp:LinkButton runat="server" ID="lnkMoveTripsSummaryDown" CssClass="btn btn-sm" OnClick="btnExtDown_Click">
                                                            <i class="fa fa-che fa-2x fa-chevron-circle-down text-info"></i>
                        </asp:LinkButton>
                    </div>
                </div>
                <div class="row ml-4">
                    <div class="col-12 col-md-12 text-center">
                        <asp:Label ID="lblTripViewsError" ForeColor="Red" runat="server"></asp:Label>
                    </div>
                </div>
            </div>                                      
        </div>

         <div class="card-footer text-right">
                <asp:Button ID="btnCancel" runat="server" CssClass="btn btn-sm btn-secondary" Text="Cancel" OnClick="btnCancel_Click" />
                <asp:Button ID="btnSave" runat="server" CssClass="btn btn-sm btn-info" Text="Save" OnClientClick="DisplayProgressBar();" ValidationGroup="Save" OnClick="btnSave_Click" />
            </div>       
    </div>
</div>

