# BuildRelease.ps1
# Builds the next version for Windows and Linux, packs both with Velopack and publishes them as one GitHub release,
# together with the Mac packages, which BuildMac.sh has built on a Mac.
# Runs on Windows: vpk can build the Linux AppImage there too.
# GitHub Actions runs this on every push to main (.github/workflows/release.yml).
#   .\BuildRelease.ps1 -Version x.y.z   build, pack and upload; needs the Mac packages of that version in .\Releases\osx-*
#   .\BuildRelease.ps1 -LocalOnly       build and pack into .\Releases and .\Releases\linux only
#
# Requires the vpk tool, matching the Velopack package version in the csproj:
#   dotnet tool install -g vpk --version 1.3.39-g8d2844f
# and, unless -LocalOnly, a GitHub token: $env:GH_TOKEN in CI, otherwise the GitHub CLI (gh auth login).
param([switch]$LocalOnly, [string]$Version)

Set-Location -Path $PSScriptRoot
$ErrorActionPreference = 'Stop'

$AppName = "Sr56"
$RepoUrl = "https://github.com/kreaton/SR56"
$FirstVersion = "1.0.0"
$PublishDir = ".\publish"
$ReleasesDir = ".\Releases"
$LinuxPublishDir = ".\publish-linux"
$LinuxReleasesDir = ".\Releases\linux"
$MacChannels = "osx-arm64", "osx-x64"

if (-not $LocalOnly) {
    foreach ($channel in $MacChannels) {
        if (-not (Test-Path ".\Releases\$channel\$AppName-$Version-$channel-full.nupkg")) { throw "No $channel package of version '$Version'. GitHub Actions builds it: push to main instead." }
    }

    # Fetch the latest published release so the version continues from it and vpk can build a delta
    $token = if ($env:GH_TOKEN) { $env:GH_TOKEN } else { gh auth token }
    if (-not $token) { throw "No GitHub token (set GH_TOKEN or run: gh auth login)" }
    if ($Version -ne $FirstVersion) {      # the first release has none before it
        vpk download github --repoUrl $RepoUrl --token $token -o $ReleasesDir
        if ($LASTEXITCODE -ne 0) { throw "vpk download failed" }
        vpk download github --repoUrl $RepoUrl --token $token --channel linux -o $LinuxReleasesDir
        if ($LASTEXITCODE -ne 0) { throw "vpk download failed (Linux)" }
    }
}

# Find the highest version already packed. It is read from the full package's file name because
# vpk download only fetches the package: a clean Releases folder has no releases.win.json.
$largestVersion = Get-ChildItem -Path $ReleasesDir -Filter "$AppName-*-full.nupkg" -ErrorAction SilentlyContinue
    | ForEach-Object { [version]($_.Name -replace "^$AppName-|-full\.nupkg$") }
    | Sort-Object -Descending
    | Select-Object -First 1
if ($largestVersion) {
    # Increment the patch number by 1
    $newVersion = "{0}.{1}.{2}" -f $largestVersion.Major, $largestVersion.Minor, ($largestVersion.Build + 1)
}
else {
    $newVersion = $FirstVersion
}

if ($Version -and $Version -ne $newVersion) { throw "The next version is $newVersion, not $Version" }

Write-Host "Publishing $AppName version $newVersion (framework-dependent, win-x64)"
if (Test-Path $PublishDir) { Remove-Item $PublishDir -Recurse -Force }
dotnet publish -c Release -r win-x64 --self-contained false -p:Version=$newVersion -o $PublishDir
if ($LASTEXITCODE -ne 0) { throw "dotnet publish failed" }

Write-Host "Packing $AppName version $newVersion with Velopack"
# --framework makes Setup.exe install the .NET 10 Desktop Runtime if it is missing
vpk pack -u $AppName --packTitle "SR-56 Simulator" --packAuthors "Per Hejndorf" -v $newVersion -p $PublishDir -e "$AppName.exe" -o $ReleasesDir --icon .\Assets\app.ico --runtime win-x64 --framework net10.0-x64-desktop
if ($LASTEXITCODE -ne 0) { throw "vpk pack failed" }

Write-Host "Publishing and packing $AppName version $newVersion (self-contained, linux-x64)"
# An AppImage can't install the .NET runtime, so it brings its own
if (Test-Path $LinuxPublishDir) { Remove-Item $LinuxPublishDir -Recurse -Force }
dotnet publish -c Release -r linux-x64 --self-contained true -p:Version=$newVersion -o $LinuxPublishDir
if ($LASTEXITCODE -ne 0) { throw "dotnet publish failed (Linux)" }
vpk '[linux]' pack -u $AppName --packTitle "SR-56 Simulator" --packAuthors "Per Hejndorf" -v $newVersion -p $LinuxPublishDir -e $AppName -o $LinuxReleasesDir --icon .\Assets\app.png --runtime linux-x64 --categories "Utility;Calculator"
if ($LASTEXITCODE -ne 0) { throw "vpk pack failed (Linux)" }

# On Windows, vpk leaves out the padding after the AppImage's file system. Linux sees only whole 512-byte blocks of
# it when the kernel mounts it (firejail --appimage, and so the AppImage catalog's test), and refuses it as cut off.
# The padding is not in the update package: Velopack has already packed that.
$appImage = Get-Item "$LinuxReleasesDir\$AppName.AppImage"
$stream = [System.IO.File]::Open($appImage.FullName, 'Append')
try { $stream.Write([byte[]]::new(4096), 0, 4096) } finally { $stream.Dispose() }

if (-not $LocalOnly) {
    Write-Host "Uploading $AppName version $newVersion to GitHub"
    # In CI, tag the commit that was built rather than whatever the branch points at by now
    $commitish = if ($env:GITHUB_SHA) { @("--targetCommitish", $env:GITHUB_SHA) } else { @() }
    # A draft until all are there, so nobody finds a release with some of them missing
    vpk upload github --repoUrl $RepoUrl --token $token -o $ReleasesDir --tag "v$newVersion" --releaseName "SR-56 Simulator $newVersion" @commitish
    if ($LASTEXITCODE -ne 0) { throw "vpk upload failed" }
    foreach ($channel in $MacChannels) {
        vpk upload github --repoUrl $RepoUrl --token $token --channel $channel -o ".\Releases\$channel" --merge --tag "v$newVersion" --releaseName "SR-56 Simulator $newVersion" @commitish
        if ($LASTEXITCODE -ne 0) { throw "vpk upload failed ($channel)" }
    }
    vpk upload github --repoUrl $RepoUrl --token $token --channel linux -o $LinuxReleasesDir --merge --publish --tag "v$newVersion" --releaseName "SR-56 Simulator $newVersion" @commitish
    if ($LASTEXITCODE -ne 0) { throw "vpk upload failed (Linux)" }
}

Write-Host "Built $AppName version $newVersion"
