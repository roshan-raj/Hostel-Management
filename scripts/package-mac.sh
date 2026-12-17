#!/usr/bin/env bash
# Builds "Hostel Management.app" for Apple silicon Macs (M1 and later) and puts it in
# a .dmg disk image: opening it shows the app beside an Applications shortcut, so
# installing is one drag.
#
#   scripts/package-mac.sh <version> [output-dir]
#
#   version  2.1.0 style, without the leading v
#
# Intel Macs aren't supported, so there's no osx-x64 build.
#
# Run it on a Mac (CI uses a GitHub macOS runner): it needs sips, iconutil, codesign
# and hdiutil, which come with macOS.
#
# The app is self-contained, so the person opening it needs nothing else installed.
# It is NOT signed with an Apple Developer ID or notarized; it gets an "ad-hoc"
# signature, which Apple silicon requires before any app will run at all. macOS still
# blocks the first launch of an app from the internet; the README explains how to
# open it anyway.
set -euo pipefail

version="${1:?usage: package-mac.sh <version> [output-dir]}"
out="${2:-artifacts}"
rid="osx-arm64"
label="mac-arm64"

# Info.plist versions must be plain numbers, so a pre-release suffix is dropped there.
plist_version="${version%%-*}"

root="$(cd "$(dirname "$0")/.." && pwd)"
work="$root/publish/$rid"
app="$work/Hostel Management.app"
rm -rf "$work"
mkdir -p "$out"

echo "Publishing for $rid..."
dotnet publish "$root/src/HostelManagement.Mac/HostelManagement.Mac.csproj" \
  -c Release -r "$rid" --self-contained true \
  -p:DebugType=none -p:Version="$version" \
  -o "$work/bin"

echo "Making the app bundle..."
mkdir -p "$app/Contents/MacOS" "$app/Contents/Resources"
cp -R "$work/bin/." "$app/Contents/MacOS/"

# The Dock and Finder icon: macOS wants an .icns made from a set of sizes.
iconset="$work/AppIcon.iconset"
mkdir -p "$iconset"
source_png="$root/src/HostelManagement.Mac/Assets/app.png"
for size in 16 32 128 256; do
  sips -z "$size" "$size" "$source_png" --out "$iconset/icon_${size}x${size}.png" >/dev/null
  double=$((size * 2))
  if [ "$double" -le 256 ]; then
    sips -z "$double" "$double" "$source_png" --out "$iconset/icon_${size}x${size}@2x.png" >/dev/null
  fi
done
iconutil -c icns "$iconset" -o "$app/Contents/Resources/AppIcon.icns"

cat > "$app/Contents/Info.plist" <<PLIST
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE plist PUBLIC "-//Apple//DTD PLIST 1.0//EN" "http://www.apple.com/DTDs/PropertyList-1.0.dtd">
<plist version="1.0">
<dict>
    <key>CFBundleName</key>
    <string>Hostel Management</string>
    <key>CFBundleDisplayName</key>
    <string>Hostel Management</string>
    <key>CFBundleIdentifier</key>
    <string>io.github.roshan-raj.hostel-management</string>
    <key>CFBundleExecutable</key>
    <string>HostelManagement</string>
    <key>CFBundleIconFile</key>
    <string>AppIcon</string>
    <key>CFBundlePackageType</key>
    <string>APPL</string>
    <key>CFBundleShortVersionString</key>
    <string>$plist_version</string>
    <key>CFBundleVersion</key>
    <string>$plist_version</string>
    <key>LSMinimumSystemVersion</key>
    <string>13.0</string>
    <key>LSApplicationCategoryType</key>
    <string>public.app-category.productivity</string>
    <key>NSHighResolutionCapable</key>
    <true/>
    <key>NSPrincipalClass</key>
    <string>NSApplication</string>
</dict>
</plist>
PLIST

echo "Signing ad-hoc..."
codesign --force --deep --sign - "$app"
codesign --verify --deep --strict "$app"

echo "Making the disk image..."
# The image holds the app and a shortcut to /Applications, which Finder shows side by
# side when the image is opened. UDZO is the usual compressed, read-only format.
stage="$work/dmg"
mkdir -p "$stage"
cp -R "$app" "$stage/"
ln -s /Applications "$stage/Applications"
dmg="$out/HostelManagement-$label.dmg"
rm -f "$dmg"
hdiutil create -volname "Hostel Management" -srcfolder "$stage" -fs HFS+ -format UDZO -ov "$dmg"
echo "Made $dmg"
