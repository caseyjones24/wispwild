#!/bin/bash
# Runs test/main.js in Node and, translated, in dotnet, and shows where the two differ. Needs node and dotnet 8: test.sh <scratch folder>
set -e; here=$(cd "$(dirname "$0")" && pwd); js=$here/../../../Assets/Scripts/Js; out=${1:?a scratch folder}; mkdir -p "$out"
node "$here/main.js" > "$out/node.txt"; node "$here/../translate.cjs" "$out/gen" --src="$here"
three=$(ls "$js"/Three*.cs 2>/dev/null | tr '\n' ';'); [ -f "$js/ThreeLoad.cs" ] || { echo 'namespace Wisp.Js { public static partial class Three { public static Val ByName(Val n, Val[] a) => default; public sealed class Vector3 : Native { public double x, y, z; } } }' > "$out/ThreeStub.cs"; three="$out/ThreeStub.cs;"; }
echo 'using Wisp.Js; static class P { static void Main() { All.Init(); Lib.Pass(10); } }' > "$out/P.cs"
cat > "$out/lang.csproj" <<X
<Project Sdk="Microsoft.NET.Sdk"><PropertyGroup><OutputType>Exe</OutputType><TargetFramework>net8.0</TargetFramework><LangVersion>9</LangVersion><EnableDefaultCompileItems>false</EnableDefaultCompileItems><InvariantGlobalization>true</InvariantGlobalization><NoWarn>\$(NoWarn);CS0162;CS0164;CS0168;CS0219;CS0414;CS1717;CS8321;CS8632;CS0649</NoWarn></PropertyGroup>
<ItemGroup><Compile Include="gen/*.cs;P.cs;$(ls "$js"/*.cs | grep -v Three | tr '\n' ';')$three" /></ItemGroup></Project>
X
cd "$out"; dotnet build lang.csproj -nologo -v q -o bin > build.txt 2>&1 || { grep -E "error" build.txt | sort -u | sed 's/\[\/.*//' | head -30; exit 1; }
dotnet bin/lang.dll > cs.txt; diff node.txt cs.txt && echo "the same: $(wc -l < node.txt) lines"
