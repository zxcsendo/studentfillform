@echo off
setlocal
cd /d "%~dp0"
set MSBUILD=%WINDIR%\Microsoft.NET\Framework\v4.0.30319\MSBuild.exe
if not exist "%MSBUILD%" (
  echo MSBuild not found: %MSBUILD%
  exit /b 1
)
"%MSBUILD%" FillupForm.vbproj /p:Configuration=Debug /p:Platform=x86 /v:minimal
if errorlevel 1 exit /b 1
echo.
echo Built: %~dp0bin\Debug\FillupForm.exe
echo lan_ip.txt is copied to bin\Debug\
exit /b 0
