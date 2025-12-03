$key = [Microsoft.Win32.Registry]::LocalMachine.OpenSubKey("SYSTEM\CurrentControlSet\Control\Print\Printers\4BARCODE 4B-2082A\PrinterDriverData")
if (!$key) { exit }
$forms = $key.GetValue("FORMS")
$key.Close()

$index = 9
$offset = 4 + ($index * 112)
$length = 112

Write-Host "Dumping Entry #$index (Offset $offset, Length $length)"
$entryBytes = $forms[$offset..($offset+$length-1)]

$hex = [System.BitConverter]::ToString($entryBytes)
Write-Host $hex
