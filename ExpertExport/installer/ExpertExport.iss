#define MyAppName "Expert Export"
#define MyAppVersion "0.8.16"
#define MyAppPublisher "Jugoslav Ilic"
#define MyAppURL "https://github.com/iddj27510/Expert-Export"
#define PublishDir "..\artifacts\publish"

#ifndef MyAppId
  #define MyAppId "8F3C1A24-6B7E-4D19-9C0A-2E5F7B1D4A11"
#endif

#ifndef MyAppCertificatePath
  #define MyAppCertificatePath "..\installer\signing\ExpertExport-Signing.pfx"
#endif

#ifndef MyAppCertificatePassword
  #define MyAppCertificatePassword ""
#endif

#ifndef MyAppTimestampUrl
  #define MyAppTimestampUrl "http://timestamp.sectigo.com"
#endif

#ifndef MyAppOutputBaseFilename
  #define MyAppOutputBaseFilename "ExpertExport-Setup-{#MyAppVersion}"
#endif

[Setup]
AppId={#MyAppId}
AppName={#MyAppName}
AppVersion={#MyAppVersion}
AppPublisher={#MyAppPublisher}
AppPublisherURL={#MyAppURL}
AppSupportURL={#MyAppURL}
DefaultDirName={commonappdata}\Autodesk\ApplicationPlugins
DefaultGroupName={#MyAppName}
DisableProgramGroupPage=yes
PrivilegesRequired=admin
PrivilegesRequiredOverridesAllowed=commandline dialog
UsePreviousPrivileges=yes
UsePreviousAppDir=yes
ArchitecturesAllowed=x64
ArchitecturesInstallIn64BitMode=x64
MinVersion=10.0
OutputDir=..\releases
OutputBaseFilename={#MyAppOutputBaseFilename}
SetupIconFile=..\installer\assets\ExpertExport.ico
Compression=lzma2
SolidCompression=yes
WizardStyle=modern
UninstallDisplayName={#MyAppName}
UninstallDisplayIcon={app}\ExpertExport-installer\ExpertExport.ico
CreateUninstallRegKey=yes
Uninstallable=yes
CloseApplications=yes
RestartApplications=no
SetupLogging=yes
LicenseFile=..\installer\wix\license.rtf
#ifndef MyAppUnsigned
SignTool=ExpertExportSigner /f "{#MyAppCertificatePath}" /p "{#MyAppCertificatePassword}" /fd sha256 /tr "{#MyAppTimestampUrl}" /td sha256 $f
#endif
#ifndef MyAppUnsigned
SignedUninstaller=yes
#endif

[Languages]
Name: "english"; MessagesFile: "compiler:Default.isl"

[Tasks]
Name: "desktopicon"; Description: "Create a desktop shortcut to the project page"; GroupDescription: "Additional options:"; Flags: unchecked

[Files]
Source: "{#PublishDir}\net48\*"; DestDir: "{app}\ExpertExport-2022"; Flags: ignoreversion recursesubdirs createallsubdirs; Excludes: "Autodesk.Inventor.Interop.dll,stdole.dll,*.pdb,ExpertExport.Inventor.addin"; Check: IsInventor2022Installed
Source: "manifests\ExpertExport-2022.addin"; DestDir: "{app}\ExpertExport-2022"; DestName: "ExpertExport.Inventor.addin"; Flags: ignoreversion; Check: IsInventor2022Installed
Source: "ExpertExport.version"; DestDir: "{app}\ExpertExport-2022"; Flags: ignoreversion; Check: IsInventor2022Installed
Source: "{#PublishDir}\net48\*"; DestDir: "{app}\ExpertExport-2023"; Flags: ignoreversion recursesubdirs createallsubdirs; Excludes: "Autodesk.Inventor.Interop.dll,stdole.dll,*.pdb,ExpertExport.Inventor.addin"; Check: IsInventor2023Installed
Source: "manifests\ExpertExport-2023.addin"; DestDir: "{app}\ExpertExport-2023"; DestName: "ExpertExport.Inventor.addin"; Flags: ignoreversion; Check: IsInventor2023Installed
Source: "ExpertExport.version"; DestDir: "{app}\ExpertExport-2023"; Flags: ignoreversion; Check: IsInventor2023Installed
Source: "{#PublishDir}\net48\*"; DestDir: "{app}\ExpertExport-2024"; Flags: ignoreversion recursesubdirs createallsubdirs; Excludes: "Autodesk.Inventor.Interop.dll,stdole.dll,*.pdb,ExpertExport.Inventor.addin"; Check: IsInventor2024Installed
Source: "manifests\ExpertExport-2024.addin"; DestDir: "{app}\ExpertExport-2024"; DestName: "ExpertExport.Inventor.addin"; Flags: ignoreversion; Check: IsInventor2024Installed
Source: "ExpertExport.version"; DestDir: "{app}\ExpertExport-2024"; Flags: ignoreversion; Check: IsInventor2024Installed
Source: "{#PublishDir}\net8.0-windows\*"; DestDir: "{app}\ExpertExport-2025"; Flags: ignoreversion recursesubdirs createallsubdirs; Excludes: "Autodesk.Inventor.Interop.dll,stdole.dll,*.pdb,ExpertExport.Inventor.addin"; Check: IsInventor2025Installed
Source: "manifests\ExpertExport-2025.addin"; DestDir: "{app}\ExpertExport-2025"; DestName: "ExpertExport.Inventor.addin"; Flags: ignoreversion; Check: IsInventor2025Installed
Source: "ExpertExport.version"; DestDir: "{app}\ExpertExport-2025"; Flags: ignoreversion; Check: IsInventor2025Installed
Source: "{#PublishDir}\net8.0-windows\*"; DestDir: "{app}\ExpertExport-2026"; Flags: ignoreversion recursesubdirs createallsubdirs; Excludes: "Autodesk.Inventor.Interop.dll,stdole.dll,*.pdb,ExpertExport.Inventor.addin"; Check: IsInventor2026Installed
Source: "manifests\ExpertExport-2026.addin"; DestDir: "{app}\ExpertExport-2026"; DestName: "ExpertExport.Inventor.addin"; Flags: ignoreversion; Check: IsInventor2026Installed
Source: "ExpertExport.version"; DestDir: "{app}\ExpertExport-2026"; Flags: ignoreversion; Check: IsInventor2026Installed
Source: "{#PublishDir}\net10.0-windows\*"; DestDir: "{app}\ExpertExport-2027"; Flags: ignoreversion recursesubdirs createallsubdirs; Excludes: "Autodesk.Inventor.Interop.dll,stdole.dll,*.pdb,ExpertExport.Inventor.addin"; Check: IsInventor2027Installed
Source: "manifests\ExpertExport-2027.addin"; DestDir: "{app}\ExpertExport-2027"; DestName: "ExpertExport.Inventor.addin"; Flags: ignoreversion; Check: IsInventor2027Installed
Source: "ExpertExport.version"; DestDir: "{app}\ExpertExport-2027"; Flags: ignoreversion; Check: IsInventor2027Installed
Source: "..\installer\assets\ExpertExport.ico"; DestDir: "{app}\ExpertExport-installer"; Flags: ignoreversion
Source: "..\installer\README.md"; DestDir: "{app}\ExpertExport-installer"; DestName: "README.md"; Flags: ignoreversion
Source: "ExpertExport-RemovePreviousVersions.ps1"; DestDir: "{tmp}"; Flags: ignoreversion deleteafterinstall

[Icons]
Name: "{group}\Expert Export on GitHub"; Filename: "{#MyAppURL}"
Name: "{group}\Uninstall Expert Export"; Filename: "{uninstallexe}"
Name: "{autodesktop}\Expert Export"; Filename: "{#MyAppURL}"; Tasks: desktopicon

[Registry]
Root: HKLM64; Subkey: "Software\ExpertExport\{#MyAppId}"; ValueType: string; ValueName: "InstalledVersion"; ValueData: "{#MyAppVersion}"; Flags: uninsdeletekey; Check: IsPerMachineInstall
Root: HKLM64; Subkey: "Software\ExpertExport\{#MyAppId}"; ValueType: string; ValueName: "InstallScope"; ValueData: "perMachine"; Flags: uninsdeletekey; Check: IsPerMachineInstall
Root: HKLM64; Subkey: "Software\ExpertExport\{#MyAppId}"; ValueType: string; ValueName: "InstallRoot"; ValueData: "{app}"; Flags: uninsdeletekey; Check: IsPerMachineInstall
Root: HKCU64; Subkey: "Software\ExpertExport\{#MyAppId}"; ValueType: string; ValueName: "InstalledVersion"; ValueData: "{#MyAppVersion}"; Flags: uninsdeletekey; Check: IsPerUserInstall
Root: HKCU64; Subkey: "Software\ExpertExport\{#MyAppId}"; ValueType: string; ValueName: "InstallScope"; ValueData: "perUser"; Flags: uninsdeletekey; Check: IsPerUserInstall
Root: HKCU64; Subkey: "Software\ExpertExport\{#MyAppId}"; ValueType: string; ValueName: "InstallRoot"; ValueData: "{app}"; Flags: uninsdeletekey; Check: IsPerUserInstall

[Code]
type
  TInstallScope = (scopeUnknown, scopePerUser, scopePerMachine);
  TInstallAction = (actionInstall, actionUpdate, actionRepair, actionDowngrade);
  TInstallState = record
    Exists: Boolean;
    Version: String;
    Scope: TInstallScope;
    Location: String;
    RegistryVersion: String;
    FileVersion: String;
    RegistryCount: Integer;
    FileCount: Integer;
    Inconsistent: Boolean;
    RepairNeeded: Boolean;
  end;

var
  Existing: TInstallState;
  InstallAction: TInstallAction;
  DetectionPage: TOutputMsgWizardPage;

function HasParam(const ParamToFind: String): Boolean;
var
  I: Integer;
begin
  Result := False;
  for I := 1 to ParamCount do
    if CompareText(ParamStr(I), ParamToFind) = 0 then
    begin
      Result := True;
      Exit;
    end;
end;

function HasParamPrefix(const Prefix: String): Boolean;
var
  I: Integer;
begin
  Result := False;
  for I := 1 to ParamCount do
    if Pos(LowerCase(Prefix), LowerCase(ParamStr(I))) = 1 then
    begin
      Result := True;
      Exit;
    end;
end;

function GetDirParameter: String;
var
  I: Integer;
  Value: String;
begin
  Result := '';
  for I := 1 to ParamCount do
  begin
    Value := ParamStr(I);
    if Pos('/DIR=', UpperCase(Value)) = 1 then
    begin
      Result := Copy(Value, 6, MaxInt);
      if (Length(Result) >= 2) and (Result[1] = '"') and (Result[Length(Result)] = '"') then
        Result := Copy(Result, 2, Length(Result) - 2);
      Exit;
    end;
  end;
end;

function IsPerUserInstall: Boolean;
begin
  Result := not IsAdminInstallMode;
end;

function IsPerMachineInstall: Boolean;
begin
  Result := IsAdminInstallMode;
end;

function IsTestMode: Boolean;
begin
  Result := HasParam('/EXPERTEXPORTTESTMODE');
end;

function GetVersionPart(const Version: String; PartIndex: Integer): Integer;
var
  S, Part: String;
  StartPos, EndPos: Integer;
begin
  S := Trim(Version);
  while PartIndex > 1 do
  begin
    StartPos := Pos('.', S);
    if StartPos = 0 then
    begin
      Result := 0;
      Exit;
    end;
    S := Copy(S, StartPos + 1, MaxInt);
    Dec(PartIndex);
  end;
  EndPos := Pos('.', S);
  if EndPos = 0 then
    EndPos := Length(S) + 1;
  Part := Copy(S, 1, EndPos - 1);
  Result := StrToIntDef(Part, 0);
end;

function CompareVersions(const VersionA, VersionB: String): Integer;
var
  I, AN, BN: Integer;
begin
  for I := 1 to 4 do
  begin
    AN := GetVersionPart(VersionA, I);
    BN := GetVersionPart(VersionB, I);
    if AN > BN then
    begin
      Result := 1;
      Exit;
    end;
    if AN < BN then
    begin
      Result := -1;
      Exit;
    end;
  end;
  Result := 0;
end;

function BoolText(Value: Boolean): String;
begin
  if Value then
    Result := 'True'
  else
    Result := 'False';
end;

function ReadRegistryInstall(RootKey: Integer; const ScopeName: String;
  var Version, Location: String): Boolean;
var
  Key, CustomVersion, CustomRoot: String;
begin
  Key := 'Software\Microsoft\Windows\CurrentVersion\Uninstall\' + '{#MyAppId}' + '_is1';
  Version := '';
  Location := '';
  Result := RegQueryStringValue(RootKey, Key, 'DisplayVersion', Version);
  if not Result then
    Result := RegQueryStringValue(RootKey, Key, 'Version', Version);
  if Result then
  begin
    RegQueryStringValue(RootKey, Key, 'InstallLocation', Location);
    CustomVersion := '';
    CustomRoot := '';
    if RegQueryStringValue(RootKey, 'Software\ExpertExport\' + '{#MyAppId}', 'InstalledVersion', CustomVersion) and (CustomVersion <> '') then
      Version := CustomVersion;
    if RegQueryStringValue(RootKey, 'Software\ExpertExport\' + '{#MyAppId}', 'InstallRoot', CustomRoot) and (CustomRoot <> '') then
      Location := CustomRoot;
    Log('Registry install detected: scope=' + ScopeName + '; version=' + Version + '; location=' + Location);
  end;
end;

function ReadVersionFile(const FileName: String): String;
var
  Text: AnsiString;
begin
  Result := '';
  if FileExists(FileName) and LoadStringFromFile(FileName, Text) then
    Result := Trim(String(Text));
end;

function ReadDllVersion(const FileName: String): String;
var
  VersionMS, VersionLS: Cardinal;
begin
  Result := '';
  if GetVersionNumbers(FileName, VersionMS, VersionLS) then
    Result := IntToStr(Integer(VersionMS shr 16)) + '.' + IntToStr(Integer(VersionMS and $FFFF)) + '.' + IntToStr(Integer(VersionLS shr 16));
end;

procedure ScanPluginRoot(const Root: String; var BestVersion, BestLocation: String;
  var FileCount: Integer; var Inconsistent: Boolean);
var
  SearchRec: TFindRec;
  Folder, VersionFile, DllFile, MarkerVersion, DllVersion, CurrentVersion: String;
begin
  if not DirExists(Root) then
    Exit;
  if FindFirst(Root + '\ExpertExport-20??', SearchRec) then
  begin
    try
      repeat
        if (SearchRec.Attributes and FILE_ATTRIBUTE_DIRECTORY) <> 0 then
        begin
          Folder := Root + '\' + SearchRec.Name;
          VersionFile := Folder + '\ExpertExport.version';
          DllFile := Folder + '\InventorExport.MainAddIn.dll';
          MarkerVersion := ReadVersionFile(VersionFile);
          DllVersion := ReadDllVersion(DllFile);
          CurrentVersion := MarkerVersion;
          if CurrentVersion = '' then
            CurrentVersion := DllVersion;
          if CurrentVersion <> '' then
          begin
            Inc(FileCount);
            if (MarkerVersion <> '') and (DllVersion <> '') and
               (CompareVersions(MarkerVersion, DllVersion) <> 0) then
              Inconsistent := True;
            if BestVersion = '' then
            begin
              BestVersion := CurrentVersion;
              BestLocation := Folder;
            end
            else if CompareVersions(CurrentVersion, BestVersion) > 0 then
            begin
              BestVersion := CurrentVersion;
              BestLocation := Folder;
            end;
            Log('File install detected: folder=' + Folder + '; marker=' + MarkerVersion + '; dll=' + DllVersion);
          end;
        end;
      until not FindNext(SearchRec);
    finally
      FindClose(SearchRec);
    end;
  end;
end;

function DetectInstall: TInstallState;
var
  MachineVersion, MachineLocation, UserVersion, UserLocation: String;
  MachineFound, UserFound: Boolean;
  FileVersion, FileLocation, SelectedRoot: String;
  FileCount: Integer;
  FileInconsistent: Boolean;
  SelectedVersion, SelectedLocation: String;
  SelectedScope: TInstallScope;
begin
  Result.Exists := False;
  Result.Version := '';
  Result.Scope := scopeUnknown;
  Result.Location := '';
  Result.RegistryVersion := '';
  Result.FileVersion := '';
  Result.RegistryCount := 0;
  Result.FileCount := 0;
  Result.Inconsistent := False;
  Result.RepairNeeded := False;

  MachineFound := ReadRegistryInstall(HKLM64, 'perMachine', MachineVersion, MachineLocation);
  UserFound := ReadRegistryInstall(HKCU64, 'perUser', UserVersion, UserLocation);
  if MachineFound then
    Inc(Result.RegistryCount);
  if UserFound then
    Inc(Result.RegistryCount);

  FileVersion := '';
  FileLocation := '';
  FileCount := 0;
  FileInconsistent := False;
  SelectedRoot := GetDirParameter;
  if IsTestMode then
  begin
    if SelectedRoot <> '' then
      ScanPluginRoot(SelectedRoot, FileVersion, FileLocation, FileCount, FileInconsistent);
  end
  else
  begin
    ScanPluginRoot(ExpandConstant('{commonappdata}\Autodesk\ApplicationPlugins'), FileVersion, FileLocation, FileCount, FileInconsistent);
    ScanPluginRoot(ExpandConstant('{userappdata}\Autodesk\ApplicationPlugins'), FileVersion, FileLocation, FileCount, FileInconsistent);
    if SelectedRoot <> '' then
      ScanPluginRoot(SelectedRoot, FileVersion, FileLocation, FileCount, FileInconsistent);
    if MachineLocation <> '' then
      ScanPluginRoot(MachineLocation, FileVersion, FileLocation, FileCount, FileInconsistent);
    if UserLocation <> '' then
      ScanPluginRoot(UserLocation, FileVersion, FileLocation, FileCount, FileInconsistent);
  end;
  Result.FileVersion := FileVersion;
  Result.FileCount := FileCount;

  SelectedVersion := '';
  SelectedLocation := '';
  SelectedScope := scopeUnknown;
  if MachineFound and UserFound then
  begin
    Result.Inconsistent := True;
    if CompareVersions(MachineVersion, UserVersion) >= 0 then
    begin
      SelectedVersion := MachineVersion;
      SelectedLocation := MachineLocation;
      SelectedScope := scopePerMachine;
    end
    else
    begin
      SelectedVersion := UserVersion;
      SelectedLocation := UserLocation;
      SelectedScope := scopePerUser;
    end;
  end
  else if MachineFound then
  begin
    SelectedVersion := MachineVersion;
    SelectedLocation := MachineLocation;
    SelectedScope := scopePerMachine;
  end
  else if UserFound then
  begin
    SelectedVersion := UserVersion;
    SelectedLocation := UserLocation;
    SelectedScope := scopePerUser;
  end;

  Result.RegistryVersion := SelectedVersion;
  if SelectedVersion <> '' then
  begin
    Result.Exists := True;
    Result.Version := SelectedVersion;
    Result.Location := SelectedLocation;
    Result.Scope := SelectedScope;
  end;

  if FileVersion <> '' then
  begin
    Result.Exists := True;
    Result.FileVersion := FileVersion;
    if Result.Version = '' then
    begin
      Result.Version := FileVersion;
      Result.Location := FileLocation;
      Result.RepairNeeded := True;
    end
    else if CompareVersions(Result.Version, FileVersion) <> 0 then
    begin
      Result.Inconsistent := True;
      Result.RepairNeeded := True;
      if CompareVersions(FileVersion, Result.Version) > 0 then
        Result.Version := FileVersion;
    end;
    if Result.Location = '' then
      Result.Location := FileLocation;
  end;

  if Result.RegistryCount > 1 then
    Result.Inconsistent := True;
  if FileInconsistent then
    Result.Inconsistent := True;
  if Result.Exists and (Result.RegistryVersion = '') then
    Result.RepairNeeded := True;
  if Result.Exists and (Result.FileVersion = '') then
    Result.RepairNeeded := True;
  if Result.Exists and (Result.Scope = scopeUnknown) then
  begin
    if Pos(ExpandConstant('{userappdata}\Autodesk\ApplicationPlugins'), FileLocation) = 1 then
      Result.Scope := scopePerUser;
    if Pos(ExpandConstant('{commonappdata}\Autodesk\ApplicationPlugins'), FileLocation) = 1 then
      Result.Scope := scopePerMachine;
  end;
  if Result.Exists and (CompareVersions(Result.Version, '{#MyAppVersion}') = 0) then
    Result.RepairNeeded := True;
end;

function ScopeName(Scope: TInstallScope): String;
begin
  case Scope of
    scopePerUser: Result := 'per-user';
    scopePerMachine: Result := 'per-machine';
  else
    Result := 'unknown';
  end;
end;

function ActionName(Action: TInstallAction): String;
begin
  case Action of
    actionInstall: Result := 'install';
    actionUpdate: Result := 'update';
    actionRepair: Result := 'repair';
    actionDowngrade: Result := 'downgrade';
  else
    Result := 'unknown';
  end;
end;

function GetDetectionMessage: String;
begin
  if not Existing.Exists then
  begin
    Result := 'No existing Expert Export installation was detected.' + #13#10#13#10 +
      'Setup version: ' + '{#MyAppVersion}' + #13#10 +
      'Action: Install';
  end
  else
  begin
    Result := 'Existing version: ' + Existing.Version + #13#10 +
      'Setup version: ' + '{#MyAppVersion}' + #13#10 +
      'Existing scope: ' + ScopeName(Existing.Scope) + #13#10 +
      'Action: ' + ActionName(InstallAction);
    if Existing.Inconsistent then
      Result := Result + #13#10#13#10 +
        'Warning: Registry and file version evidence is inconsistent. A full repair will be performed.';
    if Existing.RepairNeeded then
      Result := Result + #13#10 +
        'Missing or damaged files will be restored from this package.';
  end;
end;

function InitializeSetup(): Boolean;
var
  CurrentScope: TInstallScope;
begin
  Result := True;
  Existing := DetectInstall;
  if IsAdminInstallMode then
    CurrentScope := scopePerMachine
  else
    CurrentScope := scopePerUser;

  if Existing.Exists and (Existing.Scope <> scopeUnknown) and (Existing.Scope <> CurrentScope) then
  begin
    if WizardSilent then
    begin
      Log('Installation scope mismatch. Existing=' + ScopeName(Existing.Scope) + '; requested=' + ScopeName(CurrentScope));
      Result := False;
      Exit;
    end;
    if MsgBox('Expert Export is already installed ' + ScopeName(Existing.Scope) + '.' + #13#10 +
      'Run setup with the same scope: ' + ScopeName(Existing.Scope) + '.' + #13#10#13#10 +
      'Use /CURRENTUSER for per-user or /ALLUSERS for per-machine installation.',
      mbError, MB_OK) = IDOK then
      Result := False;
    Exit;
  end;

  if not Existing.Exists then
    InstallAction := actionInstall
  else if CompareVersions(Existing.Version, '{#MyAppVersion}') < 0 then
    InstallAction := actionUpdate
  else if CompareVersions(Existing.Version, '{#MyAppVersion}') = 0 then
    InstallAction := actionRepair
  else
    InstallAction := actionDowngrade;

  if InstallAction = actionDowngrade then
  begin
    if WizardSilent then
    begin
      if not HasParam('/ALLOWDOWNGRADE') then
      begin
        Log('Downgrade blocked. Installed=' + Existing.Version + '; setup=' + '{#MyAppVersion}' + '. Use /ALLOWDOWNGRADE to override.');
        Result := False;
        Exit;
      end;
    end
    else
    begin
      if MsgBox('A newer version of Expert Export is already installed.' + #13#10#13#10 +
        'Installed version: ' + Existing.Version + #13#10 +
        'Setup version: ' + '{#MyAppVersion}' + #13#10#13#10 +
        'Installing this older package can remove newer features.' + #13#10 +
        'Continue with downgrade?', mbConfirmation, MB_YESNO) = IDNO then
      begin
        Result := False;
        Exit;
      end;
    end;
  end;

  Log('Installation detection: exists=' + BoolText(Existing.Exists) +
    '; version=' + Existing.Version + '; scope=' + ScopeName(Existing.Scope) +
    '; action=' + ActionName(InstallAction) +
    '; inconsistent=' + BoolText(Existing.Inconsistent) +
    '; repairNeeded=' + BoolText(Existing.RepairNeeded));
end;

procedure InitializeWizard;
var
  DefaultRoot: String;
begin
  if WizardSilent then
    Exit;
  if not HasParamPrefix('/DIR=') then
  begin
    if IsAdminInstallMode then
      DefaultRoot := ExpandConstant('{commonappdata}\Autodesk\ApplicationPlugins')
    else
      DefaultRoot := ExpandConstant('{userappdata}\Autodesk\ApplicationPlugins');
    if Existing.Exists and (Existing.Location <> '') then
      DefaultRoot := Existing.Location;
    WizardForm.DirEdit.Text := DefaultRoot;
  end;
  DetectionPage := CreateOutputMsgPage(wpWelcome, 'Expert Export setup',
    'Installation detection', GetDetectionMessage);
end;

function IsInventorInstalled(Year: Integer): Boolean;
var
  ExePath, RegistryKey, InstallDir: String;
begin
  ExePath := ExpandConstant('{autopf}\Autodesk\Inventor ' + IntToStr(Year) + '\Bin\Inventor.exe');
  if FileExists(ExePath) then
  begin
    Result := True;
    Exit;
  end;
  RegistryKey := 'SOFTWARE\Autodesk\Inventor\' + IntToStr(Year);
  Result := RegKeyExists(HKLM64, RegistryKey) or RegKeyExists(HKCU64, RegistryKey);
  if Result then
    Exit;
  if RegQueryStringValue(HKLM64, RegistryKey, 'InstallDir', InstallDir) then
    Result := FileExists(AddBackslash(InstallDir) + 'Bin\Inventor.exe');
end;

function IsInventor2022Installed: Boolean;
begin
  Result := IsTestMode or IsInventorInstalled(2022);
end;

function IsInventor2023Installed: Boolean;
begin
  Result := IsTestMode or IsInventorInstalled(2023);
end;

function IsInventor2024Installed: Boolean;
begin
  Result := IsTestMode or IsInventorInstalled(2024);
end;

function IsInventor2025Installed: Boolean;
begin
  Result := IsTestMode or IsInventorInstalled(2025);
end;

function IsInventor2026Installed: Boolean;
begin
  Result := IsTestMode or IsInventorInstalled(2026);
end;

function IsInventor2027Installed: Boolean;
begin
  Result := IsTestMode or IsInventorInstalled(2027);
end;

function GetPluginFolder(Year: Integer): String;
begin
  Result := ExpandConstant('{app}\ExpertExport-' + IntToStr(Year));
end;

procedure BackupExistingPlugins;
var
  SearchRec: TFindRec;
  AppRoot, BackupRoot, Folder, Backup: String;
begin
  AppRoot := ExpandConstant('{app}');
  if IsAdminInstallMode then
    BackupRoot := ExpandConstant('{commonappdata}\ExpertExport\Backups')
  else
    BackupRoot := ExpandConstant('{userappdata}\ExpertExport\Backups');
  if IsTestMode then
    BackupRoot := ExpandConstant('{app}\..\ExpertExport-TestBackups');
  if not DirExists(AppRoot) then
    Exit;
  if FindFirst(AppRoot + '\ExpertExport-20??', SearchRec) then
  begin
    try
      repeat
        if (SearchRec.Attributes and FILE_ATTRIBUTE_DIRECTORY) <> 0 then
        begin
          Folder := AppRoot + '\' + SearchRec.Name;
          ForceDirectories(BackupRoot);
          Backup := BackupRoot + '\' + SearchRec.Name + '.backup-' + GetDateTimeString('yyyymmddhhnnss', #0, #0);
          if RenameFile(Folder, Backup) then
            Log('Backed up ' + Folder + ' to ' + Backup)
          else
          begin
            Log('Backup failed: ' + Folder + ' -> ' + Backup);
            MsgBox('Could not back up the existing plugin folder:' + #13#10 + Folder + #13#10#13#10 +
              'Setup was stopped to avoid an unsafe update.', mbError, MB_OK);
            Abort;
          end;
        end;
      until not FindNext(SearchRec);
    finally
      FindClose(SearchRec);
    end;
  end;
end;

function RemovePreviousVersionsBeforeInstall: Boolean;
var
  PowerShell, Helper, LogRoot, ReportRoot, Params: String;
  ResultCode: Integer;
begin
  Result := False;
  PowerShell := ExpandConstant('{sys}\WindowsPowerShell\v1.0\powershell.exe');
  Helper := ExpandConstant('{tmp}\ExpertExport-RemovePreviousVersions.ps1');
  if not FileExists(PowerShell) then
  begin
    Log('Pre-install cleanup aborted: Windows PowerShell was not found.');
    Exit;
  end;
  if not FileExists(Helper) then
  begin
    Log('Pre-install cleanup aborted: helper script was not found.');
    Exit;
  end;

  if IsAdminInstallMode then
    LogRoot := ExpandConstant('{commonappdata}\ExpertExport\Logs')
  else
    LogRoot := ExpandConstant('{userappdata}\ExpertExport\Logs');
  ReportRoot := LogRoot + '\PreInstall-' + GetDateTimeString('yyyymmddhhnnss', #0, #0);
  ForceDirectories(ReportRoot);

  Params := '-NoProfile -ExecutionPolicy Bypass -File "' + Helper + '" -Execute -RemoveAll -NoClipboard -NonInteractive -ReportRoot "' + ReportRoot + '"';
  if IsTestMode then
    Params := Params + ' -AppId "{#MyAppId}"';

  Log('Running mandatory pre-install cleanup: ' + Params);
  if Exec(PowerShell, Params, '', SW_HIDE, ewWaitUntilTerminated, ResultCode) then
  begin
    Log('Pre-install cleanup exit code: ' + IntToStr(ResultCode));
    Result := ResultCode = 0;
  end
  else
    Log('Pre-install cleanup could not be started.');
end;

procedure CurStepChanged(CurStep: TSetupStep);
begin
  if CurStep = ssPreInstall then
  begin
    if not RemovePreviousVersionsBeforeInstall then
    begin
      Log('Mandatory pre-install cleanup failed. Setup will stop.');
      if not WizardSilent then
        MsgBox('Expert Export could not remove previous installations safely.' + #13#10#13#10 +
          'Setup was stopped. Check the pre-install cleanup report in:' + #13#10 +
          ExpandConstant('{commonappdata}\ExpertExport\Logs'), mbError, MB_OK);
      Abort;
    end;
    BackupExistingPlugins;
  end;
end;

procedure CurUninstallStepChanged(CurUninstallStep: TUninstallStep);
var
  SearchRec: TFindRec;
  AppRoot, Folder: String;
begin
  if CurUninstallStep = usPostUninstall then
  begin
    AppRoot := ExpandConstant('{app}');
    if FindFirst(AppRoot + '\ExpertExport-20??', SearchRec) then
    begin
      try
        repeat
          if (SearchRec.Attributes and FILE_ATTRIBUTE_DIRECTORY) <> 0 then
          begin
            Folder := AppRoot + '\' + SearchRec.Name;
            DelTree(Folder, True, True, True);
          end;
        until not FindNext(SearchRec);
      finally
        FindClose(SearchRec);
      end;
    end;
    if DirExists(ExpandConstant('{app}\ExpertExport-installer')) then
      DelTree(ExpandConstant('{app}\ExpertExport-installer'), True, True, True);
  end;
end;
