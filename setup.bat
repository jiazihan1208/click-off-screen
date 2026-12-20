@echo off
chcp 65001 >nul
setlocal EnableDelayedExpansion
cd /d "%~dp0"

if not exist "hotkey-off.exe" (
  echo 找不到 hotkey-off.exe，请把本脚本和 hotkey-off.exe 放在同一目录。
  pause
  exit /b 1
)

echo ============================================
echo            快捷键熄屏 · 设置向导
echo ============================================
echo.
echo 请选择熄屏快捷键（输入序号后回车）：
echo   1. Ctrl+Alt+X   （默认，推荐）
echo   2. Ctrl+Alt+Q
echo   3. Ctrl+Shift+F10
echo   4. 自定义（例如 Ctrl+Alt+F9）
echo.
set "sel="
set /p "sel=你的选择 [1-4，直接回车=1]: "
if "!sel!"=="" set "sel=1"
set "hk="
if "!sel!"=="1" set "hk=Ctrl+Alt+X"
if "!sel!"=="2" set "hk=Ctrl+Alt+Q"
if "!sel!"=="3" set "hk=Ctrl+Shift+F10"
if "!sel!"=="4" goto :askcustom
goto :gotkey
:askcustom
set /p "hk=请输入组合键（如 Ctrl+Alt+F9）: "
:gotkey
if "!hk!"=="" set "hk=Ctrl+Alt+X"
for /f "tokens=*" %%a in ("!hk!") do set "hk=%%a"
echo(!hk!| findstr /r /i "^[A-Za-z0-9+ ]*$" >nul
if errorlevel 1 (
  echo 含有非法字符，已改用默认 Ctrl+Alt+X。
  set "hk=Ctrl+Alt+X"
)
echo.
set "auto="
set /p "auto=是否开机自启？[Y/n，直接回车=Y]: "
if "!auto!"=="" set "auto=Y"
echo.

> "hotkey.txt" echo(!hk!
echo [1/3] 已写入配置 hotkey.txt：!hk!

set "AUTO=!auto!"
powershell -NoProfile -ExecutionPolicy Bypass -Command "$startup=[Environment]::GetFolderPath('Startup'); $lnk=Join-Path $startup 'hotkey-off.lnk'; if ($env:AUTO -match '^[Nn]') { if (Test-Path -LiteralPath $lnk) { Remove-Item -LiteralPath $lnk -Force } } else { $exe=(Resolve-Path 'hotkey-off.exe').Path; $ws=New-Object -ComObject WScript.Shell; $sc=$ws.CreateShortcut($lnk); $sc.TargetPath=$exe; $sc.WorkingDirectory=(Split-Path $exe); $sc.Description='快捷键熄屏'; $sc.Save() }"
if /i "!auto!"=="N" (echo [2/3] 已取消开机自启) else (echo [2/3] 已设置开机自启)
if errorlevel 1 echo [2/3] 设置开机自启时出错，可在 shell:startup 里手动添加或删除 hotkey-off.lnk

taskkill /f /im hotkey-off.exe >nul 2>nul
ping -n 2 127.0.0.1 >nul
start "" "hotkey-off.exe"
echo [3/3] 已重启快捷键熄屏程序。
echo.
echo 设置完成：现在按 !hk! 即可熄屏。
echo 如果该组合被别的软件占用，程序会自动改用备用组合，实际生效的以托盘提示为准。
echo.
pause
