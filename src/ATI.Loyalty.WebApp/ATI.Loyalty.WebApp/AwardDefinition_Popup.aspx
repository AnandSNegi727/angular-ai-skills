<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="AwardDefinition_Popup.aspx.cs"
    Inherits="ATI.Loyalty.WebApp.AwardDefinition_Popup" %>

<!DOCTYPE html PUBLIC"-//W3C//DTD XHTML 1.0 Transitional//EN""http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head>
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>Loyalty Web</title>
    <!--meta tags-->
    <meta name="keywords" content="" />
    <meta name="description" content="" />
    <!--stylesheets-->
    <!-- Theme style -->
    <link href="Themes/dist/css/adminlte.min.css" rel="stylesheet" />
    <link href="Themes/custom.css" rel="stylesheet" type="text/css" />

    <!-- summernote -->
    <link href="Themes/plugins/summernote/summernote-bs4.min.css" rel="stylesheet" />
    <link href="Themes/plugins/select2/css/select2.min.css" rel="stylesheet" />
    <link href="Themes/plugins/select2-bootstrap4-theme/select2-bootstrap4.min.css" rel="stylesheet" />
    <link href="CSS/CustomGridView.css" rel="stylesheet" />
    <link href="Themes/custom.css" rel="stylesheet" />

    <style type="text/css">
        .hiddenbtn {
            display: none;
        }

        .showbtn {
            display: block;
        }

        input[type="checkbox"] + label {
            font-size: small;
            font-weight: 300;
        }
    </style>
    <!-- Bootstrap 4 -->
    <script type="text/javascript" src="Themes/plugins/jquery/jquery.min.js"></script>
    <script type="text/javascript" src="Themes/plugins/bootstrap/js/bootstrap.bundle.min.js"></script>

    <!--Model window script-->
    <script language="javascript" type="text/javascript">

        $(document).ready(function () {

            if (document.getElementById('hdnShipping').value == 'error') {
                EnableShippingTab();
            }
            else {
                EnablePrizeTab();
            }

            $("#txtDropShipAddress,#txtCity,#txtState,#txtZipCode,#txtCountry,#txtPhoneNumber,#txtEmail").on("keydown", function () {
                document.getElementById('lblAddShippingMessage').innerHTML = '';
                document.getElementById('btnShippingAddress').className = "showbtn btn btn-success";
                document.getElementById('btnShippingAddressCancel').className = "showbtn btn btn-secondary";
            });

            if (document.getElementById('hdnShipping').value == '1') {
                parent.dismissPop();
            }
        });

        function disableBtn() {
            document.getElementById('btnShippingAddress').className = "hiddenbtn";
            document.getElementById('btnShippingAddressCancel').className = "hiddenbtn";
        }

        function EnableDisableShipForm() {
            if ($("#chkDropShipThisPrize").is(':checked')) {
                $('#dialogDropShipAddressForm').find('input, a, button').prop('disabled', false);
                $('#dialogDropShipAddressForm').find('input, a, button').removeClass('disabled');
            } else {
                $('#dialogDropShipAddressForm').find('input, a, button').prop('disabled', true);
                $('#dialogDropShipAddressForm').find('input, a, button').addClass('disabled');
            }
        }
        document.documentElement.className += 'js';
        function EnablePrizeTab() {
            $('#custom-tabs-prizeDefinition').addClass("active").addClass("show");
            $("#custom_tabs_DropShipping").removeClass("active").removeClass("show");
            $("#custom-tabs-EventPrizeDefinition").removeClass("active").removeClass("show");
        }

        function EnableEventPrizeTab() {
            $('#custom-tabs-EventPrizeDefinition').addClass("active").addClass("show");
            $("#custom_tabs_DropShipping").removeClass("active").removeClass("show");
            $("#custom-tabs-prizeDefinition").removeClass("active").removeClass("show");
        }

        function EnableShippingTab() {
            $('#custom_tabs_DropShipping').addClass("active").addClass("show");
            $("#custom-tabs-EventPrizeDefinition").removeClass("active").removeClass("show");
            $("#custom-tabs-prizeDefinition").removeClass("active").removeClass("show");
        }

    </script>
    <!--Model window script-->
