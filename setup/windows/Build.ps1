param([string]$OutputDir=(Join-Path $PSScriptRoot '..\..\..'))
$ErrorActionPreference='Stop'
$root=(Resolve-Path -LiteralPath (Join-Path $PSScriptRoot '..\..')).Path
$compiler=Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
$out=(Resolve-Path -LiteralPath $OutputDir).Path
$zip=Join-Path (Split-Path $root -Parent) 'oneshot-skill.zip'
$exe=Join-Path $out 'oneshot-setup-windows.exe'
if(Test-Path -LiteralPath $exe){throw 'Output exists. Keep previous artifacts and choose an empty output directory.'}
if(!(Test-Path -LiteralPath $compiler)){throw 'Requires .NET Framework 4.8 x64 compiler'}
if(!(Test-Path -LiteralPath $zip)){
    python -B -X utf8 "$root\tests\check.py" --build
    if($LASTEXITCODE){throw 'ZIP build failed'}
}
python -B -X utf8 "$root\tests\check.py" --verify
if($LASTEXITCODE){throw 'ZIP verification failed'}
$common=@('/nologo','/optimize+','/codepage:65001','/platform:anycpu','/warnaserror+',
    '/r:System.Windows.Forms.dll','/r:System.Drawing.dll','/r:System.Management.dll',
    '/r:System.IO.Compression.dll','/r:System.IO.Compression.FileSystem.dll',
    "/resource:$zip,oneshot-skill.zip","$PSScriptRoot\Connection.cs","$PSScriptRoot\Package.cs","$PSScriptRoot\Assistant.cs")
$common+="$PSScriptRoot\Guide.cs"
foreach($n in 1..12){
    $common+="/resource:$root\setup\guide\step$n.png,step$n.png"
}
$test=Join-Path $out ('checks-'+[guid]::NewGuid().ToString('N')+'.exe')
try{
    & $compiler '/target:exe' '/define:OFFLINE_TESTS' '/main:OneShot.Checks' "/out:$test" @common "$PSScriptRoot\Checks.cs"
    if($LASTEXITCODE){throw 'Test compilation failed'}
    & $test
    if($LASTEXITCODE){throw 'Offline assertions failed'}
}finally{if(Test-Path -LiteralPath $test){Remove-Item -LiteralPath $test}}
& $compiler '/target:winexe' "/out:$exe" @common
if($LASTEXITCODE){throw 'Compilation failed'}
Get-FileHash -LiteralPath $zip,$exe -Algorithm SHA256 | Format-List Hash,Path
