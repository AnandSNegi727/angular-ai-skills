<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="CaptureIDImage_Popup.aspx.cs"
    Inherits="ATI.Loyalty.WebApp.CaptureIDImage_Popup" %>
<%@ Register Src="~/MessageControls/ucMessage.ascx" TagName="Message" TagPrefix="uc1" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head>
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>Loyalty Web</title>
    <!--meta tags-->
    <meta name="keywords" content="" />
    <meta name="description" content="" />
    <!--stylesheets-->
    <link href="Themes/plugins/fontawesome-free/css/all.min.css" rel="stylesheet" />
    <link href="Themes/plugins/tempusdominus-bootstrap-4/css/tempusdominus-bootstrap-4.min.css" rel="stylesheet" />
    <link href="Themes/dist/css/adminlte.min.css" rel="stylesheet" />
    <link href="Themes/plugins/select2-bootstrap4-theme/select2-bootstrap4.min.css" rel="stylesheet" />
    <link href="Themes/custom.css" rel="stylesheet" />

    <script src="JS/jquery.min.js" type="text/javascript"></script>
    <!--Model window script-->
    <script language="javascript" type="text/javascript">

        function patrondetail() {
            window.location.href = "ATI.Loyalty.Assist:[Patron Details] [" + document.getElementById('<%= hidEnrollID.ClientID%>').value + "]";
        }

        function ValidateUploader() {
            var fullPath = document.getElementById('FileUpload1').value;
            if (fullPath) {
                var startIndex = (fullPath.indexOf('\\') >= 0 ? fullPath.lastIndexOf('\\') : fullPath.lastIndexOf('/'));
                var filename = fullPath.substring(startIndex);
                if (filename.indexOf('\\') === 0 || filename.indexOf('/') === 0) {
                    filename = filename.substring(1);
                }
                if (filename == "")
                    return false;
                else {
                    document.getElementById('<%=lnkUpload.ClientID %>').click();
                }
                alert(filename);
            }
        }
        function PreviewImg(imgFile) {

            var newPreview = document.getElementById("newPreview");
            try { newPreview.filters.item("DXImageTransform.Microsoft.AlphaImageLoader").src = imgFile.value; } catch (e) { }
            newPreview.style.width = "150px";
            newPreview.style.height = "150px";
            document.getElementById('divMid').style.display = "none";
            document.getElementById("Imbtnuploadpicture").disabled = false;

            CustomPreviewImg(imgFile);
            newPreview.style.display = "none";
            document.getElementById('divMid').style.display = "block";
        }

        function CustomPreviewImg(imgFile) {
            if (imgFile.files && imgFile.files[0]) {
                var reader = new FileReader();

                reader.onload = function (e) {
                    $('#ImageMid')
                        .attr('src', e.target.result)
                        .width(150)
                        .height(150);
                };

                reader.readAsDataURL(imgFile.files[0]);
            }
        }

        function ShowMain() {
            document.getElementById('tbstep1').style.display = "block";
            document.getElementById('tbstep3').style.display = "none";
            document.getElementById('tbstep4').style.display = "none";
        }
        function ShowUpload() {
            var newimage = document.getElementById("ImageMid");
            var Imgscanpicture1 = document.getElementById("Imgscanpicture");
            newimage.src = Imgscanpicture1.src;
            var newPreview = document.getElementById("newPreview");
            try { newPreview.filters.item("DXImageTransform.Microsoft.AlphaImageLoader").src = Imgscanpicture1.src; } catch (e) { }
            document.getElementById('tbstep1').style.display = "none";
            document.getElementById('tbstep3').style.display = "block";
            document.getElementById('tbstep4').style.display = "none";

            newPreview.style.display = "none";
            document.getElementById('divMid').style.display = "block";
            SwitchOffWebCam();
        }
        function ShowUploadTwo() {
            document.getElementById('tbstep1').style.display = "block";
            document.getElementById('tbstep3').style.display = "none";
            document.getElementById('tbstep4').style.display = "none";

            //var newimage = document.getElementById("ImageShow");
            //var Imgscanpicture1 = document.getElementById("Imgscanpicture");
            //var newPreview = document.getElementById("newPreview");
            ////alert(newimage.src);
            //Imgscanpicture1.src = newimage.src;
            ////newPreview.filters.item("DXImageTransform.Microsoft.AlphaImageLoader").src = newimage.src;
            ////newPreview.filters.item("DXImageTransform.Microsoft.AlphaImageLoader").src = newimage.src;
            //newPreview.style.width = "150px";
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
            document.getElementById('tbstatus').style.display = "block";
            parent.FramePopUp1.src = "about:blank";
            var remainderTimer;
            clearTimeout(remainderTimer);
            var miliExpTime = TimeExpired * 1000;
            remainderTimer = setTimeout("Cancel()", miliExpTime);
        }

        function Cancel() {
            document.getElementById('tbstatus').style.display = "none";
            parent.hideModalPopup('lgCommonModalPopup1');

            var PlayerDashBoardUrl = parent.document.URL;
            self.parent.location = PlayerDashBoardUrl;
        }

        $(document).ready(function () {
            $("body").on("click", ".Button1", function (e) {
                Cancel();
            });
        });

        function doTimer() {
            document.getElementById('dvProgress').style.display = "block";
            //var remainderTimer;
            //remainderTimer = setTimeout("ShowReplace()", 10000);

        }

    </script>
    <!--Model window script-->
  
    <style type="text/css">
        #newPreview {
            filter: progid:DXImageTransform.Microsoft.AlphaImageLoader(sizingMethod=scale);
        }

        /* Flipping the video as it was not mirror view */
        video {
            -webkit-transform: scaleX(-1);
            transform: scaleX(-1);
            margin-top: 5px;
        }  
        /* Flipping the canvas image as it was not mirror view */
        #canvas {
            -moz-transform: scaleX(-1);
            -o-transform: scaleX(-1);
            -webkit-transform: scaleX(-1);
            transform: scaleX(-1);
            filter: FlipH;
            -ms-filter: "FlipH";
        }  

    </style>

