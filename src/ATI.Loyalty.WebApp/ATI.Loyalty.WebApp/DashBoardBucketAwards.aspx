<%@ Page Language="C#" AutoEventWireup="true"
	EnableEventValidation="false" ValidateRequest="false"
	CodeBehind="DashBoardBucketAwards.aspx.cs"
	Inherits="ATI.Loyalty.WebApp.DashBoardBucketAwards"
	MasterPageFile="~/ATI.Loyalty.WebApp.Master" %>

<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
	Namespace="Infragistics.Web.UI" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
	Namespace="Infragistics.Web.UI.EditorControls" TagPrefix="ig" %>
<%@ Register Assembly="System.Web.Extensions, Version=3.5.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35"
	Namespace="System.Web.UI" TagPrefix="asp" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
	Namespace="Infragistics.Web.UI.LayoutControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
	Namespace="Infragistics.Web.UI.GridControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics35.Web.v11.2" Namespace="Infragistics.Web.UI.GridControls" TagPrefix="ig" %>
<%@ Register Src="MessageControls/ucMessage.ascx" TagName="ucMessage" TagPrefix="uc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">

	<%--<link href="CSS/scroll.css" rel="stylesheet" type="text/css" />--%>
	<style type="text/css">
		.GVFixedHeader {
			top: expression(this.parentNode.parentNode.parentNode.scrollTop-1);
		}

		.multiselect-container {
			width: 100% !important;
		}
	</style>
	<script type="text/javascript">

		function StopParent() {
			//parent.IdStopTimer.click();
		}

		function wdgBucketAward_RowSelectionChanged(webDataGrid, evntArgs) {
			if (document.getElementById('<%=btnAddBucketAward.ClientID%>') != null && document.getElementById('<%=btnAddBucketAward.ClientID%>') != 'undefined')
				document.getElementById('<%=btnAddBucketAward.ClientID%>').disabled = true;
			__doPostBack('<%= SampleUpdatePanel.ClientID %>', '');
		}

		function wdgPlayerBucketAward_RowSelectionChanged(webDataGrid, evntArgs) {
			if (document.getElementById('<%=btnVoidAward.ClientID%>') != null && document.getElementById('<%=btnVoidAward.ClientID%>') != 'undefined')
				document.getElementById('<%=btnVoidAward.ClientID%>').disabled = true;
			__doPostBack('<%= SampleUpdatePanel.ClientID %>', '');
		}

		function wdgBucketTrans_RowSelectionChanged(webDataGrid, evntArgs) {
			var grid = $find('<%=wdgPlayerBucketAward.ClientID%>');
			grid.get_behaviors().get_selection().get_selectedRows().remove(grid.get_behaviors().get_selection().get_selectedRows().getItem(0));
			if (document.getElementById('<%=btnVoidAward.ClientID%>') != null && document.getElementById('<%=btnVoidAward.ClientID%>') != 'undefined')
				document.getElementById('<%=btnVoidAward.ClientID%>').disabled = true;

		}

		function popMessage(msg, title) {
			parent.PumaMessage(msg, title);
		}

		function CallPopUp() {
			parent.IdRedeemOfferPopup.click();
		}

		$(document).ready(function () {
			$('.ig-dialog .ig_Header').addClass('bg-color');
			RenderMultiSelectDropDown();
			var prm = Sys.WebForms.PageRequestManager.getInstance();
			prm.add_endRequest(function () {
				RenderMultiSelectDropDown();

			})
		});

		function ShowWaitAnimation() {
			document.getElementById("pageSpinner").style.display = "block";
		}

		function ShowWaitAnimationPlayerAward() {
			document.getElementById("pageSpinnerBucketAward").style.display = "block";
		}

		function RenderMultiSelectDropDown() {
			$('#<%=lstProperty.ClientID%>').multiselect({
				buttonClass: 'form-control form-control-sm text-left',
				buttonWidth: '100%',
				maxHeight: 300,
				numberDisplayed: 1,
				includeSelectAllOption: true,
				nonSelectedText: '<%=Globalize("NoneSelected")%>',
				nSelectedText: 'Properties',
				allSelectedText: 'All Properties',
				selectAllText: '<%= Globalize("SelectAll") %>',
			});

			$('#<%=lstBuckets.ClientID%>').multiselect({
				buttonClass: 'form-control form-control-sm text-left',
				buttonWidth: '100%',
				maxHeight: 300,
				numberDisplayed: 1,
				includeSelectAllOption: true,
				nonSelectedText: '<%= Globalize("NoneSelected") %>',
				nSelectedText: 'Buckets',
				allSelectedText: 'All Buckets',
				selectAllText: '<%= Globalize("SelectAll") %>',
				enableFiltering: true,
				enableCaseInsensitiveFiltering: true,
				maxHeight: 500,
				includeFilterClearBtn: true
			});

			$('#<%=lstPropertyAwardType.ClientID%>').multiselect({
				buttonClass: 'form-control form-control-sm text-left',
				buttonWidth: '100%',
				maxHeight: 300,
				numberDisplayed: 1,
				includeSelectAllOption: true,
				nonSelectedText: '<%=Globalize("NoneSelected") %>',
				nSelectedText: 'Properties',
				allSelectedText: 'All Properties',
				selectAllText: '<%= Globalize("SelectAll") %>',
			});

			$('#<%=lstBucketsAwardType.ClientID%>').multiselect({
				buttonClass: 'form-control form-control-sm text-left',
				buttonWidth: '100%',
				maxHeight: 300,
				numberDisplayed: 1,
				includeSelectAllOption: true,
				nonSelectedText: '<%= Globalize("NoneSelected") %>',
				nSelectedText: 'Buckets',
				allSelectedText: 'All Buckets',
				selectAllText: '<%= Globalize("SelectAll") %>',
				enableFiltering: true,
				enableCaseInsensitiveFiltering: true,
				maxHeight: 500,
				includeFilterClearBtn: true
			});

		}
	</script>
	<style type="text/css">
		.openpopup.ig-dialog .igdw_BodyContent, .ig-dialog .igdw_Control {
			height: 420px !important;
		}

		.CommandButton {
			height: 30px;
		}

		.ig-dialog.openpopup .igdw_BodyContent, .ig-dialog .igdw_Control {
			height: 420px !important;
		}

		.hiddenElement {
			display: none;
		}
	</style>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
	<uc1:ucMessage runat="server" ID="CommonPopup" OnCancel= "CommonPopup_Cancel" Visible="false" />
	<div id="mask1">
	</div>

	<div class="row">
		<div class="col-12 col-sm-12">
			<div class="card card-outline card-info">
				<div class="card-header">
					<h3 class="card-title"><%= Localize("BUCKETAWARDS") %></h3>
					<div class="card-tools">
						<button type="button" class="btn btn-tool" data-card-widget="maximize">
							<i class="fas fa-expand"></i>
						</button>
					</div>
				</div>
				<div class="card-body">
					<div class="row">
						<div class="col col-md">
							<asp:UpdatePanel runat="server" ID="SampleUpdatePanel">
								<ContentTemplate>
									<div class="tabs-content">
										<div style="display: none;">
											<asp:Label ID="lblPlayerName" Style="padding-left: 5px;" Width="300" runat="server"></asp:Label>
											<asp:Label ID="lblUniversalPlayerID" Width="300" runat="server"></asp:Label>
										</div>
										<div class="row">
											<div class="col col-md">
												<asp:Panel ID="pnlPlayerBucketAward" runat="server" Width="100%">
													<div class="card">
														<div class="card-body">
															<div class="row align-items-center p-1">
																<div class="col-2">
																	<asp:CheckBox ID="chkActive" Checked="True" runat="server" Text="<%$Resources:ACTIVE %>" AutoPostBack="true"
																		OnCheckedChanged="chkStatusChanged" />
																</div>
																<div class="col-2">
																	<asp:CheckBox ID="chkRedeemed" Checked="false" runat="server" Text="<%$Resources:REDEEMED %>" AutoPostBack="true"
																		OnCheckedChanged="chkStatusChanged" />
																</div>
																<div class="col-2">
																	<asp:CheckBox ID="chkVoided" Checked="false" runat="server" Text="<%$Resources:VOIDED %>" AutoPostBack="true"
																		OnCheckedChanged="chkStatusChanged" />
																</div>
																<div class="col-2">
																	<asp:CheckBox ID="chkExpired" Checked="false" runat="server" Text="<%$Resources:EXPIRED %>" AutoPostBack="true"
																		OnCheckedChanged="chkStatusChanged" />
																</div>			
															   													

																
															</div>
															<div class="row align-items-center p-1">
																 <div class="col-3">
																	<asp:ListBox ID="lstProperty" runat="server" SelectionMode="Multiple" Height="0%" CssClass="border-0 form-control form-control-sm" Width="0%" />
																</div>	
																<div class="col-3">
																	<asp:ListBox ID="lstBuckets" runat="server" SelectionMode="Multiple" Height="0%" CssClass="border-0 form-control form-control-sm" Width="0%" />
																</div>	
																<div class="col-3">
																	<asp:TextBox ID="txtFilter" runat="server"
																		placeholder="<%$Resources:SEARCHAWARDBYNAME %>" TextMode="Search" autocomplete="off" CssClass="form-control form-control-sm">
																	</asp:TextBox>
																</div>
																<div class="col">
																	<asp:Button ID="btnGetResult" OnClientClick="ShowWaitAnimationPlayerAward();" runat="server" CssClass="btn btn-sm btn-info" OnClick="btnGetResult_Click" Text="<%$Resources:SEARCHBUTTONTEXT %>"></asp:Button>
																</div>
															</div>
															<div class="row form-group">
																<div class="col-12 col-md-12 text-center text-info" id="pageSpinnerBucketAward" style="display: none">
																	<span class="spinner-border spinner-border-sm" style="width: 3rem; height: 3rem;"></span>
																</div>
															</div>
															<asp:HiddenField ID="hidDateFormat" runat="server" />
															<div id="dvGrid" class="row p-1">
																<div class="table-responsive p-0 gridview">
																	<asp:GridView runat="server" ID="wdgPlayerBucketAward" AllowSorting="true" ShowHeaderWhenEmpty="true" AutoGenerateColumns="False" PageSize="10" PagerSettings-Visible="True" PagerSettings-Mode="Numeric" PagerSettings-PageButtonCount="10" DataKeyNames="ID" GridLines="None" HeaderStyle-Height="5%" PagerStyle-CssClass="pagination-ys" CssClass="table table-head-fixed text-nowrap" HeaderStyle-CssClass="GVFixedHeader" OnSelectedIndexChanged="wdgPlayerBucketAward_SelectedIndexChanged"
																		OnPageIndexChanged="wdgPlayerBucketAward_PageIndexChanged" OnPageIndexChanging="wdgPlayerBucketAward_PageIndexChanging" OnRowDataBound="wdgPlayerBucketAward_RowDataBound" AllowPaging="true">
																		<EmptyDataTemplate>
																			<div class="row">
																				<div class="col text-center">
																					<label class="text-danger font-weight-bold"><%= Localize("NO_BUCKET_AWARDS_AVAILABLE") %></label>
																				</div>
																			</div>
																		</EmptyDataTemplate>
																		<Columns>
																			<asp:TemplateField HeaderStyle-Width="1%" Visible="false" ItemStyle-CssClass="hand BreadCrumb">
																				<HeaderTemplate>
																					<div class="row">
																						<div class="col text-center">
																							<%= Localize("UNIVERSALPLAYERID") %>
																						</div>
																					</div>
																				</HeaderTemplate>
																				<ItemTemplate>
																					<asp:Label ID="lblPlayerAwardUniversalPlayerID" runat="server" ToolTip='<%# DataBinder.Eval(Container.DataItem, "UniversalPlayerID").ToString()%>'
																						Text='<%# DataBinder.Eval(Container.DataItem, "UniversalPlayerID").ToString()%>'></asp:Label>
																				</ItemTemplate>
																			</asp:TemplateField>

																			<asp:TemplateField HeaderStyle-Width="1%" Visible="false" HeaderStyle-CssClass="hiddenElement">
																				<HeaderTemplate>
																					<div class="row">
																						<div class="col text-center">
																							<%= Localize("PLAYERNAME") %>
																						</div>
																					</div>
																				</HeaderTemplate>
																				<ItemTemplate>
																					<asp:Label ID="lblPlayerAwardPlayerName" runat="server" ToolTip='<%# DataBinder.Eval(Container.DataItem, "PlayerName").ToString()%>'
																						Text='<%# DataBinder.Eval(Container.DataItem, "PlayerName").ToString()%>'></asp:Label>
																				</ItemTemplate>
																			</asp:TemplateField>

																			<asp:TemplateField HeaderStyle-Width="12%" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center">
																				<HeaderTemplate>
																					<div>
																						<%= Localize("AWARDNAME") %>
																					</div>
																				</HeaderTemplate>
																				<ItemTemplate>
																					<asp:Label ID="lblPlayerAwardName" runat="server" ToolTip='<%# DataBinder.Eval(Container.DataItem, "Name").ToString()%>' Text='<%# DataBinder.Eval(Container.DataItem, "Name").ToString()%>'></asp:Label>
																				</ItemTemplate>
																			</asp:TemplateField>

																			<asp:TemplateField HeaderStyle-Width="10%" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center">
																				<HeaderTemplate>
																					<div>
																						<%= Localize("STARTDATE") %>
																					</div>
																				</HeaderTemplate>
																				<ItemTemplate>
																					<asp:Label ID="lblPlayerAwardStartDate" runat="server" ToolTip='<%# DataBinder.Eval(Container.DataItem, "StartDate").ToString()%>'
																						Text='<%# FormatDate(DataBinder.Eval(Container.DataItem, "StartDate").ToString())%>'></asp:Label>
																				</ItemTemplate>
																			</asp:TemplateField>

																			<asp:TemplateField HeaderStyle-Width="10%" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center">
																				<HeaderTemplate>
																					<div>
																						<%= Localize("ENDDATE") %>
																					</div>
																				</HeaderTemplate>
																				<ItemTemplate>
																					<asp:Label ID="lblPlayerAwardEndDate" runat="server" ToolTip='<%# DataBinder.Eval(Container.DataItem, "EndDate").ToString()%>'
																						Text='<%# FormatDate(DataBinder.Eval(Container.DataItem, "EndDate").ToString())%>'></asp:Label>
																				</ItemTemplate>
																			</asp:TemplateField>

																			<asp:TemplateField HeaderStyle-Width="8%" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center">
																				<HeaderTemplate>
																					<div>
																						<%= Localize("Amount") %>
																					</div>
																					</div>
																				</HeaderTemplate>
																				<ItemTemplate>
																					<asp:Label ID="lblPlayerAwardAmount" runat="server" ToolTip='<%# DataBinder.Eval(Container.DataItem, "Amount").ToString()%>'
																						Text='<%# DataBinder.Eval(Container.DataItem, "Amount").ToString()%>'></asp:Label>
																				</ItemTemplate>
																			</asp:TemplateField>

																			<asp:TemplateField HeaderStyle-Width="8%" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center">
																				<HeaderTemplate>
																					<div>
																						<%= Localize("REMAINING") %>
																					</div>
																				</HeaderTemplate>
																				<ItemTemplate>
																					<asp:Label ID="lblPlayerAwardRemaining" runat="server" ToolTip='<%# DataBinder.Eval(Container.DataItem, "Remaining").ToString()%>'
																						Text='<%# DataBinder.Eval(Container.DataItem, "Remaining").ToString()%>'></asp:Label>
																				</ItemTemplate>
																			</asp:TemplateField>

																			<asp:TemplateField HeaderStyle-Width="8%" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center">
																				<HeaderTemplate>
																					<div>
																						<%= Localize("BUCKET") %>
																					</div>
																				</HeaderTemplate>
																				<ItemTemplate>
																					<asp:Label ID="lblPlayerAwardBucketView" runat="server" ToolTip='<%# DataBinder.Eval(Container.DataItem, "BucketView").ToString()%>'
																						Text='<%# DataBinder.Eval(Container.DataItem, "BucketView").ToString()%>'></asp:Label>
																				</ItemTemplate>
																			</asp:TemplateField>

																			<asp:TemplateField HeaderStyle-Width="8%" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center">
																				<HeaderTemplate>
																					<div>
																						<%= Localize("STATUS") %>
																					</div>
																				</HeaderTemplate>
																				<ItemTemplate>
																					<asp:Label ID="lblPlayerAwardStatus" runat="server" ToolTip='<%# DataBinder.Eval(Container.DataItem, "Status").ToString()%>'
																						Text='<%# DataBinder.Eval(Container.DataItem, "Status").ToString()%>'></asp:Label>
																				</ItemTemplate>
																			</asp:TemplateField>

																			<asp:TemplateField HeaderStyle-Width="8%" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center">
																				<HeaderTemplate>
																					<div>
																						<%= Localize("PROPERTY") %>
																					</div>
																				</HeaderTemplate>
																				<ItemTemplate>
																					<asp:Label ID="lblPropertyName" runat="server" ToolTip='<%# DataBinder.Eval(Container.DataItem, "PropertyName").ToString()%>'
																						Text='<%# DataBinder.Eval(Container.DataItem, "PropertyName").ToString()%>'></asp:Label>
																				</ItemTemplate>
																			</asp:TemplateField>

																			<asp:TemplateField HeaderStyle-Width="8%" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center">
																				<HeaderTemplate>
																					<div>
																						<%= Localize("KIOSK") %>
																					</div>
																				</HeaderTemplate>
																				<ItemTemplate>
																					<asp:Label ID="lblIsKiosk" runat="server" ToolTip='<%# DataBinder.Eval(Container.DataItem, "IsKiosk").ToString()%>'
																						Text='<%# DataBinder.Eval(Container.DataItem, "IsKiosk").ToString()%>'></asp:Label>
																				</ItemTemplate>
																			</asp:TemplateField>

																			<asp:TemplateField HeaderStyle-Width="8%" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center">
																				<HeaderTemplate>
																					<div>
																						<%= Localize("PRIVATE") %>
																					</div>
																				</HeaderTemplate>
																				<ItemTemplate>
																					<asp:Label ID="lblPrivate" runat="server" Font-Size="Small"
																						ToolTip='<%# Eval("IsPrivate").ToString() == "Y" ? Globalize("Y") : Globalize("N") %>'>
                                    <%# Eval("IsPrivate").ToString()  == "Y" ? Globalize("Y") : Globalize("N")%>                                                            
																					</asp:Label>
																					<asp:HiddenField ID="hdnIsPrivate" runat="server" Value='<%# DataBinder.Eval(Container, "DataItem.IsPrivate") %>' />
																				</ItemTemplate>
																			</asp:TemplateField>

																			<asp:TemplateField HeaderStyle-Width="8%" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center">
																				<HeaderTemplate>
																					<div>
																						<%= Localize("RESTRICTED") %>
																					</div>
																				</HeaderTemplate>
																				<ItemTemplate>	
																					<asp:ImageButton ID="btnRestricted" runat="server" ImageUrl="~/Images/R.gif" OnCommand="btnRestricted_Command" ToolTip="<%$Resources:THISAWARDISRESTRICTED %>" CommandArgument='<%# DataBinder.Eval(Container.DataItem, "BucketAwardTypeId") %>' Visible='<%# (int)DataBinder.Eval(Container.DataItem, "BlackOut")==1 %>' />
																					<asp:HiddenField ID="hdnIsBlackOut" runat="server" Value='<%# DataBinder.Eval(Container.DataItem, "BlackOut") %>' />
																				</ItemTemplate>
																			</asp:TemplateField>

																			
																		</Columns>
																	</asp:GridView>
																</div>
															</div>

															<div id="dvwdgBucketTrans" class="row form-group" style="max-height: 600px; overflow-y: auto; overflow-x: auto; width: auto">
																<div class="col col-md">
																	<asp:GridView runat="server" ID="wdgBucketTrans" AllowSorting="true" ShowHeaderWhenEmpty="true" AutoGenerateColumns="False"
																		PageSize="10" PagerSettings-Visible="True" AlternatingRowStyle-BackColor="LightGray" PagerSettings-Mode="Numeric" PagerSettings-PageButtonCount="10"
																		DataKeyNames="ID" border="1" Height="100%" Width="100%" BackColor="White" BorderColor="#999999" BorderStyle="Solid" BorderWidth="1px"
																		ForeColor="Black" GridLines="Vertical"
																		Font-Bold="False" HeaderStyle-Height="5%" PagerStyle-CssClass="pagination-ys"
																		RowStyle-CssClass="ellipsis" HeaderStyle-CssClass="GVFixedHeader"
																		OnPageIndexChanged="wdgBucketTrans_PageIndexChanged" OnPageIndexChanging="wdgBucketTrans_PageIndexChanging" OnRowDataBound="wdgBucketTrans_RowDataBound" OnSelectedIndexChanged="wdgBucketTrans_SelectedIndexChanged" AllowPaging="true">
																		<EmptyDataTemplate>
																			<div class="row">
																				<div class="col text-center">
																					<label class="text-danger font-weight-bold"><%= Localize("NO_BUCKET_TRANSACTION_AVAILABLE") %></label>
																				</div>
																			</div>
																		</EmptyDataTemplate>
																		<Columns>
																			<asp:TemplateField HeaderStyle-Width="12%">
																				<HeaderTemplate>
																					<div class="row">
																						<div class="col text-center">
																							<%= Localize("TRANSACTIONDATE") %>
																						</div>
																					</div>
																				</HeaderTemplate>
																				<ItemTemplate>
																					<asp:Label ID="lblTransactionDateTime" runat="server" ToolTip='<%# DataBinder.Eval(Container.DataItem, "TransactionDateTime").ToString()%>'
																						Text='<%# FormatDate(DataBinder.Eval(Container.DataItem, "TransactionDateTime").ToString())%>'></asp:Label>
																				</ItemTemplate>
																			</asp:TemplateField>

																			<asp:TemplateField HeaderStyle-Width="10%">
																				<HeaderTemplate>
																					<div class="row">
																						<div class="col text-center">
																							<%= Localize("Property") %>
																						</div>
																					</div>
																				</HeaderTemplate>
																				<ItemTemplate>
																					<asp:Label ID="lblPropertyName" runat="server" ToolTip='<%# DataBinder.Eval(Container.DataItem, "PropertyName").ToString()%>'
																						Text='<%# DataBinder.Eval(Container.DataItem, "PropertyName").ToString()%>'></asp:Label>
																				</ItemTemplate>
																			</asp:TemplateField>

																			<asp:TemplateField HeaderStyle-Width="10%">
																				<HeaderTemplate>
																					<div class="row">
																						<div class="col text-center">
																							<%= Localize("Amount") %>
																						</div>
																					</div>
																				</HeaderTemplate>
																				<ItemTemplate>
																					<asp:Label runat="server" ID="lblAmount"
																						ToolTip='<%# Convert.ToDecimal(DataBinder.Eval(Container.DataItem, "Amount")) >= 0 
                                                                                            ? (DataBinder.Eval(Container.DataItem, "CurrencySymbol") != null 
                                                                                                ? DataBinder.Eval(Container.DataItem, "CurrencySymbol").ToString() 
                                                                                                : string.Empty) +  DataBinder.Eval(Container.DataItem, "Amount").ToString() 
                                                                                            :"(" +(DataBinder.Eval(Container.DataItem, "CurrencySymbol") != null 
                                                                                                ? DataBinder.Eval(Container.DataItem, "CurrencySymbol").ToString() 
                                                                                                : string.Empty) + (Convert.ToDecimal(DataBinder.Eval(Container.DataItem, "Amount"))*-1).ToString() + ")" %>'>
																					<%# Convert.ToDecimal(DataBinder.Eval(Container.DataItem, "Amount")) >= 0 
                                                                                                ? (DataBinder.Eval(Container.DataItem, "CurrencySymbol") != null 
                                                                                                    ? DataBinder.Eval(Container.DataItem, "CurrencySymbol").ToString() 
                                                                                                    : string.Empty) + (DataBinder.Eval(Container.DataItem, "Amount").ToString().Length > 10 
                                                                                                        ? DataBinder.Eval(Container.DataItem, "Amount").ToString().Substring(0,10) + "..." 
                                                                                                        : DataBinder.Eval(Container.DataItem, "Amount").ToString()) 
                                                                                                : "(" +(DataBinder.Eval(Container.DataItem, "CurrencySymbol") != null 
                                                                                                    ? DataBinder.Eval(Container.DataItem, "CurrencySymbol").ToString() 
                                                                                                    : string.Empty) + ((Convert.ToDecimal(DataBinder.Eval(Container.DataItem, "Amount"))* -1).ToString().Length > 10 
                                                                                                            ? (Convert.ToDecimal(DataBinder.Eval(Container.DataItem, "Amount"))*-1).ToString().Substring(0,10) + "..." 
                                                                                                            : (Convert.ToDecimal(DataBinder.Eval(Container.DataItem, "Amount"))*-1).ToString()) + ")" %>            
																					</asp:Label>
																				</ItemTemplate>
																			</asp:TemplateField>

																			<asp:TemplateField HeaderStyle-Width="8%">
																				<HeaderTemplate>
																					<div class="row">
																						<div class="col text-center">
																							<%= Localize("GAMINGDATE") %>
																						</div>
																					</div>
																				</HeaderTemplate>
																				<ItemTemplate>
																					<asp:Label ID="lblGamingDate" runat="server" ToolTip='<%# DataBinder.Eval(Container.DataItem, "GamingDate").ToString()%>'
																						Text='<%# FormatGamingDate(DataBinder.Eval(Container.DataItem, "GamingDate").ToString())%>'></asp:Label>
																				</ItemTemplate>
																			</asp:TemplateField>

																			<asp:TemplateField HeaderStyle-Width="8%">
																				<HeaderTemplate>
																					<div class="row">
																						<div class="col text-center">
																							<%= Localize("LOCATION") %>
																						</div>
																					</div>
																				</HeaderTemplate>
																				<ItemTemplate>
																					<asp:Label ID="lblLocation" runat="server" ToolTip='<%# DataBinder.Eval(Container.DataItem, "Location").ToString()%>'
																						Text='<%# DataBinder.Eval(Container.DataItem, "Location").ToString()%>'></asp:Label>
																				</ItemTemplate>
																			</asp:TemplateField>

																			<asp:TemplateField HeaderStyle-Width="8%">
																				<HeaderTemplate>
																					<div class="row">
																						<div class="col text-center">
																							<%= Localize("EGM") %>
																						</div>
																					</div>
																				</HeaderTemplate>
																				<ItemTemplate>
																					<asp:Label ID="lblEGM" runat="server" ToolTip='<%# DataBinder.Eval(Container.DataItem, "EGM").ToString()%>'
																						Text='<%# DataBinder.Eval(Container.DataItem, "EGM").ToString()%>'></asp:Label>
																				</ItemTemplate>
																			</asp:TemplateField>
																		</Columns>

																		<HeaderStyle BackColor="Black" Font-Bold="True" Font-Size="Small" Height="50px" ForeColor="White" />
																		<PagerStyle BackColor="#999999" Font-Size="Small" ForeColor="Black" HorizontalAlign="Center" />
																		<SelectedRowStyle BackColor="#D3D3D3" Font-Bold="False" ForeColor="Black" />
																		<SortedAscendingCellStyle BackColor="#F1F1F1" />
																		<SortedAscendingHeaderStyle BackColor="Gray" />
																		<SortedDescendingCellStyle BackColor="#CAC9C9" />
																		<SortedDescendingHeaderStyle BackColor="#383838" />

																	</asp:GridView>
																</div>
															</div>
														</div>
														<div class="card-footer text-right">
															<asp:Button Text="<%$Resources:Export %>" OnClick="btnExportPlayerBucketAward_Click" ID="btnExportPlayerBucketAward" CssClass="btn btn-sm btn-success" runat="server" />
															<asp:Button Text="<%$Resources:VIEWAWARDDETAIL %>" OnClick="btnViewAwardDetail_Click" ID="btnViewAwardDetail" CssClass="btn btn-sm btn-primary" runat="server" />
															<asp:Button Text="<%$Resources:SHOWAWARDTYPES %>" OnClick="btnShowAwardType_Click" ID="btnShowAwardType" CssClass="btn btn-sm btn-warning" runat="server" />
															<asp:Button Text="<%$Resources:VOIDBUCKETAWARD %>" OnClick="btnVoidBucketAward_Click" ID="btnVoidAward" CssClass="btn btn-sm btn-danger" runat="server" />
														</div>
													</div>
												</asp:Panel>
											</div>
										</div>

										<asp:Panel ID="pnlBucketAward" runat="server" Width="100%">				       
																			 														
									     <div class="row align-items-center p-1">
																<div class="col-4">
																	<strong><%=Localize("VIEWBUCKETAWARDNOTASSIGNEDTOPLAYER") %></strong>
																</div>
																<div class="col-1">
																	<asp:CheckBox ID="chkBucketActive" Checked="True" runat="server" Text="<%$Resources:ACTIVE %>" AutoPostBack="true"
																		OnCheckedChanged="chkBucketActive_CheckedChanged" />
																</div>

																
															</div>
											<div class="row align-items-center p-1">
												<div class="col-2">
																	<asp:ListBox ID="lstPropertyAwardType" runat="server" SelectionMode="Multiple" Height="0%" CssClass="border-0 form-control form-control-sm" Width="0%" />
																</div>
																<div class="col-2">
																	<asp:ListBox ID="lstBucketsAwardType" runat="server" SelectionMode="Multiple" Height="0%" CssClass="border-0 form-control form-control-sm" Width="0%" />
																</div>
																<div class="col-3">
																	<asp:TextBox ID="txtFilterAwardType" runat="server"
																		placeholder="<%$Resources:SEARCHAWARDBYNAME %>" TextMode="Search" autocomplete="off" CssClass="form-control form-control-sm">
																	</asp:TextBox>
																</div>
																<div class="col-1 text-right" runat="server" id="dvFilterLabel">
																	<asp:Label ID="lblPrivate" runat="server" Font-Bold="true"><%= Localize("PRIVATE") %></asp:Label>
																</div>
																<div class="col-2" runat="server" id="dvPrivateFilter" visible="false">
																	<asp:DropDownList ID="ddlIsPrivate" runat="server" CssClass="form-control form-control-sm">
																		<asp:ListItem Value="-1" Text="<%$Resources:All %>"></asp:ListItem>
																		<asp:ListItem Value="1" Text="<%$Resources:Global,Yes %>"></asp:ListItem>
																		<asp:ListItem Value="0" Text="<%$Resources:Global,No %>"></asp:ListItem>
																	</asp:DropDownList>
																</div>
																<div class="col">
																	<asp:Button ID="btnGetResultAwardType" OnClientClick="ShowWaitAnimation();" runat="server" CssClass="btn btn-sm btn-info"
																		OnClick="btnGetResultAwardType_Click" Text="<%$Resources:SEARCHBUTTONTEXT %>"></asp:Button>
																</div>
										    </div>
									     <div class="row form-group">
										   <div class="col-12 col-md-12 text-center text-info" id="pageSpinner" style="display: none">
												<span class="spinner-border spinner-border-sm" style="width: 3rem; height: 3rem;"></span>
										   </div>
										 </div>
										 <div id="divwdgBucketAward" class="row p-1">
																<div class="table-responsive p-0 gridview">
																	<asp:GridView runat="server" ID="wdgBucketAward" AllowSorting="true" ShowHeaderWhenEmpty="true" AutoGenerateColumns="False" PageSize="10" PagerSettings-Visible="True" PagerSettings-Mode="Numeric" PagerSettings-PageButtonCount="10" DataKeyNames="ID,BucketViewID" Width="100%" GridLines="None" PagerStyle-CssClass="pagination-ys" CssClass="table table-head-fixed text-nowrap" HeaderStyle-CssClass="GVFixedHeader"
																		OnSelectedIndexChanged="wdgBucketAward_SelectedIndexChanged"
																		OnPageIndexChanged="wdgBucketAward_PageIndexChanged" OnPageIndexChanging="wdgBucketAward_PageIndexChanging" OnRowDataBound="wdgBucketAward_RowDataBound" AllowPaging="true">
																		<EmptyDataTemplate>
																			<div class="row">
																				<div class="col text-center">
																					<label class="text-danger font-weight-bold"><%= Localize("NO_BUCKET_AWARDS_AVAILABLE") %></label>
																				</div>
																			</div>
																		</EmptyDataTemplate>
																		<Columns>
																			<asp:TemplateField HeaderStyle-Width="12%" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center">
																				<HeaderTemplate>
																					<div>
																						<%= Localize("AWARDNAME") %>
																					</div>
																				</HeaderTemplate>
																				<ItemTemplate>
																					<asp:Label ID="lblBucketAwardName" runat="server" ToolTip='<%# DataBinder.Eval(Container.DataItem, "Name").ToString()%>'
																						Text='<%# DataBinder.Eval(Container.DataItem, "Name").ToString()%>'></asp:Label>
																				</ItemTemplate>
																			</asp:TemplateField>

																			<asp:TemplateField HeaderStyle-Width="10%" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center">
																				<HeaderTemplate>
																					<div>
																						<%= Localize("STARTDATE") %>
																					</div>
																					</div>
																				</HeaderTemplate>
																				<ItemTemplate>
																					<asp:Label ID="lblBucketAwardStartDate" runat="server" ToolTip='<%# DataBinder.Eval(Container.DataItem, "StartDate").ToString()%>'
																						Text='<%# FormatDate(DataBinder.Eval(Container.DataItem, "StartDate").ToString())%>'></asp:Label>
																					<asp:HiddenField ID="hdnIsPrivate" runat="server" Value='<%# DataBinder.Eval(Container.DataItem, "IsPrivate").ToString()%>' />
																				</ItemTemplate>
																			</asp:TemplateField>

																			<asp:TemplateField HeaderStyle-Width="10%" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center">
																				<HeaderTemplate>

																					<div>
																						<%= Localize("ENDDATE") %>
																					</div>
																				</HeaderTemplate>
																				<ItemTemplate>
																					<asp:Label ID="lblBucketAwardEndDate" runat="server" ToolTip='<%# DataBinder.Eval(Container.DataItem, "EndDate").ToString()%>'
																						Text='<%# FormatDate(DataBinder.Eval(Container.DataItem, "EndDate").ToString())%>'></asp:Label>
																				</ItemTemplate>
																			</asp:TemplateField>

																			<asp:TemplateField HeaderStyle-Width="8%" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center">
																				<HeaderTemplate>
																					<div>
																						<%= Localize("BUCKET") %>
																					</div>
																				</HeaderTemplate>
																				<ItemTemplate>
																					<asp:Label ID="lblBucketAwardBucketView" runat="server" ToolTip='<%# DataBinder.Eval(Container.DataItem, "BucketView").ToString()%>'
																						Text='<%# DataBinder.Eval(Container.DataItem, "BucketView").ToString()%>'></asp:Label>
																				</ItemTemplate>
																			</asp:TemplateField>

																			<asp:TemplateField HeaderStyle-Width="8%" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center">
																				<HeaderTemplate>
																					<div>
																						<%= Localize("Amount") %>
																					</div>
																				</HeaderTemplate>
																				<ItemTemplate>
																					<asp:Label ID="lblBucketAwardAmount" runat="server" ToolTip='<%# DataBinder.Eval(Container.DataItem, "Amount").ToString()%>'
																						Text='<%# DataBinder.Eval(Container.DataItem, "Amount").ToString()%>'></asp:Label>
																				</ItemTemplate>
																			</asp:TemplateField>

																			<asp:TemplateField HeaderStyle-Width="8%" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center">
																				<HeaderTemplate>
																					<div class="col text-center">
																						<%= Localize("PROPERTY") %>
																					</div>
																				</HeaderTemplate>
																				<ItemTemplate>
																					<asp:Label ID="lblBucketPropertyName" runat="server" ToolTip='<%# DataBinder.Eval(Container.DataItem, "PropertyName").ToString()%>'
																						Text='<%# DataBinder.Eval(Container.DataItem, "PropertyName").ToString()%>'></asp:Label>
																				</ItemTemplate>
																			</asp:TemplateField>

																			<asp:TemplateField HeaderStyle-Width="8%" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center">
																				<HeaderTemplate>
																					<div>
																						<%= Localize("KIOSK") %>
																					</div>
																				</HeaderTemplate>
																				<ItemTemplate>
																					<asp:Label ID="lblBucketIsKiosk" runat="server" ToolTip='<%# DataBinder.Eval(Container.DataItem, "IsKiosk").ToString()%>'
																						Text='<%# DataBinder.Eval(Container.DataItem, "IsKiosk").ToString()%>'></asp:Label>
																				</ItemTemplate>
																			</asp:TemplateField>
																			<asp:TemplateField HeaderStyle-Width="8%" HeaderStyle-CssClass="text-center" ItemStyle-CssClass="text-center">
                                                    <HeaderTemplate>
                                                        <div class="row">
                                                            <div class="col text-center">
                                                                <%= Localize("PRIVATE") %>
                                                            </div>
                                                        </div>
                                                    </HeaderTemplate>
                                                    <ItemTemplate>														                 
														<asp:Label ID="lblPrivate" runat="server" Font-Size="Small"
																						ToolTip='<%# Eval("IsPrivate").ToString() == "Y" ? Globalize("Y") : Globalize("N") %>'>
                                    <%# Eval("IsPrivate").ToString()  == "Y" ? Globalize("Y") : Globalize("N")%>                                                            
																					</asp:Label>													
                                                    </ItemTemplate>
                                                </asp:TemplateField>
																		</Columns>
																	</asp:GridView>
																</div>
															</div>														
										 <div class="card-footer text-right">
											 
															<asp:Button Text="<%$Resources:CANCELANDRETURNTOPLAYERBUCKETAWARD %>" OnClick="btnCancel_Click" ID="btnCancel" CssClass="btn btn-sm btn-secondary" runat="server" />
															<asp:Button Text="<%$Resources:Export %>" OnClick="btnExportBucketAward_Click" ID="btnExportBucketAward" CssClass="btn btn-sm btn-success" runat="server" />
															<asp:Button Text="<%$Resources:ADDBUCKETAWARDTOPLAYER %>" OnClick="btnAddBucketAward_Click" ID="btnAddBucketAward" CssClass="btn btn-info" runat="server" />
														</div>											
										</asp:Panel>
									</div>
									<div class="ig-dialog">
										<ig:WebDialogWindow ID="wdwAwardRestriction" runat="server" Height="320px" Modal="True"
											Width="437px" WindowState="Hidden" InitialLocation="Centered">
											<ContentPane>
												<Template>
												</Template>
											</ContentPane>
											<Header CaptionText="BUCKET AWARD RESTRICTIONS">
											</Header>
											<AutoPostBackFlags WindowStateChange="On" />
										</ig:WebDialogWindow>
									</div>
									<div class="ig-dialog">
										<ig:WebDialogWindow ID="wdwBucketAwardAction" class="openpopheight" runat="server" Height="300px"
											Modal="True" Width="600px" WindowState="Hidden" InitialLocation="Centered">
											<ContentPane>
												<Template>
													<asp:Panel ID="pnlPopupValidation" runat="server" CssClass="grid">
														<div align="center">
															<asp:Label ID="lblError" runat="server" ForeColor="Red"></asp:Label>
														</div>
														<ul style="width: 250px; height: 250px; margin: 0 auto;">
															<asp:Panel runat="server" ID="ValidatePasswordPanel">
																<li><strong>Password:</strong>
																	<asp:Label ID="PasswordRequired" runat="server" ForeColor="Red">*Required</asp:Label></li>
																<li>
																	<asp:TextBox ID="TxtAuthorisationPwd" runat="server" Width="230px" TextMode="Password"></asp:TextBox>
																	<br />
																</li>
															</asp:Panel>
															<asp:Panel runat="server" ID="ValidateReasonPanel">
																<li><strong>Reason:</strong>
																	<asp:Label ID="ReasonRequired" runat="server" ForeColor="Red">*Required</asp:Label></li>
																<li>
																	<asp:DropDownList ID="ddlReason" runat="server" Width="230px" Height="24" DataTextField="Reason"
																		DataValueField="ID">
																	</asp:DropDownList>
																	<br />
																</li>
															</asp:Panel>
															<asp:Panel runat="server" ID="ValidateCommentPanel">
																<li><strong>Comment:</strong>
																	<asp:Label ID="CommentRequired" runat="server" ForeColor="Red">*Required</asp:Label></li>
																<li>
																	<asp:TextBox ID="TxtAuthComment" runat="server" Width="230px" TextMode="MultiLine"
																		Height="100px">
																	</asp:TextBox>
																</li>
															</asp:Panel>
															<li style="width: 80%">
																<br />
																<asp:Button ID="btnPopupOK" CssClass="btn small" runat="server" Width="50" Style="margin-right: 20px;"
																	OnClick="btnPopupOK_Click" Text="Submit" />
																<asp:Button ID="btnPopupCancel" CssClass="btn small" runat="server" Width="50" OnClick="btnPopupCancel_Click"
																	Text="Cancel" />
														</ul>
													</asp:Panel>
													<asp:Panel ID="pnlPopupMessage" runat="server" CssClass="grid">
														<div align="center">
															<br />
															<br />
															<br />
															<asp:Label ID="lblPopupMessage" runat="server"></asp:Label>
															<br />
															<br />
															<br />
															<br />
															<br />
															<br />
															<asp:Button ID="btnPopupClose" CssClass="btn small" runat="server" Width="50" Style="margin-right: 20px;"
																OnClick="btnPopupCancel_Click" Text="OK" />
														</div>
													</asp:Panel>
													<asp:Panel ID="pnlDashboardBucketAward" runat="server">
													</asp:Panel>
												</Template>
											</ContentPane>
											<Header CaptionText="AUTHORIZATION">
											</Header>
											<AutoPostBackFlags WindowStateChange="On" />
										</ig:WebDialogWindow>
									</div>
									<asp:HiddenField runat="server" ID="hdnAction" Value="0" />
									<asp:HiddenField runat="server" ID="hdnBucketAward" Value="0" />
								</ContentTemplate>
								<Triggers>
									<asp:PostBackTrigger ControlID="btnExportPlayerBucketAward" />
									<asp:PostBackTrigger ControlID="btnExportBucketAward" />
								</Triggers>
							</asp:UpdatePanel>
						</div>
					</div>

					<ig:WebExcelExporter runat="server" ID="WebExcelExporter" ExportMode="Download" DownloadName="ExportedData" />
					<uc1:ucMessage ID="ucMessage1" runat="server" OnProceed="btnVoidOk_Click" OnCancel="btnVoidCancel_Click" />
					<div id="awardDetailModalPopup" class="modal fade">
						<div class="modal-dialog">
							<div class="modal-content">
								<div class="modal-header  bg-info">
									<h4 class="modal-title"></h4>
									<button type="button" class="close" data-dismiss="modal" aria-label="Close">
										<span aria-hidden="true">&times;</span>
									</button>
								</div>

								<asp:UpdatePanel runat="server" ID="pnlAwardDetailModalPopup" UpdateMode="Conditional">
									<ContentTemplate>
										<div class="modal-body p-2">
											<div class="row form-group">
												<div class="col col-md">
													<asp:Label ID="lblAwardName" runat="server" Text="<%$Resources:AWARDNAME %>"></asp:Label>
													<asp:TextBox ID="txtAwardName" runat="server" Enabled="false" CssClass="form-control form-control-sm"></asp:TextBox>
												</div>
												<div class="col col-md">
													<asp:Label ID="lblStatus" runat="server" Text="<%$Resources:STATUS %>"></asp:Label>
													<asp:TextBox ID="txtStatus" runat="server" Enabled="false" CssClass="form-control form-control-sm"></asp:TextBox>
												</div>												
											</div>
											<div class="row form-group">
												<div class="col col-md">
													<asp:Label ID="lblStartDate" runat="server" Text="<%$Resources:STARTDATE %>"></asp:Label>
													<asp:TextBox ID="txtStartDate" runat="server" Enabled="false" CssClass="form-control form-control-sm"></asp:TextBox>
												</div>
												<div class="col col-md">
													<asp:Label ID="lblEndDate" runat="server" Text="<%$Resources:ENDDATE %>"></asp:Label>
													<asp:TextBox ID="txtEndDate" runat="server" Enabled="false" CssClass="form-control form-control-sm"></asp:TextBox>
												</div>
											</div>

											<div class="row form-group">
												<div class="col col-md">
													<asp:Label ID="lblIssuedAmount" runat="server" Text="<%$Resources:ISSUEDAMOUNT %>"></asp:Label>
													<asp:TextBox ID="txtIssuedAmount" runat="server" Enabled="false" CssClass="form-control form-control-sm"></asp:TextBox>
												</div>
												<div class="col col-md">
													<asp:Label ID="lblUserId" runat="server" Font-Bold="true" Text="<%$Resources:USERID %>"></asp:Label>
													<asp:TextBox ID="txtUserId" runat="server" Enabled="false" CssClass="form-control form-control-sm"></asp:TextBox>
												</div>
											</div>

											<div class="row form-group">
												<div class="col col-md">
													<asp:Label ID="lblRedeemedAmount" runat="server" Text="<%$Resources:REDEEMEDAMOUNT %>"></asp:Label>
													<asp:TextBox ID="txtRedeemedAmount" runat="server" Enabled="false" CssClass="form-control form-control-sm"></asp:TextBox>
												</div>
												<div class="col col-md">
													<asp:Label ID="lblRedeemedDate" runat="server" Text="<%$Resources:REDEEMEDDATE %>"></asp:Label>
													<asp:TextBox ID="txtRedeemedDate" runat="server" Enabled="false" CssClass="form-control form-control-sm"></asp:TextBox>
												</div>
											</div>

											<div class="row form-group">
												<div class="col col-md">
													<asp:Label ID="lblRedeemedProperty" runat="server" Text="<%$Resources:REDEEMEDPROPERTY %>"></asp:Label>
													<asp:TextBox ID="txtRedeemedProperty" runat="server" Enabled="false" CssClass="form-control form-control-sm"></asp:TextBox>
												</div>
												<div class="col col-md">
													<asp:Label ID="lblRedeemedLocation" runat="server" Text="<%$Resources:REDEEMEDLOCATION %>"></asp:Label>
													<asp:TextBox ID="txtRedeemedLocation" runat="server" Enabled="false" CssClass="form-control form-control-sm"></asp:TextBox>
												</div>
											</div>
											<div class="row form-group">
												<div class="col col-md">
													<asp:Label ID="lblAvailAmount" runat="server" Text="<%$Resources:AVAILABLEAMOUNT %>"></asp:Label>
													<asp:TextBox ID="txtAvailAmount" runat="server" Enabled="false" CssClass="form-control form-control-sm"></asp:TextBox>
												</div>
												<div class="col col-md">
													<asp:Label ID="lblVoidedDate" runat="server" Text="<%$Resources:VOIDEDDATE %>"></asp:Label>
													<asp:TextBox ID="txtVoidedDate" runat="server" Enabled="false" CssClass="form-control form-control-sm"></asp:TextBox>
												</div>
											</div>
											<div class="row form-group">
												<div class="col col-md-6">
													<asp:Label ID="lblPrivateField" runat="server" Text="<%$Resources:PRIVATE %>"></asp:Label>
													<asp:TextBox ID="txtPrivateField" runat="server" Enabled="false" CssClass="form-control form-control-sm"></asp:TextBox>
												</div>												
											</div>
											<div class="row form-group">
												<div class="col col-md">
													<asp:Label ID="lblProperty" runat="server" Text="<%$Resources:Property %>"></asp:Label>
													<asp:TextBox ID="txtAreaProperty" runat="server" Enabled="false" TextMode="MultiLine" CssClass="form-control form-control-sm"></asp:TextBox>

												</div>
												<div class="col col-md">
													<asp:Label ID="lblMemo" runat="server" Font-Bold="true" Text="<%$Resources:MEMO %>"></asp:Label>
													<asp:TextBox ID="txtAreaMemo" runat="server" Enabled="false" TextMode="MultiLine" CssClass="form-control form-control-sm"></asp:TextBox>
												</div>
											</div>
											<div class="row form-group">
												<div class="col col-md">
													<asp:Label ID="lblDisclaimer" runat="server" Text="<%$Resources:DISCLAIMER %>"></asp:Label>
													<asp:TextBox ID="txtDisclaimer" runat="server" Enabled="false" TextMode="MultiLine" CssClass="form-control form-control-sm"></asp:TextBox>
												</div>
											</div>
										</div>
									</ContentTemplate>
								</asp:UpdatePanel>
							</div>
						</div>
					</div>

					<div id="dvAwardRestriction" class="modal fade">
						<div class="modal-dialog">
							<div class="modal-content">
								<div class="modal-header bg-info">
									<h4 class="modal-title">BUCKET AWARD RESTRICTIONS</h4>
									<button type="button" class="close" data-dismiss="modal" aria-label="Close">
										<span aria-hidden="true">&times;</span>
									</button>
								</div>
								<div class="modal-body p-2">
									<asp:UpdatePanel runat="server" ID="pnlRestriction" UpdateMode="Conditional">
										<ContentTemplate>
											<ig:WebDataGrid ID="wdgRestriction" runat="server" Width="96%" Height="320" border="0"
												cellpadding="0" StyleSetName="Default" initialdatabinddepth="-1" DataKeyFields="BlackOutName"
												key="BlackOutName" autogeneratebands="False" AutoGenerateColumns="False" EnableDataViewState="True" Style="margin-left: 10px; margin-top: 10px;">
												<Columns>
													<ig:BoundDataField DataFieldName="BlackOutName" Key="BlackOutName">
														<Header Text="Exclusion Name"></Header>
													</ig:BoundDataField>
													<ig:BoundDataField DataFieldName="DateRange" Key="DateRange">
														<Header Text="Description"></Header>
													</ig:BoundDataField>
												</Columns>
												<Behaviors>
													<ig:Activation Enabled="true" />
													<ig:Filtering EnableInheritance="True">
													</ig:Filtering>
													<ig:Selection CellClickAction="Row" RowSelectType="Single">
														<SelectionClientEvents />
													</ig:Selection>
												</Behaviors>
											</ig:WebDataGrid>
										</ContentTemplate>
									</asp:UpdatePanel>
								</div>
							</div>
						</div>
					</div>
				</div>
			</div>
		</div>



	</div>




	<script type="text/javascript">

		function showModalPopup(type, title, msg) {
			if (type == 'restriction') {
				$("#dvAwardRestriction .modal-title").html(title);
				$("#dvAwardRestriction").modal({ backdrop: 'static', keyboard: false });
			}
			else {
				$("#awardDetailModalPopup .modal-title").html(title);
				$("#awardDetailModalPopup").modal({ backdrop: 'static', keyboard: false });
				// $('#awardDetailModalPopup').modal('hide');
			}
		}

		function ShowAlertModalPopup(type, title, msg) {
			$("#dvSuccessCommonModalPopup .modal-title").html(title);
			$("#dvSuccessCommonModalPopup .modal-body").html(msg);
			$("#dvSuccessCommonModalPopup").modal({ backdrop: 'static', keyboard: false });
		}

		var prm = Sys.WebForms.PageRequestManager.getInstance();
		if (prm != null) {
			prm.add_endRequest(function (sender, e) {
				if (sender._postBackSettings.panelsToUpdate != null) {
					$('.ig-dialog .ig_Header').addClass('bg-color');
				}
			});
		};
	</script>
</asp:Content>
