#include "ServiceLib.iss"

var
  EnableLog: Boolean;

const
   LabelLeft = 2;
   LabelTop = 8;
   LabelWidth = 90;
   LabelHeight = 16;
   WidthSizer = 10;
   BigControlWidth = 300;
   SmallControlWidth = 90;

function ReplaceStringInFile(fileName,fromString,toString:String):String;
var
	sl:TStringList;
	str:String;
begin
  sl:=TStringList.Create;
  sl.LoadFromFile(fileName);
  str := sl.Text;
  StringChangeEx(str,fromString,toString,true);
  sl.Text := str;
  sl.SaveToFile(fileName);
end;

procedure LogOne(str:String);
begin
 if EnableLog then
   MsgBox(str, mbInformation, MB_OK);
 Log(str);
end;

procedure LogTwo(str,param:String);
begin
 if EnableLog then
   MsgBox(str + ' = ' + param, mbInformation, MB_OK);
 Log(str + ' = ' + param);
end;


function CreateLabel(Page: TWizardPage;CtrlCaption:String;CtrlLeft,CtrlTop,CtrlWidth,CtrlHeight:Integer):TLabel;
var
  LabelVar : TLabel;
begin
  LabelVar := TLabel.Create(Page);
  with LabelVar do
  begin
    Parent := Page.Surface;
    Left := ScaleX(CtrlLeft);
    Top := ScaleY(CtrlTop);
    Width := ScaleX(CtrlWidth);
    Height := ScaleY(CtrlHeight);
    Caption := CtrlCaption;
  end;
  result:= LabelVar;
end;

function CreateComboBox(Page: TWizardPage;CtrlLeft,CtrlTop,CtrlWidth,CtrlHeight:Integer):TComboBox;
var
  CtrlVar : TComboBox;
begin
  CtrlVar := TComboBox.Create(Page);
  with CtrlVar do
  begin
    Parent := Page.Surface;
    Left := ScaleX(CtrlLeft);
    Top := ScaleY(CtrlTop);
    Width := ScaleX(CtrlWidth);
    Height := ScaleY(CtrlHeight);
  end;
  result:= CtrlVar;
end;

function CreateEdit(Page: TWizardPage;CtrlText:String;CtrlLeft,CtrlTop,CtrlWidth,CtrlHeight:Integer):TEdit;
var
  EditVar : TEdit;
begin
  EditVar := TEdit.Create(Page);
  with EditVar do
  begin
    Parent := Page.Surface;
    Left := ScaleX(CtrlLeft);
    Top := ScaleY(CtrlTop);
    Width := ScaleX(CtrlWidth);
    Height := ScaleY(CtrlHeight);
    Text := CtrlText;
    MaxLength := 100;
  end;
  result:= EditVar;
end;

function CreateMemo(Page: TWizardPage;CtrlText:String;CtrlLeft,CtrlTop,CtrlWidth,CtrlHeight:Integer):TMemo;
var
  EditVar : TMemo;
begin
  EditVar := TMemo.Create(Page);
  with EditVar do
  begin
    Parent := Page.Surface;
    Left := ScaleX(CtrlLeft);
    Top := ScaleY(CtrlTop);
    Width := ScaleX(CtrlWidth);
    Height := ScaleY(CtrlHeight);
    Text := CtrlText;
	WordWrap:=false;
	ScrollBars := ssBoth;
  end;
  result:= EditVar;
end;

function CreateCheckBox(Page: TWizardPage;CtrlCaption:String;CtrlLeft,CtrlTop,CtrlWidth,CtrlHeight:Integer):TCheckBox;
var
  CheckBoxVar : TCheckBox;
begin
  CheckBoxVar := TCheckBox.Create(Page);
  with CheckBoxVar do
  begin
    Parent := Page.Surface;
    Left := ScaleX(CtrlLeft);
    Top := ScaleY(CtrlTop);
    Width := ScaleX(CtrlWidth);
    Height := ScaleY(CtrlHeight);
    Caption := CtrlCaption;
  end;
  result:= CheckBoxVar;
end;

procedure DebugParameter;
var
  ParamCnt,ii : Integer;
  Param:String;
begin
  ParamCnt := ParamCount();
  for ii := 0 to ParamCnt do
  begin
	Param := ParamStr(ii);
    LogTwo('Param' + IntToStr(ii), Param);
  end;
end;