</head>
<body>    
    <form id="frmLogin" runat="server">
        <asp:HiddenField ID="hidEnrollID" Value="0" runat="server" />
        <asp:HiddenField ID="hidHead" runat="server" />
        <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>

        <div id="dvProgress" style="position: absolute; top: 50%; left: 35%; width: 127px; height: auto; z-index: 500; display: none;">
            <center>
                <table style="height: 53px; width: 36px;">
                    <tr>
                        <td>
                            <img src="Images/ajax-loader-black.gif" alt="" />
                        </td>
                    </tr>
                </table>
            </center>
        </div>

        <div class="modal-body" id="tbstatus" style="display: none">
            <div class="row form-group mt-4">
                <div class="col col-md text-center text-bold">
                    <asp:Label ID="lblStatus" runat="server"></asp:Label>
                </div>
            </div>
            <div class="row form-group">
                <div class="col col-md text-center">
                    <asp:Button ID="btnStatusOk" runat="server" Text="OK" CssClass="btn btn-sm btn-info" OnClick="btnStatusOk_Click" />
                </div>
            </div>
        </div>

        <div class="modal-body" id="tbstep1" style="display: none">
            <div class="row">
                 <div class="col col-md">
                    <asp:Label ID="Lbldisplaytxt" runat="server" Text="Please select whether you wish to take a new image or upload an image."></asp:Label>
                </div>
            </div>

            <div class="row">
                <div id="dvVideo" class="col col-md" style="display: none;">
                    <video id="video" width="200" height="240" autoplay="autoplay"></video>
                </div>
                <div class="col col-md mt-4">
                    <canvas id="canvas" width="200" height="200" class="img-rounded img-fluid"></canvas>
                </div>
            </div>

            <div class="row">
                <div class="col-4 col-md-4">
                    <input type="button" id="takephoto" value="Capture Image" style="display: none;" class="btn btn-sm btn-info" />
                </div>
                <div class="col-4 col-md-4">
                </div>
                <div class="col-3 col-md-3 pl-5">
                    <asp:Button ID="btnCapImgUpld" runat="server" Text="Upload" Style="display: none;" CssClass="btn btn-sm btn-info" OnClick="Imbtnuploadpicture_Click" />
                </div>
            </div>

            <div class="row form-group displayNone">
                <div class="col col-md">
                    <asp:Image ID="Imgscanpicture" runat="server" Width="150px" Height="150px" ImageUrl="~/Images/placeholderPicture.png" BorderColor="Black" BorderStyle="Outset" /><%--puma-square.png--%>
                </div>
            </div>

            <div class="modal-footer">
                <div class="row pt-2">
                    <div class="col-5">
                        <input type="button" value="Upload from File" class="btn btn-sm btn-primary" onclick="ShowUpload()" />
                    </div>
                    <div class="col-5" id="dvTakehaedshot" runat="server">
                        <asp:UpdatePanel ID="updPnl" runat="server">
                            <ContentTemplate>
                                <div id="btnTakeHeadShot"  onclick="SwitchOnWebCam();"  class="btn btn-sm btn-info">Take Headshot</div>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </div>
                    <div class="col-2">
                        <asp:Button ID="Button1" runat="server" Text="OK" CssClass="btn btn-sm btn-info" OnClick="btnStatusOk_Click" />
                    </div>
                </div>
            </div>
             <asp:HiddenField ID="hdnField" runat="server"/>
            <br />
            <div id="httpErrorMessage" runat="server" visible="false" class="alert alert-danger" clientidmode="Static" role="alert">Take Headshot feature only available to user in https mode browsing</div>
        </div>

        <div class="modal-body" id="tbstep3" style="display: none">
            <div class="row form-group">
                <div class="col col-md">
                    <asp:Image ID="ImageMid" runat="server" Width="150px" Height="150px" BorderColor="Black" BorderStyle="Outset" ImageUrl="~/Images/placeholderPicture.png" />
                </div>
                <div class="col col-md">
                    <asp:Label ID="Lbldisplaytxt3" runat="server" Text="Browse and select your image file. If you are satisfied with the image shown here, click Upload to save the new image."></asp:Label>
                </div>
            </div>
           
            <div class="row form-group">
                <div class="col col-md">
                    <asp:FileUpload ID="FileUpload1" onchange="PreviewImg(this)" accept=".png,.jpg,.jpeg,.bmp,.tiff,.tif" runat="server" />
                </div>
            </div>
             <div id="newPreview">
            </div>
            <div id="divMid">
            </div>

            <div class="row">
                <div class="form-group col-12 col-md-12 text-center">
                    <asp:Label ID="errorMsg" runat="server" ForeColor="Blue"></asp:Label>
                </div>
            </div>

            <div class="modal-footer">
                <div class="row pt-2">
                    <div class="col-12">
                        <asp:LinkButton ID="lnkUpload" runat="server" Style="display: none;" OnClick="lnkUpload_Click"></asp:LinkButton>
                        <asp:Button ID="Imbtnuploadpicture" runat="server" Enabled="false" Text="Upload" CssClass="btn btn-sm btn-info" OnClick="Imbtnuploadpicture_Click" />
                    </div>
                </div>
            </div>
        </div>

        <div class="modal-body" id="tbstep4" style="display: none">
            <div class="row form-group">
                <div class="col col-md">
                    <asp:Image ID="ImageShow" runat="server" Width="150px" Height="150px" BorderColor="Black"
                        BorderStyle="Outset" ImageUrl="~/Images/placeholderPicture.png" />
                </div>
                <div class="col col-md">
                    <span>Click 'Replace' to replace this image, or</span><br />
                    <span>Click 'OK' to use this one.</span>
                </div>
            </div>

            <div class="modal-footer">
                <div class="row pt-2">
                    <div class="col-12">
                        <input type="button" id="ImgbtnReplaceIt1" value="Replace" class="btn btn-sm btn-info" onclick="ShowUploadTwo()" />
                        <asp:LinkButton ID="ImgbtnOK" runat="server" Text="OK" CssClass="btn btn-sm btn-info" OnClientClick="Cancel()" />
                    </div>
                </div>
            </div>
        </div>
        <uc1:Message runat="server" ID="CommonPopup" OnCancel= "CommonPopup_Cancel" Visible="false" />
    </form>
