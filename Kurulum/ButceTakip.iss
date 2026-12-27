; Bütçe Takip kurulum betiği (Inno Setup 6.3 veya üstü)
; Önce program yayınlanır (repo kökünde):
;   dotnet publish ButceTakip.UI/ButceTakip.UI/ButceTakip.csproj -c Release -r win-x64 --self-contained false -o publish/uygulama
; Sonra bu dosya Inno Setup ile derlenir. setup.exe, publish/kurulum klasöründe oluşur.

[Setup]
AppId=EmirhanLeventer.ButceTakip
AppName=Bütçe Takip
AppVersion=1.0
AppPublisher=Emirhan Leventer
DefaultDirName={autopf}\ButceTakip
DefaultGroupName=Bütçe Takip
DisableProgramGroupPage=yes
; Yönetici izni istemez, sadece bu kullanıcıya kurar
PrivilegesRequired=lowest
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
OutputDir=..\publish\kurulum
OutputBaseFilename=setup
Compression=lzma2
SolidCompression=yes
WizardStyle=modern
UninstallDisplayIcon={app}\ButceTakip.exe

[Languages]
Name: "turkce"; MessagesFile: "compiler:Languages\Turkish.isl"

[Tasks]
Name: "masaustu"; Description: "Masaüstüne kısayol koy"

[Files]
Source: "..\publish\uygulama\*"; DestDir: "{app}"; Excludes: "*.pdb"; Flags: ignoreversion recursesubdirs

[Icons]
Name: "{autoprograms}\Bütçe Takip"; Filename: "{app}\ButceTakip.exe"
Name: "{autodesktop}\Bütçe Takip"; Filename: "{app}\ButceTakip.exe"; Tasks: masaustu

[Run]
Filename: "{app}\ButceTakip.exe"; Description: "Bütçe Takip'i aç"; Flags: nowait postinstall skipifsilent

; Kaldırırken kayıtlar silinmez: butce.db, %LOCALAPPDATA%\ButceTakip içinde kalır.

[Code]
// Program .NET 10 Masaüstü Çalışma Zamanı ister, kurulu değilse uyarır
function InitializeSetup(): Boolean;
var
  Kayit: TFindRec;
begin
  Result := FindFirst(ExpandConstant('{commonpf64}\dotnet\shared\Microsoft.WindowsDesktop.App\10.*'), Kayit);
  if Result then
    FindClose(Kayit)
  else
    MsgBox('Önce .NET 10 Masaüstü Çalışma Zamanı (x64) kurulmalı.' + #13#10 +
      'Adres: https://dotnet.microsoft.com/download/dotnet/10.0', mbError, MB_OK);
end;
