; Inno Setup (https://jrsoftware.org/isinfo.php) - mo file nay bang Inno Setup Compiler roi bam Compile.
; Dat HachihiScreenshot.exe (da build, tot nhat la da ky so) cung thu muc voi file nay.

#define AppName "HACHIHI Screenshot"
#define AppVersion "2.4"
#define AppPublisher "Cong Ty TNHH Cong Nghe Hoang Mai"
#define AppURL "https://hachihi.vn"
#define AppExe "HachihiScreenshot.exe"

[Setup]
AppId={{B6F0C3D2-5A7E-4C61-9B0E-3F1A8D2C7E41}
AppName={#AppName}
AppVersion={#AppVersion}
AppPublisher={#AppPublisher}
AppPublisherURL={#AppURL}
AppSupportURL={#AppURL}
DefaultDirName={autopf}\{#AppName}
DefaultGroupName={#AppName}
DisableProgramGroupPage=yes
OutputBaseFilename=HachihiScreenshot_Setup_{#AppVersion}
Compression=lzma2
SolidCompression=yes
WizardStyle=modern
UninstallDisplayIcon={app}\{#AppExe}
; Neu co file EULA (giay phep su dung) thi bo dau ; o dong duoi:
; LicenseFile=EULA.txt

[Files]
Source: "{#AppExe}"; DestDir: "{app}"; Flags: ignoreversion

[Icons]
Name: "{autoprograms}\{#AppName}"; Filename: "{app}\{#AppExe}"
Name: "{autodesktop}\{#AppName}"; Filename: "{app}\{#AppExe}"; Tasks: desktopicon

[Tasks]
Name: "desktopicon"; Description: "Tao bieu tuong ngoai Desktop"; Flags: unchecked
Name: "startup"; Description: "Khoi dong cung Windows"

[Registry]
Root: HKCU; Subkey: "Software\Microsoft\Windows\CurrentVersion\Run"; ValueType: string; ValueName: "HachihiScreenshot"; ValueData: """{app}\{#AppExe}"" --tray"; Tasks: startup; Flags: uninsdeletevalue

[Run]
Filename: "{app}\{#AppExe}"; Description: "Chay {#AppName} ngay"; Flags: nowait postinstall skipifsilent

[UninstallRun]
Filename: "{sys}\taskkill.exe"; Parameters: "/F /IM {#AppExe}"; Flags: runhidden skipifdoesntexist; RunOnceId: "KillApp"

