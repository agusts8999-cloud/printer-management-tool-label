$key = [Microsoft.Win32.Registry]::LocalMachine.OpenSubKey("SYSTEM\CurrentControlSet\Control\Print\Printers\4BARCODE 4B-2082A\PrinterDriverData")
if (!$key) { exit }
$forms = $key.GetValue("FORMS")
$key.Close()

$entrySize = 112
$count = $forms.Length / $entrySize

Write-Host "Total size: $($forms.Length)"
Write-Host "Entry count: $count"

for ($i = 0; $i -lt $count; $i++) {
    $offset = $i * $entrySize
    
    # Get first 4 bytes
    $header = $forms[$offset..($offset + 3)]
    $headerHex = [System.BitConverter]::ToString($header)
    
    # Get Name (next 64 bytes) - checking if it starts at 0 or 4
    # Let's peek at bytes 0-63 and 4-67
    
    $nameBytes0 = $forms[$offset..($offset + 63)]
    $name0 = [System.Text.Encoding]::Unicode.GetString($nameBytes0).TrimEnd([char]0)
    
    $nameBytes4 = $forms[($offset + 4)..($offset + 67)]
    $name4 = [System.Text.Encoding]::Unicode.GetString($nameBytes4).TrimEnd([char]0)
    
    Write-Host "Entry #$i"
    Write-Host "  Header (0-3): $headerHex"
    Write-Host "  Name (if at 0): $name0"
    Write-Host "  Name (if at 4): $name4"
    Write-Host ""
}
