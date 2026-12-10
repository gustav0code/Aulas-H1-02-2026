# Quickstart: validação do Catálogo de Filmes

1. `dotnet build`
2. `dotnet run --project CatalogoFilmes.API` (porta HTTP padrão: `http://localhost:5080`)
3. Abra `CatalogoFilmes.API/CatalogoFilmes.API.http` no VS Code (extensão REST Client) ou
   Visual Studio e execute as requisições em ordem.

## Roteiro de verificação

| # | Requisição | Esperado |
|---|-----------|----------|
| 1 | `GET /api/filmes` (catálogo vazio) | 200 `[]` |
| 2 | `POST` filme válido | 201 + `Location` + `id = 1` |
| 3 | `POST` mesmo título/diretor em maiúsculas | 409 |
| 4 | `POST` com título `"   "` | 400 |
| 5 | `POST` com ano `0` | 400 |
| 6 | `POST` com ano = ano atual + 1 | 400 |
| 7 | `GET /api/filmes/1` | 200 |
| 8 | `GET /api/filmes/999` | 404 |
| 9 | `PUT /api/filmes/1` dados válidos | 204 |
| 10 | `PUT /api/filmes/1` com título+diretor de outro filme | 409 |
| 11 | `PUT /api/filmes/999` | 404 |
| 12 | `DELETE /api/filmes/1` | 204 |
| 13 | `DELETE /api/filmes/1` novamente | 404 |
| 14 | `GET /openapi/v1.json` | 200 (documento OpenAPI) |
