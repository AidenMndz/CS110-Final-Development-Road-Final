#!/bin/bash
set -euo pipefail
root="$(cd "$(dirname "$0")/.." && pwd)"
unity="${UNITY_BIN:-/Applications/Unity/Hub/Editor/6000.7.0f1/Unity.app/Contents/MacOS/Unity}"
version="${1:-v1.1}"
if [[ ! "$version" =~ ^[a-zA-Z0-9._-]+$ ]]; then
  echo "Use a version such as v1.1" >&2
  exit 2
fi
if [[ ! -x "$unity" ]]; then
  echo "Set UNITY_BIN to the Unity editor executable." >&2
  exit 2
fi
output="${BUILD_ROOT:-$root/Builds}/EscapeBot2-$version-mac.app"
if [[ -e "$output" ]]; then
  echo "Build already exists at $output. Choose a new version." >&2
  exit 2
fi
mkdir -p "$(dirname "$output")"
cd "$root"
dotnet run --project Checks/Checks.csproj -p:UseAppHost=false
ESCAPEBOT_BUILD_OUTPUT="$output" "$unity" -batchmode -nographics -quit -projectPath "$root" \
  -executeMethod EscapeBotBuild.Mac -logFile "$(dirname "$output")/build-$version.log"
test -d "$output"
echo "Build created at $output"
