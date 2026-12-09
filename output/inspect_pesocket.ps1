$ErrorActionPreference = 'Stop'
$assemblyPath = Join-Path $PSScriptRoot '../ARPG3D/Server/Libs/PESocket/PESocket.dll'
$assembly = [Reflection.Assembly]::LoadFrom((Resolve-Path $assemblyPath).Path)
$opcodeMap = @{}
foreach ($field in [Reflection.Emit.OpCodes].GetFields([Reflection.BindingFlags]'Public,Static')) {
    $opcode = $field.GetValue($null)
    $opcodeMap[[int]$opcode.Value -band 65535] = $opcode
}
foreach ($type in $assembly.GetTypes()) {
    if ($type.IsEnum) { continue }
    'TYPE ' + $type.FullName
    $type.GetCustomAttributesData() | ForEach-Object { 'ATTRIBUTE ' + $_.ToString() }
    $members = @($type.GetConstructors([Reflection.BindingFlags]'Public,NonPublic,Instance,Static,DeclaredOnly')) + @($type.GetMethods([Reflection.BindingFlags]'Public,NonPublic,Instance,Static,DeclaredOnly'))
    foreach ($method in $members) {
        'METHOD ' + $method.ToString()
        $body = $method.GetMethodBody()
        if ($null -eq $body) { continue }
        $bytes = $body.GetILAsByteArray()
        $typeArgs = $null
        $methodArgs = $null
        if ($type.IsGenericType) { $typeArgs = $type.GetGenericArguments() }
        if ($method.IsGenericMethod) { $methodArgs = $method.GetGenericArguments() }
        $index = 0
        while ($index -lt $bytes.Length) {
            $offset = $index
            $key = [int]$bytes[$index++]
            if ($key -eq 254) { $key = 65024 + [int]$bytes[$index++] }
            $op = $opcodeMap[$key]
            $operand = ''
            switch ($op.OperandType.ToString()) {
                'InlineNone' { }
                'ShortInlineI' { $operand = [int]$bytes[$index++]; if ($operand -gt 127) { $operand -= 256 } }
                'ShortInlineVar' { $operand = $bytes[$index++] }
                'InlineVar' { $operand = [BitConverter]::ToUInt16($bytes,$index); $index += 2 }
                'InlineI' { $operand = [BitConverter]::ToInt32($bytes,$index); $index += 4 }
                'InlineI8' { $operand = [BitConverter]::ToInt64($bytes,$index); $index += 8 }
                'ShortInlineR' { $operand = [BitConverter]::ToSingle($bytes,$index); $index += 4 }
                'InlineR' { $operand = [BitConverter]::ToDouble($bytes,$index); $index += 8 }
                'ShortInlineBrTarget' { $jump = [int]$bytes[$index++]; if ($jump -gt 127) { $jump -= 256 }; $operand = 'IL_{0:X4}' -f ($index + $jump) }
                'InlineBrTarget' { $jump = [BitConverter]::ToInt32($bytes,$index); $index += 4; $operand = 'IL_{0:X4}' -f ($index + $jump) }
                'InlineSwitch' { $count = [BitConverter]::ToInt32($bytes,$index); $index += 4; $operand = 'switch count=' + $count; $index += 4*$count }
                default {
                    $token = [BitConverter]::ToInt32($bytes,$index)
                    $index += 4
                    try {
                        if ($op.OperandType.ToString() -eq 'InlineString') { $operand = $method.Module.ResolveString($token) }
                        else { $resolved = $method.Module.ResolveMember($token,$typeArgs,$methodArgs); $operand = $resolved.DeclaringType.FullName + '::' + $resolved.ToString() }
                    } catch { $operand = 'TOKEN_{0:X8}' -f $token }
                }
            }
            '  IL_{0:X4} {1} {2}' -f $offset,$op.Name,$operand
        }
    }
}
