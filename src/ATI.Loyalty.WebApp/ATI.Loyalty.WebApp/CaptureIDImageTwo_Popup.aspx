<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="CaptureIDImageTwo_Popup.aspx.cs"
    Inherits="ATI.Loyalty.WebApp.CaptureIDImageTwo_Popup" %>
<%@ Register Src="~/MessageControls/ucMessage.ascx" TagName="Message" TagPrefix="uc1" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head>
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>Loyalty Web</title>
    <!--meta tags-->
    <meta name="keywords" content="" />
    <meta name="description" content="" />
    <link href="Themes/google-font.css" rel="stylesheet" />
    <link href="Themes/plugins/fontawesome-free/css/all.min.css" rel="stylesheet" />
    <link href="Themes/plugins/tempusdominus-bootstrap-4/css/tempusdominus-bootstrap-4.min.css" rel="stylesheet" />
    <link href="Themes/dist/css/adminlte.min.css" rel="stylesheet" />
    <link href="Themes/plugins/daterangepicker/daterangepicker.css" rel="stylesheet" />
    <link href="Themes/plugins/jqvmap/jqvmap.min.css" rel="stylesheet" />

    <link href="Themes/plugins/select2/css/select2.min.css" rel="stylesheet" />
    <link href="Themes/plugins/select2-bootstrap4-theme/select2-bootstrap4.min.css" rel="stylesheet" />
    <link href="Themes/custom.css" rel="stylesheet" />

    <style type="text/css">
        .calendar {
            display: none;
            position: absolute;
            width: 150px;
        }

        .Display1 {
            display: none;
        }

        #newPreview {
            filter: progid:DXImageTransform.Microsoft.AlphaImageLoader(sizingMethod=scale);
        }
    </style>
    <script src="JS/jquery.min.js" type="text/javascript"></script>
    <script src="JS/IDScan/IdErrorDescription.js" type="text/javascript"></script>
    <script src="JS/IDScan/ScannerErrorDescription.js" type="text/javascript"></script>
    <script type="text/JavaScript" src="JS/IDScan//SDKLicenseKey.js"></script>
    <script type="text/JavaScript" src="JS/IDScan//ScannerTypeDetection.js"></script>
    <script type="text/javascript" src="JS/IDScan//jquery-1.5.1.min.js"></script>
    <script type="text/javascript" src="JS/IDScan//jquery.base64.min.js"></script>
    <!--Model window script-->
    <script language="javascript" type="text/javascript">
        var CSSNLibActiveX;
        var SDKLicenseKey;

        function ScannerCall() {
            try {
                CSSNLibActiveX = new ActiveXObject("ScanX.CSSNLib"); //create cssn lib sdk active x object
                //alert(CSSNLibActiveX);
                SDKLicenseKey = GetSDKLicenseKey();
                SDKLicenseKey = 'CG1949WEHPCHUL1C';
            }
            catch (e) {
                alert("Scanner device not detected.");
            }
        }

        window.onbeforeunload = winUnload;
        var myinterval;
        var ver;
        function winUnload() {
            //UnInitLibrary();
        }

        function InitLibrary() {
            //ver = getInternetExplorerVersion();
            try {
                var result = CSSNLibActiveX.InitSLibLibrary(SDKLicenseKey); //initialize scan lib sdk with license key
                //alert(result);
                if (result < 1 && result != -13) {
                    ScannerErrors(result);
                    alert("Error in initializing");
                }
                else {
                    scannerName = GetScannerNameByType(CSSNLibActiveX.ScannerType);
                    //alert("Scanner Status: Connected - " + scannerName);
                    //document.getElementById("ConnectionStatus").innerHTML = "<b>Scanner Status: Connected - " + scannerName + "</b>";  //commented on 01/2/2013
                    result = CSSNLibActiveX.InitIdDataLibrary(SDKLicenseKey);
                    if (result < 1 && result != -13) {
                        alert("Error init Id Lib - " + result)
                    }
                    //alert("Success");
                    myinterval = setInterval("CheckCardInsertion()", 500);
                    //document.getElementById("FileLocation").innerHTML = "Images are being displayed from the memory"; //commented on 01/2/2013
                    //document.getElementById("btnScanCard").disabled = false; //commented on 01/2/2013
                    //document.getElementById("btnCalibrate").disabled = false; //commented on 01/2/2013
                    //                 if (ver >= 9.0) {
                    //                     // As the IE version is newer- 9.0 or higher, hence, make the checkbox for Save images to disk visible
                    //                     //document.getElementById("chkbox").style.visibility = "visible"; ////commented on 01/2/2013
                    //                 }
                    //                 else {
                    //                     // If the IE version is older than 9.0 then either the URI is not available (IE 7 and older than that) or the URI limit is very low for displaying the image (IE 8 has URI limit of 32 KB)
                    //                     // Hence leave the check box for Save images to disk hidden.
                    //                     //document.getElementById("cbSaveImageToDisk").checked = true; //commented on 01/2/2013
                    //                     SaveImageToDisk();
                    //                 }
                    //document.getElementById("cbAutoDetectState").checked = true; //commented on 01/2/2013
                    //document.getElementById("cbAutoDetectState").disabled = false; //commented on 01/2/2013
                    //BuildRegions(); //commented on 01/2/2013
                }
            }
            catch (e) {
                alert("Scanner device not detected.");
            }
        }

        function ProcessCard() {
            var stateid = -1;
            // Auto detect crops and rotates the internal image for better OCR results
            stateid = CSSNLibActiveX.AutoDetectState("");
            //                if (stateid < 0)
            //                    IdLibErrors(stateid);
            //        

            var result = CSSNLibActiveX.ProcState("", stateid);
            //            if (result >= 0) {
            CSSNLibActiveX.RefreshData(); //fill all library properties with extracted DL data
            var StrImage1 = $.base64.encode(CSSNLibActiveX.GetFaceImageBufferDirect("", "jpg", stateid));
            document.getElementById('<%=hdnfaceImageval.ClientID%>').value = StrImage1;
            //document.getElementById('dvScanImg').innerHTML = "<img id='scnImg' src= \"data:image/jpg;base64," + StrImage1 + "\" height='0px' width='0px'/>"; 
            //document.getElementById('ImgScanId').src = document.getElementById("scnImg").src;
            //            }
            //            else {
            //                if (result < 0) {
            //                    IdLibErrors(result);
            //                }
            //            }
        }

        function CheckCardInsertion() {
            if (CSSNLibActiveX.PaperInTray() == 1) { ScanCard(); }
            if (CSSNLibActiveX.PressedButton() >= 1) { ScanCard(); }
        }
        function SaveImageToDisk() {
            //commented on 01/2/2013
            //if (document.getElementById("cbSaveImageToDisk").checked == true) {
            //document.getElementById("FileLocation").innerHTML = "C:\\CSSNDemoImages";
            //document.getElementById("instruction").style.visibility = "visible"; //to show it				  								  
            //             }
            //             else {
            //                 document.getElementById("FileLocation").innerHTML = "Images are being displayed from the memory";
            //                 document.getElementById("instruction").style.visibility = "hidden" //to hide it
            //             }
        }

        function ScanCard() {
            ClearData();
            try {
                document.getElementById('divScanAlert').style.display = "none";
                //CSSNLibActiveX.ResetIDFields();
                //alert(CSSNLibActiveX.IsScannerValid());
                if (CSSNLibActiveX.IsScannerValid() != 0) {
                    //                 if (CSSNLibActiveX.IsNeedCalibration() == 1) {
                    //                     CSSNLibActiveX.CalibrateScannerEx();
                    //                 }

                    CSSNLibActiveX.setScanHeight(-1); //auto detect height
                    CSSNLibActiveX.setScanWidth(-1); //auto detect width
                    CSSNLibActiveX.SetResolution(300);
                    //                 if (document.getElementById("cbSaveImageToDisk").checked == true) {  //commented on 01/2/2013
                    //                     CSSNLibActiveX.ScanToFileEx("C:\\CSSNDemoImages\\scannedImage.jpg");  //commented on 01/2/2013
                    //                     document.getElementById('scanImage').innerHTML = "<img id=image src=C:\\CSSNDemoImages\\scannedImage.jpg></img>"  //commented on 01/2/2013
                    //                 } //commented on 01/2/2013
                    //                 else { //commented on 01/2/2013
                    try {
                        CSSNLibActiveX.ScanToFileEx("C:\\CSSNDemoImages\\scannedImage.jpg");
                        //var StrImage = "data:image/jpg;base64" + $.base64.encode(CSSNLibActiveX.GetImageBufferDataDirect("jpg")) + "\"";  //Created 04/02/2013

                        var StrImage = $.base64.encode(CSSNLibActiveX.GetImageBufferDataDirect("jpg"));

                    }
                    catch (e) {

                    }
                    document.getElementById('<%=hdnimageval.ClientID%>').value = StrImage;
                    //alert("Image Content" + StrImage);
                    //document.getElementById('robImg').src = StrImage;
                    //document.getElementById('<%=ImageShow.ClientID%>').src = StrImage; //Created 04/02/2013
                    //                document.getElementById('<%=lnkScanImageSave.ClientID%>').click(); //Created 04/02/2013
                    //document.getElementById('dvScanImg').innerHTML = "<img id='scnImg' src= \"data:image/jpg;base64," + $.base64.encode(CSSNLibActiveX.GetImageBufferDataDirect("jpg")) + "\" height='0px' width='0px'/>"; //commented on 04/02/2013
                    document.getElementById('dvScanImg').innerHTML = "<img id='scnImg' src= \"data:image/jpg;base64," + StrImage + "\" height='0px' width='0px'/>"; //commented on 04/02/2013

                    //alert(document.getElementById("robmonImg").src);
                    //                document.getElementById('robmonImgCopy').src = document.getElementById("robmonImg").src;
                    //alert("src :" +document.getElementById("scnImg").id);
                    try {
                        document.getElementById('ImgScanId').src = document.getElementById("scnImg").src;
                    }
                    catch (Exp) {
                        document.getElementById('ImgScanId').src = "C:\\CSSNDemoImages\\scannedImage.jpg";
                    }
                    var stateid = -1;
                    // Auto detect crops and rotates the internal image for better OCR results
                    stateid = CSSNLibActiveX.AutoDetectState("");
                    if (stateid >= 0) {
                        var result = CSSNLibActiveX.ProcState("", stateid);
                        if (result >= 0) {
                            ProcessCard();
                            document.getElementById('<%=lnkScanImageSave.ClientID%>').click(); //Created 04/02/2013
                        }
                    }
                    else {
                        document.getElementById('divScanAlert').style.display = "block";
                    }
                    //alert(document.getElementById('<%=ImageShow.ClientID%>').id);
                    //}
                    //document.getElementById("btnProcessCard").disabled = false; //commented on 01/2/2013
                    //document.getElementById("btnRotate").disabled = false;  //commented on 01/2/2013
                    //document.getElementById("btnClearData").disabled = false;  //commented on 01/2/2013

                }
                else {
                    alert("Scanner not valid, please check connection to the scanner.")
                }
            }
            catch (e) {
            }
        }

        function UnInitLibrary() {
            CSSNLibActiveX.unInit();
        }

        function ShowImage() {
            document.getElementById('dvScanImg').innerHTML = "<img id='scnImg' src= \"data:image/jpg;base64," + document.getElementById('<%=hdnimageval.ClientID%>').value + "\" height='0px' width='0px'/>"; //commented on 04/02/2013
            try {
                document.getElementById('ImgScanId').src = document.getElementById("scnImg").src;
            }
            catch (Exp) {
                document.getElementById('ImgScanId').src = "C:\\CSSNDemoImages\\scannedImage.jpg";
            }
        }

        function ClearData() {
            try {
                CSSNLibActiveX.ResetIDFields();
                //document.getElementById("text").innerHTML = ""; //commented on 01/2/2013
                //document.getElementById('scanImage').innerHTML = "<img src=images/cardDemo.jpg></img>" //commented on 01/2/2013
                //document.getElementById('sigImage').innerHTML = "<img src=images/signatureDemo.jpg></img>" //commented on 01/2/2013
                //document.getElementById('faceImage').innerHTML = "<img src=images/faceDemo.jpg></img>" //commented on 01/2/2013
            }
            catch (Exp) { }
        }

        var _validFileExtensions = [".jpg", ".jpeg", ".bmp", ".gif", ".png"];
        function PreviewImg(imgFile) {
            if (imgFile.type == "file") {
                var sFileName = imgFile.value;
                if (sFileName.length > 0) {
                    var blnValid = false;
                    for (var j = 0; j < _validFileExtensions.length; j++) {
                        var sCurExtension = _validFileExtensions[j];
                        if (sFileName.substr(sFileName.length - sCurExtension.length, sCurExtension.length).toLowerCase() == sCurExtension.toLowerCase()) {
                            blnValid = true;
                            break;
                        }
                    }

                    if (!blnValid) {
                        alert("Sorry, uploaded file is invalid, allowed extensions are: " + _validFileExtensions.join(", "));
                        document.getElementById("<%=Imbtnuploadpicture.ClientID%>").style.display = "none";
                    } else {
                        document.getElementById("<%=Imbtnuploadpicture.ClientID%>").style.display = "block";
                        var reader = new FileReader();
                        reader.onload = function (e) {
                            document.getElementById('<%=ImageMid.ClientID%>').setAttribute('src', e.target.result);
                            document.getElementById('<%=hidImage.ClientID%>').value = e.target.result;
                        }
                        reader.readAsDataURL(imgFile.files[0]);
                    }
                    return;
                }
            }
        }


        function ShowMain() {
            document.getElementById('tbstep1').style.display = "block";
            document.getElementById('tbstep3').style.display = "none";
            document.getElementById('tbstep4').style.display = "none";


        }
        function ShowScanID() {
            document.getElementById('tbstep1').style.display = "none";
            document.getElementById('tbstep3').style.display = "none";
            document.getElementById('tbstep4').style.display = "none";
            document.getElementById('DivScanID').style.display = "block";
            InitLibrary();
        }
        function ShowUpload() {
            document.getElementById('tbstep1').style.display = "none";
            document.getElementById('tbstep3').style.display = "block";
            document.getElementById('tbstep4').style.display = "none";



        }
        function ShowUploadTwo() {
            document.getElementById('tbstep1').style.display = "block";
            document.getElementById('tbstep3').style.display = "none";
            document.getElementById('tbstep4').style.display = "none";
            document.getElementById('<%=ImageShow.ClientID%>').setAttribute('src', document.getElementById('<%=hidImage.ClientID%>').value);
            //var newimage = document.getElementById("ImageShow");
            //var newPreview = document.getElementById("newPreview");

            //try { newPreview.filters.item("DXImageTransform.Microsoft.AlphaImageLoader").src = newimage.src; } catch (e) { }
            //newPreview.style.width = "250px";
            //newPreview.style.height = "150px";
            //document.getElementById('divMid').style.display = "none";

        }
        function ShowReplace() {
            document.getElementById('tbstep1').style.display = "none";
            document.getElementById('tbstep3').style.display = "none";
            document.getElementById('tbstep4').style.display = "block";
            document.getElementById('dvProgress').style.display = "none";

        }

        function DisplayStatus(TimeExpired) {
            document.getElementById('tbstep1').style.display = "none";
            document.getElementById('tbstep3').style.display = "none";
            document.getElementById('tbstep4').style.display = "none";
            document.getElementById('DivScanID').style.display = "none";
            document.getElementById('tbstatus').style.display = "block";
            parent.FramePopUp1.src = "about:blank";
            var remainderTimer;
            clearTimeout(remainderTimer);
            var miliExpTime = TimeExpired * 1000;
            remainderTimer = setTimeout("Cancel()", miliExpTime);
        }


        //function Cancel() {
        //    document.getElementById('tbstatus').style.display = "none";
        //    parent.FramePopUp1.src = "about:blank";
        //    parent.dialog1.style.display = 'None';
        //    parent.mask.style.display = 'None';
        //    document.getElementById('dvProgress').style.display = "none";
        //}
        function Cancel() {
            document.getElementById('tbstatus').style.display = "none";
            parent.hideModalPopup('lgCommonModalPopup1');
        }

        function doTimer() {
            document.getElementById('dvProgress').style.display = "block";
            //var remainderTimer;
            //remainderTimer = setTimeout("ShowReplace()", 10000);
        }

    </script>
    <!--Model window script-->
    
