@echo off
rem Build HachihiScreenshot.exe bang csc co san trong Windows (khong can Visual Studio)
set CSC=%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe
if not exist "%CSC%" set CSC=%WINDIR%\Microsoft.NET\Framework\v4.0.30319\csc.exe
set ICON=
if exist app.ico set ICON=/win32icon:app.ico

"%CSC%" /nologo /target:winexe /optimize+ /out:HachihiScreenshot.exe /win32manifest:app.manifest %ICON% /r:System.Windows.Forms.dll /r:System.Drawing.dll /r:System.Web.Extensions.dll HachihiScreenshot.cs
if errorlevel 1 (
  echo.
  echo BUILD LOI.
  pause
  exit /b 1
)
echo.
echo Xong: HachihiScreenshot.exe
echo Buoc tiep theo: ky so (signtool) roi dong goi bang installer.iss (Inno Setup).
pause
