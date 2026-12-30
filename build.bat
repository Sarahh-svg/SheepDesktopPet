@echo off
setlocal
pushd "%~dp0" || exit /b 1
set "CSC=%SystemRoot%\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
if not exist "%CSC%" set "CSC=%SystemRoot%\Microsoft.NET\Framework\v4.0.30319\csc.exe"
if not exist "%CSC%" (
  echo Microsoft .NET Framework 4.x compiler not found.
  exit /b 1
)
if not exist bin mkdir bin
"%CSC%" /nologo /target:winexe /optimize+ /codepage:65001 /platform:anycpu /reference:System.dll /reference:System.Drawing.dll /reference:System.Windows.Forms.dll /reference:System.Core.dll /resource:assets\classic.png,classic.png /resource:assets\nap.png,nap.png /resource:assets\eat.png,eat.png /resource:assets\idle.png,idle.png /resource:assets\sleep.png,sleep.png /out:bin\SheepDesktopPet.exe src\Program.cs
if errorlevel 1 exit /b 1
echo Built bin\SheepDesktopPet.exe
popd
exit /b 0
