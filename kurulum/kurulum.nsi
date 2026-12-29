; Klinik Randevu Sistemi kurulum dosyasının tarifi (NSIS).
; Doğrudan değil, kurulum-hazirla.bat ile çalıştırılır.

Unicode true
SetCompressor /SOLID lzma
!include "MUI2.nsh"

!define AD "Klinik Randevu Sistemi"
!define PROGRAM "KlinikRandevu.WinForms.exe"
!define KALDIR_KAYDI "Software\Microsoft\Windows\CurrentVersion\Uninstall\KlinikRandevu"

Name "${AD}"
OutFile "KlinikRandevuKurulum.exe"

; Program yalnızca kuran kullanıcıya kurulur, bu yüzden yönetici izni istemez.
RequestExecutionLevel user
InstallDir "$LOCALAPPDATA\Programs\KlinikRandevu"

!define MUI_ICON "..\KlinikRandevu.WinForms\klinik.ico"
!define MUI_UNICON "..\KlinikRandevu.WinForms\klinik.ico"

!define MUI_WELCOMEPAGE_TEXT "Bu sihirbaz ${AD} programını bilgisayarınıza kuracak.$\r$\n$\r$\nProgram kayıtlarını PostgreSQL veritabanında saklar. PostgreSQL kurulu değilse önce postgresql.org adresinden kurun ve belirlediğiniz şifreyi not edin.$\r$\n$\r$\nDevam etmek için Kur düğmesine basın."
!define MUI_FINISHPAGE_RUN "$INSTDIR\${PROGRAM}"
!define MUI_FINISHPAGE_RUN_TEXT "Programı şimdi aç"

!insertmacro MUI_PAGE_WELCOME
!insertmacro MUI_PAGE_INSTFILES
!insertmacro MUI_PAGE_FINISH
!insertmacro MUI_UNPAGE_CONFIRM
!insertmacro MUI_UNPAGE_INSTFILES
!insertmacro MUI_LANGUAGE "Turkish"

Section "Kurulum"
    ; Eski sürümden dosya kalmaması için klasör önce boşaltılır. Kayıtlar veritabanında olduğu için silinmez.
    RMDir /r "$INSTDIR"
    SetOutPath "$INSTDIR"
    File /r "publish\*"

    CreateShortcut "$DESKTOP\${AD}.lnk" "$INSTDIR\${PROGRAM}"
    CreateShortcut "$SMPROGRAMS\${AD}.lnk" "$INSTDIR\${PROGRAM}"

    ; Windows'un "Yüklü uygulamalar" listesinde görünmesi için
    WriteUninstaller "$INSTDIR\Kaldir.exe"
    WriteRegStr HKCU "${KALDIR_KAYDI}" "DisplayName" "${AD}"
    WriteRegStr HKCU "${KALDIR_KAYDI}" "DisplayIcon" "$INSTDIR\${PROGRAM}"
    WriteRegStr HKCU "${KALDIR_KAYDI}" "DisplayVersion" "1.0.0"
    WriteRegStr HKCU "${KALDIR_KAYDI}" "UninstallString" '"$INSTDIR\Kaldir.exe"'
SectionEnd

Section "Uninstall"
    RMDir /r "$INSTDIR"
    Delete "$DESKTOP\${AD}.lnk"
    Delete "$SMPROGRAMS\${AD}.lnk"
    DeleteRegKey HKCU "${KALDIR_KAYDI}"
SectionEnd
