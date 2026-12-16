#!/bin/sh
# ============================================================
#  SHAHR-E FARSH  -  one-click Android APK build (macOS / Linux)
#
#  Requirements (one time):
#   1. Unity 6000.0.32f1 installed (Unity Hub) with
#      "Android Build Support" + OpenJDK + Android SDK & NDK Tools
#   2. Signed in to Unity Hub once (free Personal license).
#
#  Output: SHAHR-E-FARSH/Builds/SHAHR-E-FARSH.apk
#
#  Usage:  ./BUILD-APK-UNIX.sh
#  Or set the editor path:  UNITY_EXE=/path/to/Unity ./BUILD-APK-UNIX.sh
# ============================================================

set -e

UNITY_EXE="${UNITY_EXE:-/Applications/Unity/Hub/Editor/6000.0.32f1/Unity.app/Contents/MacOS/Unity}"
if [ ! -x "$UNITY_EXE" ]; then
    UNITY_EXE="${UNITY_EXE:-$HOME/Unity/Hub/Editor/6000.0.32f1/Editor/Unity}"
fi

SCRIPT_DIR=$(CDPATH= cd -- "$(dirname -- "$0")" && pwd)
PROJECT_DIR="$SCRIPT_DIR/SHAHR-E-FARSH"
LOG="$SCRIPT_DIR/build_log.txt"

if [ ! -e "$UNITY_EXE" ]; then
    echo "Unity not found at: $UNITY_EXE"
    echo "Edit UNITY_EXE in this script or run: UNITY_EXE=/path/to/Unity $0"
    exit 1
fi

echo "Building SHAHR-E FARSH APK ... (first run: 10-30 minutes)"
"$UNITY_EXE" -batchmode -nographics \
    -projectPath "$PROJECT_DIR" \
    -executeMethod BuildAndroid.BuildAPKFromCLI \
    -logFile "$LOG"

if [ $? -ne 0 ] || [ ! -f "$PROJECT_DIR/Builds/SHAHR-E-FARSH.apk" ]; then
    echo "BUILD FAILED. See: $LOG (search for 'error')"
    echo "If it mentions a license: open Unity Hub once, sign in, rerun."
    exit 1
fi

echo "APK ready: $PROJECT_DIR/Builds/SHAHR-E-FARSH.apk"