function IsParamAvailable(ParamKey:String):Boolean;
var
  ParamCnt,ii : Integer;
  Param:String;
begin
  result := false;
  ParamCnt := ParamCount();
  for ii := 0 to ParamCnt do
  begin
	Param := ParamStr(ii);
	if Trim(Param) = ParamKey then
	begin
		result := true;
		exit;
	end;
  end;
end;

function GetParamValueAsString(ParamKey:String):String;
var
  ParamCnt,ii : Integer;
  Param:String;
begin
  result := '';
  ParamCnt := ParamCount();
  ParamKey := UpperCase(Trim(ParamKey));
  for ii := 0 to ParamCnt do
  begin
	Param := UpperCase(Trim(ParamStr(ii)));
	if Param = ParamKey then
	begin
	  if(ii+1 <= ParamCnt) then
	  begin
		result := Trim(ParamStr(ii+1));
		exit;
	  end;
	end;
  end;
end;

function GetParamValueAsInteger(ParamKey:String):Integer;
begin
  result:= StrToIntDef(GetParamValueAsString(ParamKey),0);
end;

function GetParamValueAsStringList(ParamKey:String):TStringList;
begin
  result:= TStringList.Create;
  result.CommaText := GetParamValueAsString(ParamKey);
end;

procedure ParseEnableLogParamter;
begin
 EnableLog := IsParamAvailable('/EnableLog');
end;

procedure ShowMessage(Message:String);
begin
  MsgBox(Message, mbInformation, MB_OK)
  Log(Message);
end;

function UnInstallMatchingServices(ServiceFileName:String;IgnoreErrors:Boolean):Boolean;
var
  Names: TArrayOfString;
  ServicePath,ServiceName:String;
  I,ServiceCount:Integer;
  DeleteProblem,StopProblem:Boolean;
