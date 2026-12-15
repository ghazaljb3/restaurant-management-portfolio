[CmdletBinding()]
param(
    [Parameter(Mandatory = $true)][string]$OutputPath,
    [ValidateSet('Microsoft.ACE.OLEDB.12.0', 'Microsoft.ACE.OLEDB.16.0')]
    [string]$Provider = 'Microsoft.ACE.OLEDB.12.0'
)
$ErrorActionPreference = 'Stop'
$destination = [IO.Path]::GetFullPath($OutputPath)
if (Test-Path -LiteralPath $destination) { throw 'Choose a new output path. This script never overwrites an existing database.' }
if ([IO.Path]::GetExtension($destination) -ne '.mdb') { throw 'The output must have an .mdb extension.' }

# Create a completely new Jet 4-format database. Never copy or edit an old MDB:
# deleted Access records can remain in unallocated pages.
$engine = New-Object -ComObject DAO.DBEngine.120
$builder = New-Object System.Data.OleDb.OleDbConnectionStringBuilder
$builder.Provider = $Provider
$builder['Data Source'] = $destination
$database = $null
try { $database = $engine.CreateDatabase($destination, ';LANGID=0x0409;CP=1252;COUNTRY=0', 64) }
finally {
    if ($database) {
        $database.Close()
        [void][Runtime.InteropServices.Marshal]::FinalReleaseComObject($database)
    }
    [void][Runtime.InteropServices.Marshal]::FinalReleaseComObject($engine)
}

function Get-DemoHash([string]$Password) {
    $salt = New-Object byte[] 16
    $rng = [Security.Cryptography.RandomNumberGenerator]::Create()
    try { $rng.GetBytes($salt) } finally { $rng.Dispose() }
    $derive = New-Object Security.Cryptography.Rfc2898DeriveBytes($Password, $salt, 210000, [Security.Cryptography.HashAlgorithmName]::SHA256)
    try { return 'PBKDF2-SHA256$210000$' + [Convert]::ToBase64String($salt) + '$' + [Convert]::ToBase64String($derive.GetBytes(32)) }
    finally { $derive.Dispose() }
}

$connection = New-Object System.Data.OleDb.OleDbConnection($builder.ConnectionString)
function Invoke-DemoSql([string]$Sql, [object[]]$Values = @()) {
    $command = $connection.CreateCommand()
    try {
        $command.CommandText = $Sql
        foreach ($value in $Values) {
            $type = if ($value -is [int]) { [Data.OleDb.OleDbType]::Integer } elseif ($value -is [datetime]) { [Data.OleDb.OleDbType]::Date } else { [Data.OleDb.OleDbType]::VarWChar }
            $parameter = $command.Parameters.Add('p' + $command.Parameters.Count, $type)
            if ($type -eq [Data.OleDb.OleDbType]::VarWChar) { $parameter.Size = [Math]::Max(1, ([string]$value).Length) }
            $parameter.Value = $value
        }
        [void]$command.ExecuteNonQuery()
    } finally { $command.Dispose() }
}
try {
    $connection.Open()
    $schema = Get-Content -LiteralPath (Join-Path $PSScriptRoot 'demo-schema.sql') -Raw
    foreach ($statement in $schema.Split(';')) {
        if ($statement.Trim()) { Invoke-DemoSql $statement }
    }
    $birthday = [datetime]::new(2000, 1, 1)
    Invoke-DemoSql 'INSERT INTO [Admins] VALUES (?, ?, ?, ?, ?, ?)' @('Demo Manager', 'manager-demo', 1001, 30, (Get-DemoHash 'ManagerDemo!2022'), $birthday)
    Invoke-DemoSql 'INSERT INTO [Workers] VALUES (?, ?, ?, ?, ?, ?)' @('Demo Worker', 'worker-demo', 2001, 25, (Get-DemoHash 'WorkerDemo!2022'), $birthday)
    Invoke-DemoSql 'INSERT INTO [DeliveryMen] VALUES (?, ?, ?, ?, ?, ?)' @('Demo Courier', 'courier-demo', 3001, 25, (Get-DemoHash 'CourierDemo!2022'), $birthday)
    Invoke-DemoSql 'INSERT INTO [Customers] VALUES (?, ?, ?, ?, ?)' @('Demo Customer', 'customer-demo', 4001, (Get-DemoHash 'CustomerDemo!2022'), $birthday)
    Invoke-DemoSql 'INSERT INTO [Customers] VALUES (?, ?, ?, ?, ?)' @('Demo Guest', 'guest-demo', 4002, (Get-DemoHash 'GuestDemo!2022'), $birthday)
    Invoke-DemoSql 'INSERT INTO [Products] VALUES (?, ?, ?, ?)' @('Classic Burger', 'burger-demo', '650', 35)
    Invoke-DemoSql 'INSERT INTO [Products] VALUES (?, ?, ?, ?)' @('Garden Burger', 'garden-demo', '450', 30)
    Invoke-DemoSql 'INSERT INTO [Products] VALUES (?, ?, ?, ?)' @('Fries', 'fries-demo', '300', 12)
    Invoke-DemoSql 'INSERT INTO [Products] VALUES (?, ?, ?, ?)' @('Iced Tea', 'tea-demo', '120', 10)
    Invoke-DemoSql 'INSERT INTO [orders] ([id of worker], [id of customer], [id of delivery man], [price]) VALUES (?, ?, ?, ?)' @('worker-demo', 'customer-demo', 'courier-demo', 47)
    Invoke-DemoSql 'INSERT INTO [orders] ([id of worker], [id of customer], [id of delivery man], [price]) VALUES (?, ?, ?, ?)' @('worker-demo', 'guest-demo', 'courier-demo', 30)
    Invoke-DemoSql 'INSERT INTO [median (orders - products)] ([id of product], [id of order]) VALUES (?, ?)' @('burger-demo', 1)
    Invoke-DemoSql 'INSERT INTO [median (orders - products)] ([id of product], [id of order]) VALUES (?, ?)' @('fries-demo', 1)
    Invoke-DemoSql 'INSERT INTO [median (orders - products)] ([id of product], [id of order]) VALUES (?, ?)' @('garden-demo', 2)
    Invoke-DemoSql 'INSERT INTO [branches] VALUES (?, ?, ?)' @('branch-demo', 'manager-demo', 'Demo Central')
} finally { $connection.Dispose() }
Write-Output ('Created a fresh fictional demonstration database: ' + $destination)
