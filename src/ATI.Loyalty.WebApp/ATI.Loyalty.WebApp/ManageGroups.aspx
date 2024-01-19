<%@ Page Title="" Language="C#" MasterPageFile="~/ATI.Loyalty.WebApp.Master" EnableEventValidation="false" ValidateRequest="false" AutoEventWireup="true" CodeBehind="ManageGroups.aspx.cs" Inherits="ATI.Loyalty.WebApp.ManageGroups" %>

<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
	Namespace="Infragistics.Web.UI.GridControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
	Namespace="Infragistics.Web.UI.LayoutControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
	Namespace="Infragistics.Web.UI.ListControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
	Namespace="Infragistics.Web.UI.EditorControls" TagPrefix="ig" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">

	<!-- Bootstrap 4 -->
	<script type="text/javascript" src="Themes/plugins/bootstrap/js/bootstrap.bundle.min.js"></script>

	<style type="text/css">
		.sameButtonSize {
			width: 85px;
		}

		.sameButtonSize1 {
			width: 135px;
		}
	</style>
	<script type="text/javascript">

		function initDropDown(sender, args) {
			$(sender.get_element()).find('input.igdd_ValueDisplay').on('focus', function () {
				this.blur();
			});
		}

		function PointMultiplierPopup() {

			launchWindow('#dialog1', 'pointmultiplier_popup.aspx?Child=0', 'Multiplier', 1);
		}

		function PopDialog(id) {
			//Get the screen height and width
			var maskHeight = $(document).height();
			var maskWidth = $(window).width();

			//Set heigth and width to mask to fill up the whole screen
			$('#mask').css({ 'width': maskWidth, 'height': maskHeight });

			//transition effect		
			$('#mask').fadeIn(1000);
			$('#mask').fadeTo("slow", 0.5);

			//Get the window height and width
			var winH = $(window).height();
			var winW = $(window).width();

			//Set the popup window to center
			$(id).css('top', (winH + 90) / 2 - $(id).height());
			$(id).css('left', winW / 2 - $(id).width() / 2);

			//transition effect
			$(id).fadeIn(2000);
		}

		function dismissPop() {
			$('#mask').hide();
			$('.window').hide();
		}

		function ResetControls(controlId) {
			$(controlId).find('span').html("");
			$(controlId).find('input[type="text"]').val("");
			$(controlId).find('input[type="radio"]').removeAttr('checked');
			$(controlId).find('input[type="checkbox"]').removeAttr('checked');
		}

		function CheckBoxListVisibilityToggler(ddl, chkBoxLst) {
			var value = $('#' + ddl.id).val();
			var chkList = document.getElementById(chkBoxLst);
			if (chkList) {
				if (value == 1) {
					$(chkList).hide();
				} else {
					$(chkList).show();
				}
			}
		}

		function allowOnlyNumber(evt) {
			evt = (evt) ? evt : window.event;
			var charCode = (evt.which) ? evt.which : evt.keyCode;
			if (charCode > 31 && (charCode < 48 || charCode > 57) && (charCode < 96 || charCode > 105)) {
				return false;
			}
			return true;
		}

		function isNumber() {
			$('.numeric').keydown(function (event) {
				// Allow special chars + arrows 

				if (event.keyCode == 46 || event.keyCode == 8 || event.keyCode == 9
					|| event.keyCode == 27 || event.keyCode == 13 || event.keyCode == 190 || event.keyCode == 110
					|| (event.keyCode == 65 && event.ctrlKey === true)
					|| (event.keyCode >= 35 && event.keyCode <= 39)) {
					return;
				}
				else {
					// If it's not a number stop the keypress
					if (event.shiftKey || (event.keyCode < 48 || event.keyCode > 57) && (event.keyCode < 96 || event.keyCode > 105)) {
						event.preventDefault();
					}

				}
			});
			$(".numeric").bind("paste", function (e) {
				return false;
			});
			$(".numeric").bind("drop", function (e) {
				return false;
			});
		}

		$(document).ready(function () {
			isNumber();
		});


		function SearchList() {

			var selectionEl = document.getElementById('<%= lstGroups.ClientID %>');
			var tb = document.getElementById('<%= txtFilter.ClientID %>');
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

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

	<div class="row">
		<div class="col-12 col-md-12 col-sm-12">
			<div class="card card-outline card-info">
				<div class="card-header">
					<h3 class="card-title"><%= Localize("Group_Type") %></h3>
					<div class="card-tools">
						<button type="button" class="btn btn-tool" data-card-widget="maximize">
							<i class="fas fa-expand"></i>
						</button>
					</div>
				</div>

				<div class="card-body">
					<div class="row form-group">
						<div class="col-3">
							<asp:DropDownList ID="ddlStatus" runat="server" CssClass="form-control form-control-sm" OnSelectedIndexChanged="ddlStatus_SelectedIndexChanged" AutoPostBack="true">
								<asp:ListItem Text="<%$Resources:Global, All %>" Value="All" Selected="true"></asp:ListItem>
								<asp:ListItem Text="<%$Resources:Global, Active %>" Value="Active"></asp:ListItem>
								<asp:ListItem Text="<%$Resources:Global, InActive %>" Value="Inactive"></asp:ListItem>
							</asp:DropDownList>
							<asp:TextBox ID="txtFilter" TextMode="Search" onkeyup="SearchList()" onsearch="SearchList()" runat="server" placeholder="<%$Resources:Global, Search %>"
								CssClass="form-control form-control-sm mt-1"></asp:TextBox>
							<asp:ListBox ID="lstGroups" runat="server" CssClass="form-control form-control-sm" AutoPostBack="True"
								Style="height: 92%; border-top: none;" OnSelectedIndexChanged="lstGroups_SelectedIndexChanged"></asp:ListBox>
						</div>

						<div class="col-9">
							<div class="card">
								<div class="card-header">
									<div class="card-tools p-3">
										<asp:LinkButton ID="btnAddGroup" runat="server" CssClass="btn btn-tool bg-info" ToolTip="<%$Resources:Add_Group %>" OnClick="btnAddGroupType_Click">
                                            <i class="fa fa-plus"></i>     
										</asp:LinkButton>
									</div>
								</div>

								<div class="card-body" style="min-height: 500px;">

									<asp:Panel ID="pnlControl" runat="server">
										<asp:UpdatePanel runat="server" ID="UpdatePanel1" UpdateMode="Conditional">
											<ContentTemplate>
												<div class="row">
													<div class="form-group col-4 col-md-4" id="dvGroupId" runat="server" visible="false">
														<asp:Label ID="lblGroupId" runat="server" Text="<%$Resources:Group_ID %>"></asp:Label>
														<asp:TextBox ID="txtGroupId" runat="server" ReadOnly="true" Enabled="false" CssClass="form-control form-control-sm"></asp:TextBox>
													</div>
												</div>
												<div class="row">
													<div class="form-group col-4 col-md-4">
														<asp:Label ID="lblName" runat="server" Text="<%$Resources:Global, Name %>"></asp:Label>
														<asp:TextBox ID="txtGroupName" runat="server" CssClass="form-control form-control-sm"></asp:TextBox>
													</div>
													<div class="form-group col-4 col-md-4">
														<asp:Label ID="Label1" runat="server" Text="<%$Resources:Global, Property %>"></asp:Label>
														<asp:DropDownList runat="server" ID="ddlProperty" CssClass="form-control form-control-sm searchable" multiple="true" SelectionMode="Multiple"></asp:DropDownList>
													</div>
													<div class="form-group col-4 col-md-4 form-check mt-3">
														<asp:CheckBox ID="chkGroupActive" Checked="false" runat="server" Text="<%$Resources:Global, Active %>" />
													</div>
												</div>

												<div class="row">
													<div class="form-group col-4 col-md-4">
														<asp:Label ID="Label4" runat="server" Text="<%$Resources:Global, Description%>"></asp:Label>
														<asp:TextBox ID="txtGroupDiscription" runat="server" CssClass="form-control form-control-sm" TextMode="MultiLine"></asp:TextBox>
													</div>
													<div class="form-group col-2 col-md-2">
														<span><%= Localize("Start_Date") %></span>
														<div class="input-group date datePicker" id="eventStartDate" data-target-input="nearest">
															<asp:TextBox ID="txtGroupFromDate" runat="server" CssClass="form-control form-control-sm datetimepicker-input" MaxLength="10" AutoPostBack="false" data-target="#eventStartDate" />
															<div class="input-group-append" data-target="#eventStartDate" data-toggle="datetimepicker">
																<div class="input-group-text"><i class="fa fa-calendar"></i></div>
															</div>
														</div>
													</div>
													<div class="form-group col-2 col-md-2">
														<span><%= Localize("End_Date") %></span>
														<div class="input-group date datePicker" id="eventEndDate" data-target-input="nearest">
															<asp:TextBox ID="txtGroupToDate" runat="server" CssClass="form-control form-control-sm datetimepicker-input" MaxLength="10" AutoPostBack="false" data-target="#eventEndDate" onblur="javascript:SetEndTime(this.value)" />
															<div class="input-group-append" data-target="#eventEndDate" data-toggle="datetimepicker">
																<div class="input-group-text"><i class="fa fa-calendar"></i></div>
															</div>
														</div>
													</div>
												</div>

												<div class="row form-group">
													<div class="col-4 col-md-4">
														<asp:Label ID="Label5" runat="server" Text="<%$Resources:Group_Members %>"></asp:Label>
														<asp:UpdatePanel ID="updplListCount" runat="server" UpdateMode="Conditional">
															<ContentTemplate>
																<asp:TextBox ID="lblPlayerCount" CssClass="form-control form-control-sm" ReadOnly="true" Enabled="false" runat="server" Text="0"></asp:TextBox>
															</ContentTemplate>
														</asp:UpdatePanel>
													</div>
													<div class="col-2 col-md-2">
														<asp:Label ID="Label6" runat="server" Text="<%$Resources:Multiplier %>"></asp:Label><br />
														<asp:Label ID="lblPointMultiplier" runat="server" CssClass="text-center" Text="<%$Resources:None %>"></asp:Label>
													</div>
													<div class="col-3 col-md-3 mt-3 pt-1">
														<asp:Button ID="btnPlayerList" runat="server" CssClass="btn btn-sm btn-primary sameButtonSize1" Text="<%$Resources:View_Players_List %>" OnClick="btnPlayerList_Click" Enabled="false" />
													</div>
												</div>

												<div class="row">
													<div class="form-group col-4 col-md-4">
														<span><%= Localize("Import_Players") %></span>
														<asp:FileUpload runat="server" ID="fuAddAccessList" CssClass="form-control form-control-sm" />
													</div>
													<div class="form-group col-2 col-md-2 mt-3 pt-1">
														<asp:Button ID="imgBtnAccessListSave" runat="server" Text="<%$Resources:Global, Save %>" CssClass="btn btn-sm btn-success sameButtonSize" OnClick="imgBtnAccessListSave_OnClick" />
													</div>
													<div class="form-group col-3 col-md-3 mt-3 pt-1">
														<asp:Button ID="btnClear" runat="server" Text="<%$Resources:Clear_Invitation_List %>" ToolTip="aa" CssClass="btn btn-sm btn-danger sameButtonSize1" OnClientClick="AlertModalPopup('CLEAR INVITATION LIST');" />
													</div>
												</div>

												<div class="row">
													<div class="form-group col-4 col-md-4">
														<span><%= Localize("Add_Player_Invitation_List") %></span>
														<asp:TextBox runat="server" ID="txtPlayerId" CssClass="form-control form-control-sm" Text="" PlaceHolder="<%$Resources:Player_ID %>" AutoCompleteType="Disabled" />
														<asp:Label ID="lblPlayerName" CssClass="text-bold" runat="server" Visible="false"></asp:Label>
													</div>

													<div class="form-group col-2 col-md-2 mt-3 pt-1" style="display: none;">
														<asp:LinkButton runat="server" ID="lnkPlayerSearch" CssClass="btn btn-sm btn-info"><i class="fa fa-search" title="Search"></i></asp:LinkButton>
													</div>

													<div class="form-group col-3 col-md-3 mt-3 pt-1">
														<asp:Button ID="imgBtnAddPlayerSave" OnClick="imgBtnAddPlayerSave_OnClick" runat="server"
															Text="<%$Resources:Add_Player %>" CssClass="btn btn-sm btn-primary sameButtonSize" />
													</div>
												</div>

												<div class="row">
													<div class="form-group col-4 col-md-4">
														<span><%= Localize("Find_Player_Invitation_List") %></span>
														<asp:TextBox runat="server" ID="txtFindPlayerId" CssClass="form-control form-control-sm" Text="" PlaceHolder="<%$Resources:Player_ID %>" AutoCompleteType="Disabled" />
													</div>
													<div class="form-group col-3 col-md-3 mt-3 pt-1">
														<asp:Button ID="imgBtnFindPlayers" OnClick="imgBtnFindPlayers_OnClick" Text="<%$Resources:Find %>" runat="server" CssClass="btn btn-sm btn-primary sameButtonSize" />
													</div>
												</div>

												<div class="row">
													<div class="form-group col-12 col-md-12 text-center">
														<asp:Label ID="lblGroupErrorMsg" ForeColor="Red" runat="server"></asp:Label>
													</div>
												</div>
											</ContentTemplate>
											<Triggers>
												<asp:PostBackTrigger ControlID="imgBtnAccessListSave" />
											</Triggers>
										</asp:UpdatePanel>
									</asp:Panel>
								</div>

								<div class="card-footer text-right">
									<asp:Button ID="btnPointMultiplier" runat="server" CssClass="btn btn-sm btn-success" Text="Multiplier"
										OnClick="btnPointMultiplier_Click" />
									<asp:Button ID="btnCancel" runat="server" CssClass="btn btn-sm btn-secondary" Text="<%$Resources:Global, Cancel %>"
										OnClick="btnCancel_Click" />
									<asp:Button ID="btnSave" runat="server" CssClass="btn btn-sm btn-info" Text="<%$Resources:Global, Save %>"
										OnClick="btnSave_Click" />
								</div>
							</div>
						</div>
					</div>
				</div>
			</div>
		</div>
	</div>

	<div id="divPointMultiplierPopup" class="modal fade">
		<div class="modal-dialog">
			<div class="modal-content">
				<div class="modal-header bg-info">
					<h4 class="modal-title"><%= Localize("Multiplier") %></h4>
					<button type="button" class="close" data-dismiss="modal" aria-label="Close">
						<span aria-hidden="true">&times;</span>
					</button>
				</div>
				<asp:UpdatePanel runat="server" ID="pnlPointMultiplier" UpdateMode="Conditional">
					<ContentTemplate>
						<div class="modal-body">
							<div class="row form-group">
								<div class="col-5 col-md-5">
									<asp:Label ID="lblPointName" runat="server" Text="<%$Resources:Global, Name%>"></asp:Label>
									<asp:TextBox ID="txtPointName" CssClass="form-control form-control-sm" runat="server" Enabled="false"></asp:TextBox>
								</div>
								<div class="col-5 col-md-5">
									<asp:Label ID="lblPointDescription" runat="server" Text="<%$Resources:Global, Description%>"></asp:Label>
									<asp:TextBox ID="txtPointDescription" CssClass="form-control form-control-sm" TextMode="MultiLine" runat="server" Enabled="false"></asp:TextBox>
								</div>
								<div class="col-2 col-md-2 form-check mt-3">
									<asp:CheckBox ID="chkPointName" Checked="false" runat="server" Text="<%$Resources:Global, Active %>" />
								</div>
							</div>
							<div class="row form-group">
								<div class="col-5 col-md-5">
									<asp:Label ID="lblBasis" runat="server" Text="<%$Resources:Basis %>"></asp:Label>
									<asp:TextBox ID="txtBasis" MaxLength="5" runat="server" CssClass="form-control form-control-sm numeric"></asp:TextBox>

								</div>
								<div class="col-5 col-md-5">
									<asp:Label ID="lblFactor" runat="server" Text="<%$Resources:Factor %>"></asp:Label>
									<asp:TextBox ID="txtFactor" MaxLength="5" runat="server" CssClass="form-control form-control-sm numeric"></asp:TextBox>
								</div>
							</div>
							<div class="row form-group">
								<div class="col-12 col-md-12 text-center">
									<asp:Label ID="lblErrorMessage" runat="server"></asp:Label>
								</div>
							</div>

							<div class="card-footer text-right">
								<asp:Button ID="btnPointCancel" runat="server" CssClass="btn btn-sm btn-secondary" Text="<%$Resources:Global, Cancel %>"
									OnClick="btnPointCancel_Click" />
								<asp:Button ID="btnPointSave" runat="server" CssClass="btn btn-sm btn-info" Text="<%$Resources:Global, Save %>"
									OnClick="btnPointSave_Click" />
							</div>
						</div>
					</ContentTemplate>
				</asp:UpdatePanel>
			</div>
		</div>
	</div>

	<div id="divPlayerListPopup" class="modal fade">
		<div class="modal-dialog">
			<div class="modal-content">
				<div class="modal-header bg-info">
					<h4 class="modal-title"><%= Localize("Player_List") %></h4>
					<button type="button" class="close" data-dismiss="modal" aria-label="Close">
						<span aria-hidden="true">&times;</span>
					</button>
				</div>
				<asp:UpdatePanel runat="server" ID="pnlPlyerListPopup" UpdateMode="Conditional">
					<ContentTemplate>
						<div class="modal-body">
							<div class="row">
								<div class="form-group col-12 col-md-12">
									<ig:WebDataGrid ID="wdgPlayerList" runat="server" Width="97%" Height="300px" AutoGenerateColumns="False"
										Border="1" key="pdID" StyleSetName="Default">
										<Columns>
											<ig:BoundDataField DataFieldName="PlayerID" Width="20%" Key="HostName">
												<Header Text="<%$Resources:Player_ID %>"></Header>
											</ig:BoundDataField>
											<ig:BoundDataField DataFieldName="UniversalPlayerID" Width="23%" Key="UniversalPlayerID">
												<Header Text="<%$Resources:Universal_Player_ID %>"></Header>
											</ig:BoundDataField>
											<ig:BoundDataField DataFieldName="FirstName" Width="23%" Key="FirstName">
												<Header Text="<%$Resources:First_Name %>"></Header>
											</ig:BoundDataField>
											<ig:BoundDataField DataFieldName="LastName" Width="24%" Key="LastName">
												<Header Text="<%$Resources:Last_Name %>"></Header>
											</ig:BoundDataField>
										</Columns>
										<Behaviors>
											<ig:Filtering>
											</ig:Filtering>
										</Behaviors>
									</ig:WebDataGrid>
								</div>
							</div>
							<div class="card-footer text-right">
								<asp:Button ID="btnClose" runat="server" CssClass="btn btn-sm btn-secondary" Text="<%$Resources:Global, Close %>" OnClick="btnClose_Click" />
							</div>
						</div>
					</ContentTemplate>
				</asp:UpdatePanel>
			</div>
		</div>
	</div>

	<%-- Alert model popup --%>
	<div id="divAlertModalPopup" class="modal fade">
		<div class="modal-dialog">
			<div class="modal-content">
				<div class="modal-header bg-info">
					<h4 class="modal-title"></h4>
					<button type="button" class="close" data-dismiss="modal" aria-label="Close">
						<span aria-hidden="true">&times;</span>
					</button>
				</div>
				<div class="modal-body">
					<div class="row">
						<div class="col-12 text-center">
							<span><%= Localize("ARE_YOU_SURE_CLEAR_LIST") %></span>
						</div>
					</div>
					<div class="row pt-2">
						<div class="col-12 text-center">
							<asp:Button ID="imgBtnClearInvitationList" OnClick="imgBtnClearInvitationList_OnClick"
								runat="server" CssClass="btn btn-success" Text="<%$Resources:Global, Ok %>" />
							<asp:Button ID="ImageButton5" runat="server" data-dismiss="modal"
								CssClass="GoLeft btn btn-secondary" Text="<%$Resources:Global, Cancel %>" />
						</div>
					</div>
				</div>
			</div>
		</div>
	</div>

	<asp:HiddenField ID="hidID" runat="server" />
	<asp:HiddenField ID="hidActiveFilter" runat="server" />
	<asp:HiddenField ID="hdnSelectedBucket" runat="server" ClientIDMode="Static" />

	<script type="text/javascript">

		function AlertModalPopup(title) {
			$("#divAlertModalPopup .modal-title").html(title);
			$("#divAlertModalPopup").modal({ backdrop: 'static', keyboard: false });
		}

		function HideModelPopUp(divId) {
			parent.hideModalPopup(divId);
		}

		function LaunchPlayerListPopUp(title) {
			$("#divPlayerListPopup .modal-title").html(title);
			$("#divPlayerListPopup").modal({ backdrop: 'static', keyboard: false });
		}

		function LaunchPointMultiplierPopUp() {			
			$("#divPointMultiplierPopup").modal({ backdrop: 'static', keyboard: false });
		}


		$(function () {
			$("#ctl00_ContentPlaceHolder1_ddlProperty").change(function () {
				$('#hdnSelectedBucket').val($(this).val())
			});
		});


		$(document).ready(function () {
			if ($('#hdnSelectedBucket').val() != '') {
				var selectedBuckets = $('#hdnSelectedBucket').val().split(',');
				console.log(selectedBuckets);
				if (selectedBuckets != '') {
					$("#ctl00_ContentPlaceHolder1_ddlProperty").val(selectedBuckets).trigger('change');
				}
			}
			else {
				$("#ctl00_ContentPlaceHolder1_ddlProperty").val('').trigger('change');
			}
		});

	</script>

</asp:Content>
