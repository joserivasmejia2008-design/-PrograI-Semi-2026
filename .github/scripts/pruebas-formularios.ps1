param([Parameter(Mandatory=$true)][string]$Proyecto)
$ErrorActionPreference='Stop'
Add-Type -AssemblyName System.Windows.Forms
Add-Type -AssemblyName System.Drawing
[System.Windows.Forms.Application]::EnableVisualStyles()
$base=Split-Path (Resolve-Path $Proyecto)
$exe=Get-ChildItem (Join-Path $base 'bin/Release') -Recurse -Filter *.exe | Where-Object { $_.BaseName -eq [IO.Path]::GetFileNameWithoutExtension($Proyecto) } | Select-Object -First 1
if(-not $exe){ throw 'No se encontró el ejecutable esperado' }
$asm=[Reflection.Assembly]::LoadFrom($exe.FullName)
$flags=[Reflection.BindingFlags]'Instance,NonPublic,Public'
function Campo($form,$nombre){ $f=$form.GetType().GetField($nombre,$flags); if(-not $f){throw "Falta control $nombre"}; $f.GetValue($form) }
function GuardarCaptura($form,$nombre){
  $form.CreateControl()
  $bmp=New-Object Drawing.Bitmap($form.Width,$form.Height)
  try {$form.DrawToBitmap($bmp,(New-Object Drawing.Rectangle(0,0,$form.Width,$form.Height)));$bmp.Save((Join-Path (Get-Location) "capturas/$nombre.png"),[Drawing.Imaging.ImageFormat]::Png)}finally{$bmp.Dispose()}
}
New-Item -ItemType Directory -Force capturas | Out-Null
$nombre=[IO.Path]::GetFileNameWithoutExtension($Proyecto)
if($nombre -eq 'SistemaTriaj'){
 $form=[Activator]::CreateInstance($asm.GetType('SistemaTriaje.Form1',$true))
 try {
  $form.Show()
  [System.Windows.Forms.Application]::DoEvents()
  GuardarCaptura $form 'SistemaTriaj'
  $nombreCampo=Campo $form 'txtNombre'; $edad=Campo $form 'txtEdad'; $lista=Campo $form 'lstPacientes'
  foreach($i in @(3,1,2)){
   $nombreCampo.Text="Paciente prueba $i";$edad.Text='30'
   (Campo $form "btnPrioridad$i").PerformClick()
  }
  if($lista.Items.Count -ne 3){throw 'Registro de prioridades incorrecto'}
  (Campo $form 'btnLimpiar').PerformClick()
  if($nombreCampo.Text -ne '' -or $edad.Text -ne ''){throw 'Limpieza incorrecta'}
 }finally{$form.Dispose()}
}elseif($nombre -eq 'WindowsApp3'){
 $tipo=$asm.GetTypes() | Where-Object {$_.Name -eq 'Form1' -and [Windows.Forms.Form].IsAssignableFrom($_)} | Select-Object -First 1
 $form=[Activator]::CreateInstance($tipo)
 try{
  $form.Show()
  [System.Windows.Forms.Application]::DoEvents()
  GuardarCaptura $form 'WindowsApp3'
  $monto=Campo $form 'txtMonto';$resultado=Campo $form 'lblResultado'
  $monto.Text='100'; (Campo $form 'btnCalcular').PerformClick()
  if($resultado.Text -notmatch '1[.,]50'){throw 'Cálculo incorrecto'}
  (Campo $form 'btnLimpiar').PerformClick()
  if($monto.Text -ne '' -or $resultado.Text -notmatch '0[.,]00'){throw 'Limpieza incorrecta'}
 }finally{$form.Dispose()}
}elseif($nombre -in 'Parcial2-1','miPrimeaAplicacion'){
 $tipos=$asm.GetTypes() | Where-Object { -not $_.IsAbstract -and [Windows.Forms.Form].IsAssignableFrom($_) -and $_.GetConstructor([Type[]]@()) }
 foreach($tipo in $tipos){
  $form=[Activator]::CreateInstance($tipo)
  try {
   GuardarCaptura $form ($nombre+'-'+$tipo.Name)
   $controles=New-Object System.Collections.Generic.List[object]
   function Recorrer($c){foreach($h in $c.Controls){if($h -is [Windows.Forms.Button]){$controles.Add([PSCustomObject]@{Formulario=$tipo.Name;Nombre=$h.Name;Texto=$h.Text;Habilitado=$h.Enabled})};Recorrer $h}}
   Recorrer $form
   $controles | Export-Csv -Append -NoTypeInformation -Path "capturas/$nombre-controles.csv"
  }finally{$form.Dispose()}
 }
}else{throw "Proyecto no cubierto: $nombre"}
