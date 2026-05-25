$ErrorActionPreference = 'Stop'
$baseUrl = 'http://localhost:5000/api/users'
$validToken = 'dev-token'

Write-Output '--- INVALID (no token) ---'
try {
    Invoke-RestMethod -Uri $baseUrl -Method Post -ContentType 'application/json' -Body (@{ firstName='T'; lastName='T'; email='t@example.com' } | ConvertTo-Json) -ErrorAction Stop
    Write-Output 'UNEXPECTED: request succeeded without token'
} catch {
    if ($_.Exception.Response) { $sr = New-Object System.IO.StreamReader ($_.Exception.Response.GetResponseStream()); Write-Output $sr.ReadToEnd() } else { Write-Output $_.Exception.Message }
}

Write-Output '--- INVALID (bad token) ---'
try {
    Invoke-RestMethod -Uri $baseUrl -Method Post -ContentType 'application/json' -Headers @{ Authorization = 'Bearer bad-token' } -Body (@{ firstName='T'; lastName='T'; email='t2@example.com' } | ConvertTo-Json) -ErrorAction Stop
    Write-Output 'UNEXPECTED: request succeeded with bad token'
} catch {
    if ($_.Exception.Response) { $sr = New-Object System.IO.StreamReader ($_.Exception.Response.GetResponseStream()); Write-Output $sr.ReadToEnd() } else { Write-Output $_.Exception.Message }
}

Write-Output '--- VALID TOKEN ---'
try {
    $r = Invoke-RestMethod -Uri $baseUrl -Method Post -ContentType 'application/json' -Headers @{ Authorization = "Bearer $validToken" } -Body (@{ firstName='Alice'; lastName='Auth'; email='alice.auth@example.com' } | ConvertTo-Json) -ErrorAction Stop
    Write-Output 'CREATE RESPONSE:'; $r | ConvertTo-Json -Depth 5; $id = $r.id; Write-Output "CreatedId:$id"
} catch {
    Write-Output 'CREATE ERROR:'; if ($_.Exception.Response) { $sr = New-Object System.IO.StreamReader ($_.Exception.Response.GetResponseStream()); Write-Output $sr.ReadToEnd() } else { Write-Output $_.Exception.Message }
}

Write-Output '--- VALID GET with token ---'
try {
    $l = Invoke-RestMethod -Uri $baseUrl -Method Get -Headers @{ Authorization = "Bearer $validToken" }
    $l | ConvertTo-Json -Depth 5
} catch {
    Write-Output 'GET ERROR:'; Write-Output $_.Exception.Message
}

Write-Output '--- DONE ---'