</head>
<body onload="javascript:disableBtn();">
    <form id="frmLogin" runat="server">
        <div id="loading_layer" style="display: none; text-align: center; font-style: italic; font-weight: bold; font-size: large;">
            <img src="Images/ajax-loader-black.gif" alt="" />
        </div>
        <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>
        <div class="row">
            <div class="col-12">
                <div class="card card-info card-outline card-tabs">
                    <div class="card-header p-0 pt-1 border-bottom-0">
                        <ul class="nav nav-tabs" id="custom-tabs-three-tab" role="tablist">
                            <li class="nav-item" runat="server" id="tbPrizeDefinition" onclick="EnablePrizeTab();">
                                <a class="nav-link active" id="custom-tabs-three-home-tab" data-toggle="pill" href="#custom-tabs-prizeDefinition" role="tab" aria-controls="custom-tabs-three-home" aria-selected="true"><%= Localize("PRIZE_DEFINITION") %></a>
                            </li>
                            <li class="nav-item" runat="server" id="tbEventDefinition" onclick="EnableEventPrizeTab();">
                                <a class="nav-link" id="custom-tabs-three-profile-tab" data-toggle="pill" href="#custom-tabs-EventPrizeDefinition" role="tab" aria-controls="custom-tabs-three-profile" aria-selected="false"><%= Localize("EVENT_PRIZE_DEFINITION") %></a>
                            </li>
                            <li class="nav-item" runat="server" id="tbShippingAddress" onclick="EnableShippingTab();">
                                <a class="nav-link" id="custom-tabs-three-messages-tab" data-toggle="pill" href="#custom_tabs_DropShipping" role="tab" aria-controls="custom-tabs-three-messages" aria-selected="false"><%= Localize("DROP_SHIPING_ADDRESS") %></a>
                            </li>
                        </ul>


                    </div>
                    <div class="card-body">
                        <div class="tab-content">
                            <div class="tab-pane fade active show dvPrizeScreen" id="custom-tabs-prizeDefinition" role="tabpanel" aria-labelledby="custom-tabs-three-home-tab">

                                <div class="row">
                                    <div class="col-12 text-right">
                                        <asp:Button ID="btnPrintPdf" Text="<%$Resources:PRINT %>" Visible="False" CssClass="GoRight btn small" runat="server"
                                            OnClientClick="javascript:window.print();return false;" />
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col">
                                        <div class="row">
                                            <div class="col-12">
                                                <div class="form-group">
                                                    <asp:Label ID="lblPrizeDetail" runat="server" Text="<%$Resources:PRIZE_NAME %>" Font-Size="Small" Font-Bold="true"></asp:Label>
                                                    <asp:TextBox ID="txtPrizeName" Enabled="False" runat="server" CssClass="form-control"
                                                        MaxLength="50"></asp:TextBox>
                                                </div>
                                            </div>
                                            <div class="col-12">
                                                <div class="form-group">
                                                    <asp:Label ID="lblPrizeDesc" runat="server" Text="<%$Resources:PRIZE_DESC %>" Font-Size="Small" Font-Bold="true"></asp:Label>
                                                    <asp:TextBox ID="txtPrizeDesc" Enabled="False" TextMode="MultiLine" runat="server" Rows="2" Columns="20" Height="75"
                                                        CssClass="form-control"></asp:TextBox>
                                                </div>
                                            </div>
                                            <div class="col-6">
                                                <div class="form-group">
                                                    <asp:Label ID="lblPrizeType" runat="server" Text="<%$Resources:PRIZE_TYPE %>" Font-Size="Small" Font-Bold="true"></asp:Label>
                                                    <asp:TextBox ID="txtPrizeType" Enabled="False" runat="server" CssClass="form-control"></asp:TextBox>
                                                </div>
                                            </div>
                                            <div class="col-6">
                                                <div class="form-group">
                                                    <asp:Label Text="<%$Resources:PRIZE_VALUE %>" ID="lblPrizeValue" runat="server" MaxLength="10" Font-Size="Small" Font-Bold="true" />
                                                    <asp:TextBox runat="server" Enabled="False" ID="txtPrizeValue" CssClass="form-control" />
                                                </div>


                                            </div>
                                            <div class="col-6">
                                                <div class="form-group">
                                                    <asp:Label Text="<%$Resources:FULFILMENT_TYPE %>" ID="lblFullfilmentType" runat="server" Font-Size="Small" Font-Bold="true" />

                                                    <asp:TextBox ID="txtFulfillmentType" Enabled="False" runat="server" CssClass="form-control"></asp:TextBox>
                                                </div>

                                            </div>
                                            <div class="col-6">
                                                <div class="form-group">
                                                    <asp:Label ID="lblMaxRedeemPerEvent" runat="server" Text="<%$Resources:MAX_REDEEM_EVENT %>" Font-Size="Small" Font-Bold="true"></asp:Label>
                                                    <asp:TextBox runat="server" Enabled="False" ID="txtMaxRedeemPerEvent" CssClass="form-control"
                                                        MaxLength="10" />
                                                </div>

                                            </div>
                                        </div>

                                    </div>

                                    <div class="col">
                                        <div class="row">
                                            <div class="col-6">
                                                <div class="form-group">
                                                    <asp:Label ID="lblOnHand" runat="server" Text="<%$Resources:ON_HAND %>" Font-Size="Small" Font-Bold="true"></asp:Label>
                                                    <asp:CheckBox runat="server" Enabled="False" ID="chkNoLimit" Text="No Limit" Font-Size="Small" Font-Bold="true" />
                                                </div>
                                            </div>
                                            <div class="col-6">
                                                <div class="form-group">
                                                    <asp:Label Text="<%$Resources:INVENTORY %>" ID="lblInventory" runat="server" Font-Size="Small" Font-Bold="true" />
                                                    <asp:TextBox runat="server" Enabled="False" ID="txtInventory" CssClass="form-control"></asp:TextBox>
                                                </div>
                                            </div>
                                            <div class="col-6">
                                                <div class="form-group">
                                                    <asp:Label ID="lblDropShip" runat="server" Text="<%$Resources:DROP_SHIP %>" Font-Size="Small" Font-Bold="true"></asp:Label>
                                                    <asp:CheckBox runat="server" Enabled="False" ID="chkDropShipNoLimit" Text="No Limit" Font-Size="Small" Font-Bold="true" />
                                                </div>
                                            </div>
                                            <div class="col-6">
                                                <div class="form-group">
                                                    <asp:Label Text="<%$Resources:INVENTORY %>" Enabled="False" CssClass="W30" ID="lblDropShipInventory"
                                                        runat="server" Font-Size="Small" Font-Bold="true" />
                                                    <asp:TextBox runat="server" Enabled="False" ID="txtDropShipInventory" CssClass="form-control"></asp:TextBox>
                                                </div>
                                            </div>
                                            <div class="col-6">
                                                <div class="form-group">
                                                    <asp:Label Text="<%$Resources:MAX_SPLIT %>" ID="lblMaxSplit" runat="server" Font-Size="Small" Font-Bold="true" />
                                                    <asp:CheckBox runat="server" Enabled="False" ID="chkMaySplit" Text="<%$Resources:MAY_SPLIT %>" Font-Size="Small" Font-Bold="true" />
                                                </div>
                                            </div>
                                            <div class="col-6">
                                                <div class="form-group">
                                                    <asp:TextBox runat="server" Enabled="False" ID="txtMaxSplit" CssClass="form-control"></asp:TextBox>
                                                </div>
                                            </div>
                                            <div class="col-5">
                                                <div class="form-group">
                                                    <asp:CheckBox runat="server" Enabled="False" ID="chkMayReturn" Text="<%$Resources:MAY_RETURN %>" Font-Size="Small" Font-Bold="true" />
                                                </div>
                                            </div>
                                            <div class="col-7">
                                                <div class="form-group">
                                                    <asp:CheckBox runat="server" Enabled="false" ID="chkPinValidate" Text="<%$Resources:REQ_PIN_VALIDATION %>" Font-Size="Small" Font-Bold="true" />
                                                </div>
                                            </div>
                                            <div class="col-12">
                                                <div class="form-group">
                                                    <asp:Label ID="lblExternalItemId" runat="server" Text="<%$Resources:EXTERNAL_ITEM_ID %>" Font-Size="Small" Font-Bold="true"></asp:Label>
                                                    <asp:TextBox ID="txtExternalItemId" Enabled="False" runat="server" CssClass="form-control"
                                                        MaxLength="50"></asp:TextBox>
                                                </div>
                                            </div>
                                        </div>

                                    </div>

                                </div>
                                <div class="row">
                                    <div class="col">
                                        <div class="form-group">
                                            <asp:Label ID="lblRequiredCost" runat="server" Text="<%$Resources:REQ_COST %>" Font-Size="Small" Font-Bold="true"></asp:Label>
                                            <asp:TextBox runat="server" ID="txtRequiredCost" Enabled="False" CssClass="form-control" MaxLength="10" />
                                        </div>
                                    </div>
                                    <div class="col">
                                        <div class="form-group">
                                            <asp:Label Text="<%$Resources:FROM_BUCKET %>" CssClass="" ID="lblFrmBucketType" runat="server" Font-Size="Small" Font-Bold="true" />
                                            <asp:TextBox ID="txtFromBucket" Enabled="False" runat="server" CssClass="form-control"></asp:TextBox>
                                        </div>
                                    </div>

                                </div>
                                <div class="row">
                                    <div class="col">
                                        <div class="form-group">
                                            <asp:Label ID="lblActualCost" runat="server" Text="<%$Resources:ACTUAL_COST %>" Font-Size="Small" Font-Bold="true"></asp:Label>
                                            <asp:TextBox runat="server" Enabled="False" ID="txtActualCost" CssClass="form-control" MaxLength="10" />
                                        </div>
                                    </div>
                                    <div class="col">
                                        <div class="form-group">
                                            <asp:Label Text="<%$Resources:FROM_BUCKET %>" CssClass="" ID="Label2" runat="server" Font-Size="Small" Font-Bold="true" />
                                            <asp:TextBox ID="txtToBucket" Enabled="False" runat="server" CssClass="form-control"></asp:TextBox>
                                        </div>
                                    </div>
                                </div>
                            </div>

                            <div class="tab-pane fade active dvEventScreen" id="custom-tabs-EventPrizeDefinition" role="tabpanel" aria-labelledby="custom-tabs-three-home-tab">
                                <div class="row">
                                    <div class="col">
                                        <div class="row">
                                            <div class="col-12">
                                                <div class="form-group">
                                                    <asp:Label ID="lblCriteriaEventName" runat="server" Text="<%$Resources:EVENT_NAME %>" Font-Bold="true" Font-Size="Small"></asp:Label>
                                                    <asp:TextBox ID="txtCriteriaEventName" runat="server" CssClass="form-control" Enabled="False"></asp:TextBox>
                                                </div>


                                            </div>
                                            <div class="col-12">
                                                <div class="form-group">
                                                    <asp:Label ID="lblCriteriaPrizeDescription" runat="server" Text="<%$Resources:PRIZE_DESC %>" Font-Bold="true" Font-Size="Small"></asp:Label>
                                                    <asp:TextBox ID="txtCriteriaPrizeDesc" TextMode="MultiLine" Enabled="False" runat="server"
                                                        CssClass="form-control"></asp:TextBox>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                    <div class="col">
                                        <div class="row">
                                            <div class="col-12">
                                                <div class="form-group">
                                                    <asp:Label ID="lblCriteriaPrizeName" runat="server" Text="<%$Resources:PRIZE_NAME %>" Font-Bold="true" Font-Size="Small"></asp:Label>
                                                    <asp:TextBox ID="txtCriteriaPrizeName" runat="server" CssClass="form-control" Enabled="False"></asp:TextBox>
                                                </div>
                                            </div>
                                            <div class="col-6">
                                                <div class="form-group">
                                                    <asp:Label Text="<%$Resources:PRINT_TEMPLATE %>" CssClass="" ID="lblCriteriaPrintTemplate" runat="server" Font-Bold="true" Font-Size="Small" />
                                                </div>
                                            </div>
                                            <div class="col-6">
                                                <div class="form-group">
                                                    <asp:CheckBox runat="server" ID="chkCriteriaPrintTemplate" Enabled="False" Text="<%$Resources:PRINT_TEMPLATE %>"
                                                        Style="display: block;" />
                                                </div>
                                            </div>
                                            <div class="col-12">
                                                <div class="form-group">
                                                    <asp:TextBox ID="txtCriteriaPrintTemplate" Enabled="False" CssClass="form-control" runat="server" />
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-12">
                                        <strong><%= Localize("CONFIGURE_PRIZE_CRITERIA") %></strong>
                                        <div class="row table-responsive p-0" style="height: 200px">
                                            <asp:GridView runat="server" ID="grdCriteriaDefinition" AllowPaging="False" PageSize="22"
                                                CssClass="table table-head-fixed text-nowrap" PagerSettings-Visible="False" AutoGenerateColumns="False"
                                                ShowHeaderWhenEmpty="True" ShowHeader="True" ShowFooter="False" HeaderStyle-HorizontalAlign="Left"
                                                GridLines="None" Width="100%">
                                                <Columns>
                                                    <asp:BoundField HeaderText="<%$Resources:CATEGORY %>" DataField="CategoryType" />
                                                    <asp:BoundField HeaderText="<%$Resources:FROM %>" DataField="From" NullDisplayText="" />
                                                    <asp:BoundField HeaderText="<%$Resources:TO %>" DataField="To" NullDisplayText="" />
                                                </Columns>
                                                <RowStyle CssClass="p4 rowstyle"></RowStyle>
                                                <AlternatingRowStyle CssClass="p4 rowstyle"></AlternatingRowStyle>
                                                <PagerStyle CssClass="pagination" HorizontalAlign="Center" VerticalAlign="Middle" />
                                                <PagerSettings Mode="NumericFirstLast" FirstPageText="First" PreviousPageText="Previous"
                                                    NextPageText="Next" LastPageText="Last" />
                                                <EmptyDataTemplate>
                                                    <%= Localize("NO_CRITERIA_EXIST") %>
                                                </EmptyDataTemplate>
                                            </asp:GridView>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <div runat="server" class="tab-pane fade active dvShippingAddress" id="custom_tabs_DropShipping" role="tabpanel" aria-labelledby="custom-tabs-three-home-tab">
                                <div class="row">
                                    <div class="form-group" style="margin-left: 10px;">
                                        <asp:CheckBox runat="server" Text="<%$Resources:DROP_SHIP_PRIZE %>" Font-Bold="True" ID="chkDropShipThisPrize"
                                            onclick="javascript:EnableDisableShipForm();" />
                                    </div>
                                </div>
                                <div id="dialogDropShipAddressForm">
                                    <div class="row">
                                        <div class="col">
                                            <div class="form-group">
                                                <asp:Label ID="lblDropShipAddress" runat="server" Text="<%$Resources:DROP_SHIPING_ADDRESS %>" Font-Bold="true" Font-Size="Small"></asp:Label>
                                                <asp:HiddenField ID="hdnShipping" runat="server" Value="0"></asp:HiddenField>
                                                <asp:TextBox ID="txtDropShipAddress" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="3"></asp:TextBox>
                                            </div>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col">
                                            <div class="form-group">
                                                <asp:Label ID="lblCity" runat="server" Text="<%$Resources:CITY %>" CssClass="GoLeft" Font-Bold="true" Font-Size="Small"></asp:Label>
                                                <asp:TextBox ID="txtCity" runat="server" CssClass="form-control"></asp:TextBox>
                                            </div>
                                        </div>
                                        <div class="col">
                                            <div class="form-group">
                                                <asp:Label ID="lblState" runat="server" Text="<%$Resources:STATE %>" Font-Bold="true" Font-Size="Small"></asp:Label>
                                                <asp:TextBox ID="txtState" runat="server" CssClass="form-control"></asp:TextBox>
                                            </div>
                                        </div>
                                        <div class="col">
                                            <div class="form-group">
                                                <asp:Label ID="lblZipCode" runat="server" Text="<%$Resources:ZIPCODE %>" Font-Bold="true" Font-Size="Small"></asp:Label>
                                                <asp:TextBox ID="txtZipCode" runat="server" CssClass="form-control"></asp:TextBox>
                                            </div>

                                        </div>
                                        <div class="col">
                                            <div class="form-group">
                                                <asp:Label ID="lblCountry" runat="server" Text="<%$Resources:COUNTRY %>" Font-Bold="true" Font-Size="Small"></asp:Label>
                                                <asp:TextBox ID="txtCountry" runat="server" CssClass="form-control"></asp:TextBox>
                                            </div>
                                        </div>

                                    </div>
                                    <div class="row">
                                        <div class="col">
                                            <div class="form-group">
                                                <asp:Label ID="lblPhoneNumber" runat="server" Text="<%$Resources:PHONE_NUMBER %>" Font-Bold="true" Font-Size="Small"></asp:Label>
                                                <asp:TextBox ID="txtPhoneNumber" runat="server" CssClass="form-control"></asp:TextBox>
                                            </div>
                                        </div>
                                        <div class="col">
                                            <div class="form-group">
                                                <asp:Label ID="lblEmailAddress" runat="server" Text="<%$Resources:EMAIL %>" Font-Bold="true" Font-Size="Small"></asp:Label>
                                                <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control"></asp:TextBox>
                                            </div>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="form-group">
                                            <asp:Label Text="" ID="lblAddShippingMessage" ForeColor="Red" runat="server" />
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-md-2 col-2 text-right">
                                            <div class="form-group">
                                                <asp:Button ID="btnShippingAddressCancel" runat="server" OnClick="btnShippingAddressCancel_Click" Width="90px"
                                                    Text="<%$Resources:CANCEL %>" CssClass="btn btn-secondary" OnClientClick="return confirm('Are you sure you want to discard this information?');" />
                                            </div>
                                        </div>
                                        <div class="col-md-2 col-2 text-right">
                                            <div class="form-group">
                                                <asp:Button ID="btnShippingAddress" OnClick="btnShippingAddress_Click" runat="server" Width="90px"
                                                    OnClientClick="return confirm('Are you sure you want to change this information?');"
                                                    Text="<%$Resources:SAVE %>" CssClass="btn btn-default" ValidationGroup="ShippingGroup" />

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

        <script type="text/javascript">
            $(document).ready(function () {
                //* show all elements & remove preloader
                setTimeout('$("html").removeClass("js")', 1000);
            });
        </script>
    </form>
</body>
</html>
