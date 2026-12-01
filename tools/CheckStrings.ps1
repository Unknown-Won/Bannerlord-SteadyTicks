# Checks that every translatable text in the code ("{=SteadyTicks_id}English text") has an entry in
# src/_Module/ModuleData/Languages/module_strings.xml with exactly the same English text, and that the XML has no extra ids.
# Run before packaging a release. With -Write, rewrites the XML from the code instead (keeps the header comment).
param([switch]$Write)

$root = Split-Path -Parent $PSScriptRoot
$xmlPath = Join-Path $root 'src\_Module\ModuleData\Languages\module_strings.xml'

$code = [ordered]@{}
$problems = @()
Get-ChildItem (Join-Path $root 'src') -Recurse -Filter *.cs | Where-Object { $_.FullName -notmatch '\\(bin|obj)\\' } | ForEach-Object {
    $text = [IO.File]::ReadAllText($_.FullName)
    foreach ($m in [regex]::Matches($text, '"\{=(SteadyTicks_\w+)\}((?:[^"\\]|\\.)*)"')) {
        $id = $m.Groups[1].Value
        $english = $m.Groups[2].Value -replace '\\"', '"'
        if ($code.Contains($id) -and $code[$id] -ne $english) { $problems += "Same id with different texts in the code: $id" }
        $code[$id] = $english
    }
}

if ($Write) {
    $esc = { param($s) $s.Replace('&', '&amp;').Replace('"', '&quot;').Replace('<', '&lt;').Replace('>', '&gt;') }
    $lines = @(
        '<?xml version="1.0" encoding="utf-8"?>',
        '<!--',
        '  Steady Ticks: English texts. This file is also the template for translations.',
        '  To translate: copy this file into a language folder (for example Languages\DE), set the tag below',
        '  to that language, and translate only the text="..." values. Keep each id, and keep {WORDS} in braces',
        '  as they are: the mod fills them in. See TRANSLATING.md.',
        '-->',
        '<base xmlns:xsi="http://www.w3.org/2001/XMLSchema-instance" xmlns:xsd="http://www.w3.org/2001/XMLSchema" type="string">',
        '  <tags>',
        '    <tag language="English" />',
        '  </tags>',
        '  <strings>')
    foreach ($id in $code.Keys) { $lines += "    <string id=`"$id`" text=`"$(& $esc $code[$id])`" />" }
    $lines += '  </strings>', '</base>', ''
    [IO.File]::WriteAllText($xmlPath, ($lines -join "`n"), (New-Object Text.UTF8Encoding($false)))
    Write-Output "Wrote $($code.Count) texts to module_strings.xml"
}

[xml]$xml = [IO.File]::ReadAllText($xmlPath)
$inXml = @{}
foreach ($s in $xml.base.strings.string) { $inXml[$s.id] = $s.text }

foreach ($id in $code.Keys) {
    if (-not $inXml.ContainsKey($id)) { $problems += "Missing from the XML: $id" }
    elseif ($inXml[$id] -ne $code[$id]) { $problems += "Text differs for ${id}:`n  code: $($code[$id])`n  xml:  $($inXml[$id])" }
}
foreach ($id in $inXml.Keys) { if (-not $code.Contains($id)) { $problems += "In the XML but not in the code: $id" } }

$data = Join-Path $root 'src\_Module\ModuleData\Languages\language_data.xml'
if (-not (Test-Path $data) -or -not ((Get-Content $data -Raw) -match 'xml_path="module_strings.xml"')) {
    $problems += 'language_data.xml is missing or does not list module_strings.xml, so the game would never load the texts'
}

if ($problems.Count -gt 0) {
    $problems | ForEach-Object { Write-Output $_ }
    exit 1
}

Write-Output "$($code.Count) texts: code and module_strings.xml match"
