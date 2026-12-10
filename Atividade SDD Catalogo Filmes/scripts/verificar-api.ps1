# Executa o roteiro de verificação do quickstart.md contra a API em execução.
# Uso: dotnet run --project CatalogoFilmes.API   (em outro terminal)
#      powershell -ExecutionPolicy Bypass -File scripts/verificar-api.ps1
param([string]$BaseUrl = "http://localhost:5080")

$ErrorActionPreference = "Stop"
$script:falhas = 0
$anoAtual = (Get-Date).Year

function Testar([string]$descricao, [string]$metodo, [string]$rota, $corpo, [int]$esperado) {
    $params = @{ Uri = "$BaseUrl$rota"; Method = $metodo; UseBasicParsing = $true }
    if ($null -ne $corpo) {
        $params.Body = [System.Text.Encoding]::UTF8.GetBytes(($corpo | ConvertTo-Json -Compress))
        $params.ContentType = "application/json; charset=utf-8"
    }
    try {
        $resp = Invoke-WebRequest @params
        $status = [int]$resp.StatusCode
        $conteudo = $resp.Content
    } catch [System.Net.WebException] {
        $status = [int]$_.Exception.Response.StatusCode
        $leitor = New-Object System.IO.StreamReader($_.Exception.Response.GetResponseStream())
        $conteudo = $leitor.ReadToEnd()
    }
    $ok = $status -eq $esperado
    if (-not $ok) { $script:falhas++ }
    $marca = if ($ok) { "OK  " } else { "FAIL" }
    Write-Host ("[{0}] {1,-6} {2,-22} esperado {3} obtido {4}  {5}" -f $marca, $metodo, $rota, $esperado, $status, $descricao)
    return $conteudo
}

$filme1 = @{ titulo = "Cidade de Deus"; diretor = "Fernando Meirelles"; anoLancamento = 2002; disponivel = $true }
$filme2 = @{ titulo = "  Central do Brasil  "; diretor = "Walter Salles"; anoLancamento = 1998 }

$lista = Testar "lista vazia" GET "/api/filmes" $null 200
if ($lista.Trim() -ne "[]") { Write-Host "      -> corpo esperado [] mas veio $lista"; $script:falhas++ }

$criado = Testar "cadastro válido" POST "/api/filmes" $filme1 201 | ConvertFrom-Json
$criado2 = Testar "cadastro com espaços nas pontas" POST "/api/filmes" $filme2 201 | ConvertFrom-Json
if ($criado2.titulo -ne "Central do Brasil") { Write-Host "      -> Trim não aplicado: '$($criado2.titulo)'"; $script:falhas++ }
if ($criado2.disponivel -ne $true) { Write-Host "      -> Disponivel padrão deveria ser true"; $script:falhas++ }

Testar "duplicado (maiúsc./minúsc.)" POST "/api/filmes" @{ titulo = "CIDADE DE DEUS"; diretor = "fernando meirelles"; anoLancamento = 2002 } 409 | Out-Null
Testar "título só espaços" POST "/api/filmes" @{ titulo = "   "; diretor = "X"; anoLancamento = 2000 } 400 | Out-Null
Testar "diretor ausente" POST "/api/filmes" @{ titulo = "Sem diretor"; anoLancamento = 2000 } 400 | Out-Null
Testar "ano zero" POST "/api/filmes" @{ titulo = "A"; diretor = "B"; anoLancamento = 0 } 400 | Out-Null
Testar "ano = atual + 1" POST "/api/filmes" @{ titulo = "A"; diretor = "B"; anoLancamento = $anoAtual + 1 } 400 | Out-Null
Testar "ano = atual (válido)" POST "/api/filmes" @{ titulo = "Filme Recente"; diretor = "B"; anoLancamento = $anoAtual } 201 | Out-Null
Testar "id no corpo é ignorado" POST "/api/filmes" @{ id = 999; titulo = "Com Id"; diretor = "C"; anoLancamento = 2010 } 201 | Out-Null
Testar "id 999 não foi criado" GET "/api/filmes/999" $null 404 | Out-Null

Testar "consulta existente" GET "/api/filmes/$($criado.id)" $null 200 | Out-Null
Testar "consulta id 0" GET "/api/filmes/0" $null 404 | Out-Null

Testar "atualização válida" PUT "/api/filmes/$($criado.id)" @{ titulo = "Cidade de Deus"; diretor = "Fernando Meirelles"; anoLancamento = 2002; disponivel = $false } 204 | Out-Null
$atual = Testar "dados atualizados" GET "/api/filmes/$($criado.id)" $null 200 | ConvertFrom-Json
if ($atual.disponivel -ne $false) { Write-Host "      -> atualização não persistiu"; $script:falhas++ }

Testar "atualizar p/ duplicado de outro" PUT "/api/filmes/$($criado.id)" @{ titulo = "central do brasil"; diretor = "WALTER SALLES"; anoLancamento = 1998; disponivel = $true } 409 | Out-Null
Testar "atualizar com dados inválidos" PUT "/api/filmes/$($criado.id)" @{ titulo = ""; diretor = "X"; anoLancamento = 2000; disponivel = $true } 400 | Out-Null
$inalterado = Testar "filme inalterado após erros" GET "/api/filmes/$($criado.id)" $null 200 | ConvertFrom-Json
if ($inalterado.titulo -ne "Cidade de Deus") { Write-Host "      -> filme alterado indevidamente"; $script:falhas++ }
Testar "atualizar inexistente" PUT "/api/filmes/999" @{ titulo = "Q"; diretor = "Q"; anoLancamento = 2000; disponivel = $true } 404 | Out-Null

foreach ($caso in @(@{ d = "JSON malformado"; b = "{ invalido" }, @{ d = "corpo vazio"; b = "" }, @{ d = "ano com tipo inválido"; b = '{"titulo":"A","diretor":"B","anoLancamento":"abc"}' })) {
    try {
        Invoke-WebRequest -Uri "$BaseUrl/api/filmes" -Method POST -Body $caso.b -ContentType "application/json" -UseBasicParsing | Out-Null
        $s = 201
    } catch [System.Net.WebException] {
        $s = [int]$_.Exception.Response.StatusCode
    }
    $m = if ($s -eq 400) { "OK  " } else { $script:falhas++; "FAIL" }
    Write-Host ("[{0}] {1,-6} {2,-22} esperado {3} obtido {4}  {5}" -f $m, "POST", "/api/filmes", 400, $s, $caso.d)
}

Testar "exclusão" DELETE "/api/filmes/$($criado.id)" $null 204 | Out-Null
Testar "exclusão repetida" DELETE "/api/filmes/$($criado.id)" $null 404 | Out-Null
$restantes = Testar "listagem após exclusão" GET "/api/filmes" $null 200 | ConvertFrom-Json
if (@($restantes).Count -ne 3) { Write-Host "      -> esperado 3 filmes, obtido $(@($restantes).Count)"; $script:falhas++ }

Testar "documento OpenAPI" GET "/openapi/v1.json" $null 200 | Out-Null

Write-Host ""
if ($script:falhas -eq 0) { Write-Host "Todas as verificações passaram." } else { Write-Host "$($script:falhas) verificação(ões) falharam."; exit 1 }
