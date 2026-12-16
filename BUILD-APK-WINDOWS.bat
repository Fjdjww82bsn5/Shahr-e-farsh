@echo off
setlocal
rem ============================================================
rem  SHAHR-E FARSH  -  one-click Android APK build (Windows)
rem
rem  Requirements (one time):
rem   1. Unity Hub + Unity 6000.0.32f1 installed with:
rem      "Android Build Support" + OpenJDK + Android SDK & NDK Tools
rem   2. Sign in to Unity Hub once (free Personal license).
rem
rem  Output: SHAHR-E-FARSH\Builds\SHAHR-E-FARSH.apk
rem  First build takes 10-30 minutes (script import + IL2CPP).
rem ============================================================

set "UNITY_EXE=C:\Program Files\Unity\Hub\Editor\6000.0.32f1\Editor\Unity.exe"

if not exist "%UNITY_EXE%" (
  echo Unity not found at:
echo   "%UNITY_EXE%"
  echo Edit the UNITY_EXE line at the top of this file to match your install.
  pause
  exit /b 1
)

set "PROJECT_DIR=%~dp0SHAHR-E-FARSH"
set "LOG=%~dp0build_log.txt"

echo.
echo Building SHAHR-E FARSH APK ...
echo Project:  "%PROJECT_DIR%"
echo Log file: "%LOG%"
echo (This window shows nothing while Unity works - check the log for progress.)
echo.

"%UNITY_EXE%" -batchmode -nographics -projectPath "%PROJECT_DIR%" -executeMethod BuildAndroid.BuildAPKFromCLI -logFile "%LOG%"

if errorlevel 1 (
  echo.
  echo ================= BUILD FAILED =================
  echo Open "%LOG%" and search for "error".
  echo Common causes:
  echo  - No Unity license: open Unity Hub once, sign in, then rerun.
  echo  - Android Build Support / NDK not installed in Hub.
  echo =================================================
  pause
  exit /b 1
)

echo.
echo ==================== DONE ====================
echo APK ready: "%PROJECT_DIR%\Builds\SHAHR-E-FARSH.apk"
echo Copy it to your phone and install it.
echo ==============================================
pause
