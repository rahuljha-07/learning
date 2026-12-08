#!/usr/bin/env bash
set -euo pipefail

if [[ $# -ne 2 ]]; then
    printf 'Usage: bash %s --check EXPORT_DIR\n       bash %s EXPORT_DIR NEW_EVIDENCE_DIR\n' "$0" "$0" >&2
    exit 2
fi

if [[ $1 == --check ]]; then
    check_only=true
    export_dir=$(cd -- "$2" && pwd -P)
else
    check_only=false
    export_dir=$(cd -- "$1" && pwd -P)
fi

project="$export_dir/Unity-iPhone.xcodeproj"
input_files=(
    Info.plist
    Unity-iPhone.xcodeproj/project.pbxproj
    Unity-iPhone.xcodeproj/xcshareddata/xcschemes/Unity-iPhone.xcscheme
    UnityFramework/PrivacyInfo.xcprivacy
    Data/Managed/Metadata/global-metadata.dat
    Il2CppOutputProject/Source/il2cppOutput/Il2CppCodeRegistration.cpp
)
for path in "${input_files[@]}"; do
    if [[ ! -s "$export_dir/$path" ]]; then
        printf 'Xcode export is missing a nonempty %s\n' "$path" >&2
        exit 1
    fi
done

if $check_only; then
    cd -- "$export_dir"
    shasum -a 256 "${input_files[@]}"
    exit 0
fi

if [[ $(uname -s) != Darwin ]]; then
    printf 'iOS device compilation requires macOS with full Xcode.\n' >&2
    exit 1
fi

host_arch=$(uname -m)
if [[ ! -s "$export_dir/Il2CppOutputProject/IL2CPP/build/deploy_$host_arch/il2cpp" ]]; then
    printf 'Xcode export is missing the IL2CPP tool for macOS %s.\n' "$host_arch" >&2
    exit 1
fi

mkdir -- "$2"
evidence_dir=$(cd -- "$2" && pwd -P)
derived_data="$evidence_dir/DerivedData"
log="$evidence_dir/xcodebuild.log"

(
    cd -- "$export_dir"
    shasum -a 256 "${input_files[@]}"
) > "$evidence_dir/export.sha256"
printf 'macOS host architecture %s\n' "$host_arch" | tee "$log"
xcodebuild -version 2>&1 | tee -a "$log"
xcrun --sdk iphoneos --show-sdk-version 2>&1 | tee -a "$log"
xcodebuild -list -project "$project" 2>&1 | tee -a "$log"
xcodebuild -project "$project" -scheme Unity-iPhone \
    -configuration Release -destination 'generic/platform=iOS' \
    -derivedDataPath "$derived_data" -resultBundlePath "$evidence_dir/Compile.xcresult" \
    CODE_SIGNING_ALLOWED=NO CODE_SIGNING_REQUIRED=NO build 2>&1 | tee -a "$log"

products=("$derived_data/Build/Products/Release-iphoneos/"*.app)
if [[ ! -d ${products[0]} ]]; then
    printf 'Xcode exited successfully but the expected iOS application is missing.\n' | tee -a "$log" >&2
    exit 1
fi
printf 'iOS build product %s\n' "${products[@]}" | tee -a "$log"
