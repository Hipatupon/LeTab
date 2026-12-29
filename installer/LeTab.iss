; Optional Inno Setup script (English default + multilingual; translations made with AI)
#define MyAppName "LeTab"
#define MyAppVersion "1.0.0"
#define MyAppExeName "LeTab.exe"

[Setup]
AppId={{8F9F4D2A-7B1C-4A9E-9B6A-5F3C1E2D7A10}
AppName={#MyAppName}
AppVersion={#MyAppVersion}
AppPublisher=Hipatupon
AppPublisherURL=https://github.com/Hipatupon/LeTab
AppSupportURL=https://github.com/Hipatupon/LeTab/issues
DefaultDirName={localappdata}\Programs\{#MyAppName}
DefaultGroupName={#MyAppName}
PrivilegesRequired=lowest
ShowLanguageDialog=yes
OutputDir=..\dist
OutputBaseFilename=LeTab-Setup-Inno
SetupIconFile=..\assets\letab.ico
UninstallDisplayIcon={app}\letab.ico
Compression=lzma2
SolidCompression=yes
WizardStyle=modern
ChangesAssociations=yes

[Languages]
Name: "english"; MessagesFile: "compiler:Default.isl"
Name: "turkish"; MessagesFile: "compiler:Languages\Turkish.isl"
Name: "spanish"; MessagesFile: "compiler:Languages\Spanish.isl"
Name: "german"; MessagesFile: "compiler:Languages\German.isl"
Name: "french"; MessagesFile: "compiler:Languages\French.isl"
Name: "italian"; MessagesFile: "compiler:Languages\Italian.isl"
Name: "portuguese"; MessagesFile: "compiler:Languages\Portuguese.isl"
Name: "russian"; MessagesFile: "compiler:Languages\Russian.isl"
Name: "japanese"; MessagesFile: "compiler:Languages\Japanese.isl"
Name: "korean"; MessagesFile: "compiler:Languages\Korean.isl"
Name: "polish"; MessagesFile: "compiler:Languages\Polish.isl"
Name: "dutch"; MessagesFile: "compiler:Languages\Dutch.isl"

[CustomMessages]
english.AiNotice=Translations made with AI
turkish.AiNotice=Çeviriler AI ile yapılmıştır

[Tasks]
Name: "desktopicon"; Description: "{cm:CreateDesktopIcon}"; Flags: unchecked
Name: "associate"; Description: "Associate .ltab files with LeTab"; Flags: checkedonce

[Files]
Source: "..\bin\Release\LeTab.exe"; DestDir: "{app}"; Flags: ignoreversion
Source: "..\assets\letab.ico"; DestDir: "{app}"; Flags: ignoreversion

[Registry]
Root: HKA; Subkey: "Software\Classes\.ltab"; ValueType: string; ValueName: ""; ValueData: "LeTab.Project"; Flags: uninsdeletevalue; Tasks: associate
Root: HKA; Subkey: "Software\Classes\LeTab.Project"; ValueType: string; ValueName: ""; ValueData: "LeTab Project File"; Flags: uninsdeletekey; Tasks: associate
Root: HKA; Subkey: "Software\Classes\LeTab.Project\DefaultIcon"; ValueType: string; ValueName: ""; ValueData: "{app}\letab.ico"; Tasks: associate
Root: HKA; Subkey: "Software\Classes\LeTab.Project\shell\open\command"; ValueType: string; ValueName: ""; ValueData: """{app}\{#MyAppExeName}"" ""%1"""; Tasks: associate

[Icons]
Name: "{group}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"; IconFilename: "{app}\letab.ico"
Name: "{group}\Uninstall {#MyAppName}"; Filename: "{uninstallexe}"
Name: "{autodesktop}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"; IconFilename: "{app}\letab.ico"; Tasks: desktopicon

[Run]
Filename: "{app}\{#MyAppExeName}"; Description: "{cm:LaunchProgram,{#StringChange(MyAppName, '&', '&&')}}"; Flags: nowait postinstall skipifsilent
