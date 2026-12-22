@echo off
setlocal
cd /d "%~dp0"
set "CSC=%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
if not exist "%CSC%" set "CSC=%WINDIR%\Microsoft.NET\Framework\v4.0.30319\csc.exe"
if not exist "%CSC%" (
  echo C# compiler not found. Install or enable .NET Framework.
  exit /b 1
)
if not exist "build" mkdir "build"
"%CSC%" /nologo /optimize+ /target:exe /out:"build\DG_WardrobeUnlock_Offline_EN.exe" "src\en\WardrobeUnlock.cs" || exit /b 1
"%CSC%" /nologo /optimize+ /target:exe /out:"build\DG_WardrobeUnlock_Offline_CN.exe" "src\zh-CN\WardrobeUnlock.cs" || exit /b 1
"build\DG_WardrobeUnlock_Offline_EN.exe" --self-test || exit /b 1
"build\DG_WardrobeUnlock_Offline_CN.exe" --self-test || exit /b 1
echo Build and self-tests completed.
exit /b 0