</body>
    <script type="text/javascript">

        function SwitchOnWebCam() {
            //$('#lblErrorMessage').text("");
            //$("#hdnField").val("");
            document.getElementById('dvVideo').style.display = "block";
            var video = document.getElementById('video');
            var mediaConfig = { video: true };
            var errBack = function (e) {
                console.log('An error has occurred!', e)
            };
            // Put video listeners into place
            if (navigator.mediaDevices && navigator.mediaDevices.getUserMedia) {
                navigator.mediaDevices.getUserMedia(mediaConfig).then(function (stream) {
                    //video.src = window.URL.createObjectURL(stream);
                    video.srcObject = stream;
                    video.play();
                });
            }
            //document.getElementById('dvExistingImage').style.display = "none";
            document.getElementById('takephoto').style.display = "block";
        };

        document.getElementById('takephoto').addEventListener('click', function () {
            var canvas = document.getElementById('canvas');
            var context = canvas.getContext('2d');
            context.drawImage(video, 0, 0, 200, 200);
            document.getElementById('btnCapImgUpld').style.display = "block";

            //document.getElementById('imgCapturedImg').setAttribute('src', document.getElementById('canvas').toDataURL());
            //document.getElementById('hdnField').value = document.getElementById('canvas').toDataURL('image/jpeg', 1);
            // Get base64 data to send to server for upload  
            var imagebase64data = canvas.toDataURL("image/png");

            imagebase64data = imagebase64data.replace('data:image/png;base64,', '');
            document.getElementById('hdnField').value = imagebase64data;
        });

        function SwitchOffWebCam() {
            document.getElementById('dvVideo').style.display = "block";

            (function () {
                const video = document.querySelector("#tbstep1 video");

                const stopVideoButton = document.querySelector("#tbstep1 #stopbutton");

                stopVideoButton.onclick = function () {
                    localStream.getVideoTracks()[0].stop();
                    video.src = "";

                    localStream.getAudioTracks()[0].stop();
                    audio.src = "";
                };
            })();
        };

        function ClosePopUp() {
            parent.hideModalPopup('lgCommonModalPopup1');
        }

        setTimeout(httpSecureDisable, 100);

        function httpSecureDisable() {
            if ($('#httpErrorMessage') != null && $('#httpErrorMessage').is(":visible")) {
                $("#btnTakeHeadShot").prop('disabled', true);
                $("#btnTakeHeadShot").addClass('disabled');
                $('.col-5').css('padding-right', '34px');
            }
        }
    </script>
</html>
