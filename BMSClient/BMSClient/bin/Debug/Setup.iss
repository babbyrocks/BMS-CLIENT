[Setup]
AppName=BMS Client
AppVersion=1.0
DefaultDirName={autopf}\BMSClient
OutputDir=Output
OutputBaseFilename=BMSClient_Installer
Compression=lzma
SolidCompression=yes

[Files]
Source: "C:\Users\Kwasi\source\repos\BMSClient\BMSClient\bin\Debug\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs

[Dirs]
Name: "C:\IBS\bms\ebo"; Permissions: users-modify

[Icons]
Name: "{group}\BMS Client"; Filename: "{app}\BMSClient.exe"
Name: "{commondesktop}\BMS Client"; Filename: "{app}\BMSClient.exe"; WorkingDir: "{app}"

[Run]
Filename: "{app}\BMSClient.exe"; Description: "Launch BMS Client"; Flags: nowait postinstall skipifsilent