begin
  result:=true;
  DeleteProblem := false;
  StopProblem := false;

  if RegGetSubkeyNames(HKEY_LOCAL_MACHINE,'System\CurrentControlSet\Services\',Names) then
  begin
    ServiceCount := GetArrayLength(Names);
    for I := 0 to GetArrayLength(Names)-1 do
    begin
      ServicePath := '';
      ServiceName := Names[I];
      if RegQueryStringValue(HKEY_LOCAL_MACHINE, 'System\CurrentControlSet\Services\'+ServiceName,'ImagePath', ServicePath) then
      begin
	  if Pos(ServiceFileName,ServicePath) <> 0 then
	  begin
	   LogOne('Service Name = ' + ServiceName);
         try
           SimpleStopService(ServiceName,true,true);
         except
           StopProblem := false;
         end;
         try
           SimpleDeleteService(ServiceName);
         except
           DeleteProblem := false;
         end;
	  end;
      end;
    end;
  end;
end;


function ExecuteInRemoteMachine(ComputerName,UserName,Password:String;FileName,Parameter:String):Boolean;
var
  ExeCommand:String;
  ResultCode:Integer;
begin
  ExeCommand := Format('psexec \\%s -d -i -u %s -p %s "%s" %s', [ComputerName,UserName,Password,FileName,Parameter]);
  if Exec(ExeCommand, '', '', SW_HIDE,ewWaitUntilTerminated, ResultCode) then
  begin
	result:= true;
  end
  else
  begin
	result:= false;
  end;
end;

var
	// array fo string that keep the drive letters
	DrvLetters: array of String;

function GetDriveType( lpDisk: AnsiString ): Integer;
external 'GetDriveTypeA@kernel32.dll stdcall';

function GetLogicalDriveStrings( nLenDrives: LongInt; lpDrives: AnsiString ): Integer;
external 'GetLogicalDriveStringsA@kernel32.dll stdcall';

const
  DRIVE_UNKNOWN = 0; // The drive type cannot be determined.
  DRIVE_NO_ROOT_DIR = 1; // The root path is invalid. For example, no volume is mounted at the path.
  DRIVE_REMOVABLE = 2; // The disk can be removed from the drive.
  DRIVE_FIXED = 3; // The disk cannot be removed from the drive.
  DRIVE_REMOTE = 4; // The drive is a remote (network) drive.
  DRIVE_CDROM = 5; // The drive is a CD-ROM drive.
  DRIVE_RAMDISK = 6; // The drive is a RAM disk.


// function to convert disk type to string
function DriveTypeString( dtype: Integer ): String ;
begin
  case dtype of
    DRIVE_NO_ROOT_DIR : Result := 'Root path invalid';
    DRIVE_REMOVABLE : Result := 'Removable';
    DRIVE_FIXED : Result := 'Fixed';
    DRIVE_REMOTE : Result := 'Network';
    DRIVE_CDROM : Result := 'CD-ROM';
    DRIVE_RAMDISK : Result := 'Ram disk';
  else
    Result := 'Unknown';
  end;
end;

procedure FillDriveComboItems(cbDrive:TComboBox);
var
  n: Integer;
  drivesletters: AnsiString;
  lenletters: Integer;
  drive: String;
  disktype, posnull: Integer;
  sd: String;
  nLoopCounter : Integer;
begin
  //get the system drive
  sd := UpperCase(ExpandConstant('{sd}'));
  //get all drives letters of system
  drivesletters := StringOfChar( ' ', 64 );
  lenletters := GetLogicalDriveStrings( 63, drivesletters );
  SetLength( drivesletters , lenletters );
  drive := '';
  n := 0;
  nLoopCounter := 0;
  cbDrive.Items.Clear;
  while ( (Length(drivesletters) > 0) ) do
  begin
    //If something went wrong then we'll break after 1000 looping
    if (nLoopCounter = 10000) then
      break;
    posnull := Pos( #0, drivesletters );
    if posnull > 0 then
    begin
      drive:= UpperCase( Copy( drivesletters, 1, posnull - 1 ) );
      // get number type of disk
      disktype := GetDriveType( drive );
      // add it only if it is hardisk
      if (disktype = DRIVE_FIXED)  then
      begin
        cbDrive.Items.Add( drive)
        SetArrayLength(DrvLetters, N+1);
        DrvLetters[n] := drive;
        // default select C: Drive
        //if ( Copy(drive,1,2) = 'C:' ) then cbDrive.ItemIndex := n;
        // or default to system drive
        if ( Copy(drive,1,2) = sd ) then
          cbDrive.ItemIndex := n;
        n := n + 1;
      end;
  	drivesletters := Copy( drivesletters, posnull+1, Length(drivesletters));
    end
  end;
end;


function StringListToCommaText(strLst:TStrings):String;
var
  i:Integer;
begin
  Result:='';
  for i:= 0 to strLst.Count -1 do
  begin
    Result := Result + strLst[i];
    if (i <> strLst.Count -1) then
      Result := Result + ',';
  end;
  StringChangeEx(Result,' ','^',true);
end;

function CommaTextToStringList(strText:string):TStringList;
var
  i:Integer;
  tmpStrLst : TStringList;
  tmStr:String;
begin
  tmpStrLst:=TStringList.Create;
  result:=TStringList.Create;
  tmpStrLst.CommaText := strText;
  for i:= 0 to tmpStrLst.Count -1 do
  begin
    tmStr := tmpStrLst[i];
    StringChangeEx(tmStr,'^',' ',true);
    result.Add(tmStr);
  end;
end;


function KillApp(FileName:string):Boolean;
var
  ResultCode:Integer;
begin
  if Exec(ExpandConstant('{sys}\tskill.exe'), FileName + ' /A', '', SW_HIDE, ewWaitUntilTerminated, ResultCode) = false then  
    result := false
  else
    result := true;
end;


function UpdateServiceDescription(ServiceName,ServiceDescription:String):Boolean;
begin
    result := RegWriteStringValue(HKEY_LOCAL_MACHINE,'System\CurrentControlSet\Services\'+ServiceName,'Description',ServiceDescription);
end;


function Set64BitDotNetASPdotNetAsDefault:Boolean;
var
  ResultCode:Integer;
  File:String;
begin
  File := ExpandConstant('{win}\Microsoft.NET\Framework64\v4.0.30319\aspnet_regiis.exe')
  if Exec(File, ' -iru ' , ExtractFileDir(File), SW_HIDE, ewWaitUntilTerminated, ResultCode) = false then  
    result := false
  else
    result := true;
end;

procedure CustomUpdateStatus(statusMsg:string);
begin
  if (WizardForm <> nil) and (WizardForm.StatusLabel <> nil) then
    WizardForm.StatusLabel.Caption := statusMsg;
end;

procedure InstallDBScript(DBServer,DBUser,DBPassword,DBDBName,DBFileName,OutputFileName:String;IsFullScript:Boolean);
var
  ResultCode:Integer;
  FullString,TimeString:String;
  InstallerResult:Boolean;
begin
  if (IsFullScript) then
    FullString := 'Baseline'
  else
    FullString:='Upgrade';

  DeleteFile(OutputFileName);
  Log('Installing DB Script - ' + ExpandConstant('{tmp}\OSQL.EXE') + ' ' + Format('-b -S %s -U %s -P %s -d %s -i %s -o %s ',[DBServer,DBUser,DBPassword,DBDBName,DBFileName,OutputFileName]));
  CustomUpdateStatus(DBDBName +' Installation : Running '+ FullString +' script in database server.');
  InstallerResult:=Exec(ExpandConstant('{tmp}\OSQL.EXE'),Format('-b -S %s -U %s -P %s -d %s -i %s -o %s ',[DBServer,DBUser,DBPassword,DBDBName,DBFileName,OutputFileName]),ExpandConstant('{tmp}\') , SW_HIDE, ewWaitUntilTerminated, ResultCode);
  if ((InstallerResult = false) or (ResultCode <> 0)) then
  begin
    ShowMessage('Error installing database script. Please see the Log file ' + OutputFileName +' for details.');
    if FileExists(OutputFileName) then
      ShellExec('', OutputFileName,'', '', SW_SHOW, ewNoWait, ResultCode);
  end;
end;


function InstallRemoteApp(AppFile,AppName,AppServer,AppUserName,AppPassword, AppParameter:String):Boolean;
var
  tmpStatusMsg:String;
  ResultCode:Integer;
  ResultStatus:Boolean;
  Sys32Path,remoteFile:String;
begin
  Result:= false;
  tmpStatusMsg :=  'Installing ' + AppName + ' remotely : ';
  Sys32Path :=ExpandConstant('{sys}\');

  //Clear the existing one
  CustomUpdateStatus(tmpStatusMsg + ' Creating authentication cache...');
  Exec(Sys32Path+'net.exe',' use \\'+AppServer+'\C$ /Clear',ExpandConstant('{tmp}\') , SW_HIDE, ewWaitUntilTerminated, ResultCode);
  ResultStatus := Exec(Sys32Path+'net.exe' ,' use \\'+AppServer+'\C$ ' + AppPassword +' /USER:'+AppUserName,ExpandConstant('{tmp}\') , SW_HIDE, ewWaitUntilTerminated, ResultCode);

  if (ResultStatus = false) then
  begin
    ShowMessage('Unable to do create authentication cache for remote server ' + AppServer);
    exit;
  end;

  if (FileExists('\\'+AppServer+'\C$\'+ExtractFileName(AppFile))) then
  begin
    if (DeleteFile('\\'+AppServer+'\C$\'+ExtractFileName(AppFile))= false) then
    begin
      ShowMessage('Unable to remove a previous copy of the installer in the remote server ' + AppServer);
      exit;
    end;
  end;

  remoteFile := '\\'+AppServer+'\C$\'+ExtractFileName(AppFile);
  if (FileCopy(AppFile,remoteFile,True) = false) then
  begin
    ShowMessage('Unable to copy file to remote server ' + AppServer);
    exit;
  end;

  CustomUpdateStatus(tmpStatusMsg + ' Running setup file remotely...');
  Log('Running - ' + ExpandConstant('{tmp}\PsExec.exe')+ ' ' +AppParameter);
	ResultStatus := Exec(ExpandConstant('{tmp}\PsExec.exe'),AppParameter,ExpandConstant('{tmp}\') , SW_HIDE, ewWaitUntilTerminated, ResultCode);

  DeleteFile(remoteFile);

  if (ResultStatus) then
  begin
    if (ResultCode <> 0) then
    begin
      ShowMessage('Unable to do a Remote Installation of ' + AppName);
    end
    else
    begin
      Result:= true;
    end;
  end
  else
  begin
    ShowMessage('Unable to do a Remote Installation of ' + AppName);
  end;

  //Clear the
  CustomUpdateStatus(tmpStatusMsg + ' Clearing authentication cache...');
  Exec(Sys32Path+'net.exe',' use \\'+AppServer+'\C$ /Clear',ExpandConstant('{tmp}\') , SW_HIDE, ewWaitUntilTerminated, ResultCode);

end;