param([string]$BaseUrl = 'http://localhost:5080')

$script:errors = 0
$suffix = [DateTime]::UtcNow.ToString('HHmmssfff')

function Api {
    param([string]$Method, [string]$Path, $Body, [string]$Token)
    $headers = @{ 'Content-Type' = 'application/json' }
    if ($Token) { $headers.Authorization = 'Bearer ' + $Token }
    $json = ''
    if ($Body) { $json = $Body | ConvertTo-Json -Compress }
    $params = @{
        Uri = $BaseUrl + $Path
        Method = $Method
        Headers = $headers
        UseBasicParsing = $true
        TimeoutSec = 30
    }
    if ($json) { $params.Body = $json }
    try {
        $response = Invoke-WebRequest @params
        return @{ Code = [int]$response.StatusCode; Body = $response.Content }
    } catch {
        $response = $_.Exception.Response
        if ($null -eq $response) { return @{ Code = 0; Body = $_.Exception.Message } }
        $reader = New-Object System.IO.StreamReader($response.GetResponseStream())
        $text = $reader.ReadToEnd(); $reader.Close()
        return @{ Code = [int]$response.StatusCode; Body = $text }
    }
}

function Check {
    param([string]$Id, [string]$Label, $Response, [int]$Code, [string]$Contains = '')
    if ($Response.Code -eq $Code -and (-not $Contains -or $Response.Body -like ('*' + $Contains + '*'))) {
        Write-Output ('PASS ' + $Id + ' ' + $Label + ' (' + $Code + ')')
    } else {
        $script:errors++
        Write-Output ('FAIL ' + $Id + ' ' + $Label + ' expected=' + $Code + ' actual=' + $Response.Code + ' body=' + $Response.Body)
    }
}

function Ok([string]$Message) { Write-Output ('PASS ' + $Message) }
function Bad([string]$Message) { $script:errors++; Write-Output ('FAIL ' + $Message) }
function J($r) { if ($r.Body) { try { return $r.Body | ConvertFrom-Json } catch { return $null } } return $null }

Write-Output '== Lab7 smoke =='

$r = Api 'GET' '/api/classes' $null ''
$classes = ConvertFrom-Json -InputObject $r.Body
Check 'TC-A01' 'classes public' $r 200
if ($classes.Count -eq 3 -and $classes[0].name -eq 'Warrior' -and $classes[0].baseHp -eq 150) { Ok 'TC-A01 seed Warrior 150/12/10' } else { Bad 'TC-A01 seed data' }

$r = Api 'GET' '/api/topup-packages' $null ''
$packages = ConvertFrom-Json -InputObject $r.Body
Check 'TC-A02' 'packages public' $r 200
if ($packages.Count -eq 4) { Ok 'TC-A02 4 packages' } else { Bad 'TC-A02 count' }

$userA = 'lab7A_' + $suffix
$userB = 'lab7B_' + $suffix
$password = '123456'

$r = Api 'POST' '/api/auth/register' @{ username = $userA; password = $password } ''
$regA = J $r
Check 'TC-A03' 'register A' $r 201
$codeA = ''
if ($regA -and $regA.accountCode -match '^GA[A-HJ-NP-Z2-9]{6}$') { $codeA = $regA.accountCode; Ok ('TC-A03 accountCode ' + $codeA) } else { Bad ('TC-A03 accountCode ' + $regA.accountCode) }

$r = Api 'POST' '/api/auth/register' @{ username = $userB; password = $password } ''
$regB = J $r
Check 'SETUP' 'register B' $r 201
$codeB = if ($regB) { $regB.accountCode } else { '' }
$passwordB = $password

$r = Api 'POST' '/api/auth/login' @{ username = $userA; password = $password } ''
$loginA = J $r
Check 'TC-A04' 'login A' $r 200
if ($loginA -and $loginA.role -eq 'Player') { Ok 'TC-A04 role Player' } else { Bad 'TC-A04 role A' }
$tokenA = if ($loginA) { $loginA.token } else { '' }

