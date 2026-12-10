# Contrato da API: `/api/filmes`

Formato: JSON (`application/json`), nomes de propriedades em camelCase.
Erros: `application/problem+json` (ProblemDetails).

## GET `/api/filmes`
- **200 OK** — `FilmeDto[]` ordenado por `id` (lista vazia `[]` quando não há filmes).

## GET `/api/filmes/{id}`
- **200 OK** — `FilmeDto`
- **404 Not Found** — filme inexistente.

## POST `/api/filmes`
Corpo (`CriarFilmeDto`):
```json
{ "titulo": "Cidade de Deus", "diretor": "Fernando Meirelles", "anoLancamento": 2002, "disponivel": true }
```
- **201 Created** — `FilmeDto`; header `Location: /api/filmes/{id}`.
- **400 Bad Request** — título/diretor vazios ou só espaços; ano ≤ 0 ou > ano atual; JSON inválido.
- **409 Conflict** — já existe filme com o mesmo título e diretor (case-insensitive).

## PUT `/api/filmes/{id}`
Corpo (`AtualizarFilmeDto`): mesmos campos do POST, sem `id`.
- **204 No Content**
- **400 Bad Request** — dados inválidos.
- **404 Not Found** — filme inexistente.
- **409 Conflict** — outro filme já possui o mesmo título e diretor.

## DELETE `/api/filmes/{id}`
- **204 No Content**
- **404 Not Found** — filme inexistente.

## Exemplo de erro
```json
{
  "type": "https://tools.ietf.org/html/rfc9110#section-15.5.10",
  "title": "Filme duplicado",
  "status": 409,
  "detail": "Já existe um filme com o título 'Cidade de Deus' e diretor 'Fernando Meirelles'."
}
```
