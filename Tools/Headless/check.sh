#!/usr/bin/env bash
# Unity olmadan denetim: tum kaynaklari Unity API taklitlerine karsi derler, kural testlerini ve kural simulasyonunu calistirir.
# Gereken: .NET 8 SDK. Kullanim: Tools/Headless/check.sh
set -euo pipefail
cd "$(dirname "$0")"
LINE=$(dotnet --list-sdks | grep '^8\.' | tail -1)   # "8.0.x [/yol/sdk]"
SDK="$(echo "$LINE" | sed 's/.*\[\(.*\)\]/\1/')/$(echo "$LINE" | cut -d' ' -f1)"
ROOT=$(dirname "$(dirname "$SDK")")
REF=$(ls -d "$ROOT"/packs/Microsoft.NETCore.App.Ref/8.*/ref/net8.0 | tail -1)
RT=$(ls "$ROOT"/shared/Microsoft.NETCore.App/ | grep '^8\.' | tail -1)
mkdir -p bin
REFS=$(for f in "$REF"/*.dll; do printf -- '-r:%s ' "$f"; done)
SRC=$(find ../../Assets Stubs -name '*.cs' | sort; echo Program.cs)
dotnet "$SDK/Roslyn/bincore/csc.dll" -nologo -langversion:9.0 -nullable:disable -define:UNITY_EDITOR -nowarn:CS0649,CS0169,CS0414,CS0067 \
  -out:bin/Headless.dll $REFS $SRC
cat > bin/Headless.runtimeconfig.json <<J
{ "runtimeOptions": { "tfm": "net8.0", "framework": { "name": "Microsoft.NETCore.App", "version": "$RT" }, "configProperties": { "System.Globalization.Invariant": true } } }
J
echo "DERLEME: hata yok"
dotnet bin/Headless.dll ../../TestSonuclari
