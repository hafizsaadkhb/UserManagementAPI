$ErrorActionPreference = 'Stop'
$baseUrl = 'http://localhost:5000/api/users'

Write-Output '--- CREATE ---'
$create = @{ firstName='Alice'; lastName='Smith'; email='alice@example.com' } | ConvertTo-Json
try {
    $r = Invoke-RestMethod -Uri $baseUrl -Method Post -ContentType 'application/json' -Body $create
    Write-Output 'CREATE RESPONSE:'
    $r | ConvertTo-Json -Depth 5
    $id = $r.id
    Write-Output "CreatedId:$id"
} catch {
    Write-Output 'CREATE ERROR:'
    if ($_.Exception.Response) {
        $sr = New-Object System.IO.StreamReader ($_.Exception.Response.GetResponseStream())
        Write-Output $sr.ReadToEnd()
    } else {
        Write-Output $_.Exception.Message
    }
    exit 1
}

Write-Output '--- LIST ---'
try {
    $l = Invoke-RestMethod -Uri $baseUrl -Method Get
    $l | ConvertTo-Json -Depth 5
} catch {
    Write-Output 'LIST ERROR:'; Write-Output $_.Exception.Message
}

Write-Output '--- GET ---'
try {
    $g = Invoke-RestMethod -Uri "$baseUrl/$id" -Method Get
    $g | ConvertTo-Json -Depth 5
} catch {
    Write-Output 'GET ERROR:'; Write-Output $_.Exception.Message
}

Write-Output '--- INVALID CREATE (bad email and empty lastName) ---'
try {
    $bad = @{ firstName='Bob'; lastName=''; email='not-an-email' } | ConvertTo-Json
    $res = Invoke-RestMethod -Uri $baseUrl -Method Post -ContentType 'application/json' -Body $bad
    Write-Output 'UNEXPECTED: invalid create succeeded:'
    $res | ConvertTo-Json -Depth 5
} catch {
    if ($_.Exception.Response) {
        $sr = New-Object System.IO.StreamReader ($_.Exception.Response.GetResponseStream())
        Write-Output $sr.ReadToEnd()
    } else { Write-Output $_.Exception.Message }
}

Write-Output '--- DUPLICATE CREATE ---'
try {
    $dup = @{ firstName='Alice2'; lastName='Smith2'; email='alice@example.com' } | ConvertTo-Json
    $res = Invoke-RestMethod -Uri $baseUrl -Method Post -ContentType 'application/json' -Body $dup
    Write-Output 'UNEXPECTED: duplicate create succeeded:'
    $res | ConvertTo-Json -Depth 5
} catch {
    if ($_.Exception.Response) {
        $sr = New-Object System.IO.StreamReader ($_.Exception.Response.GetResponseStream())
        Write-Output $sr.ReadToEnd()
    } else { Write-Output $_.Exception.Message }
}

Write-Output '--- UPDATE ---'
try {
    $update = @{ firstName='Alicia' } | ConvertTo-Json
    $u = Invoke-RestMethod -Uri "$baseUrl/$id" -Method Put -ContentType 'application/json' -Body $update
    $u | ConvertTo-Json -Depth 5
} catch {
    Write-Output 'UPDATE ERROR:'
    if ($_.Exception.Response) {
        $sr = New-Object System.IO.StreamReader ($_.Exception.Response.GetResponseStream())
        Write-Output $sr.ReadToEnd()
    } else { Write-Output $_.Exception.Message }
}

Write-Output '--- DELETE ---'
try {
    $del = Invoke-WebRequest -Uri "$baseUrl/$id" -Method Delete -UseBasicParsing -ErrorAction Stop
    Write-Output "DeleteStatus:$($del.StatusCode)"
} catch {
    if ($_.Exception.Response) {
        $sr = New-Object System.IO.StreamReader ($_.Exception.Response.GetResponseStream())
        Write-Output $sr.ReadToEnd()
    } else { Write-Output $_.Exception.Message }
}

Write-Output '--- VERIFY DELETED ---'
try {
    Invoke-RestMethod -Uri "$baseUrl/$id" -Method Get -ErrorAction Stop
    Write-Output 'UNEXPECTED: Deleted user still exists'
} catch {
    if ($_.Exception.Response) {
        $sr = New-Object System.IO.StreamReader ($_.Exception.Response.GetResponseStream())
        Write-Output $sr.ReadToEnd()
    } else { Write-Output $_.Exception.Message }
}

Write-Output '--- DONE ---'
