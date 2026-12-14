#!/bin/bash
set -eu
cd "$(dirname "$0")/.."
app="${1:-$PWD/Sidekick.app}"
bin="$app/Contents/Resources/runtime"
mkdir -p "$bin" "$app/Contents/MacOS"
clang -arch arm64 scripts/mac-launch.c -o "$app/Contents/MacOS/Sidekick"
dotnet publish src/Sidekick.Avalonia -c Release -r osx-arm64 --self-contained -o "$bin"
clang -arch arm64 -dynamiclib -framework AppKit -fobjc-arc src/Sidekick.Common.Platform/Mac/Focus.m -o "$bin/libSidekickFocus.dylib"
cp LICENSE "$app/Contents/Resources/"
sips -s format icns src/Sidekick.Avalonia/Assets/favicon.ico --out "$app/Contents/Resources/Sidekick.icns" || true
cat > "$app/Contents/Info.plist" <<'PLIST'
<?xml version="1.0" encoding="UTF-8"?>
<plist version="1.0"><dict>
<key>CFBundleExecutable</key><string>Sidekick</string>
<key>CFBundleIdentifier</key><string>local.sidekick.macpreview</string>
<key>CFBundleIconFile</key><string>Sidekick.icns</string>
<key>CFBundleName</key><string>Sidekick</string>
<key>CFBundlePackageType</key><string>APPL</string>
<key>CFBundleShortVersionString</key><string>1.0.0</string>
<key>CFBundleVersion</key><string>1</string>
<key>NSHighResolutionCapable</key><true/>
</dict></plist>
PLIST
xattr -cr "$app"
codesign --force --sign - "$app"
codesign --verify --strict "$app"
