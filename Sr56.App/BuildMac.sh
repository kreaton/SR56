#!/bin/bash
# BuildMac.sh
# Builds the Mac app and packs it with Velopack into Releases/osx-<arch>. It only builds: BuildRelease.ps1 publishes.
# Has to run on a Mac, because packing uses Apple's own tools. GitHub Actions runs it (.github/workflows/mac.yml).
#   bash BuildMac.sh [arm64|x64] [version]
# Requires the vpk tool, matching the Velopack package version in the csproj:
#   dotnet tool install -g vpk --version 1.3.39-g8d2844f
set -euo pipefail
cd "$(dirname "$0")"

arch=${1:-arm64}
version=${2:-1.0.0}
publish=publish-osx-$arch
releases=Releases/osx-$arch

# With a version it is for a release: fetch the latest one, so vpk can build a delta (1.0.0 is the first, with none before it)
if [ $# -ge 2 ] && [ "$version" != 1.0.0 ]; then
    vpk download github --repoUrl https://github.com/kreaton/SR56 --token "$GH_TOKEN" --channel "osx-$arch" -o "$releases"
fi

# Self-contained: a Mac app can't install the .NET runtime, so it brings its own
rm -rf "$publish"
dotnet publish -c Release -r "osx-$arch" --self-contained true -p:Version="$version" -o "$publish"

# "-" signs without an Apple certificate. Macs with an Apple processor don't start an app that isn't signed at all,
# but a downloaded copy still has to be allowed once in System Settings.
vpk pack -u Sr56 --packTitle "SR-56 Simulator" --packAuthors "Per Hejndorf" --bundleId com.github.kreaton.sr56 \
    -v "$version" -p "$publish" -e Sr56 -o "$releases" --icon Assets/app.icns \
    --runtime "osx-$arch" --channel "osx-$arch" --signAppIdentity -
ls -l "$releases"
