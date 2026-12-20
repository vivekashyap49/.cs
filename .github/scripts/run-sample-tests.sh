#!/usr/bin/env bash
set -euo pipefail

export DOTNET_NOLOGO=1
export DOTNET_CLI_TELEMETRY_OPTOUT=1

run_sample() {
    local name="$1"
    local source_file="$2"
    local input="$3"
    local expected="$4"
    local temp_dir
    local actual

    temp_dir="$(mktemp -d)"
    cat > "$temp_dir/Sample.csproj" <<'EOF'
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <OutputType>Exe</OutputType>
    <TargetFramework>net8.0</TargetFramework>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>disable</Nullable>
  </PropertyGroup>
</Project>
EOF

    cp "$source_file" "$temp_dir/Program.cs"
    printf '%s' "$input" > "$temp_dir/input.txt"

    if ! actual="$(dotnet run --project "$temp_dir/Sample.csproj" --configuration Release --verbosity quiet < "$temp_dir/input.txt")"; then
        echo "FAIL: $name did not execute successfully."
        rm -rf "$temp_dir"
        exit 1
    fi

    if [[ "$actual" != "$expected" ]]; then
        printf 'FAIL: %s\nExpected:\n%s\nActual:\n%s\n' "$name" "$expected" "$actual"
        rm -rf "$temp_dir"
        exit 1
    fi

    echo "PASS: $name"
    rm -rf "$temp_dir"
}

run_sample "IPA08" "IPA08/IPA8.cs" \
 \
$'1001\nAshwa\nIT\n5\ntrue\n1002\nPreeti\nIT\n4\ntrue\n1003\nUma\nAdmin\n3\nfalse\n1004\nAkash\nHardware\n4.5\nfalse\nIT\n' \
$'2\n1003\nUma'

run_sample "IPA11" "IPA11/IPA11.cs" \
$'101\nCricket\nBasic\n20\n102\nCricket\nIntermediate\n25\n111\nFootball\nIntermediate\n50\n113\nBaseBall\nAdvanced\n100\nCricket\nIntermediate\n' \
$'45\n102'

run_sample "IPA12" "IPA12/IPA12.cs" \
$'dolo650\nFAC124W\nfever\n100\nparacetamol\nPAC545B\nbodypain\n150\nalmox\nALM747S\nfever\n200\naspirin\nASP849Q\nflu\n250\nfever\n' \
$'100\n200'

run_sample "IPA13" "IPA13/IPA13.cs" \
$'100\nTesla\n1000\n500\nHills\n200\nFord\n2000\n1500\nDesert\n300\nRoyce\n3000\n1700\nHills\n400\nMercedez\n1000\n400\nDesert\nDesert\nMercedez\n' \
$'1900\nMercedez::B2'

run_sample "IPA23" "IPA23/IPA23.cs" \
$'111\nAmrita\n5000\n10000\nChennai\n222\nKarunya\n16000\n20000\nCoimbatore\n333\nAppleTech\n10000\n12000\nChennai\n444\nAruna\n6000\n10000\nVellore\nChennai\nKarunya\n' \
$'22000\nKarunya::A'
101\nBest Stay\n01-jan-2022\n10\nYes\n20000\n102\nApple Stay\n12-Feb-2022\n3\nYes\n4000\n103\nAccord\n11-May-2022\n5\nYes\n15000\n104\nRoyal Park\n22-Dec-2021\n7\nYes\n12000\nMay\nYes\n' \
 \
$'1001\nAshwa\nIT\n5\ntrue\n1002\nPreeti\nIT\n4\ntrue\n1003\nUma\nAdmin\n3\nfalse\n1004\nAkash\nHardware\n4.5\nfalse\nIT\n' \
$'2\n1003\nUma'

run_sample "IPA11" "IPA11/IPA11.cs" \
$'101\nCricket\nBasic\n20\n102\nCricket\nIntermediate\n25\n111\nFootball\nIntermediate\n50\n113\nBaseBall\nAdvanced\n100\nCricket\nIntermediate\n' \
$'45\n102'

run_sample "IPA12" "IPA12/IPA12.cs" \
$'dolo650\nFAC124W\nfever\n100\nparacetamol\nPAC545B\nbodypain\n150\nalmox\nALM747S\nfever\n200\naspirin\nASP849Q\nflu\n250\nfever\n' \
$'100\n200'

run_sample "IPA13" "IPA13/IPA13.cs" \
$'100\nTesla\n1000\n500\nHills\n200\nFord\n2000\n1500\nDesert\n300\nRoyce\n3000\n1700\nHills\n400\nMercedez\n1000\n400\nDesert\nDesert\nMercedez\n' \
$'1900\nMercedez::B2'

run_sample "IPA23" "IPA23/IPA23.cs" \
$'111\nAmrita\n5000\n10000\nChennai\n222\nKarunya\n16000\n20000\nCoimbatore\n333\nAppleTech\n10000\n12000\nChennai\n444\nAruna\n6000\n10000\nVellore\nChennai\nKarunya\n' \
$'22000\nKarunya::A'
5\n103'

run_sample "IPA10" "IPA10/IPA10.cs" \
$'1001\nAshwa\nIT\n5\ntrue\n1002\nPreeti\nIT\n4\ntrue\n1003\nUma\nAdmin\n3\nfalse\n1004\nAkash\nHardware\n4.5\nfalse\nIT\n' \
$'2\n1003\nUma'

run_sample "IPA11" "IPA11/IPA11.cs" \
$'101\nCricket\nBasic\n20\n102\nCricket\nIntermediate\n25\n111\nFootball\nIntermediate\n50\n113\nBaseBall\nAdvanced\n100\nCricket\nIntermediate\n' \
$'45\n102'

run_sample "IPA12" "IPA12/IPA12.cs" \
$'dolo650\nFAC124W\nfever\n100\nparacetamol\nPAC545B\nbodypain\n150\nalmox\nALM747S\nfever\n200\naspirin\nASP849Q\nflu\n250\nfever\n' \
$'100\n200'

run_sample "IPA13" "IPA13/IPA13.cs" \
$'100\nTesla\n1000\n500\nHills\n200\nFord\n2000\n1500\nDesert\n300\nRoyce\n3000\n1700\nHills\n400\nMercedez\n1000\n400\nDesert\nDesert\nMercedez\n' \
$'1900\nMercedez::B2'

run_sample "IPA23" "IPA23/IPA23.cs" \
$'111\nAmrita\n5000\n10000\nChennai\n222\nKarunya\n16000\n20000\nCoimbatore\n333\nAppleTech\n10000\n12000\nChennai\n444\nAruna\n6000\n10000\nVellore\nChennai\nKarunya\n' \
$'22000\nKarunya::A'
