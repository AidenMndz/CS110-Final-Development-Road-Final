#!/bin/bash
set -euo pipefail
ulimit -c 0
root="$(cd "$(dirname "$0")/.." && pwd)"
scratch="$(mktemp -d "${TMPDIR:-/tmp}/escapebot-defect.XXXXXX")"
trap 'rm -rf "$scratch"' EXIT
mkdir -p "$scratch/Assets" "$scratch/Checks"
cp "$root"/Assets/{ArchiveRescue,Delivery,OutpostLevel,ProfileValidation}.cs "$scratch/Assets/"
cp "$root"/Checks/{Checks.csproj,Program.cs} "$scratch/Checks/"
export DOTNET_CLI_TELEMETRY_OPTOUT=1
cd "$scratch"
echo "Baseline suite in an isolated copy"
dotnet run --project Checks/Checks.csproj -p:UseAppHost=false > baseline.log 2>&1
echo "Baseline passing checks: $(grep -c '^PASS ' baseline.log)"
python3 - <<'PY'
from pathlib import Path
p=Path("Assets/Delivery.cs")
s=p.read_text()
old="else if (CollectedCount < TotalCells)"
assert s.count(old)==1
p.write_text(s.replace(old,"else if (CollectedCount < 0)"))
PY
echo "Injected defect in temporary copy: relay ignores missing cells"
if dotnet run --project Checks/Checks.csproj -p:UseAppHost=false > mutation.log 2>&1; then
  echo "FAIL: suite did not detect the injected defect"
  exit 1
fi
if ! grep -q 'Require all cells' mutation.log; then
  echo "FAIL: unexpected error"
  tail -15 mutation.log
  exit 1
fi
echo "PASS: Require all cells detected the injected defect"
echo "Original project was not modified by the mutation test."