</head>
<body>
    <form id="frmLogin" runat="server">
        <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>
        <div id="dvProgress" style="position: absolute; top: 50%; left: 35%; width: 127px; height: auto; z-index: 500; display: none;">
            <center>
                <table style="height: 53px; width: 36px;">
                    <tr>
                        <td>
                            <img src="Images/ajax-loader-black.gif" />
                    </tr>
                </table>
            </center>
        </div>
        <table width="100%" id="tbstatus" style="display: none">
            <%----%>
            <tr height="100px">
                <td align="left"></td>
            </tr>
            <tr height="100px" valign="top">
                <td align="center">
                    <asp:Label ID="lblStatus" Font-Bold="true" runat="server"></asp:Label>
                </td>
            </tr>
            <tr>
                <td colspan="2" align="center">
                    <asp:Button ID="btnStatusOk" runat="server" Text="Ok" CssClass="btn small" OnClick="btnStatusOk_Click" />
                </td>
            </tr>
        </table>
        <div class="modal-body">
            <div id="tbstep1" style="display: none;" class="">

                <div class="row form-group m-1 mt-4">
                    <div class="col col-md">
                        <asp:Image ID="Imgscanpicture" runat="server" Width="250px" Height="150px" ImageUrl="~/Images/placeholderID.png"
                            BorderColor="Black" BorderStyle="Outset" />
                    </div>
                    <div class="col col-md">
                        Place the ID on the scanner and click, 'Preview the Scan', or Click 'Upload from File'
                    </div>
                </div>
                <div class="row form-group m-1 mt-4">
                    <div class="col col-md">
                        <input type="button" value="Scan Preview" class="btn btn-sm btn-block btn-info" onclick="ShowScanID();" />
                    </div>
                    <div class="col col-md">
                        <input type="button" value="Upload from File" class="btn btn-sm btn-block btn-primary" onclick="ShowUpload()" />
                    </div>
                </div>

            </div>
            <div id="tbstep3" style="display: none;">

                <div class="row form-group">
                    <div class="col col-md">
                        <div id="newPreview">
                        </div>
                        <div id="divMid">
                            <asp:HiddenField runat="server" ID="hidImage" Value="" />
                            <asp:Image ID="ImageMid" runat="server" Width="250px" Height="150px" BorderColor="Black" ImageUrl="~/Images/placeholderID.png" />
                        </div>
                    </div>
                    <div class="col col-md">
                        <asp:Label ID="Lbldisplaytxt3" runat="server" Text="Click  'Upload' if you are satisfied with the image."
                            CssClass=""></asp:Label>
                    </div>
                </div>
                <div class="row">
                    <div class="col col-md text-center">
                        <asp:FileUpload ID="FileUpload1" CssClass="form-control-file" onchange="PreviewImg(this)" runat="server" accept="image/jpg, image/jpeg, image/bmp, image/gif, image/png" />
                    </div>
                    <div class="col col-md">
                        <asp:Button ID="Imbtnuploadpicture" runat="server" Text="Upload" CssClass="btn btn-sm btn-info displayNone" OnClick="Imbtnuploadpicture_Click" Style="float: right;" />
                    </div>
                </div>
            </div>

            <div id="tbstep4" style="display: none">
                <div class="row form-group">
                    <div class="col col-md">
                        <asp:Image ID="ImageShow" runat="server" Width="250px" Height="150px" BorderColor="Black"
                            BorderStyle="Outset" ImageUrl="~/Images/placeholderID.png" />
                    </div>
                    <div class="col col-md">
                        Click 'Replace it' to replace this picture, or Click 'OK' to use this one.
                    </div>
                </div>
                <div class="modal-footer">
                    <div class="row pt-2">
                        <div class="col-12">
                            <input type="button" id="btnReplace" value="Replace" class="btn btn-sm btn-info" onclick="ShowUploadTwo()" />
                            <asp:Button ID="ImgbtnOK" runat="server" Text="OK" CssClass="btn btn-sm btn-info" OnClientClick="Cancel()" />
                        </div>
                    </div>
                </div>
            </div>

            <div id="DivScanID" style="display: none;">
                <div class="row form-group">
                    <div class="col col-md">
                        <div id="Div2"></div>
                        <div id="div3">
                            <img id="ImgScanId" style="width: 280px; height: 170px; border-color: Black;" src="~/Images/placeholderID.png" runat="server" alt="" />
                        </div>
                    </div>
                    <div class="col col-md mt-1">
                        Click 'Scan the ID' when ready
                        <div id="dvScanImg" style="display: block; height: 100px; width: 100px;"></div>

                    </div>
                </div>

                <div class="row form-group">
                    <div id="divScanAlert" style="display: none;" class="col col-md text-center">
                        Please insert a valid ID
                    </div>
                </div>

                <div class="row form-group">
                    <div class="col col-md">
                        <asp:Button CssClass="btn btn-sm btn-info" Text="Scan the ID" ID="ImgIdSave" runat="server" OnClientClick="return ScannerCall();" OnClick="ImgIdSave_Click" />
                        <asp:LinkButton ID="lnkScanImageSave" CssClass="Display1" runat="server" OnClick="lnkScanImageSave_Click"></asp:LinkButton>
                        <asp:HiddenField ID="hdnimageval" EnableViewState="true" runat="server" />
                        <asp:HiddenField ID="hdnfaceImageval" EnableViewState="true" runat="server" />
                    </div>
                </div>

            </div>
        </div>
        <uc1:Message runat="server" ID="CommonPopup" OnCancel= "CommonPopup_Cancel" Visible="false" />
    </form>
</body>
</html>
