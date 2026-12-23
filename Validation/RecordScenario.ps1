$ErrorActionPreference='Stop'
Add-Type -AssemblyName System.Runtime.WindowsRuntime
$synth=[Windows.Media.SpeechSynthesis.SpeechSynthesizer,Windows.Media.SpeechSynthesis,ContentType=WindowsRuntime]::new()
$synth.Voice=[Windows.Media.SpeechSynthesis.SpeechSynthesizer]::AllVoices | Where-Object Language -eq ko-KR|Select-Object -First 1
$streamType=[Windows.Media.SpeechSynthesis.SpeechSynthesisStream,Windows.Media.SpeechSynthesis,ContentType=WindowsRuntime]
$method=[System.WindowsRuntimeSystemExtensions].GetMethods()|Where-Object {$_.Name -eq 'AsTask' -and $_.IsGenericMethod -and $_.GetParameters().Count -eq 1 -and $_.GetGenericArguments().Count -eq 1}|Select-Object -First 1
$path=Resolve-Path 'Assets/StreamingAssets/Scenario'
$profiles=@{'민재'=@(.95,1.10);'도윤'=@(.87,1.02);'서진'=@(.99,.99);'선생님'=@(.83,1);'담임'=@(1.08,.98);'삼촌'=@(.75,.96);'직원'=@(1.06,1.08);'방송'=@(1,.86);'경찰관'=@(.8,.94);'아이 1'=@(1.14,1.09);'아이 2'=@(1.19,1.03);'사장님'=@(.93,.92)}
foreach($row in Get-Content "$path/Lines.tsv" -Encoding UTF8){
 $id,$who,$text=$row.Split([char]9)
 $synth.Options.AudioPitch=$profiles[$who][0]
 $synth.Options.SpeakingRate=$profiles[$who][1]
 $task=$method.MakeGenericMethod($streamType).Invoke($null,@($synth.SynthesizeTextToStreamAsync($text.Replace('112','일일이'))))
 $speech=$task.GetAwaiter().GetResult()
 $read=[System.IO.WindowsRuntimeStreamExtensions]::AsStreamForRead($speech)
 $file=[IO.File]::Create("$path/$id.wav")
 try{$read.CopyTo($file)}finally{$file.Dispose();$read.Dispose();$speech.Dispose()}
}
$synth.Dispose()
Get-ChildItem "$path/*.wav"|Measure-Object Length -Sum