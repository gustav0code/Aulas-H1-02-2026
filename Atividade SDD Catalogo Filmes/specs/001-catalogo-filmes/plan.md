# Plano de Implementação: Catálogo de Filmes

**Branch**: `001-catalogo-filmes` | **Data**: 2026-12-10 | **Spec**: [spec.md](./spec.md)
**Entrada**: especificação da funcionalidade em `specs/001-catalogo-filmes/spec.md`

## Resumo

API REST para gerenciar os filmes de um catálogo (CRUD completo da entidade `Filme`), em
.NET 10 com Controllers, organizada em quatro projetos segundo um DDD simplificado, com
Repository Pattern, DTOs, injeção de dependência e persistência em memória (`List<Filme>`)
mantida entre requisições por um repositório Singleton thread-safe.

## Contexto técnico

| Item | Decisão |
|------|---------|
| Linguagem/Versão | C# 14 / .NET 10 (`net10.0`) |
| Framework | ASP.NET Core Web API com Controllers |
| Dependências | `Microsoft.AspNetCore.OpenApi` (geração do documento OpenAPI) — nenhuma outra |
| Armazenamento | Em memória: `List<Filme>` dentro de `FilmeRepository` (Singleton + `lock`) |
| Testes | Testes manuais/automatizados via arquivo `CatalogoFilmes.API.http` e script de verificação |
| Plataforma alvo | Qualquer SO com .NET 10 SDK |
| Tipo de projeto | Web API (backend apenas) |
| Restrições | Sem banco de dados, Entity Framework, autenticação ou interface gráfica |
| Escala | Uso didático; um único processo |

## Verificação da Constituição

| Princípio | Como o plano atende | Status |
|-----------|---------------------|--------|
| I. Código simples | Sem bibliotecas extras; uma entidade, um serviço, um repositório, um controller | ✅ |
| II. Separação de responsabilidades | Quatro projetos com referências unidirecionais (ver abaixo) | ✅ |
| III. DDD simplificado | `Filme` com setters privados e validação no construtor/`Atualizar` | ✅ |
| IV. Repository Pattern | `IFilmeRepository` no Domain; `FilmeRepository` na Infrastructure | ✅ |
| V. Injeção de dependência | Registro em `Program.cs`; dependências via construtor | ✅ |
| VI. DTOs | `CriarFilmeDto`, `AtualizarFilmeDto`, `FilmeDto` na Application | ✅ |
| VII. Validação | Exceções específicas traduzidas em um único `IExceptionHandler` | ✅ |
| VIII. Padronização HTTP | 200/201/204 e 400/404/409 com `ProblemDetails` | ✅ |
| IX. Documentação | `AddOpenApi`/`MapOpenApi` + README | ✅ |
| X. Escopo | Somente o CRUD especificado | ✅ |

## Estrutura do projeto

### Documentação (desta funcionalidade)

```text
specs/001-catalogo-filmes/
├── spec.md          # /speckit.specify + /speckit.clarify
├── plan.md          # este arquivo (/speckit.plan)
├── research.md      # decisões técnicas (/speckit.plan)
├── data-model.md    # modelo de dados (/speckit.plan)
├── quickstart.md    # roteiro de validação (/speckit.plan)
├── contracts/
│   └── filmes-api.md
├── tasks.md         # /speckit.tasks
└── analysis.md      # /speckit.analyze
```

### Código-fonte (raiz do repositório)

```text
CatalogoFilmes.slnx
CatalogoFilmes.Domain/
├── Entities/Filme.cs
├── Exceptions/DomainException.cs
└── Repositories/IFilmeRepository.cs
CatalogoFilmes.Application/
├── DTOs/CriarFilmeDto.cs
├── DTOs/AtualizarFilmeDto.cs
├── DTOs/FilmeDto.cs
├── Exceptions/FilmeNaoEncontradoException.cs
├── Exceptions/FilmeDuplicadoException.cs
├── Services/IFilmeService.cs
└── Services/FilmeService.cs
CatalogoFilmes.Infrastructure/
└── Repositories/FilmeRepository.cs
CatalogoFilmes.API/
├── Controllers/FilmesController.cs
├── Handlers/ExcecaoHandler.cs
├── Program.cs
└── CatalogoFilmes.API.http
```

**Decisão de estrutura**: os quatro projetos ficam na raiz, para que o comando do
enunciado `dotnet run --project CatalogoFilmes.API` funcione sem ajustes.

### Dependências entre projetos

```text
CatalogoFilmes.API ──────────► CatalogoFilmes.Application ──► CatalogoFilmes.Domain
        │                                                          ▲
        └──────────────────► CatalogoFilmes.Infrastructure ────────┘
```

- `Domain`: nenhuma referência.
- `Application` → `Domain`.
- `Infrastructure` → `Domain`.
- `API` → `Application` e `Infrastructure` (esta apenas para registrar
  `IFilmeRepository → FilmeRepository` no contêiner de DI).

## Fluxo de uma requisição

```text
HTTP → FilmesController → IFilmeService (FilmeService) → Filme (regras) + IFilmeRepository
     ← DTO / código HTTP ← exceções → ExcecaoHandler → ProblemDetails (400/404/409)
```

## Mapeamento regra → camada

| Regra | Onde |
|-------|------|
| Título/diretor obrigatórios, sem apenas espaços, com `Trim` | `Filme` (Domain) |
| Ano > 0 e ≤ ano atual | `Filme` (Domain) |
| Id gerado e imutável | `FilmeRepository` gera; `Filme.Id` tem setter privado e `DefinirId` só aceita uma vez |
| Duplicidade título+diretor (case-insensitive), inclusive em update | `FilmeService` via `IFilmeRepository.ExisteComTituloEDiretor(..., idIgnorado)` |
| 404 para inexistente | `FilmeService` lança `FilmeNaoEncontradoException` |
| Tradução exceção → HTTP | `ExcecaoHandler` (API) |
| Lista vazia → 200 `[]` | Comportamento natural do `GET` |

## Concorrência

- `FilmeRepository` é registrado como **Singleton** e protege a lista com `lock`; as
  consultas retornam cópias da lista (`ToList()`), nunca a lista interna.
- A verificação de duplicidade seguida da gravação precisa ser atômica; o `FilmeService`
  serializa as operações de escrita (cadastrar/atualizar/excluir) com um `Lock` estático,
  evitando que duas requisições simultâneas gravem o mesmo título+diretor.

## Rastreamento de complexidade

Nenhuma violação da constituição a justificar.
