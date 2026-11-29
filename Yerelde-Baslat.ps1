$ErrorActionPreference = 'Stop'
Set-Location $PSScriptRoot
$bin = Get-ChildItem "$env:ProgramFiles\PostgreSQL\*\bin\pg_ctl.exe" | Sort-Object LastWriteTime -Descending | Select-Object -First 1 -ExpandProperty DirectoryName
if (!$bin) { throw 'PostgreSQL kurulumunu kontrol edin.' }
$localRoot = if ($env:BERBER_LOCAL_ROOT) { $env:BERBER_LOCAL_ROOT } else { Join-Path $env:LOCALAPPDATA 'SuleymanBerber' }
New-Item -ItemType Directory -Path $localRoot -Force | Out-Null
$cluster = Join-Path $localRoot 'db'
$key = Join-Path $localRoot 'db.key'
if (!(Test-Path "$cluster\PG_VERSION")) {
    $secret = [Convert]::ToBase64String([Guid]::NewGuid().ToByteArray() + [Guid]::NewGuid().ToByteArray())
    ConvertFrom-SecureString (ConvertTo-SecureString $secret -AsPlainText -Force) | Set-Content $key
    $tmp = Join-Path $localRoot ([Guid]::NewGuid().ToString()+'.tmp')
    try {
        [IO.File]::WriteAllText($tmp,$secret)
        & "$bin\initdb.exe" -D $cluster -U berber --auth=scram-sha-256 "--pwfile=$tmp" --encoding=UTF8 --locale=C
        if ($LASTEXITCODE) { throw 'Veritabani olusturulamadi.' }
    } finally { Remove-Item -LiteralPath $tmp }
}
$env:PGPASSWORD = [Net.NetworkCredential]::new('',(Get-Content $key | ConvertTo-SecureString)).Password
$env:PGUSER = 'berber'
$env:PGDATABASE = 'postgres'
$env:PGPORT = '55439'
$env:PGHOST = '127.0.0.1'
& "$bin\pg_ctl.exe" status -D $cluster *> $null
if ($LASTEXITCODE) {
    & "$bin\pg_ctl.exe" start -D $cluster -l "$localRoot\postgres.log" -o "-h 127.0.0.1 -p 55439"
    if ($LASTEXITCODE) { throw 'PostgreSQL baslatilamadi.' }
}
$env:KEY_DIRECTORY = (New-Item -ItemType Directory -Path "$localRoot\keys" -Force).FullName
if (!$env:ADMIN_PASSWORD) {
    $env:ADMIN_PASSWORD = [Guid]::NewGuid().ToString('N')
    Write-Host "Bu oturumun yerel yonetim parolasi: $env:ADMIN_PASSWORD"
}
$env:ASPNETCORE_URLS = 'http://127.0.0.1:5284'
if ($env:BERBER_PUBLISH_DIR) {
    Set-Location $env:BERBER_PUBLISH_DIR
    dotnet SuleymanBerber.dll
} else {
    dotnet run --no-launch-profile
}