$r = Api 'POST' '/api/auth/login' @{ username = 'admin'; password = 'Admin@123' } ''
$loginAdmin = J $r
Check 'TC-A04' 'login admin' $r 200
if ($loginAdmin -and $loginAdmin.role -eq 'Admin') { Ok 'TC-A04 role Admin' } else { Bad 'TC-A04 role admin' }
$tokenAdmin = if ($loginAdmin) { $loginAdmin.token } else { '' }

$r = Api 'GET' '/api/accounts/me' $null $tokenA
$me = J $r
Check 'TC-A05' 'GET me' $r 200
if ($me -and $me.balance -eq 0 -and $me.accountCode -eq $codeA -and $me.createdAt -match 'Z$') { Ok 'TC-A05 balance/code/UTC' } else { Bad ('TC-A05 ' + $r.Body) }

$r = Api 'PUT' '/api/accounts/me/password' @{ currentPassword = 'wrong'; newPassword = 'newpass123' } $tokenA
Check 'TC-A06' 'wrong current password' $r 400 'Mật khẩu hiện tại không đúng'
$r = Api 'PUT' '/api/accounts/me/password' @{ currentPassword = $password; newPassword = 'newpass123' } $tokenA
Check 'TC-A06' 'change password' $r 204
$password = 'newpass123'
$r = Api 'POST' '/api/auth/login' @{ username = $userA; password = $password } ''
Check 'TC-A06' 'login new password' $r 200
$loginA = J $r; $tokenA = if ($loginA) { $loginA.token } else { '' }

$r = Api 'POST' '/api/characters' @{ name = 'Sage Lv1'; classId = 2 } $tokenA
$charA = J $r
Check 'TC-A07' 'create Mage' $r 201
if ($charA -and $charA.level -eq 1 -and $charA.className -eq 'Mage' -and $charA.hp -eq 90 -and $charA.attack -eq 18 -and $charA.defense -eq 4) { Ok 'TC-A07 Mage 90/18/4' } else { Bad ('TC-A07 ' + $r.Body) }
$charId = if ($charA) { $charA.id } else { 0 }

$r = Api 'POST' '/api/characters' @{ name = 'Bad Class'; classId = 99 } $tokenA
Check 'TC-A08' 'bad classId' $r 400 'Lớp nhân vật không tồn tại'

$r = Api 'POST' ('/api/characters/' + $charId + '/level-up') @{} $tokenA
$level2 = J $r
Check 'TC-A09' 'level-up' $r 200
if ($level2 -and $level2.level -eq 2 -and $level2.hp -eq 100 -and $level2.attack -eq 23 -and $level2.defense -eq 5) { Ok 'TC-A09 level2 100/23/5' } else { Bad ('TC-A09 ' + $r.Body) }

$r = Api 'POST' '/api/auth/login' @{ username = $userB; password = $passwordB } ''
$loginB = J $r
Check 'SETUP' 'login B' $r 200
$tokenB = if ($loginB) { $loginB.token } else { '' }
$r = Api 'POST' ('/api/characters/' + $charId + '/level-up') @{} $tokenB
Check 'TC-A10' 'B level-up A char' $r 404 'Không tìm thấy nhân vật của bạn'

$r = Api 'PUT' ('/api/characters/' + $charId) @{ name = 'Sage Renamed' } $tokenA
$renamed = J $r
Check 'TC-A11' 'rename only' $r 200
if ($renamed -and $renamed.level -eq 2 -and $renamed.hp -eq 100) { Ok 'TC-A11 stats kept' } else { Bad 'TC-A11 stats changed' }

$r = Api 'POST' '/api/topups' @{ packageId = 2 } $tokenA
$order = J $r
Check 'TC-A12' 'create topup' $r 201
if ($order -and $order.status -eq 'Pending' -and $order.amount -eq 50000 -and $order.xuReceived -eq 525 -and $order.transferContent -eq $codeA) { Ok 'TC-A12 order fields' } else { Bad ('TC-A12 ' + $r.Body) }
$orderId = if ($order) { $order.id } else { 0 }

