@echo off
cd /d "%~dp0"
set "CSC=%SystemRoot%\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
if not exist "%CSC%" set "CSC=%SystemRoot%\Microsoft.NET\Framework\v4.0.30319\csc.exe"
if not exist "%CSC%" (
    echo csc.exe not found. This tool needs the .NET Framework 4.x compiler shipped with Windows 10/11.
    pause
    exit /b 1
)
"%CSC%" /nologo /codepage:65001 /target:winexe /optimize+ /platform:anycpu /r:System.Windows.Forms.dll /r:System.Drawing.dll /out:click-off.exe click-off.cs
if errorlevel 1 goto fail
"%CSC%" /nologo /codepage:65001 /target:winexe /optimize+ /platform:anycpu /r:System.Windows.Forms.dll /r:System.Drawing.dll /out:hotkey-off.exe hotkey-off.cs
if errorlevel 1 goto fail
echo Built click-off.exe and hotkey-off.exe
pause
exit /b 0
:fail
echo Build failed.
pause
exit /b 1
