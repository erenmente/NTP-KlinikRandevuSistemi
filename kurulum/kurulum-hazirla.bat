@echo off
chcp 65001 >nul
cd /d "%~dp0"

set "MAKENSIS=%ProgramFiles(x86)%\NSIS\makensis.exe"
if not exist "%MAKENSIS%" (
    echo NSIS bulunamadı. Önce şu komutu çalıştırın: winget install NSIS.NSIS
    pause
    exit /b 1
)

echo [1/2] Program derleniyor...
if exist publish rmdir /s /q publish
dotnet publish ..\KlinikRandevu.WinForms -c Release -r win-x64 --self-contained -o publish
if errorlevel 1 (
    echo Derleme başarısız oldu.
    pause
    exit /b 1
)

echo [2/2] Kurulum dosyası hazırlanıyor, birkaç dakika sürebilir...
"%MAKENSIS%" /V2 kurulum.nsi
if errorlevel 1 (
    echo Kurulum dosyası oluşturulamadı.
    pause
    exit /b 1
)

echo Hazır: %cd%\KlinikRandevuKurulum.exe
pause
