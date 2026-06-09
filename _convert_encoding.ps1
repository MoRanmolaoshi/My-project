[System.Reflection.Assembly]::LoadWithPartialName("System.Text") | Out-Null
$file = 'Assets/Script/Inventory/Logic/Inventorymanager.cs'
$gbk = [System.Text.Encoding]::GetEncoding(936)
$content = [System.IO.File]::ReadAllText((Resolve-Path $file), $gbk)
[System.IO.File]::WriteAllText((Resolve-Path $file), $content, [System.Text.Encoding]::UTF8)
Write-Output 'Done'
