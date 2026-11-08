param([Parameter(Mandatory=$true)][string]$Manifest)
$ErrorActionPreference = 'Stop'
$plan = Get-Content -LiteralPath $Manifest -Raw -Encoding UTF8 | ConvertFrom-Json
$limit = 16
$running = New-Object System.Collections.Generic.List[object]
$failed = $false
$next = 0
function Quote-Argument([string]$value) {
    if ($value.Contains('"')) { throw 'Unexpected quote in verification argument' }
    return '"' + $value + '"'
}
try {
    while ($next -lt $plan.tasks.Count -or $running.Count -gt 0) {
        while ($next -lt $plan.tasks.Count -and $running.Count -lt $limit) {
            $task = $plan.tasks[$next]
            $info = New-Object System.Diagnostics.ProcessStartInfo
            $info.FileName = [IO.Path]::GetFullPath($plan.executable)
            $values = @($plan.worker, $Manifest, [string]($next + 1), $plan.json_module, $plan.functions_module)
            $info.Arguments = ($values | ForEach-Object { Quote-Argument ([string]$_) }) -join ' '
            $info.UseShellExecute = $false
            $info.CreateNoWindow = $true
            $info.RedirectStandardOutput = $true
            $info.RedirectStandardError = $true
            $info.WorkingDirectory = (Get-Location).Path
            $process = New-Object System.Diagnostics.Process
            $process.StartInfo = $info
            if (-not $process.Start()) { throw "Cannot start verification: $($task.label)" }
            $running.Add([pscustomobject]@{Process=$process; Label=$task.label;
                Output=$process.StandardOutput.ReadToEndAsync(); Error=$process.StandardError.ReadToEndAsync()})
            Write-Output "Supcon: verifying $($task.label)..."
            $next++
        }
        for ($i = $running.Count - 1; $i -ge 0; $i--) {
            $item = $running[$i]
            if (-not $item.Process.HasExited) { continue }
            $item.Process.WaitForExit()
            $stdout = $item.Output.Result
            $stderr = $item.Error.Result
            if ($item.Process.ExitCode -eq 0) {
                Write-Output "Supcon: passed $($item.Label)"
            } else {
                $failed = $true
                Write-Output "Supcon: FAILED $($item.Label)"
                if ($stdout) { Write-Output $stdout.Trim() }
                if ($stderr) { Write-Output $stderr.Trim() }
            }
            $item.Process.Dispose()
            $running.RemoveAt($i)
        }
        if ($running.Count -gt 0) { Start-Sleep -Milliseconds 20 }
    }
} finally {
    foreach ($item in $running) {
        if (-not $item.Process.HasExited) { $item.Process.Kill(); $item.Process.WaitForExit() }
        $item.Process.Dispose()
    }
}
if ($failed) { exit 1 }
exit 0
