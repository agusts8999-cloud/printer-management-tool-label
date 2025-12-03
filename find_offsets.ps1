$key = [Microsoft.Win32.Registry]::LocalMachine.OpenSubKey("SYSTEM\CurrentControlSet\Control\Print\Printers\4BARCODE 4B-2082A\PrinterDriverData")
if (!$key) { exit }
$forms = $key.GetValue("FORMS")
$key.Close()

$index = 9
$offset = 4 + ($index * 112)
$length = 112
$entryBytes = $forms[$offset..($offset+$length-1)]

# Look for 40000 (0x9C40) -> 40 9C 00 00
for ($i = 0; $i -lt $length - 3; $i++) {
    if ($entryBytes[$i] -eq 0x40 -and $entryBytes[$i+1] -eq 0x9C -and $entryBytes[$i+2] -eq 0x00 -and $entryBytes[$i+3] -eq 0x00) {
        Write-Host "Found 40000 (Width) at offset: $i"
    }
}

# Look for 30000 (0x7530) -> 30 75 00 00
for ($i = 0; $i -lt $length - 3; $i++) {
    if ($entryBytes[$i] -eq 0x30 -and $entryBytes[$i+1] -eq 0x75 -and $entryBytes[$i+2] -eq 0x00 -and $entryBytes[$i+3] -eq 0x00) {
        Write-Host "Found 30000 (Height) at offset: $i"
    }
}
