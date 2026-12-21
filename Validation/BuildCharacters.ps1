param([switch]$Validation)
$ErrorActionPreference='Stop'
$managed=Resolve-Path '../Helmom-Play/Sightline_Data/Managed'
$symbols='UNITY_STANDALONE_WIN'
if($Validation){$symbols+=',HELMOM_QA'}
$refs=Get-ChildItem "$managed/*.dll" | Where-Object Name -ne 'Assembly-CSharp.dll' | ForEach-Object {"/r:$($_.FullName)"}
$src=Get-ChildItem Assets/*.cs | ForEach-Object FullName
& ../helmom-compiler/tasks/net472/csc.exe /nologo /target:library /nostdlib /langversion:9 /optimize "/define:$symbols" "/out:$managed/Assembly-CSharp.dll" $refs $src
exit $LASTEXITCODE