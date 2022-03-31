#define ProductVersion "13.5.3707"
#define MyUnInstallerName "Quick Merge"
#define MyAppName "Quick Merge"
#define MyAppVerName "QuickMerge"
#define MyAppPublisher "House Advantage"
#define MyInstallerExeName "QuickMergeInstaller"
#define MyDirectory "QuickMerge"
#define ProgramGroup "Quick Merge"
#define ProgramFileName "QuickMerge.exe"
#define ProgramDescription "Quick Merge"
#define ServiceConfigFileName "QuickMerge.exe.config"
#define ProgramReleaseDir "..\QuickMerge\bin\Release"
#define ModuleName "QuickMerge"
[Setup]
AppName={#MyAppName}
AppVerName={#MyAppVerName}
AppPublisher={#MyAppPublisher}
DefaultDirName={pf}\House Advantage\{#MyAppName}
DefaultGroupName={#MyAppName}
OutputBaseFilename={#MyInstallerExeName}
OutputDir=SetupFiles\SeparateInstallers
Compression=lzma
SolidCompression=true
CreateAppDir=true
UninstallDisplayName={#MyUnInstallerName}
AppVersion={#ProductVersion}
DisableStartupPrompt=true

[Files]
Source: {#ProgramReleaseDir}\*.*; DestDir: {app}; Excludes: *.pdb, *vshost*; Flags: ignoreversion replacesameversion recursesubdirs createallsubdirs touch

[Code]
#include "UtilityFunctions.iss"

var
  DBServerLabel: TLabel;
  DBServerEdit :TEdit;

  DBNameLabel: TLabel;
  DBNameEdit :TEdit;

  DBUserLabel: TLabel;
  DBUserEdit :TEdit;

  DBPasswordLabel: TLabel;
  DBPasswordEdit :TEdit;

  DBServer :String;
  DBName: String;
  DBUser :String;
  DBPassword :String;


function GetAppDirectoryX:string;
begin
	result:= ExpandConstant('{app}');
end;

function IsServiceParameterAvailableEx(ShowErrors:Boolean):Boolean;
var
 i,j:Integer;
 currentCmd:String;
begin
  if  (Trim(DBServer) = '' )then
    result:= false
  else
    result:= true;

  if ((result = false) and (ShowErrors = true)) then
  begin
    MsgBox('DB Server should not be empty.', mbInformation, MB_OK);
    exit;
  end;

  if  (Trim(DBName) = '' )then
    result:= false
  else
    result:= true;

  if ((result = false) and (ShowErrors = true)) then
  begin
    MsgBox('DB Name should not be empty.', mbInformation, MB_OK);
    exit;
  end;

  if  (Trim(DBUser) = '' )then
    result:= false
  else
    result:= true;

  if ((result = false) and (ShowErrors = true)) then
  begin
    MsgBox('DB User should not be empty.', mbInformation, MB_OK);
    exit;
  end;

  if  (Trim(DBPassword) = '' )then
    result:= false
  else
    result:= true;

  if ((result = false) and (ShowErrors = true)) then
  begin
    MsgBox('DB Password should not be empty.', mbInformation, MB_OK);
    exit
  end;


end;

function IsServiceParameterAvailable:Boolean;
begin
  result:= IsServiceParameterAvailableEx(false);
end;

function IsAllParametersAvailableEx(ShowErrors:Boolean):Boolean;
begin
 result := IsServiceParameterAvailableEx(ShowErrors);
end;

function IsAllParametersAvailable:Boolean;
begin
  result:= IsAllParametersAvailableEx(false);
end;

procedure UpdateVariablesFromUI;
begin
  DBServer := DBServerEdit.Text;
  DBUser := DBUserEdit.Text;
  DBPassword :=DBPasswordEdit.Text;
  DBName := DBNameEdit.Text;
end;

function ConfigFormNextButtonClick(Page: TWizardPage): Boolean;
begin
  UpdateVariablesFromUI;
  Result := IsAllParametersAvailableEx(true);
end;

function ConfigFormCreatePage(PreviousPageId: Integer): Integer;
var
  Page: TWizardPage;
  ControlLeft : Integer;
  NextControlLeft : Integer;
  ControlTop : Integer;
  AdditionalWidth:Integer;
begin
  Page := CreateCustomPage(PreviousPageId,'{#ModuleName} Server Configuration','{#ModuleName} Server Parameters');

  ControlLeft := LabelLeft;
  ControlTop := LabelTop;
  AdditionalWidth  := 10;

  DBServerLabel := CreateLabel(Page,'DB Server:',ControlLeft,ControlTop,LabelWidth,LabelHeight);
  DBServerEdit := CreateEdit(Page,'',ControlLeft+LabelWidth+WidthSizer+AdditionalWidth,ControlTop,BigControlWidth,LabelHeight);
  ControlTop := ControlTop + 25;

  DBNameLabel := CreateLabel(Page,'DB Name:',ControlLeft,ControlTop,LabelWidth,LabelHeight);
  DBNameEdit := CreateEdit(Page,'',ControlLeft+LabelWidth+WidthSizer+AdditionalWidth,ControlTop,BigControlWidth,LabelHeight);
  ControlTop := ControlTop + 25;

  DBUserLabel := CreateLabel(Page,'DB User:',ControlLeft,ControlTop,LabelWidth,LabelHeight);
  DBUserEdit := CreateEdit(Page,'',ControlLeft+LabelWidth+WidthSizer+AdditionalWidth,ControlTop,BigControlWidth,LabelHeight);
  ControlTop := ControlTop + 25;

  DBPasswordLabel := CreateLabel(Page,'DB Password:',ControlLeft,ControlTop,LabelWidth,LabelHeight);
  DBPasswordEdit := CreateEdit(Page,'',ControlLeft+LabelWidth+WidthSizer+AdditionalWidth,ControlTop,BigControlWidth,LabelHeight);
  ControlTop := ControlTop + 25;

  with Page do
  begin
    OnNextButtonClick := @ConfigFormNextButtonClick;
  end;
  Result := Page.ID;
end;


procedure InitializeWizard();
var
  NextId: Integer;
begin
	NextId := ConfigFormCreatePage(wpSelectDir);
end;

function ReplaceStringInFileX(fileName,fromString,toString:String):String;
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

procedure UpdateConfigFile;
begin    	
  DeleteFile(ExpandConstant('{app}')+'\{#ServiceConfigFileName}');
  RenameFile(ExpandConstant('{app}')+'\Setup.config',ExpandConstant('{app}')+'\{#ServiceConfigFileName}');
	ReplaceStringInFileX(ExpandConstant('{app}')+'\{#ServiceConfigFileName}' ,'DBUserXYZ' , DBUser);
	ReplaceStringInFileX(ExpandConstant('{app}')+'\{#ServiceConfigFileName}', 'DBPasswordXYZ' , DBPassword);
	ReplaceStringInFileX(ExpandConstant('{app}')+'\{#ServiceConfigFileName}','DBServerXYZ' , DBServer);
  ReplaceStringInFileX(ExpandConstant('{app}')+'\{#ServiceConfigFileName}','DBNameXYZ' , DBName);
end;

procedure CurStepChanged(CurStep: TSetupStep);
begin
  if (CurStep=ssPostInstall) then
  begin
    UpdateConfigFile;
  end;
end;

function InitializeSetup(): Boolean;
begin
    result := True;
end;

procedure CurUninstallStepChanged(CurUninstallStep: TUninstallStep);
begin
  if (CurUninstallStep=usUninstall) then
  begin
    KillApp('mmc');
    KillApp('{#ProgramFileName}');
  end;
end;
[Icons]
Name: {group}\Quick Merge; Filename: {app}\{#ProgramFileName}; WorkingDir: {app}; IconFilename: {app}\{#ProgramFileName}; IconIndex: 0
Name: {userdesktop}\Quick Merge; Filename: {app}\{#ProgramFileName}; WorkingDir: {app}; IconFilename: {app}\{#ProgramFileName}; IconIndex: 0
