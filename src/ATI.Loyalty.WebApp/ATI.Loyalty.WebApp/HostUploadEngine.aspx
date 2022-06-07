<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="HostUploadEngine.aspx.cs"
    Inherits="ATI.Loyalty.WebApp.HostUploadEngine" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title></title>
    <link href="CSS/reset.css" rel="stylesheet" type="text/css" />
    <link href="CSS/layout.css" rel="stylesheet" type="text/css" />
    <script src="JS/jquery.min.js" type="text/javascript"></script>
    <script type="text/javascript">
        //File Upload ProgressBar
        //Global variables
        var intervalID1 = 0;
        var subintervalID1 = 0;
        var intervalID2 = 0;
        var subintervalID2 = 0;

        var fileUpload;
        var previousClass = '';

                $(document).ready(function () {
                    FileUploadProgress();
                });


        function FileUploadProgress() {
            $("#dvPrMessage1").html('Transfering File to Server... Please Wait...');
            //Initialize progressbar
            setProgress(1, 0);

            //Start polling to check on the progress ...
            //startProgress(1);
            intervalID1 = window.setInterval(function () {
                PageMethods.GetFileUploadStatus(function (result) {
                    if (result) {
                        setProgress(1, result.percentComplete);
                        if (result.percentComplete == 100) {
                            //clear the interval                            
                            window.clearInterval(intervalID1);
                            clearTimeout(subintervalID1);
                            PushToDB();
                        }
                    }
                });
            }, 1000);
        }

        function PushToDB() {
            $("#dvPrMessage1").html('Parsing Records From CSV... Please Wait...');
            //Initialize progressbar
            setProgress(1, 0);
            //Start polling to check on the progress ...
            //startProgress(1);
            intervalID1 = window.setInterval(function () {
                PageMethods.GetBatchUploadStatus(function (result) {
                    if (result) {
                        setProgress(1, result.percentComplete);
                        if (result.percentComplete == 100) {
                            //clear the interval
                            window.clearInterval(intervalID1);
                            clearTimeout(subintervalID1);
                        }
                    }
                });
            }, 1000);
        }

        //Stop progrss when file was successfully uploaded
        function onComplete(PB, type, msg) {
            if (PB == 1) {
                window.clearInterval(intervalID1);
                clearTimeout(subintervalID1);
                $("#dvPrMessage1").html(msg);
            } else {
                window.clearInterval(intervalID2);
                clearTimeout(subintervalID2);
                $("#dvPrMessage2").html(msg);
            }
            if (type == 1) {
                setProgress(PB, 100);
            }
        }

        //Set progressbar based on completion value
        function setProgress(PB, completed) {
            if (PB == 1) {
                $("#dvProgressPrcent1").html(completed + '%');
                $("#dvProgress1").css({ 'width': completed + '%' });
            } else {
                $("#dvProgressPrcent2").html(completed + '%');
                $("#dvProgress2").css({ 'width': completed + '%' });
            }
        }

        //This will call every 200 milisecond and update the progress based on value
        function startProgress(PB) {
            if (PB == 1) {
                var increase1 = $("#dvProgressPrcent1").html().replace('%', '');
                increase1 = Number(increase1) + 1;
                if (increase1 <= 100) {
                    setProgress(PB, increase1);
                    subintervalID1 = setTimeout("startProgress(1)", 200);
                } else {
                    window.clearInterval(subintervalID1);
                    clearTimeout(subintervalID1);
                }
            } else {
                var increase2 = $("#dvProgressPrcent2").html().replace('%', '');
                increase2 = Number(increase2) + 1;
                if (increase2 <= 100) {
                    setProgress(PB, increase2);
                    subintervalID2 = setTimeout("startProgress(2)", 200);
                } else {
                    window.clearInterval(subintervalID2);
                    clearTimeout(subintervalID2);
                }
            }
        }
    </script>
</head>
<body style="background-color: #F0F0F0;">
    <form runat="server" id="fromdata">
        <asp:ScriptManager ID="ScriptManager1" runat="server" EnablePageMethods="true" />
    
    <asp:Panel runat="server" ID="pnlUploadNotification" CssClass="P4 M2">
                        <div class="NewLine">
                            <b id="dvPrMessage1"></b>
                            <div id="dvProgressContainer1" class="dvProgressContainer">
                                <div id="dvProgress1" class="dvProgress" style="text-align: center;">
                                    <div id="dvProgressPrcent1"></div>
                                </div>                                                             
                            </div>
                        </div>
                        <div class="NewLine H10">
                            <b id="dvPrMessage2"></b>
                             <div id="dvProgressContainer2" class="dvProgressContainer">
                                <div id="dvProgress2" class="dvProgress" style="text-align: center;">
                                    <div id="dvProgressPrcent2"></div>
                                </div>                                                             
                            </div>
                        </div>
                    </asp:Panel>
                    </form>
</body>
</html>
