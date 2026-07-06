; Установщик LP31, созданный отдельно от существующего Setup_31.
; Сборка: C:\Program Files (x86)\Inno Setup 6\ISCC.exe inno31.iss

#define SourceRoot ".."

[Setup]
AppId={{ADDEC28E-ACA1-46FC-90A0-E41B16598A35}
AppName=LP31
AppVersion=1.0.0
AppVerName=LP31 1.0.0
DefaultDirName={autopf}\LP31
DefaultGroupName=LP31
AllowNoIcons=yes
PrivilegesRequired=lowest
OutputDir=.
OutputBaseFilename=inno31
Compression=lzma
SolidCompression=yes
WizardStyle=modern
ArchitecturesAllowed=x64compatible
UninstallDisplayIcon={app}\LP31.exe

[Languages]
Name: "english"; MessagesFile: "compiler:Default.isl"
Name: "russian"; MessagesFile: "compiler:Languages\Russian.isl"

[Tasks]
Name: "desktopicon"; Description: "{cm:CreateDesktopIcon}"; GroupDescription: "{cm:AdditionalIcons}"; Flags: unchecked

[Files]
Source: "{#SourceRoot}\LP31.exe"; DestDir: "{app}"; Flags: ignoreversion
Source: "{#SourceRoot}\D3DCompiler_47_cor3.dll"; DestDir: "{app}"; Flags: ignoreversion
Source: "{#SourceRoot}\PresentationNative_cor3.dll"; DestDir: "{app}"; Flags: ignoreversion
Source: "{#SourceRoot}\vcruntime140_cor3.dll"; DestDir: "{app}"; Flags: ignoreversion
Source: "{#SourceRoot}\PenImc_cor3.dll"; DestDir: "{app}"; Flags: ignoreversion
Source: "{#SourceRoot}\wpfgfx_cor3.dll"; DestDir: "{app}"; Flags: ignoreversion
Source: "{#SourceRoot}\Microsoft.Data.SqlClient.SNI.dll"; DestDir: "{app}"; Flags: ignoreversion
Source: "{#SourceRoot}\Sql\CreateDatabase.sql"; DestDir: "{app}\Sql"; Flags: ignoreversion
Source: "{#SourceRoot}\INSTALL_GUIDE.txt"; DestDir: "{app}"; Flags: ignoreversion

[Icons]
Name: "{group}\LP31"; Filename: "{app}\LP31.exe"
Name: "{autodesktop}\LP31"; Filename: "{app}\LP31.exe"; Tasks: desktopicon

[Run]
Filename: "{app}\LP31.exe"; Description: "{cm:LaunchProgram,LP31}"; Flags: nowait postinstall skipifsilent
