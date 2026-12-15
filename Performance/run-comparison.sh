#!/bin/bash
set -euo pipefail
root="$(cd "$(dirname "$0")/.." && pwd)"
baseline="${1:-23717afa2b87091d21c5efdf1990e998d3345047}"
scratch="$(mktemp -d "${TMPDIR:-/tmp}/escapebot-perf.XXXXXX")"
trap 'rm -rf "$scratch"' EXIT
export DOTNET_CLI_TELEMETRY_OPTOUT=1
for version in before after; do
  mkdir -p "$scratch/$version/Assets" "$scratch/$version/Performance"
  cp "$root"/Assets/{ArchiveRescue,Delivery,OutpostLevel}.cs "$scratch/$version/Assets/"
  cp "$root"/Performance/{Benchmark.csproj,Program.cs} "$scratch/$version/Performance/"
  if [[ "$version" == before ]]; then
    git -C "$root" show "$baseline:Assets/Delivery.cs" > "$scratch/$version/Assets/Delivery.cs"
  fi
  echo "=== $version ==="
  (cd "$scratch/$version" && dotnet run -c Release --project Performance/Benchmark.csproj -p:UseAppHost=false)
done
