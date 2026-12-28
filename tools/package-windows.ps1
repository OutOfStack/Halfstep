# Package an existing Windows player. Use make installer to rebuild it first.
param([switch]$DraftRelease)

$ErrorActionPreference = 'Stop'
$compiler = @(
    $env:ISCC
    "$env:LOCALAPPDATA\Programs\Inno Setup 6\ISCC.exe"
    "${env:ProgramFiles(x86)}\Inno Setup 6\ISCC.exe"
    "$PSScriptRoot\..\.utmp\installer\compiler\ISCC.exe"
) | Where-Object { $_ -and (Test-Path -LiteralPath $_ -PathType Leaf) } | Select-Object -First 1
if (!$compiler) { throw 'Install Inno Setup 6 or set ISCC to the full path of ISCC.exe.' }

$settings = Join-Path $PSScriptRoot '../ProjectSettings/ProjectSettings.asset'
$line = Select-String -LiteralPath $settings -Pattern '^\s*bundleVersion:\s*(\d+\.\d+\.\d+)\s*$'
if (!$line) { throw 'Expected a numeric major.minor.patch Unity bundleVersion.' }
$version = $line.Matches[0].Groups[1].Value

if ($DraftRelease) {
    $tag = "v$version"
    $commit = git rev-parse HEAD
    if ($LASTEXITCODE) { throw 'Cannot identify the release commit.' }
    $changes = git status --porcelain
    if ($LASTEXITCODE -or $changes) { throw 'Start a release from a clean checkout.' }
    gh api "repos/{owner}/{repo}/commits/$commit" --silent
    if ($LASTEXITCODE) { throw 'Check gh authentication and push the release commit first.' }
    $existing = git ls-remote origin "refs/tags/$tag"
    if ($LASTEXITCODE -or $existing) { throw "Expected a new release tag. Check origin and bundleVersion ($tag)." }
    make build
    if ($LASTEXITCODE) { throw 'Windows player build failed.' }
}

& $compiler /Q "/DAppVersion=$version" "$PSScriptRoot\installer.iss"
if ($LASTEXITCODE) { throw "Inno Setup failed with exit code $LASTEXITCODE." }

if ($DraftRelease) {
    $installer = Join-Path $PSScriptRoot "../Builds/Halfstep-$version-windows-x64-setup.exe"
    make build-mac
    if ($LASTEXITCODE) { throw 'Mac player build or packaging failed.' }
    $mac = Join-Path $PSScriptRoot "../Builds/Halfstep-$version-macos-arm64.zip"
    Copy-Item -LiteralPath "$PSScriptRoot/../Builds/macOS/Halfstep.zip" -Destination $mac
    $notes = "Windows x64 setup is unsigned. The Apple silicon ZIP is an ad hoc signed test build without Apple notarization. See [Mac setup](https://github.com/OutOfStack/Halfstep/blob/$commit/docs/development.md#prepare-the-app-on-the-mac)."
    gh release create $tag $installer $mac --draft --target $commit --title "Halfstep $version" --notes $notes --generate-notes
    if ($LASTEXITCODE) { throw 'Could not create the GitHub release draft with both desktop builds.' }
}