$r = Api 'POST' '/api/topups' @{ packageId = 1 } $tokenA
Check 'TC-A13' 'second pending' $r 409 'Bạn đang có đơn nạp chờ duyệt'

$r = Api 'GET' '/api/admin/topups' $null ''
Check 'TC-A14' 'admin no token' $r 401
$r = Api 'GET' '/api/admin/topups' $null $tokenA
Check 'TC-A14' 'admin player token' $r 403

$r = Api 'GET' '/api/admin/topups?status=Pending' $null $tokenAdmin
Check 'TC-A15' 'admin pending list' $r 200 $userA

$r = Api 'PUT' ('/api/admin/topups/' + $orderId + '/approve') @{} $tokenAdmin
Check 'TC-A16' 'approve' $r 200
$r = Api 'GET' '/api/accounts/me' $null $tokenA
$me = J $r
Check 'TC-A16' 'balance after approve' $r 200
if ($me -and $me.balance -eq 525) { Ok 'TC-A16 balance 525' } else { Bad ('TC-A16 balance ' + $r.Body) }

$r = Api 'PUT' ('/api/admin/topups/' + $orderId + '/approve') @{} $tokenAdmin
Check 'TC-A17' 'approve twice' $r 409 'Đơn đã được xử lý trước đó'

$r = Api 'POST' '/api/topups' @{ packageId = 1 } $tokenA
$order2 = J $r
$order2Id = if ($order2) { $order2.id } else { 0 }
Check 'SETUP' 'create reject order' $r 201
$r = Api 'PUT' ('/api/admin/topups/' + $order2Id + '/reject') @{ note = 'No transaction found' } $tokenAdmin
Check 'TC-A18' 'reject' $r 200 'No transaction found'
$r = Api 'GET' '/api/accounts/me' $null $tokenA
$me = J $r
if ($me -and $me.balance -eq 525) { Ok 'TC-A18 balance unchanged' } else { Bad 'TC-A18 balance changed' }

$r = Api 'POST' '/api/topups' @{ packageId = 1 } $tokenA
$order3 = J $r
$order3Id = if ($order3) { $order3.id } else { 0 }
Check 'SETUP' 'create cancel order' $r 201
$r = Api 'PUT' ('/api/topups/' + $order3Id + '/cancel') @{} $tokenA
Check 'TC-A19' 'cancel' $r 200 'Cancelled'
$r = Api 'PUT' ('/api/topups/' + $order3Id + '/cancel') @{} $tokenA
Check 'TC-A19' 'cancel twice' $r 409 'Đơn này đã được xử lý'

$r = Api 'GET' '/api/admin/accounts' $null $tokenAdmin
Check 'TC-A20' 'admin accounts' $r 200 $userA
$r = Api 'GET' '/api/admin/characters' $null $tokenAdmin
Check 'TC-A20' 'admin characters' $r 200 'Sage Renamed'

$r = Api 'DELETE' ('/api/admin/characters/' + $charId) $null $tokenAdmin
Check 'TC-A21' 'admin delete' $r 204
$r = Api 'GET' '/api/characters' $null $tokenA
$remaining = ConvertFrom-Json -InputObject $r.Body
if ($remaining.Count -eq 0) { Ok 'TC-A21 char gone' } else { Bad 'TC-A21 char still there' }

$r = Api 'POST' '/api/characters' @{ name = 'Max Mage'; classId = 2 } $tokenA
$maxChar = J $r
$maxId = if ($maxChar) { $maxChar.id } else { 0 }
Check 'SETUP' 'create max-level char' $r 201
$mysql = 'C:\Program Files\MySQL\MySQL Server 26.10\bin\mysql.exe'
& $mysql -u root -p123456 -e ('UPDATE game_asm1_demo.Characters SET Level=100 WHERE Id=' + $maxId + ';') 2>$null
$r = Api 'POST' ('/api/characters/' + $maxId + '/level-up') @{} $tokenA
Check 'TC-A22' 'max level' $r 409 'Nhân vật đã đạt cấp tối đa (100)'

Write-Output ('== RESULT errors=' + $script:errors + ' ==')
if ($script:errors -gt 0) { exit 1 }
exit 0
