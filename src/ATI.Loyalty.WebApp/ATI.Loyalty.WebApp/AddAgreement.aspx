<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="AddAgreement.aspx.cs" Inherits="ATI.Loyalty.WebApp.AddAgreement" EnableEventValidation="false" EnableViewState="true" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
	Namespace="Infragistics.Web.UI.GridControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
	Namespace="Infragistics.Web.UI.ListControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics35.Web.v11.2" Namespace="Infragistics.Web.UI.GridControls"
	TagPrefix="ig" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
	Namespace="Infragistics.Web.UI.LayoutControls" TagPrefix="ig" %>
<%@ Register Assembly="Infragistics35.Web.v11.2, Version=11.2.20112.2225, Culture=neutral, PublicKeyToken=7dd5c3163f2cd0cb"
	Namespace="Infragistics.Web.UI.EditorControls" TagPrefix="ig" %>
<%@ Register Src="~/MessageControls/ucMessage.ascx" TagName="Message" TagPrefix="uc" %>


<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
	<title></title>
	<link href="Themes/google-font.css" rel="stylesheet" />
	<link href="Themes/plugins/fontawesome-free/css/all.min.css" rel="stylesheet" />
	<link href="Themes/plugins/tempusdominus-bootstrap-4/css/tempusdominus-bootstrap-4.min.css" rel="stylesheet" />
	<link href="Themes/dist/css/adminlte.min.css" rel="stylesheet" />
	<link href="Themes/plugins/daterangepicker/daterangepicker.css" rel="stylesheet" />
	<link href="Themes/plugins/jqvmap/jqvmap.min.css" rel="stylesheet" />

	<link href="Themes/plugins/select2/css/select2.min.css" rel="stylesheet" />
	<link href="Themes/plugins/select2-bootstrap4-theme/select2-bootstrap4.min.css" rel="stylesheet" />
	<link href="Themes/custom.css" rel="stylesheet" />

	<!-- jQuery -->
	<script type="text/javascript" src="Themes/plugins/jquery/jquery.min.js"></script>
	<!-- jQuery UI 1.11.4 -->
	<script type="text/javascript" src="Themes/plugins/jquery-ui/jquery-ui.min.js"></script>


	<script src="JS/jquery.maskedinput.js" type="text/javascript"></script>

	<script type="text/javascript">

		function SuccessMessage(msg, redirection) {
			var maskHeight = $(document).height();
			var maskWidth = $(window).width();
			$('#mask').css({ 'width': maskWidth, 'height': maskHeight });
			$('#mask').fadeIn(1000);
			$('#mask').fadeTo("slow", 0.5);

			document.getElementById('dvDilog').style.display = 'block';
			document.getElementById('messagearea').innerHTML = msg;
		}

		function Close() {
			$("#dvDilog").hide();
			$("#messagearea").text('');
			$("#mask").hide();
		}

		function disableSpeceficDateValidator() {
			document.getElementById('dvProgress').style.display = "block";
			ValidatorEnable(document.getElementById("reqArrivalTime"), false);
			ValidatorEnable(document.getElementById("reqStartDate"), false);
			ValidatorEnable(document.getElementById("reqDepartTime"), false);
			ValidatorEnable(document.getElementById("reqEndDate"), false);
		}

		function updateProgress(num1) {
			document.getElementById('dvProgress').style.top = num1 + "px";
		}

		window.addEventListener('scroll', function () {
			var top = window.scrollY + ($(window).height() / 2);
			updateProgress(top);
		});

		$(document).on("submit", function () {
			$.each(Page_Validators, function (i, v) {
				var strControlToValidateID = v.controltovalidate;
				var $controlToValidate = $("#" + strControlToValidateID);
				var arrInvalidControls = new Array(); //collection of all invalid field ids for later
				if (!v.isvalid) {
					$controlToValidate.css("border-color", "#D00"); //manually set border-color per OP's question
					$controlToValidate.focus(); /*set focus to top-most invalid field on error, or you can use the v.focusOnError property to check if validator has this set (string "t" if true), but I don't want to have to set this every time*/
					arrInvalidControls.push(strControlToValidateID);  //collect all invalid field ids for later                    
					hideProgressBar();
				} else {
					$controlToValidate.css("border-color", "");
				}
			});
		});

		function GetNoNights() {
			var objFromDate = document.getElementById("txtStartDate").value;
			var objToDate = document.getElementById("txtEndDate").value;

			var start = new Date(objFromDate);
			var end = new Date(objToDate);


			document.getElementById('lblNoOfNight').innerText = "";
			if (start <= end) {
				var days = Math.floor((end.getTime() - start.getTime()) / (1000 * 60 * 60 * 24));
				document.getElementById('lblNoOfNight').innerText = days;
			}
			document.getElementById('lblNoOfNight').InnerHTML = (new Date(objToDate).getDay() - new Date(objFromDate).getDay());
		}

		function ValidateTourNoOfNight() {
			var objFromDate = document.getElementById("txtRecurrenceRangeStartDate").value;
			var objToDate = document.getElementById("txtEndBy").value;

			var start = new Date(objFromDate);
			var end = new Date(objToDate);

			if (start <= end) {
				var days = (end.getTime() - start.getTime()) / (1000 * 60 * 60 * 24);


				var fieldVal = document.getElementById("txtTourNoOfNight").value;

				if (fieldVal == "" || fieldVal == '') {
					return true;
				}
				if (parseInt(fieldVal) <= days) {

					return true;
				}
				else {

					alert('The no of nights cannot be be more than ' + days);
					document.getElementById("txtTourNoOfNight").value = "";
				}
			}

		}

		function CheckDate() {

			var rdSpecificDate = document.getElementById("rdSpecificDate");

			if (rdSpecificDate.checked == true) {
				var objFromDate = document.getElementById("txtStartDate").value;
				var objToDate = document.getElementById("txtEndDate").value;

				if (objFromDate.trim() == "" && objToDate.trim() == "") {
					return false;
				}


				var date1 = new Date(objFromDate);
				var date2 = new Date(objToDate);


				if (date1 > date2) {
					alert("Start date should be less than End Date");
					return false;
				}
				else { return true; }
			}
			else {
				var objFromDate = document.getElementById("txtRecurrenceRangeStartDate").value;
				var objToDate = document.getElementById("txtEndBy").value;

				if (objFromDate.trim() == "" && objToDate.trim() == "") {
					return false;
				}

				var date1 = new Date(objFromDate);
				var date2 = new Date(objToDate);


				if (date1 > date2) {
					alert("Start date should be less than EndBy");
					return false;
				}
				else { return true; }
			}


		}

		function IsDecimal(txt, event) {
			var charCode = (event.which) ? event.which : event.keyCode

			if (charCode == '8') {
				return true;
			}
			if (charCode == 46) {
				if (txt.value.indexOf(".") < 0)
					return true;
				else
					return false;
			}

			if (txt.value.indexOf(".") > 0) {
				var txtlen = txt.value.length;
				var dotpos = txt.value.indexOf(".");
				if ((txtlen - dotpos) > 2)
					return false;
			}

			if (charCode > 31 && (charCode < 48 || charCode > 57))
				return false;

			return true;


		}


		$(document).ready(

			function () {              
				var times = new Date();

				isNumber();

				$(".Decimal").bind("paste", function (e) {
					return false;
				});
				$(".Decimal").bind("drop", function (e) {
					return false;
				});

				RecurrenceRadioChange('rdEndBy');
				if (document.getElementById('rdPerBus').checked) {
					CommisionStrategyRadioChange('rdPerBus');
				}
				else if (document.getElementById('rdNoCommission').checked) {
					CommisionStrategyRadioChange('rdNoCommission');
				}
				else if (document.getElementById('rdPerCustomer').checked) {
					CommisionStrategyRadioChange('rdPerCustomer');
				}
				else if (document.getElementById('rdCustomerSpend').checked) {
					CommisionStrategyRadioChange('rdCustomerSpend');
				}
				else if (document.getElementById('rdTieredStrategy').checked) {
					CommisionStrategyRadioChange('rdTieredStrategy');
				}
				else {
					CommisionStrategyRadioChange('rdPerCustomer');
				}

				$('#txtRecurrenceRangeStartDate').datepicker('disable');
				$('#txtTourArrivalTime').attr("disabled", "disabled");
				$('#txtTourDepartTime').attr("disabled", "disabled");
				$('#txtTourNoOfNight').attr("disabled", "disabled");
				$('#txtEndBy').datepicker('disable');

				ScheduleDetailRadioChange('rdSpecificDate');   
			});

		function isNumber() {
			$('.numeric').keydown(function (event) {
				// Allow special chars + arrows 

				if (event.keyCode == 46 || event.keyCode == 8 || event.keyCode == 9
					|| event.keyCode == 27 || event.keyCode == 13
					|| (event.keyCode == 65 && event.ctrlKey === true)
					|| (event.keyCode >= 35 && event.keyCode <= 39)) {
					return;
				}
				else {
					// If it's not a number stop the keypress
					if (event.shiftKey || ($(this).val().length == 0 && event.keyCode == 48) || (event.keyCode < 48 || event.keyCode > 57) && (event.keyCode < 96 || event.keyCode > 105)) {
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

		function ScheduleDetailRadioChange(obj) {
			$("#txtRecurrenceRangeStartDate").val('');
			$('#txtRecurrenceRangeStartDate').datepicker('disable');
			$('#txtTourArrivalTime').attr("disabled", "disabled");
			$('#txtTourDepartTime').attr("disabled", "disabled");
			$('#txtTourNoOfNight').attr("disabled", "disabled");
			$('#txtEndBy').datepicker('disable');

			$('#imgRecurrenceRangeStartDate').attr("disabled", false);
			$('#imgEndBy').attr("disabled", false);

			$('#imgStartDate').attr("disabled", "disabled");
			$('#imgEndDate').attr("disabled", "disabled");


			$("#txtTourArrivalTime").val('');
			$("#txtTourDepartTime").val('');
			$("#txtTourNoOfNight").val('');

			document.getElementById('lblNoOfNight').innerText = "";

			if (obj != null && obj != undefined) {

				if (obj == 'rdSpecificDate') {
					objId = 'rdSpecificDate';
				}
				else {
					var objId = obj.firstChild.id;
				}
				if (objId == 'rdSpecificDate') {

					$('#imgRecurrenceRangeStartDate').attr("disabled", "disabled");
					$('#imgEndBy').attr("disabled", "disabled");

					$('#imgStartDate').attr("disabled", false);
					$('#imgEndDate').attr("disabled", false);

					$('#txtRecurrenceRangeStartDate').datepicker('disable');
					$('#txtTourArrivalTime').attr("disabled", "disabled");
					$('#txtTourDepartTime').attr("disabled", "disabled");
					$('#txtTourNoOfNight').attr("disabled", "disabled");
					$('#txtEndBy').datepicker('disable');

					$('#txtStartDate').datepicker('enable');
					$('#txtEndDate').datepicker('enable');


					$("#ddlMonthly").val('1');
					$("#ddlYearly").val('1');
					$("#ddlDaysYearly").val('1');

					$("#pnlSpecificDate").find("*").attr("disabled", false);
					$("#pnlWeekly").find("*").attr("disabled", "disabled");
					$("#pnlMonthly").find("*").attr("disabled", "disabled");
					$("#pnlYearly").find("*").attr("disabled", "disabled");

					ValidatorEnable(document.getElementById("reqRecurrenceRangeStartDate"), false);
					ValidatorEnable(document.getElementById("reqtxtTourNoOfNight"), false);
					ValidatorEnable(document.getElementById("reqtxtTourDepartTime"), false);
					ValidatorEnable(document.getElementById("reqtxtTourArrivalTime"), false);
					document.getElementById("reqtxtTourNoOfNight").style.display = "none";
					document.getElementById("reqtxtTourDepartTime").style.display = "none";
					document.getElementById("reqtxtTourArrivalTime").style.display = "none";
					document.getElementById("reqRecurrenceRangeStartDate").style.display = "none";


					ValidatorEnable(document.getElementById("reqtxtEndBy"), false);
					document.getElementById("reqtxtEndBy").style.display = "none";

					ValidatorEnable(document.getElementById("reqtxtOccueences"), false);
					document.getElementById("reqtxtOccueences").style.display = "none";


					ValidatorEnable(document.getElementById("reqArrivalTime"), true);
					ValidatorEnable(document.getElementById("reqStartDate"), true);
					ValidatorEnable(document.getElementById("reqDepartTime"), true);
					ValidatorEnable(document.getElementById("reqEndDate"), true);

					document.getElementById("reqArrivalTime").style.display = "none";
					document.getElementById("reqStartDate").style.display = "none";
					document.getElementById("reqDepartTime").style.display = "none";
					document.getElementById("reqEndDate").style.display = "none";

					var checkBoxList = document.getElementById("<%=pnlWeekly.ClientID %>");
					var checkboxes = checkBoxList.getElementsByTagName("input");
					for (var i = 0; i < checkboxes.length; i++) {
						checkboxes[i].checked = false;
					}


					$('#pnlRecurrence').find(':input').each(function () {
						switch (this.type) {
							case 'text':
								$(this).val('');
								break;
							case 'img':
								$(this).display = 'none';
								break;
						}
					});

					$("#pnlRecurrence").find("*").attr("disabled", true);


					//$('#rdEndBy').checked = true;
					// RecurrenceRadioChange('rdEndBy');
					document.getElementById("rdEndBy").checked = true;
				}
				if (objId == 'rdWeekly') {

					RecurrenceRadioChange('rdEndBy');

					$('#txtRecurrenceRangeStartDate').datepicker('enable');
					$('#txtTourArrivalTime').attr("disabled", false);
					$('#txtTourDepartTime').attr("disabled", false);
					$('#txtTourNoOfNight').attr("disabled", false);
					$('#txtEndBy').datepicker('enable');
					ValidatorEnable(document.getElementById("reqRecurrenceRangeStartDate"), true);
					document.getElementById("reqRecurrenceRangeStartDate").style.display = "none";

					ValidatorEnable(document.getElementById("reqtxtTourNoOfNight"), true);
					ValidatorEnable(document.getElementById("reqtxtTourDepartTime"), true);
					ValidatorEnable(document.getElementById("reqtxtTourArrivalTime"), true);
					document.getElementById("reqtxtTourNoOfNight").style.display = "none";
					document.getElementById("reqtxtTourDepartTime").style.display = "none";
					document.getElementById("reqtxtTourArrivalTime").style.display = "none";

					ValidatorEnable(document.getElementById("reqtxtEndBy"), true);
					document.getElementById("reqtxtEndBy").style.display = "none";


					$('#txtStartDate').datepicker('disable');
					$('#txtEndDate').datepicker('disable');

					$("#ddlMonthly").val('1');
					$("#ddlYearly").val('1');
					$("#ddlDaysYearly").val('1');

					$("#pnlWeekly").find("*").attr("disabled", false);
					$("#pnlMonthly").find("*").attr("disabled", "disabled");
					$("#pnlYearly").find("*").attr("disabled", "disabled");



					$('#pnlSpecificDate').find(':input').each(function () {
						switch (this.type) {
							case 'text':
								$(this).val('');
								break;
						}
					});

					ValidatorEnable(document.getElementById("reqArrivalTime"), false);
					ValidatorEnable(document.getElementById("reqStartDate"), false);
					ValidatorEnable(document.getElementById("reqDepartTime"), false);
					ValidatorEnable(document.getElementById("reqEndDate"), false);

					$("#pnlSpecificDate").find("*").attr("disabled", true);
					$("#pnlRecurrence").find("*").attr("disabled", false);

				}
				if (objId == 'rdMonthly') {

					RecurrenceRadioChange('rdEndBy');

					$('#txtRecurrenceRangeStartDate').datepicker('enable');
					$('#txtTourArrivalTime').attr("disabled", false);
					$('#txtTourDepartTime').attr("disabled", false);
					$('#txtTourNoOfNight').attr("disabled", false);
					$('#txtEndBy').datepicker('enable');
					ValidatorEnable(document.getElementById("reqRecurrenceRangeStartDate"), true);
					document.getElementById("reqRecurrenceRangeStartDate").style.display = "none";

					ValidatorEnable(document.getElementById("reqtxtTourNoOfNight"), true);
					ValidatorEnable(document.getElementById("reqtxtTourDepartTime"), true);
					ValidatorEnable(document.getElementById("reqtxtTourArrivalTime"), true);
					document.getElementById("reqtxtTourNoOfNight").style.display = "none";
					document.getElementById("reqtxtTourDepartTime").style.display = "none";
					document.getElementById("reqtxtTourArrivalTime").style.display = "none";

					ValidatorEnable(document.getElementById("reqtxtEndBy"), true);
					document.getElementById("reqtxtEndBy").style.display = "none";

					$('#txtStartDate').datepicker('disable');
					$('#txtEndDate').datepicker('disable');

					$("#ddlMonthly").val('1');
					$("#ddlYearly").val('1');
					$("#ddlDaysYearly").val('1');

					$("#pnlSpecificDate").find("*").attr("disabled", "disabled");
					$("#pnlWeekly").find("*").attr("disabled", "disabled");
					$("#pnlMonthly").find("*").attr("disabled", false);
					$("#pnlYearly").find("*").attr("disabled", "disabled");

					$('#pnlSpecificDate').find(':input').each(function () {
						switch (this.type) {
							case 'text':
								$(this).val('');
								break;
						}
					});

					var checkBoxList = document.getElementById("<%=pnlWeekly.ClientID %>");
					var checkboxes = checkBoxList.getElementsByTagName("input");
					for (var i = 0; i < checkboxes.length; i++) {
						checkboxes[i].checked = false;
					}

					$("#pnlSpecificDate").find("*").attr("disabled", true);
					$("#pnlRecurrence").find("*").attr("disabled", false);


					ValidatorEnable(document.getElementById("reqArrivalTime"), false);
					ValidatorEnable(document.getElementById("reqStartDate"), false);
					ValidatorEnable(document.getElementById("reqDepartTime"), false);
					ValidatorEnable(document.getElementById("reqEndDate"), false);
				}
				if (objId == 'rdYearly') {

					RecurrenceRadioChange('rdEndBy');

					$('#txtRecurrenceRangeStartDate').datepicker('enable');
					$('#txtTourArrivalTime').attr("disabled", false);
					$('#txtTourDepartTime').attr("disabled", false);
					$('#txtTourNoOfNight').attr("disabled", false);
					$('#txtEndBy').datepicker('enable');
					ValidatorEnable(document.getElementById("reqRecurrenceRangeStartDate"), true);
					document.getElementById("reqRecurrenceRangeStartDate").style.display = "none";

					ValidatorEnable(document.getElementById("reqtxtTourNoOfNight"), true);
					ValidatorEnable(document.getElementById("reqtxtTourDepartTime"), true);
					ValidatorEnable(document.getElementById("reqtxtTourArrivalTime"), true);
					document.getElementById("reqtxtTourNoOfNight").style.display = "none";
					document.getElementById("reqtxtTourDepartTime").style.display = "none";
					document.getElementById("reqtxtTourArrivalTime").style.display = "none";

					ValidatorEnable(document.getElementById("reqtxtEndBy"), true);
					document.getElementById("reqtxtEndBy").style.display = "none";

					$('#txtStartDate').datepicker('disable');
					$('#txtEndDate').datepicker('disable');

					$("#ddlMonthly").val('1');
					$("#ddlYearly").val('1');
					$("#ddlDaysYearly").val('1');

					$("#pnlSpecificDate").find("*").attr("disabled", "disabled");
					$("#pnlWeekly").find("*").attr("disabled", "disabled");
					$("#pnlMonthly").find("*").attr("disabled", "disabled");
					$("#pnlYearly").find("*").attr("disabled", false);

					$('#pnlSpecificDate').find(':input').each(function () {
						switch (this.type) {
							case 'text':
								$(this).val('');
								break;
						}
					});

					var checkBoxList = document.getElementById("<%=pnlWeekly.ClientID %>");
					var checkboxes = checkBoxList.getElementsByTagName("input");
					for (var i = 0; i < checkboxes.length; i++) {
						checkboxes[i].checked = false;
					}
					$("#pnlSpecificDate").find("*").attr("disabled", true);

					ValidatorEnable(document.getElementById("reqArrivalTime"), false);
					ValidatorEnable(document.getElementById("reqStartDate"), false);
					ValidatorEnable(document.getElementById("reqDepartTime"), false);
					ValidatorEnable(document.getElementById("reqEndDate"), false);
					$("#pnlRecurrence").find("*").attr("disabled", false);
				}
			}
			$("#txtOccueences").attr("disabled", true);

		}

		function RecurrenceRadioChange(obj) {

			if (obj != null && obj != undefined) {

				if (obj == 'rdEndBy') {
					objId = 'rdEndBy';
				}
				else {
					var objId = obj.firstChild.id;
				}


				$('#txtRecurrenceRangeStartDate').datepicker('disable');
				$('#txtTourArrivalTime').attr("disabled", "disabled");
				$('#txtTourDepartTime').attr("disabled", "disabled");
				$('#txtTourNoOfNight').attr("disabled", "disabled");
				$('#txtEndBy').datepicker('disable');

				ValidatorEnable(document.getElementById("reqRecurrenceRangeStartDate"), false);
				document.getElementById("reqRecurrenceRangeStartDate").style.display = "none";

				ValidatorEnable(document.getElementById("reqtxtTourNoOfNight"), false);
				ValidatorEnable(document.getElementById("reqtxtTourDepartTime"), false);
				ValidatorEnable(document.getElementById("reqtxtTourArrivalTime"), false);
				document.getElementById("reqtxtTourNoOfNight").style.display = "none";
				document.getElementById("reqtxtTourDepartTime").style.display = "none";
				document.getElementById("reqtxtTourArrivalTime").style.display = "none";

				ValidatorEnable(document.getElementById("reqtxtEndBy"), false);
				document.getElementById("reqtxtEndBy").style.display = "none";

				ValidatorEnable(document.getElementById("reqtxtOccueences"), false);
				document.getElementById("reqtxtOccueences").style.display = "none";

				if (objId == 'rdEndBy') {

					document.getElementById("rdEndBy").checked = true;
					$('#rdEndBy').checked = true;
					$('#rdOccueences').checked = false;
					$('#rdNoEndDate').checked = false;


					$("#txtEndBy").val('');
					$("#txtOccueences").val('');
					$("#txtNoEndDate").val('');
					$("#txtEndBy").attr("disabled", false);
					$("#txtOccueences").attr("disabled", "disabled");
					$("#txtNoEndDate").attr("disabled", "disabled");

					$('#txtRecurrenceRangeStartDate').datepicker('enable');
					$('#txtTourArrivalTime').attr("disabled", false);
					$('#txtTourDepartTime').attr("disabled", false);
					$('#txtTourNoOfNight').attr("disabled", false);
					$('#txtEndBy').datepicker('enable');

					ValidatorEnable(document.getElementById("reqRecurrenceRangeStartDate"), true);
					document.getElementById("reqRecurrenceRangeStartDate").style.display = "none";

					ValidatorEnable(document.getElementById("reqtxtTourNoOfNight"), true);
					ValidatorEnable(document.getElementById("reqtxtTourDepartTime"), true);
					ValidatorEnable(document.getElementById("reqtxtTourArrivalTime"), true);
					document.getElementById("reqtxtTourNoOfNight").style.display = "none";
					document.getElementById("reqtxtTourDepartTime").style.display = "none";
					document.getElementById("reqtxtTourArrivalTime").style.display = "none";

					ValidatorEnable(document.getElementById("reqtxtEndBy"), true);
					document.getElementById("reqtxtEndBy").style.display = "none";
				}
				if (objId == 'rdOccueences') {
					$("#txtEndBy").val('');
					$("#txtOccueences").val('');
					$("#txtNoEndDate").val('');
					$('#txtEndBy').attr("disabled", true);
					$("#txtOccueences").attr("disabled", false);
					$("#txtEndBy").attr("disabled", "disabled");
					$("#txtNoEndDate").attr("disabled", "disabled");

					$('#txtRecurrenceRangeStartDate').datepicker('enable');
					$('#txtTourArrivalTime').attr("disabled", false);
					$('#txtTourDepartTime').attr("disabled", false);
					$('#txtTourNoOfNight').attr("disabled", false);
					$('#txtEndBy').datepicker('disable');

					ValidatorEnable(document.getElementById("reqRecurrenceRangeStartDate"), true);
					document.getElementById("reqRecurrenceRangeStartDate").style.display = "none";

					ValidatorEnable(document.getElementById("reqtxtEndBy"), false);
					document.getElementById("reqtxtEndBy").style.display = "none";

					ValidatorEnable(document.getElementById("reqtxtOccueences"), true);
					document.getElementById("reqtxtOccueences").style.display = "none";
				}
				if (objId == 'rdNoEndDate') {
					$("#txtEndBy").val('');
					$("#txtOccueences").val('');
					$("#txtNoEndDate").val('');
					$("#txtNoEndDate").attr("disabled", false);
					$("#txtEndBy").attr("disabled", "disabled");
					$("#txtOccueences").attr("disabled", "disabled");

					$('#txtRecurrenceRangeStartDate').datepicker('enable');
					$('#txtEndBy').attr("disabled", true);
					$('#txtTourArrivalTime').attr("disabled", false);
					$('#txtTourDepartTime').attr("disabled", false);
					$('#txtTourNoOfNight').attr("disabled", false);
					$('#txtEndBy').datepicker('disable');

					ValidatorEnable(document.getElementById("reqRecurrenceRangeStartDate"), true);
					document.getElementById("reqRecurrenceRangeStartDate").style.display = "none";
					ValidatorEnable(document.getElementById("reqtxtEndBy"), false);
					document.getElementById("reqtxtEndBy").style.display = "none";

				}
			}

		}

		function CommisionStrategyRadioChange(obj) {
			if (obj != null && obj != undefined) {

				if (obj == 'rdNoCommission') {
					objId = 'rdNoCommission';
				}
				else if (obj == 'rdPerCustomer') {
					objId = 'rdPerCustomer';
				}
				else if (obj == 'rdPerBus') {
					objId = 'rdPerBus';
				}
				else if (obj == 'rdTieredStrategy') {
					objId = 'rdTieredStrategy';
				}
				else if (obj == 'rdCustomerSpend') {
					objId = 'rdCustomerSpend';
				}
				else {
					var objId = obj.firstChild.id;
				}

				if (objId == 'rdNoCommission') {
					$("#txtCustomerSpend").val('');
					$("#txtPerBus").val('');
					$("#ddlTieredStrategy").val('0');

					$("#txtPerCustomer").attr("disabled", "disabled");
					$("#txtCustomerSpend").attr("disabled", "disabled");
					$("#txtPerBus").attr("disabled", "disabled");
					$("#ddlTieredStrategy").attr("disabled", "disabled");

					ValidatorEnable(document.getElementById("reqPerCustomer"), false);
					ValidatorEnable(document.getElementById("reqCustomerSpend"), false);
					ValidatorEnable(document.getElementById("reqPerBus"), false);
					ValidatorEnable(document.getElementById("reqTieredCommission"), false);

					document.getElementById("reqPerCustomer").style.display = "none";
					document.getElementById("reqCustomerSpend").style.display = "none";
					document.getElementById("reqPerBus").style.display = "none";
					document.getElementById("reqTieredCommission").style.display = "none";
				}

				if (objId == 'rdPerCustomer') {
					$("#txtCustomerSpend").val('');
					$("#txtPerBus").val('');
					$("#ddlTieredStrategy").val('0');

					$("#txtPerCustomer").attr("disabled", false);
					$("#txtCustomerSpend").attr("disabled", "disabled");
					$("#txtPerBus").attr("disabled", "disabled");
					$("#ddlTieredStrategy").attr("disabled", "disabled");

					ValidatorEnable(document.getElementById("reqPerCustomer"), true);
					ValidatorEnable(document.getElementById("reqCustomerSpend"), false);
					ValidatorEnable(document.getElementById("reqPerBus"), false);
					ValidatorEnable(document.getElementById("reqTieredCommission"), false);

					document.getElementById("reqPerCustomer").style.display = "none";
					document.getElementById("reqCustomerSpend").style.display = "none";
					document.getElementById("reqPerBus").style.display = "none";
					document.getElementById("reqTieredCommission").style.display = "none";

				}
				if (objId == 'rdCustomerSpend') {

					$("#txtPerCustomer").val('');
					$("#txtPerBus").val('');
					$("#ddlTieredStrategy").val('0');


					$("#txtCustomerSpend").attr("disabled", false);
					$("#txtPerCustomer").attr("disabled", "disabled");
					$("#txtPerBus").attr("disabled", "disabled");
					$("#ddlTieredStrategy").attr("disabled", "disabled");

					ValidatorEnable(document.getElementById("reqPerCustomer"), false);
					ValidatorEnable(document.getElementById("reqCustomerSpend"), true);
					ValidatorEnable(document.getElementById("reqPerBus"), false);
					ValidatorEnable(document.getElementById("reqTieredCommission"), false);

					document.getElementById("reqPerCustomer").style.display = "none";
					document.getElementById("reqCustomerSpend").style.display = "none";
					document.getElementById("reqPerBus").style.display = "none";
					document.getElementById("reqTieredCommission").style.display = "none";
				}
				if (objId == 'rdPerBus') {
					$("#txtPerCustomer").val('');
					$("#txtCustomerSpend").val('');
					$("#ddlTieredStrategy").val('0');


					$("#txtPerBus").attr("disabled", false);
					$("#txtCustomerSpend").attr("disabled", "disabled");
					$("#txtPerCustomer").attr("disabled", "disabled");
					$("#ddlTieredStrategy").attr("disabled", "disabled");

					ValidatorEnable(document.getElementById("reqPerCustomer"), false);
					ValidatorEnable(document.getElementById("reqCustomerSpend"), false);
					ValidatorEnable(document.getElementById("reqPerBus"), true);
					ValidatorEnable(document.getElementById("reqTieredCommission"), false);

					document.getElementById("reqPerCustomer").style.display = "none";
					document.getElementById("reqCustomerSpend").style.display = "none";
					document.getElementById("reqPerBus").style.display = "none";
					document.getElementById("reqTieredCommission").style.display = "none";

				}
				if (objId == 'rdTieredStrategy') {
					$("#txtPerCustomer").val('');
					$("#txtCustomerSpend").val('');
					$("#txtPerBus").val('');

					$("#ddlTieredStrategy").attr("disabled", false);
					$("#txtCustomerSpend").attr("disabled", "disabled");
					$("#txtPerBus").attr("disabled", "disabled");
					$("#txtPerCustomer").attr("disabled", "disabled");

					ValidatorEnable(document.getElementById("reqPerCustomer"), false);
					ValidatorEnable(document.getElementById("reqCustomerSpend"), false);
					ValidatorEnable(document.getElementById("reqPerBus"), false);
					ValidatorEnable(document.getElementById("reqTieredCommission"), true);

					document.getElementById("reqPerCustomer").style.display = "none";
					document.getElementById("reqCustomerSpend").style.display = "none";
					document.getElementById("reqPerBus").style.display = "none";
					document.getElementById("reqTieredCommission").style.display = "none";
				}
			}
		}

		function chkCompChange(obj) {
			if (obj != null && obj != undefined) {
				if (obj == 'chkComp') {
					objId = 'chkComp';
				}
				else {
					var objId = obj.firstChild.id;
				}

				//$("#ddlComp").val('0');
				$("#ddlComp").attr("disabled", false);
				ValidatorEnable(document.getElementById("reqDdlComp"), true);
				document.getElementById("reqDdlComp").style.display = "none";

				if (document.getElementById(objId).checked == false) {

					$("#ddlComp").val('0');
					$("#ddlComp").attr("disabled", true);
					ValidatorEnable(document.getElementById("reqDdlComp"), false);
					document.getElementById("reqDdlComp").style.display = "none";
				}
			}
		}

		function chkBucketAwardChange(obj) {
			if (obj != null && obj != undefined) {
				if (obj == 'chkBucketAward') {
					objId = 'chkBucketAward';
				}
				else {
					var objId = obj.firstChild.id;
				}

				$("#ddlchkBucketAward").val('0');
				$("#ddlchkBucketAward").attr("disabled", false);
				ValidatorEnable(document.getElementById("reqddlchkBucketAward"), true);
				document.getElementById("reqddlchkBucketAward").style.display = "none";

				if (document.getElementById(objId).checked == false) {

					$("#ddlchkBucketAward").val('0');
					$("#ddlchkBucketAward").attr("disabled", true);
					ValidatorEnable(document.getElementById("reqddlchkBucketAward"), false);
					document.getElementById("reqDdlComp").style.display = "none";
				}
			}
		}

        function chkOtherChange(obj) {
            if (obj != null && obj != undefined) {
                if (obj == 'chkOfferr') {
                    objId = 'chkOfferr';
                }
                else {
                    var objId = obj.firstChild.id;
                }
                $("#<%=ddlOffers.ClientID%>").multiselect("clearSelection");
                $("#<%=ddlOffers.ClientID%>").multiselect("enable");
                document.getElementById("reqddlOffer").style.display = "none";
                if (document.getElementById(objId).checked == false) {
                    $("#<%=ddlOffers.ClientID%>").multiselect("disable");
                    document.getElementById("reqddlOffer").style.display = "none";
                }
            }
        }

		function chkPromoChange(obj) {
			if (obj != null && obj != undefined) {
				if (obj == 'chkPromoAmount') {
					objId = 'chkPromoAmount';
				}
				else {
					var objId = obj.firstChild.id;
				}

				$("#txtPromoAmount").val('');
				$("#txtExpiry").val('');
				$("#txtPromoAmount").attr("disabled", false);
				$("#txtExpiry").attr("disabled", false);
				$("#ddlExpiry").attr("disabled", false);
				ValidatorEnable(document.getElementById("reqPromoAmount"), true);
				ValidatorEnable(document.getElementById("reqExpiry"), true);
				document.getElementById("reqPromoAmount").style.display = "none";
				document.getElementById("reqExpiry").style.display = "none";

				if (document.getElementById(objId).checked == false) {

					$("#txtPromoAmount").val('');
					$("#txtExpiry").val('');
					$("#txtPromoAmount").attr("disabled", true);
					$("#txtExpiry").attr("disabled", true);
					$("#ddlExpiry").attr("disabled", true);
					ValidatorEnable(document.getElementById("reqPromoAmount"), false);
					ValidatorEnable(document.getElementById("reqExpiry"), false);
				}
			}
		}

		function ValidateCheckBoxList(sender, args) {

			var rdWeekly = document.getElementById("<%=rdWeekly.ClientID %>");

			if (rdWeekly.checked == false) {
				args.IsValid = true;
				return;
			}

			var checkBoxList = document.getElementById("<%=pnlWeekly.ClientID %>");
			var checkboxes = checkBoxList.getElementsByTagName("input");
			var isValid = false;
			for (var i = 0; i < checkboxes.length; i++) {
				if (checkboxes[i].checked) {
					isValid = true;
					break;
				}
			}
			args.IsValid = isValid;
		}

		function showProgressBar() {
			document.getElementById('dvProgress').style.display = "block";
		}

		function hideProgressBar() {
			document.getElementById('dvProgress').style.display = "none";
		}

		function EnableDisblePageControls() {
			ScheduleDetailRadioChange('rdSpecificDate');
			CommisionStrategyRadioChange('rdNoCommission');
		}

		function AlertModalPopup(title) {
			$("#divAlertModalPopup .modal-title").html(title);
			$("#divAlertModalPopup").modal({ backdrop: 'static', keyboard: false });
		}

        function InsurancePopup(title) {
            $("#divInsurancePopup .modal-title").html(title);
            $("#divInsurancePopup").modal({ backdrop: 'static', keyboard: false });
		}

		function Validate() {
			
			if (document.getElementById("rdPerCustomer").checked) {
				ValidatorEnable(document.getElementById("reqPerCustomer"), true);
			}
			else {
				ValidatorEnable(document.getElementById("reqPerCustomer"), false);
			}

			if (document.getElementById("rdCustomerSpend").checked) {
				ValidatorEnable(document.getElementById("reqCustomerSpend"), true);
			}
			else {
				ValidatorEnable(document.getElementById("reqCustomerSpend"), false);
			}
			if (document.getElementById("rdPerBus").checked) {
				ValidatorEnable(document.getElementById("reqPerBus"), true);
			}
			else {
				ValidatorEnable(document.getElementById("reqPerBus"), false);
			}
			if (document.getElementById("rdTieredStrategy").checked) {
				ValidatorEnable(document.getElementById("reqTieredCommission"), true);
			}
			else {
				ValidatorEnable(document.getElementById("reqTieredCommission"), false);
			}		
		
		}

    </script>
</head>

<body>
	<form id="form1" runat="server">
		<script type="text/javascript">
			function ClearControls() {
                RenderMultiSelectDropDown();
                $("#ddlOffers option").each(function () {
                    this.selected = false;
                });
				var txtScheduleName = $("#txtScheduleName");
				txtScheduleName.val('');

				document.getElementById("rdSpecificDate").checked = true;

				ScheduleDetailRadioChange('rdSpecificDate');

				var txtArrivalTime = $("#txtArrivalTime");
				txtArrivalTime.val('');

				var txtStartDate = $("#txtStartDate");
				txtStartDate.val('');

				var txtDepartTime = $("#txtDepartTime");
				txtDepartTime.val('');

				var txtEndDate = $("#txtEndDate");
				txtEndDate.val('');

				document.getElementById("lblNoOfNight").innerHTML = '';
				document.getElementById("rdWeekly").checked = false;
				document.getElementById("chkMonday").checked = false;
				document.getElementById("chkTuesday").checked = false;
				document.getElementById("chkWednesday").checked = false;
				document.getElementById("chkThursday").checked = false;
				document.getElementById("chkFriday").checked = false;
				document.getElementById("chkSaturday").checked = false;
				document.getElementById("chkSunday").checked = false;

				document.getElementById("rdMonthly").checked = false;


				document.getElementById("ddlMonthly").selectedIndex = 0;
				document.getElementById("rdYearly").checked = false;

				document.getElementById("ddlYearly").selectedIndex = 0;
				document.getElementById("ddlDaysYearly").selectedIndex = 0;
				var txtRecurrenceRangeStartDate = $("#txtRecurrenceRangeStartDate");
				txtRecurrenceRangeStartDate.val('');

				var txtEndBy = $("#txtEndBy");
				txtEndBy.val('');

				document.getElementById("rdEndBy").checked = false;
				document.getElementById("rdOccueences").checked = false;
				document.getElementById("rdNoEndDate").checked = false;

				var txtTourArrivalTime = $("#txtTourArrivalTime");
				txtTourArrivalTime.val('');

				var txtTourDepartTime = $("#txtTourDepartTime");
				txtTourDepartTime.val('');

				var txtTourNoOfNight = $("#txtTourNoOfNight");
				txtTourNoOfNight.val('');

				document.getElementById("rdNoCommission").checked = true;
				CommisionStrategyRadioChange('rdNoCommission');

				var txtPerCustomer = $("#txtPerCustomer");
				txtPerCustomer.val('');

				var txtCustomerSpend = $("#txtCustomerSpend");
				txtCustomerSpend.val('');

				var txtPerBus = $("#txtPerBus");
				txtPerBus.val('');


				document.getElementById("ddlTieredStrategy").selectedIndex = 0;
				document.getElementById("ddlLetterTemplate").selectedIndex = 0;

				document.getElementById("chkComp").checked = false;
				document.getElementById("chkBucketAward").checked = false;
				document.getElementById("chkOfferr").checked = false;
                $("#<%=ddlOffers.ClientID%>").multiselect("disable");
				$("#txtPromoAmount").val('');
				$("#txtExpiry").val('');
				$("#txtPromoAmount").attr("disabled", true);
				$("#txtExpiry").attr("disabled", true);
				$("#ddlExpiry").attr("disabled", true);
				document.getElementById("chkPromoAmount").checked = false;

				document.getElementById("ddlComp").selectedIndex = 0;
				document.getElementById("ddlchkBucketAward").selectedIndex = 0;

				var txtBoxAdCoOp = $("#txtBoxAdCoOp");
				txtBoxAdCoOp.val('');

				var txtBoxOtherDbt = $("#txtBoxOtherDbt");
				txtBoxOtherDbt.val('');

				var txtBoxMeals = $("#txtBoxMeals");
				txtBoxMeals.val('');
			}
        </script>

		<asp:ScriptManager ID="ScriptManager1" runat="server" AsyncPostBackTimeout="3600"></asp:ScriptManager>
		<div id="dvProgress" style="position: absolute; top: 50%; left: 35%; width: 127px; height: auto; z-index: 500; display: none;">
			<center>
				<table style="height: 53px; width: 36px;">
					<tr>
						<td>
							<img src="Images/ajax-loader-black.gif" />
						</td>
					</tr>
				</table>
			</center>
		</div>

		<div class="col-12 col-md-12 col-sm-12">
			<div class="card mt-1">
				<div id="dvContent" class="card-body scroll-y" style="height: 500px;">
					<asp:UpdatePanel ID="UpdERTest" runat="server">
						<ContentTemplate>
							<div class="row form-group">
								<div class="col-4 col-md-4">
									<asp:Label ID="lblName" Text="<%$ Resources:lblNameTxt %>" runat="server"></asp:Label>
									<asp:RequiredFieldValidator ID="reqName" CssClass="errorClass" runat="server" ControlToValidate="txtName"
										ValidationGroup="Save" ErrorMessage="*" Display="Dynamic"></asp:RequiredFieldValidator>
									<asp:TextBox ID="txtName" CssClass="form-control form-control-sm" MaxLength="100" runat="server"></asp:TextBox>
								</div>
								<div class="col-4 col-md-4">
									<asp:Label ID="lblStatus" Text="<%$ Resources: lblStatusTxt %>" runat="server"></asp:Label>
									<asp:DropDownList ID="ddlStatus" runat="server" AutoPostBack="true" CssClass="form-control form-control-sm" OnSelectedIndexChanged="ddlStatus_SelectedIndexChanged">
									</asp:DropDownList>
								</div>
								<div class="col-4 col-md-4">
									<asp:Label ID="lblInvoice" Text="<%$ Resources:lblInvoiceTxt %>" runat="server"></asp:Label>
									<asp:RadioButtonList ID="rdInvoiceTo" runat="server" RepeatDirection="Horizontal">
										<asp:ListItem Selected="True">Operator</asp:ListItem>
										<asp:ListItem>Carrier</asp:ListItem>
									</asp:RadioButtonList>
								</div>
							</div>

							<div class="row form-group">
								<div class="col-4 col-md-4">
									<asp:Label ID="lblDescription" Text="<%$ Resources:lblDescriptionTxt %>" runat="server"></asp:Label>
									<asp:TextBox ID="txtDescription" Rows="2" TextMode="MultiLine" CssClass="form-control form-control-sm" MaxLength="100" runat="server"></asp:TextBox>
								</div>
								<div class="col-4 col-md-4">
									<asp:Label ID="lblYourCost" Text="<%$ Resources:lblYourCostTxt %>" runat="server">$</asp:Label>
									<asp:TextBox ID="txtYourCost" CssClass="form-control form-control-sm Decimal" MaxLength="100" onkeypress="return IsDecimal(this,event);" runat="server"></asp:TextBox>
								</div>
								<div class="col-4 col-md-4">
									<asp:Label ID="lblCityofOrigin" Text="<%$ Resources:lblCityofOriginTxt %>" runat="server"></asp:Label>
									<asp:TextBox ID="txtCityOfOrigin" CssClass="form-control form-control-sm" MaxLength="100" runat="server"></asp:TextBox>
								</div>
							</div>

							<div class="row form-group">
								<div class="col-4 col-md-4">
									<asp:Label ID="lblDestination" Text="<%$ Resources:lblDestinationTxt %>" runat="server"></asp:Label>
									<asp:RequiredFieldValidator ID="reqDestination" CssClass="errorClass" runat="server"
										ValidationGroup="Save" ControlToValidate="ddlDestination" InitialValue="0" ErrorMessage="*"
										Display="Dynamic"></asp:RequiredFieldValidator>
									<asp:DropDownList ID="ddlDestination" runat="server" CssClass="form-control form-control-sm">
										<asp:ListItem Text="<%$ Resources: ddlDestinationValue1 %>" Selected="True" Value="0"></asp:ListItem>
										<asp:ListItem Text="<%$ Resources: ddlDestinationValue2 %>" Value="1"></asp:ListItem>
									</asp:DropDownList>
								</div>
								<div class="col-4 col-md-4">
									<asp:Label ID="lblOperator" Text="<%$ Resources: lblOperatorTxt %>" runat="server"></asp:Label>
									<asp:RequiredFieldValidator ID="reqOperator" CssClass="errorClass" runat="server"
										ValidationGroup="Save" ControlToValidate="ddlOperator" InitialValue="0" ErrorMessage="*"
										Display="Dynamic"></asp:RequiredFieldValidator>
									<asp:DropDownList ID="ddlOperator" runat="server" CssClass="form-control form-control-sm">
									</asp:DropDownList>
								</div>
								<div class="col-4 col-md-4">
									<asp:Label ID="lblBenefitDescription" Text="<%$ Resources: lblBenefitDescriptionTxt %>" runat="server"></asp:Label>
									<asp:TextBox ID="txtBenefitDescription" TextMode="MultiLine" MaxLength="100" CssClass="form-control form-control-sm" runat="server"></asp:TextBox>
								</div>
							</div>

							<div class="row form-group">
								<div class="col-4 col-md-4">
									<asp:Label ID="lblCarrier" Text="<%$ Resources: lblCarrierTxt %>" runat="server"></asp:Label>
									<asp:RequiredFieldValidator ID="reqCarrier" CssClass="errorClass" runat="server"
										ValidationGroup="Save" ControlToValidate="ddlCarrier" InitialValue="0" ErrorMessage="*"
										Display="Dynamic"></asp:RequiredFieldValidator>
									<asp:DropDownList ID="ddlCarrier" runat="server" CssClass="form-control form-control-sm">
									</asp:DropDownList>
								</div>
								<div class="col-4 col-md-4">
									<asp:Label ID="lblMaxPassengers" Text="<%$ Resources: lblMaxPassengersTxt %>" runat="server"></asp:Label>
									<asp:RequiredFieldValidator ID="reqMaxPassengers" CssClass="errorClass" runat="server"
										ValidationGroup="Save" ControlToValidate="txtMaxPassengers" ErrorMessage="*"
										Display="Dynamic"></asp:RequiredFieldValidator>
									<asp:TextBox ID="txtMaxPassengers" CssClass="form-control form-control-sm numeric" MaxLength="100" runat="server"></asp:TextBox>
								</div>
								<div class="col-4 col-md-4">
									<asp:Label ID="lblNoOfCharters" Text="<%$ Resources: lblNoOfChartersTxt %>" runat="server"></asp:Label>
									<asp:RequiredFieldValidator ID="reqNoOfCharters" CssClass="errorClass" runat="server"
										ValidationGroup="Save" ControlToValidate="txtNoOFCharters" ErrorMessage="*" Display="Dynamic"></asp:RequiredFieldValidator>
									<asp:TextBox ID="txtNoOFCharters" runat="server" CssClass=" form-control form-control-sm numeric"></asp:TextBox>
								</div>
							</div>

							<div class="row">
								<div class="col-12 col-md-12 text-center">
									<hr />
								</div>
							</div>

							<div class="row form-group">
								<div class="col-10 col-md-10">
									<asp:Label ID="lblScheduleName" Text="<%$ Resources: lblScheduleNameTxt %>" runat="server"></asp:Label>
									<asp:RequiredFieldValidator ID="RequiredFieldValidator1" CssClass="errorClass" runat="server"
										ValidationGroup="Add" ControlToValidate="txtScheduleName" ErrorMessage="*" Display="Dynamic"></asp:RequiredFieldValidator>
									<asp:TextBox ID="txtScheduleName" MaxLength="100" CssClass="form-control form-control-sm" runat="server"></asp:TextBox>
								</div>
							</div>

							<div class="row form-group">
								<div class="col-6 col-md-6">
									<asp:Label ID="lblScheduleDetail" Text="<%$ Resources: lblScheduleDetailTxt %>" runat="server"></asp:Label>
								</div>
							</div>

							<div class="row form-group">
								<div class="col-3 col-md-3">
									<asp:RadioButton ID="rdSpecificDate" onchange="ScheduleDetailRadioChange(this);" Checked="true" runat="server" GroupName="ScheduleGroup" Text="<%$ Resources: rdSpecificDateTxt %>" />
								</div>
								<div id="pnlSpecificDate" runat="server" class="col-9 col-md-9">
									<div class="row">
										<div class="col col-md">
											<span>Start Date</span>
											<asp:RequiredFieldValidator ID="reqStartDate" CssClass="errorClass" runat="server"
												ValidationGroup="Add" ControlToValidate="txtStartDate" ErrorMessage="*" Display="Dynamic"></asp:RequiredFieldValidator>
                                            <div class="input-group date datePicker" id="startDate" data-target-input="nearest">
                                                <asp:TextBox ID="txtStartDate" runat="server" CssClass="form-control form-control-sm datetimepicker-input" MaxLength="10" AutoPostBack="false" data-target="#startDate"/>
                                                <div class="input-group-append" data-target="#startDate" data-toggle="datetimepicker">
                                                    <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                                </div>
                                            </div>
										</div>
										<div class="col col-md">
											<span>Arrival Time</span>
											<asp:RequiredFieldValidator ID="reqArrivalTime" CssClass="errorClass" runat="server"
												ValidationGroup="Add" ControlToValidate="txtArrivalTime" ErrorMessage="*" Display="Dynamic"></asp:RequiredFieldValidator>
											<div class="input-group date timePicker" id="arvlstartTime" data-target-input="nearest">
												<asp:TextBox ID="txtArrivalTime" CssClass="form-control form-control-sm datetimepicker-input timepicker" runat="server" data-target="#arvlstartTime"></asp:TextBox>
												<div class="input-group-append" data-target="#arvlstartTime" data-toggle="datetimepicker">
													<div class="input-group-text"><i class="far fa-clock"></i></div>
												</div>
											</div>
										</div>
										<div class="col col-md">
											<span>End Date</span>
											<asp:RequiredFieldValidator ID="reqEndDate" CssClass="errorClass" runat="server"
												ValidationGroup="Add" ControlToValidate="txtEndDate" ErrorMessage="*" Display="Dynamic"></asp:RequiredFieldValidator>
                                            <div class="input-group date datePicker" id="endDate" data-target-input="nearest">
                                                <asp:TextBox ID="txtEndDate" runat="server" CssClass="form-control form-control-sm datetimepicker-input" MaxLength="10" AutoPostBack="false" data-target="#endDate"/>
                                                <div class="input-group-append" data-target="#endDate" data-toggle="datetimepicker">
                                                    <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                                </div>
                                            </div>
										</div>
									</div>
									<div class="row form-group">
										<div class="col col-md">
											<span>Depart Time</span>
											<asp:RequiredFieldValidator ID="reqDepartTime" CssClass="errorClass" runat="server"
												ValidationGroup="Add" ControlToValidate="txtDepartTime" ErrorMessage="*" Display="Dynamic"></asp:RequiredFieldValidator>
											<div class="input-group date timePicker" id="dprtEndTime" data-target-input="nearest">
												<asp:TextBox ID="txtDepartTime" CssClass="form-control form-control-sm datetimepicker-input timepicker" runat="server" data-target="#dprtEndTime"></asp:TextBox>
												<div class="input-group-append" data-target="#dprtEndTime" data-toggle="datetimepicker">
													<div class="input-group-text"><i class="far fa-clock"></i></div>
												</div>
											</div>
										</div>
										<div class="col col-md">
											<span># of Nights</span>
											<asp:Label runat="server" CssClass="text-bold" Text="<%$ Resources: lblNoOfNightTxt %>" ID="lblNoOfNight"></asp:Label>
										</div>
									</div>
								</div>
							</div>

							<div class="row">
								<div class="col-2 col-md-2">
									<asp:RadioButton ID="rdWeekly" GroupName="ScheduleGroup" onchange="ScheduleDetailRadioChange(this);" Text="<%$ Resources: rdWeeklyTxt %>" runat="server" />
									<asp:CustomValidator ID="reqChWeekly" ErrorMessage="*" ValidationGroup="Add" ForeColor="Red"
										ClientValidationFunction="ValidateCheckBoxList" runat="server" />
								</div>
								<div id="pnlWeekly" runat="server" class="col-10 col-md-10">
									<div class="row">
										<div class="col col-md">
											<asp:CheckBox ID="chkMonday" runat="server" Text="<%$ Resources: CHkDay1 %>" />
										</div>
										<div class="col col-md">
											<asp:CheckBox ID="chkTuesday" runat="server" Text="<%$ Resources: CHkDay2 %>" />
										</div>
										<div class="col col-md">
											<asp:CheckBox ID="chkWednesday" runat="server" Text="<%$ Resources: CHkDay3 %>" />
										</div>
										<div class="col col-md">
											<asp:CheckBox ID="chkThursday" runat="server" Text="<%$ Resources: CHkDay4 %>" />
										</div>
									</div>
									<div class="row form-group">
										<div class="col col-md">
											<asp:CheckBox ID="chkFriday" runat="server" Text="<%$ Resources: CHkDay5 %>" />
										</div>
										<div class="col col-md">
											<asp:CheckBox ID="chkSaturday" runat="server" Text="<%$ Resources: CHkDay6 %>" />
										</div>
										<div class="col col-md">
											<asp:CheckBox ID="chkSunday" runat="server" Text="<%$ Resources: CHkDay7 %>" />
										</div>
									</div>
								</div>
							</div>

							<div class="row form-group">
								<div class="col-2 col-md-2">
									<asp:RadioButton ID="rdMonthly" GroupName="ScheduleGroup" onchange="ScheduleDetailRadioChange(this);" Text="<%$ Resources: rdMonthlyTxt %>" runat="server" />
								</div>
								<div id="pnlMonthly" runat="server" class="col-10 col-md-10">
									<div class="row">
										<div class="col col-md">
											<asp:DropDownList ID="ddlMonthly" CssClass="form-control form-control-sm searchable" runat="server">
											</asp:DropDownList>
										</div>
										<div class="col col-md">
											<span><%=Localize("pnlMonthlyTxt") %></span>
										</div>
									</div>
								</div>
							</div>

							<div class="row form-group">
								<div class="col-2 col-md-2">
									<asp:RadioButton ID="rdYearly" GroupName="ScheduleGroup" onchange="ScheduleDetailRadioChange(this);" Text="<%$ Resources: rdYearlyTxt %>" runat="server" />
								</div>
								<div id="pnlYearly" runat="server" class="col-10 col-md-10">
									<div class="row">
										<div class="col col-md">
											<asp:DropDownList ID="ddlYearly" CssClass="form-control form-control-sm searchable" runat="server">
												<asp:ListItem Text="<%$ Resources: DdlMonth1 %>" Value="1"></asp:ListItem>
												<asp:ListItem Text="<%$ Resources: DdlMonth2 %>" Value="2"></asp:ListItem>
												<asp:ListItem Text="<%$ Resources: DdlMonth3 %>" Value="3"></asp:ListItem>
												<asp:ListItem Text="<%$ Resources: DdlMonth4 %>" Value="4"></asp:ListItem>
												<asp:ListItem Text="<%$ Resources: DdlMonth5 %>" Value="5"></asp:ListItem>
												<asp:ListItem Text="<%$ Resources: DdlMonth6 %>" Value="6"></asp:ListItem>
												<asp:ListItem Text="<%$ Resources: DdlMonth7 %>" Value="7"></asp:ListItem>
												<asp:ListItem Text="<%$ Resources: DdlMonth8 %>" Value="8"></asp:ListItem>
												<asp:ListItem Text="<%$ Resources: DdlMonth9 %>" Value="9"></asp:ListItem>
												<asp:ListItem Text="<%$ Resources: DdlMonth10 %>" Value="10"></asp:ListItem>
												<asp:ListItem Text="<%$ Resources: DdlMonth11 %>" Value="11"></asp:ListItem>
												<asp:ListItem Text="<%$ Resources: DdlMonth12 %>" Value="12"></asp:ListItem>
											</asp:DropDownList>
										</div>
										<div class="col col-md">
											<span>Month</span>
										</div>
										<div class="col col-md">
											<asp:DropDownList ID="ddlDaysYearly" runat="server" CssClass="form-control form-control-sm searchable">
											</asp:DropDownList>
										</div>
										<div class="col col-md">
											<%=Localize("ddlDaysYearlyTxt") %>
										</div>
									</div>
								</div>
							</div>

							<div class="row form-group">
								<div class="col-2 col-md-2">
									<asp:Label ID="lblRecurrenceRange" Text="<%$ Resources: lblRecurrenceRangeTxt %>" runat="server"></asp:Label>
								</div>
								<div id="pnlRecurrence" runat="server" class="col-10 col-md-10">
									<div class="row">
										<div class="col col-md mt-2">
											<span>Start Date</span>
											<asp:RequiredFieldValidator ID="reqRecurrenceRangeStartDate" ControlToValidate="txtRecurrenceRangeStartDate"
												runat="server" Display="Dynamic" ValidationGroup="Add" ErrorMessage="*" CssClass="errorClass">
											</asp:RequiredFieldValidator>
											<div class="input-group date datePicker" id="eventStartDate" data-target-input="nearest">
												<asp:TextBox ID="txtRecurrenceRangeStartDate" runat="server" CssClass="form-control form-control-sm datetimepicker-input" MaxLength="10" AutoPostBack="false" data-target="#eventStartDate" />
												<div class="input-group-append" data-target="#eventStartDate" data-toggle="datetimepicker">
													<div class="input-group-text"><i class="fa fa-calendar"></i></div>
												</div>
											</div>
										</div>
										<div class="col col-md">
											<asp:RadioButton ID="rdEndBy" GroupName="Occurence" onchange="RecurrenceRadioChange(this);" Checked="true" runat="server" Text="<%$ Resources: rdEndByTxt %>" />
											<asp:RequiredFieldValidator ID="reqtxtEndBy" CssClass="errorClass" runat="server"
												ValidationGroup="Add" ControlToValidate="txtEndBy" ErrorMessage="*" Display="Dynamic"></asp:RequiredFieldValidator>
											<div class="input-group date datePicker" id="eventEndDate" data-target-input="nearest">
												<asp:TextBox ID="txtEndBy" runat="server" CssClass="form-control form-control-sm datetimepicker-input" MaxLength="10" AutoPostBack="false" data-target="#eventEndDate" />
												<div class="input-group-append" data-target="#eventEndDate" data-toggle="datetimepicker">
													<div class="input-group-text"><i class="fa fa-calendar"></i></div>
												</div>
											</div>
										</div>
										<div class="col col-md">
											<asp:RadioButton ID="rdOccueences" GroupName="Occurence" onchange="RecurrenceRadioChange(this);" runat="server" Text="<%$ Resources: rdOccueencesTxt %>" />
											<asp:RequiredFieldValidator ID="reqtxtOccueences" CssClass="errorClass" runat="server"
												ValidationGroup="Add" ControlToValidate="txtOccueences" ErrorMessage="*" Display="Dynamic"></asp:RequiredFieldValidator>
											<asp:TextBox ID="txtOccueences" CssClass="form-control form-control-sm numeric" runat="server"></asp:TextBox>
										</div>
										<div class="col col-md">
											<asp:RadioButton ID="rdNoEndDate" GroupName="Occurence" onchange="RecurrenceRadioChange(this);" runat="server" Text="<%$ Resources: rdNoEndDateTxt %>" />
										</div>
									</div>
								</div>
							</div>

							<div class="row form-group">
								<div class="col-2 col-md-2 mt-4">
									<asp:Label ID="lblTourTime" runat="server" Text="<%$ Resources: lblTourTimeTxt %>"></asp:Label>
								</div>
								<div id="pnlTourTime" runat="server" class="col-10 col-md-10">
									<div class="row">
										<div class="col col-md">
											<asp:Label ID="lblTourArrivalTime1" runat="server" Text="<%$ Resources: lblTourArrivalTime1Txt %>"></asp:Label>
											<asp:RequiredFieldValidator ID="reqtxtTourArrivalTime" CssClass="errorClass" runat="server"
												ValidationGroup="Add" ControlToValidate="txtTourArrivalTime" ErrorMessage="*"
												Display="Dynamic"></asp:RequiredFieldValidator>
											<div class="input-group date timePicker" id="tourArrvlTime" data-target-input="nearest">
												<asp:TextBox ID="txtTourArrivalTime" CssClass="form-control form-control-sm datetimepicker-input timepicker" runat="server" data-target="#tourArrvlTime"></asp:TextBox>
												<div class="input-group-append" data-target="#tourArrvlTime" data-toggle="datetimepicker">
													<div class="input-group-text"><i class="far fa-clock"></i></div>
												</div>
											</div>
										</div>

										<div class="col col-md">
											<asp:Label ID="lblTourDepartTime1" runat="server" Text="<%$ Resources: lblTourDepartTime1Txt %>"></asp:Label>
											<asp:RequiredFieldValidator ID="reqtxtTourDepartTime" CssClass="errorClass" runat="server"
												ValidationGroup="Add" ControlToValidate="txtTourDepartTime" ErrorMessage="*"
												Display="Dynamic"></asp:RequiredFieldValidator>
											<div class="input-group date timePicker" id="tourDprtTime" data-target-input="nearest">
												<asp:TextBox ID="txtTourDepartTime" CssClass="form-control form-control-sm datetimepicker-input timepicker" runat="server" data-target="#tourDprtTime"></asp:TextBox>
												<div class="input-group-append" data-target="#tourDprtTime" data-toggle="datetimepicker">
													<div class="input-group-text"><i class="far fa-clock"></i></div>
												</div>
											</div>

										</div>

										<div class="col col-md">
											<span><%=Localize("TourNigjtTxt") %></span>
											<asp:RequiredFieldValidator ID="reqtxtTourNoOfNight" CssClass="errorClass" runat="server"
												ValidationGroup="Add" ControlToValidate="txtTourNoOfNight" ErrorMessage="*" Display="Dynamic"></asp:RequiredFieldValidator>
											<asp:TextBox ID="txtTourNoOfNight" CssClass="form-control form-control-sm numeric" runat="server" MaxLength="2"></asp:TextBox>
										</div>
									</div>
								</div>
							</div>

							<div class="row form-group">
								<div class="col-6 col-md-6">
									<asp:Label ID="lblCommisionStrategy" Text="<%$ Resources: lblCommisionStrategyTxT %>" runat="server"></asp:Label>
								</div>
								<div class="col-6 col-md-6">
									<asp:Label ID="lblOffer" Text="<%$ Resources: lblOfferTxt %>" runat="server"></asp:Label>
								</div>
							</div>

							<div class="row form-group">
								<div class="col-1 col-md-1 mt-2">
									<asp:RadioButton ID="rdNoCommission" Checked="true" GroupName="CommisionStrategy" onchange="CommisionStrategyRadioChange(this);" Text="" runat="server" />
								</div>
								<div class="col-5 col-md-5">
									<asp:Label ID="lblNoCommission" Text="<%$ Resources: lblNoCommissionTxt %>" runat="server"></asp:Label>
								</div>
								<div class="col-3 col-md-3">
									<asp:CheckBox ID="chkComp" onchange="chkCompChange(this);" Text="<%$ Resources: chkCompTxt %>" runat="server" />
								</div>
								<div class="col-3 col-md-3">
									<asp:DropDownList ID="ddlComp" Enabled="false" runat="server" CssClass="form-control form-control-sm searchable">
									</asp:DropDownList>
									<asp:RequiredFieldValidator ID="reqDdlComp" Enabled="false" runat="server" ValidationGroup="Add"
										ErrorMessage="*" ControlToValidate="ddlComp" Display="Dynamic" CssClass="error"
										InitialValue="0"></asp:RequiredFieldValidator>
								</div>
							</div>

							<div class="row form-group">
								<div class="col-1 col-md-1 mt-4">
									<asp:RadioButton ID="rdPerCustomer" GroupName="CommisionStrategy" onchange="CommisionStrategyRadioChange(this);"
										Text="" runat="server" />
								</div>
								<div class="col-5 col-md-5">
									<asp:Label ID="lblPerCustomer" Text="<%$ Resources: lblPerCustomerTxt %>" runat="server"></asp:Label>
									<asp:RequiredFieldValidator ID="reqPerCustomer" ControlToValidate="txtPerCustomer"
										Display="Dynamic" ForeColor="Red" ValidationGroup="Save" runat="server" ErrorMessage="*"></asp:RequiredFieldValidator>
									<asp:TextBox ID="txtPerCustomer" CssClass="form-control form-control-sm Decimal" onkeypress="return IsDecimal(this,event);" runat="server"></asp:TextBox>
								</div>
								<div class="col-3 col-md-3">
									<asp:CheckBox ID="chkBucketAward" onchange="chkBucketAwardChange(this);" Text="<%$ Resources: chkBucketAwardTxt %>" runat="server" />
								</div>
								<div class="col-3 col-md-3">
									<asp:DropDownList ID="ddlchkBucketAward" Enabled="false" runat="server" CssClass="form-control form-control-sm searchable">
									</asp:DropDownList>
									<asp:RequiredFieldValidator ID="reqddlchkBucketAward" Enabled="false" runat="server"
										ValidationGroup="Add" ErrorMessage="*" ControlToValidate="ddlchkBucketAward"
										Display="Dynamic" CssClass="error" InitialValue="0"></asp:RequiredFieldValidator>
								</div>
							</div>

							<div class="row form-group">
								<div class="col-1 col-md-1 mt-4">
									<asp:RadioButton ID="rdCustomerSpend" GroupName="CommisionStrategy" onchange="CommisionStrategyRadioChange(this);" Text="" runat="server" />
								</div>
								<div class="col-5 col-md-5">
									<asp:Label ID="lblCustomerSpend" Text="<%$ Resources: reqCustomerSpendTxt %>" runat="server"></asp:Label>
									<asp:RequiredFieldValidator ID="reqCustomerSpend" runat="server" ValidationGroup="Save"
										ErrorMessage="*" ControlToValidate="txtCustomerSpend" Display="Dynamic" CssClass="error"></asp:RequiredFieldValidator>
									<asp:TextBox ID="txtCustomerSpend" CssClass="form-control form-control-sm Decimal" onkeypress="return IsDecimal(this,event);" runat="server"></asp:TextBox>
								</div>
								<div class="col-3 col-md-3">
									<asp:CheckBox ID="chkOfferr" Text="<%$ Resources: chkOfferrTxt %>" onchange="chkOtherChange(this);" runat="server" />
								</div>
								<div class="col-3 col-md-3">
									<asp:ListBox ID="ddlOffers" runat="server" SelectionMode="Multiple" Height="0%" Width="0%" Style="display: none" CssClass="form-control form-control-sm" />
									 <asp:CustomValidator ControlToValidate="ddlOffers" ValidationGroup="Add" ID="reqddlOffer" ErrorMessage="*"
                                        ForeColor="Red" ValidateEmptyText="true" ClientValidationFunction="ValidateMultiSelect" runat="server" Display="Dynamic" />
								</div>
							</div>

							<div class="row form-group">
								<div class="col-1 col-md-1 mt-4">
									<asp:RadioButton ID="rdPerBus" GroupName="CommisionStrategy" Text=" " onchange="CommisionStrategyRadioChange(this);" runat="server" />
								</div>
								<div class="col-5 col-md-5">
									<asp:Label ID="lblrdPerBus" Text="<%$ Resources: lblrdPerBusTxt %>" runat="server"></asp:Label>
									<asp:RequiredFieldValidator ID="reqPerBus" runat="server" ValidationGroup="Save"
										ErrorMessage="*" ControlToValidate="txtPerBus" Display="Dynamic" CssClass="error"></asp:RequiredFieldValidator>
									<asp:TextBox ID="txtPerBus" CssClass="form-control form-control-sm Decimal" onkeypress="return IsDecimal(this,event);" runat="server"></asp:TextBox>
								</div>
								<div class="col-3 col-md-3">
									<asp:CheckBox ID="chkPromoAmount" Text="<%$ Resources: chkPromoAmountTxt %>" onchange="chkPromoChange(this);" runat="server" />
								</div>
								<div class="col-3 col-md-3">
									<asp:TextBox ID="txtPromoAmount" Enabled="false" CssClass="form-control form-control-sm numeric" runat="server"></asp:TextBox>
									<asp:RequiredFieldValidator ID="reqPromoAmount" Enabled="false" runat="server"
										ValidationGroup="Add" ErrorMessage="*" ControlToValidate="txtPromoAmount"
										Display="Dynamic" CssClass="error"></asp:RequiredFieldValidator>
								</div>
							</div>

							<div class="row form-group">
								<div class="col-1 col-md-1 mt-4">
									<asp:RadioButton ID="rdTieredStrategy" GroupName="CommisionStrategy" Text=" " onchange="CommisionStrategyRadioChange(this);" runat="server" />
								</div>
								<div class="col-5 col-md-5">
									<asp:Label ID="lblTieredStrategy" Text="<%$ Resources: lblTieredStrategyTxt %>" runat="server"></asp:Label>
									<asp:RequiredFieldValidator ID="reqTieredCommission" runat="server" ValidationGroup="Save"
										ErrorMessage="*" ControlToValidate="ddlTieredStrategy" Display="Dynamic" CssClass="error"
										InitialValue="0"></asp:RequiredFieldValidator>
									<asp:DropDownList ID="ddlTieredStrategy" runat="server" CssClass="form-control form-control-sm searchable">
										<asp:ListItem Value="0">Select One</asp:ListItem>
									</asp:DropDownList>
								</div>
								<div class="col-3 col-md-3">
									<asp:Label ID="lblExpiry" runat="server"><%=Localize("Expiration") %></asp:Label>
									<asp:RequiredFieldValidator ID="reqExpiry" Enabled="false" runat="server"
										ValidationGroup="Add" ErrorMessage="*" ControlToValidate="txtExpiry"
										Display="Dynamic" CssClass="error"></asp:RequiredFieldValidator>
									<asp:TextBox ID="txtExpiry" Enabled="false" CssClass="form-control form-control-sm numeric" runat="server" MaxLength="3"></asp:TextBox>
								</div>
								<div class="col-3 col-md-3 mt-4">
									<asp:DropDownList ID="ddlExpiry" Enabled="false" runat="server" CssClass="form-control form-control-sm searchable">
										<asp:ListItem Text="<%$ Resources: ddlExpiryTxt1 %>" Selected="True"></asp:ListItem>
										<asp:ListItem Text="<%$ Resources: ddlExpiryTxt2 %>"></asp:ListItem>
									</asp:DropDownList>
								</div>
							</div>

							<div class="row form-group">
								<div class="col-3 col-md-3">
									<asp:Label ID="lblLetterTemplate" Text="<%$ Resources: lblLetterTemplateTxt %>" runat="server"></asp:Label>
									<asp:RequiredFieldValidator ID="reqddlLetterTemplate" runat="server" ValidationGroup="Add"
										ErrorMessage="*" ControlToValidate="ddlLetterTemplate" Display="Dynamic" CssClass="errorClass"
										InitialValue="0"></asp:RequiredFieldValidator>
									<asp:DropDownList ID="ddlLetterTemplate" CssClass="form-control form-control-sm" runat="server">
									</asp:DropDownList>
								</div>
								<div class="col-3 col-md-3">
									<asp:Label ID="lblMeals" Text="<%$ Resources: lblMealsMeals %>" runat="server"></asp:Label>
									<asp:TextBox ID="txtBoxMeals" CssClass="form-control form-control-sm Decimal" onkeypress="return IsDecimal(this,event);" runat="server"></asp:TextBox>
								</div>
								<div class="col-3 col-md-3">
									<asp:Label ID="lblAdCoOp" Text="<%$ Resources: lblAdCoOpTxt %>" runat="server"></asp:Label>
									<asp:TextBox ID="txtBoxAdCoOp" CssClass="form-control form-control-sm Decimal" onkeypress="return IsDecimal(this,event);" runat="server"></asp:TextBox>
								</div>
								<div class="col-3 col-md-3">
									<asp:Label ID="lblOtherDbt" Text="<%$ Resources: lblOtherDbtTxt %>" runat="server"></asp:Label>
									<asp:TextBox ID="txtBoxOtherDbt" CssClass="form-control form-control-sm Decimal" onkeypress="return IsDecimal(this,event);" runat="server"></asp:TextBox>
								</div>
							</div>

							<div class="row form-group">
								<div class="col col-md text-right">
									<asp:UpdatePanel ID="pnlAdd" runat="server">
										<ContentTemplate>
											<asp:Button ID="btnAdd" CssClass="btn btn-sm btn-primary" ValidationGroup="Add" runat="server" Text="<%$Resources:btnAddTxt %>" OnClick="btnAdd_Click" />
										</ContentTemplate>
										<Triggers>
											<asp:AsyncPostBackTrigger ControlID="btnAdd" />
										</Triggers>
									</asp:UpdatePanel>
								</div>
							</div>

							<div class="row form-group">
								<div class="col-12 col-md-12">
									<asp:UpdatePanel ID="uppnlGrd" runat="server" UpdateMode="Conditional">
										<ContentTemplate>
											<ig:WebDataGrid ID="grdSchedules" runat="server" Width="99%" Height="200px" border="0"
												ShowHeader="true" cellpadding="0" StyleSetName="Default" initialdatabinddepth="-1"
												DataKeyFields="ID" key="ID" autogeneratebands="False" AutoGenerateColumns="False"
												EnableDataViewState="True">
												<Columns>
													<ig:BoundDataField Key="ScheduleTypeText" DataFieldName="ScheduleTypeText" Width="10%">
														<Header Text="<%$ Resources: WebDataGridColumnHeaderType %>"></Header>
													</ig:BoundDataField>
													<ig:BoundDataField Key="OccuranceText" DataFieldName="OccuranceText" Width="13%">
														<Header Text="<%$ Resources: WebDataGridColumnHeaderOccurs %>"></Header>
													</ig:BoundDataField>
													<ig:BoundDataField Key="StartDateText" DataFieldName="StartDateText" Width="13%">
														<Header Text="<%$ Resources: WebDataGridColumnHeaderStartDate %>"></Header>
													</ig:BoundDataField>
													<ig:BoundDataField Key="EndDateText" DataFieldName="EndDateText" Width="13%">
														<Header Text="<%$ Resources: WebDataGridColumnHeaderEndDate %>"></Header>
													</ig:BoundDataField>
													<ig:BoundDataField Key="TourArrivalText" DataFieldName="TourArrivalText" Width="11%">
														<Header Text="<%$ Resources: WebDataGridColumnHeaderArrivalTime %>"></Header>
													</ig:BoundDataField>
													<ig:BoundDataField Key="TourDepartText" DataFieldName="TourDepartText" Width="11%">
														<Header Text="<%$ Resources: WebDataGridColumnHeaderDepartDate %>"></Header>
													</ig:BoundDataField>
													<ig:BoundDataField Key="TourNumberOfNights" DataFieldName="TourNumberOfNights" Width="7%">
														<Header Text="<%$ Resources: WebDataGridColumnHeaderNight %>"></Header>
													</ig:BoundDataField>
													<ig:BoundDataField Key="EndBy" DataFieldName="EndDateText" Width="13%">
														<Header Text="<%$ Resources: WebDataGridColumnHeaderEndBy %>"></Header>
													</ig:BoundDataField>
													<ig:TemplateDataField Key="Remove">
														<ItemTemplate>
															<asp:ImageButton ID="btnRemove" runat="server" ImageUrl="~/Images/buttonDeleteGrid.png"
																OnClick="btnRemoveSchedule_Click" />
														</ItemTemplate>
														<Header Text="<%$ Resources: WebDataGridColumnHeaderRemove %>"></Header>
													</ig:TemplateDataField>
												</Columns>
												<EmptyRowsTemplate>
													<span><%=Localize("NoDataFoundMsg") %></span>
												</EmptyRowsTemplate>
												<Behaviors>
													<ig:Activation Enabled="true" />
												</Behaviors>
											</ig:WebDataGrid>
										</ContentTemplate>
										<Triggers>
											<%--  <asp:PostBackTrigger ControlID="btnAdd" />--%>
											<asp:AsyncPostBackTrigger ControlID="btnAdd" />
										</Triggers>
									</asp:UpdatePanel>
								</div>
							</div>

							<div class="row">
								<div class="form-group col-12 col-md-12 text-center">
									<asp:Label ID="lblError" runat="server"></asp:Label>
								</div>
							</div>
						</ContentTemplate>
					</asp:UpdatePanel>
				</div>

				<div class="card-footer text-right">
					<asp:UpdatePanel ID="updPnal" runat="server">
						<ContentTemplate>
							<asp:Button ID="btnSave" runat="server" OnClientClick="Validate(); showProgressBar();" OnClick="btnSave_Agreement" CssClass="btn btn-sm btn-info" Text="<%$Resources:btnSaveTxt %>" ValidationGroup="Save" />
							<asp:Button ID="btnCancel" runat="server" OnClientClick="Cancel();" CssClass="btn btn-sm btn-secondary" Text="<%$Resources:btnCancelTxt %>" />
						</ContentTemplate>
					</asp:UpdatePanel>
				</div>
				<script type="text/javascript">
					
				</script>
			</div>
        </div>

        <div id="divInsurancePopup" class="modal fade">
            <div class="modal-dialog">
                <div class="modal-content">
                    <div class="modal-header bg-info">
                        <h4 class="modal-title">Notification</h4>
                        <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                            <span aria-hidden="true">&times;</span>
                        </button>
                    </div>
                    <asp:UpdatePanel ID="updPnlInsurance" runat="server">
                        <ContentTemplate>
                            <div class="modal-body" id="div2" runat="server">
                                <div class="row">
                                    <div class="col-12 text-center">
                                        <asp:Label ID="lblArrivedMessage" runat="server"></asp:Label>
                                    </div>
                                </div>
                                <div class="row pt-2">
                                    <div class="col-12 text-center">
                                        <asp:Button ID="btnYesClicked" OnClientClick="disableSpeceficDateValidator();" OnClick="btnInsuranceYes_Click"
                                            CssClass="btn btn-sm btn-info" runat="server" Text="<%$Resources:btnYesClickedTxt %>" />
                                        <asp:Button ID="btnNoClicked" CssClass="btn btn-sm btn-secondary" data-dismiss="modal"
                                            runat="server" Text="<%$Resources:btnNoClickedTxt %>" />
                                    </div>
                                </div>
                            </div>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </div>
            </div>
        </div>

        <div id="divAlertModalPopup" class="modal fade">
            <div class="modal-dialog">
                <div class="modal-content">
                    <div class="modal-header bg-info">
                        <h4 class="modal-title">Notification</h4>
                        <button type="button" class="close" data-dismiss="modal" aria-label="Close" onclick="Cancel();">
                            <span aria-hidden="true">&times;</span>
                        </button>
                    </div>
                    <div class="modal-body" id="div1" runat="server">
                        <div class="row">
                            <div class="col-12 text-center">
                                <span>Successfully Saved Agreement.Please close and refresh.</span>
                            </div>
                        </div>
                        <div class="row pt-2">
                            <div class="col-12 text-center">
                                <asp:Button ID="btnClose" runat="server" CssClass="btn btn-success" Text="OK" OnClientClick="Cancel();" />
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>

        <%--Pop Ups--%>
		<div id="dvDilog" style="position: absolute; border-style: solid; display: none; height: 150px; width: 400px; top: 17%; left: 10%; border: 0"
			class="window">
			<div class="popup-header bg-color" id="dvpopupheader">
				<%=Localize("ViewTourTxt") %>
			</div>
			<div id="loginmodal" style="margin-top: 10%">
				<div id="messagearea" style="text-align: center;">
				</div>
				<div id="buttonarea" style="margin-top: 8%; padding-right: 2%" class="GoRight">
					<input type="button" onclick="Close();" class="btn small" value="Ok" />

				</div>
			</div>
		</div>
		<div id="mask">
		</div>
    <uc:Message runat="server" ID="CommonPopup" OnCancel= "CommonPopup_Cancel" Visible="false" />
	</form>

	<script type="text/javascript" src="Themes/plugins/bootstrap/js/bootstrap.bundle.min.js"></script>
	<script type="text/javascript" src="Themes/plugins/jqvmap/jquery.vmap.min.js"></script>
	<script type="text/javascript" src="Themes/plugins/jqvmap/maps/jquery.vmap.usa.js"></script>
	<script type="text/javascript" src="Themes/plugins/moment/moment.min.js"></script>
	<script type="text/javascript" src="Themes/plugins/daterangepicker/daterangepicker.js"></script>

	<script type="text/javascript" src="Themes/plugins/tempusdominus-bootstrap-4/js/tempusdominus-bootstrap-4.min.js"></script>
	<script type="text/javascript" src="Themes/dist/js/adminlte.js"></script>
	<script type="text/javascript" src="Themes/plugins/select2/js/select2.full.min.js"></script>
	<script type="text/javascript" src="Themes/plugins/bootstrap-multiselect/bootstrap-multiselect.js"></script>

	<script type="text/javascript" src="Scripts/webapp-master.js"></script>

	<script type="text/javascript">
        function ValidateMultiSelect(sender, args) {
            if (!$('#chkOfferr').is(":checked")) { args.IsValid = true }
            else { args.IsValid = $("[id*=ddlOffers] option:selected").length > 0 };

        }
						function RenderMultiSelectDropDown() {
							$('#<%=ddlOffers.ClientID%>').multiselect({
								buttonClass: 'form-control form-control-sm text-left',
								buttonWidth: '100%',
								maxHeight: 300,
								numberDisplayed: 1,
								includeSelectAllOption: true,
								nonSelectedText: '----Select Offer----',
								nSelectedText: 'selected',
								allSelectedText: 'All selected',
								selectAllText: 'Select all'
							});
						}

						function Cancel() {
							parent.hideModalPopup('lgCommonModalPopup1');
						}

						$('.datePicker').datetimepicker({							
                            format: 'MM/DD/yyyy',
							//format: getLocaleDateString($('#ctl00_hdnDateFormat').val()),  //'MM/DD/yyyy',
							useCurrent: false                            
						});

						$('.timePicker').datetimepicker({
							format: 'LT',
							useCurrent: false
						});

						$('#startDate').datetimepicker({							
                            format: 'MM/DD/yyyy',                            
                            useCurrent: false,
                            minDate: new Date('<%= DateTime.Today.ToString()%>')
						});

						$('#endDate').datetimepicker({
							format: 'MM/DD/yyyy',
							useCurrent: false,
                            minDate: new Date('<%= DateTime.Today.ToString()%>')
						});
						
						// Getting called after page postback
						Sys.WebForms.PageRequestManager.getInstance().add_endRequest(EndRequestHandler);
						function EndRequestHandler(sender, args) {
							$('.searchable').select2({});

							$('.datePicker').datetimepicker({
								format: 'MM/DD/yyyy',
								useCurrent: false                        
							});

							$('.timePicker').datetimepicker({
								format: 'LT',
								useCurrent: false
							});

                            $('#startDate').datetimepicker({
                                format: 'MM/DD/yyyy',
                                useCurrent: false,
                                minDate: new Date('<%= DateTime.Today.ToString()%>')
                            });

                            $('#endDate').datetimepicker({
                                format: 'MM/DD/yyyy',
                                useCurrent: false,
                                minDate: new Date('<%= DateTime.Today.ToString()%>')
							});                            
						}


						$(document).ready(function () {

							RenderMultiSelectDropDown();
							$("#<%=ddlOffers.ClientID%>").multiselect('deselectAll', true);
							$("#<%=ddlOffers.ClientID%>").multiselect('updateButtonText');
                            $("#<%=ddlOffers.ClientID%>").multiselect("disable");

			var prm = Sys.WebForms.PageRequestManager.getInstance();
			prm.add_endRequest(function () {
				RenderMultiSelectDropDown();
			});                            


		});	

    </script>

</body>
</html>
