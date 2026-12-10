# CatalogoFilmes — API REST com Spec-Driven Development

API REST em **.NET 10 / ASP.NET Core (Controllers)** para gerenciar os filmes de um catálogo,
desenvolvida com o fluxo SDD do **GitHub Spec Kit** (constitution → specify → clarify → plan →
tasks → analyze → implement).

## Pré-requisitos

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) (`dotnet --version` ≥ 10.0)
- Git

## Como executar

```bash
dotnet build
dotnet run --project CatalogoFilmes.API
```

A API sobe em **http://localhost:5080**.

| Recurso | URL |
|---------|-----|
| Endpoints | `http://localhost:5080/api/filmes` |
| Documento OpenAPI (Development) | `http://localhost:5080/openapi/v1.json` |

### Testando

- **Arquivo `.http`**: abra [`CatalogoFilmes.API/CatalogoFilmes.API.http`](CatalogoFilmes.API/CatalogoFilmes.API.http)
  no VS Code (extensão *REST Client*) ou no Visual Studio e execute as requisições.
- **Script automático** (com a API rodando em outro terminal):

  ```powershell
  powershell -ExecutionPolicy Bypass -File scripts/verificar-api.ps1
  ```

  Executa 26 verificações (CRUD, validações, duplicidade, 404, JSON inválido, OpenAPI).

## Endpoints

| Método | Endpoint | Sucesso | Erros |
|--------|----------|---------|-------|
| GET | `/api/filmes` | 200 OK (lista, `[]` se vazia) | — |
| GET | `/api/filmes/{id}` | 200 OK | 404 |
| POST | `/api/filmes` | 201 Created + `Location` | 400, 409 |
| PUT | `/api/filmes/{id}` | 204 No Content | 400, 404, 409 |
| DELETE | `/api/filmes/{id}` | 204 No Content | 404 |

Exemplo de corpo (POST/PUT):

```json
{ "titulo": "Cidade de Deus", "diretor": "Fernando Meirelles", "anoLancamento": 2002, "disponivel": true }
```

Erros são retornados como `application/problem+json` (ProblemDetails).

## Regras de negócio

- Título e diretor obrigatórios, sem conter apenas espaços (armazenados com `Trim`).
- Ano de lançamento > 0 e ≤ ano atual.
- Id gerado automaticamente (sequencial) e imutável — o PUT não recebe `id` no corpo.
- Não há dois filmes com o mesmo título e diretor (ignorando maiúsculas/minúsculas), inclusive na atualização.
- Dados em memória: persistem entre requisições e são perdidos ao reiniciar a aplicação.

## Arquitetura

```text
CatalogoFilmes.API ─────────► CatalogoFilmes.Application ──► CatalogoFilmes.Domain
        └────────────────────► CatalogoFilmes.Infrastructure ─────────┘
```

| Projeto | Conteúdo |
|---------|----------|
| `CatalogoFilmes.Domain` | Entidade `Filme` (regras/invariantes), `DomainException`, `IFilmeRepository` |
| `CatalogoFilmes.Application` | DTOs, `IFilmeService`/`FilmeService` (casos de uso, duplicidade, 404) |
| `CatalogoFilmes.Infrastructure` | `FilmeRepository` com `List<Filme>` em memória e `lock` |
| `CatalogoFilmes.API` | `FilmesController`, `ExcecaoHandler` (exceção → HTTP), DI e OpenAPI em `Program.cs` |

O repositório é registrado como **Singleton** (mesma lista em todas as requisições) e o
serviço como **Scoped**.

## Spec Kit

A estrutura foi inicializada com a CLI oficial:

```bash
uv tool install specify-cli --from git+https://github.com/github/spec-kit.git
specify init --here --integration copilot --script ps
```

Os comandos do agente (GitHub Copilot) ficam em `.github/skills/speckit-*`; os templates e
scripts em `.specify/`.

## Artefatos do Spec Kit

| Etapa | Arquivo |
|-------|---------|
| Constitution | [.specify/memory/constitution.md](.specify/memory/constitution.md) |
| Prompts usados | [.specify/memory/prompts.md](.specify/memory/prompts.md) |
| Specify + Clarify | [specs/001-catalogo-filmes/spec.md](specs/001-catalogo-filmes/spec.md) |
| Plan | [plan.md](specs/001-catalogo-filmes/plan.md), [research.md](specs/001-catalogo-filmes/research.md), [data-model.md](specs/001-catalogo-filmes/data-model.md), [contracts/](specs/001-catalogo-filmes/contracts/filmes-api.md), [quickstart.md](specs/001-catalogo-filmes/quickstart.md) |
| Tasks | [specs/001-catalogo-filmes/tasks.md](specs/001-catalogo-filmes/tasks.md) |
| Analyze | [specs/001-catalogo-filmes/analysis.md](specs/001-catalogo-filmes/analysis.md) |

O histórico de commits (`git log --oneline`) mostra cada etapa do fluxo.

Respostas teóricas: [respostas.md](respostas.md).
