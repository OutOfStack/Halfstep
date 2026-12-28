[Setup]
AppId={{22140AFB-9132-4674-A93C-51E34426EB6D}
AppName=Halfstep
AppVersion={#AppVersion}
VersionInfoVersion={#AppVersion}
AppPublisher=OutOfStack
AppPublisherURL=https://github.com/OutOfStack/Halfstep
DefaultDirName={autopf}\Halfstep
PrivilegesRequired=lowest
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
DisableProgramGroupPage=yes
WizardStyle=modern
SetupIconFile=halfstep.ico
UninstallDisplayIcon={app}\halfstep.ico
OutputDir=..\Builds
OutputBaseFilename=Halfstep-{#AppVersion}-windows-x64-setup
SolidCompression=yes

[Tasks]
Name: desktopicon; Description: "{cm:CreateDesktopIcon}"; Flags: unchecked

[Files]
; Only ship the player and its runtime directories. Unity also writes private build backups here.
#define Player "..\Builds\Windows"
Source: "{#Player}\Halfstep.exe"; DestDir: "{app}"; Flags: ignoreversion
Source: "{#Player}\UnityCrashHandler64.exe"; DestDir: "{app}"; Flags: ignoreversion
Source: "{#Player}\*.dll"; DestDir: "{app}"; Flags: ignoreversion
Source: "{#Player}\CoreCLR\*"; DestDir: "{app}\CoreCLR"; Flags: ignoreversion recursesubdirs
Source: "{#Player}\D3D12\*"; DestDir: "{app}\D3D12"; Flags: ignoreversion recursesubdirs
Source: "{#Player}\Halfstep_Data\*"; DestDir: "{app}\Halfstep_Data"; Flags: ignoreversion recursesubdirs
Source: "{#Player}\Managed\*"; DestDir: "{app}\Managed"; Flags: ignoreversion recursesubdirs
Source: "halfstep.ico"; DestDir: "{app}"; Flags: ignoreversion
Source: "..\LICENSE"; DestDir: "{app}"; DestName: "LICENSE.txt"; Flags: ignoreversion
Source: "..\Assets\Loadout\Oswald-Bold - OFL.txt"; DestDir: "{app}"; Flags: ignoreversion

[Icons]
Name: "{autoprograms}\Halfstep"; Filename: "{app}\Halfstep.exe"; IconFilename: "{app}\halfstep.ico"
Name: "{autodesktop}\Halfstep"; Filename: "{app}\Halfstep.exe"; IconFilename: "{app}\halfstep.ico"; Tasks: desktopicon

[Run]
Filename: "{app}\Halfstep.exe"; Description: "{cm:LaunchProgram,Halfstep}"; Flags: nowait postinstall skipifsilent
