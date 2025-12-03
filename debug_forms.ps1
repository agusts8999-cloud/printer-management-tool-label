$key = [Microsoft.Win32.Registry]::LocalMachine.OpenSubKey("SYSTEM\CurrentControlSet\Control\Print\Printers\4BARCODE 4B-2082A\PrinterDriverData")
if (!$key) {
    Write-Host "ERROR: Cannot open registry key"
    exit 1
}

$forms = $key.GetValue("FORMS")
$key.Close()

if (!$forms) {
    Write-Host "ERROR: FORMS data not found"
    exit 1
}

Write-Host "=== FORMS DATA ANALYSIS ==="
Write-Host "Total size: $($forms.Length) bytes"
Write-Host "Header: 4 bytes"
Write-Host "Entry size: 112 bytes"
Write-Host "Entries: $(($forms.Length - 4) / 112)"
Write-Host ""

# Parse entries
$entryCount = [Math]::Floor(($forms.Length - 4) / 112)
for ($i = 0; $i -lt $entryCount; $i++) {
    $offset = 4 + ($i * 112)
    
    # Name (64 bytes, Unicode)
    $nameBytes = $forms[$offset..($offset+63)]
    $name = [System.Text.Encoding]::Unicode.GetString($nameBytes).TrimEnd([char]0)
    
    # Width at offset 64 (4 bytes, little-endian int32)
    $widthBytes = $forms[($offset+64)..($offset+67)]
    $width = [BitConverter]::ToInt32($widthBytes, 0)
    
    # Height  at offset 68 (4 bytes, little-endian int32)
    $heightBytes = $forms[($offset+68)..($offset+71)]
    $height = [BitConverter]::ToInt32($heightBytes, 0)
    
    Write-Host "[$i] Name: '$name'"
    Write-Host "    Width: $width (1/1000 mm) = $([Math]::Round($width/1000.0, 1)) mm"
    Write-Host "    Height: $height (1/1000 mm) = $([Math]::Round($height/1000.0, 1)) mm"
    Write-Host ""
}
