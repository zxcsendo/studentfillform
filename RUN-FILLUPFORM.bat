@echo off
cd /d "%~dp0bin\Debug"
if not exist FillupForm.exe (
  echo Build first: run build.bat in the project folder.
  pause
  exit /b 1
)
if not exist lan_ip.txt echo 127.0.0.1> lan_ip.txt
start "" FillupForm.exe
