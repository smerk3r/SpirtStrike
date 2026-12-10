#define MyAppName "SpirtStrike"
#define MyAppVersion "1.0.0"
#define MyAppPublisher "SpirtStrike"
#define MyAppExeName "SpirtStrike.exe"

[Setup]
AppId={{A4F15D88-5F4A-4E0C-8E2B-51B4D2B9E112}
AppName={#MyAppName}
AppVersion={#MyAppVersion}
AppPublisher={#MyAppPublisher}
DefaultDirName={autopf}\SpirtStrike
DefaultGroupName={#MyAppName}
DisableProgramGroupPage=yes
PrivilegesRequired=lowest
PrivilegesRequiredOverridesAllowed=dialog
OutputDir=Output
OutputBaseFilename=SpirtStrike-Setup
SetupIconFile=Assets\spirtstrike.ico
UninstallDisplayIcon={app}\{#MyAppExeName}
ArchitecturesInstallIn64BitMode=x64
Compression=lzma2
SolidCompression=yes
WizardStyle=modern
Uninstallable=yes

[Languages]
Name: "english"; MessagesFile: "compiler:Default.isl"
Name: "russian"; MessagesFile: "compiler:Languages\Russian.isl"

[Tasks]
Name: "desktopicon"; Description: "Create a desktop shortcut"; GroupDescription: "Additional shortcuts:"; Flags: checkedonce

[Files]
Source: "publish\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs

[Icons]
Name: "{autoprograms}\SpirtStrike"; Filename: "{app}\{#MyAppExeName}"
Name: "{autodesktop}\SpirtStrike"; Filename: "{app}\{#MyAppExeName}"; Tasks: desktopicon

[Run]
Filename: "{app}\{#MyAppExeName}"; Description: "Launch SpirtStrike"; Flags: postinstall nowait skipifsilent