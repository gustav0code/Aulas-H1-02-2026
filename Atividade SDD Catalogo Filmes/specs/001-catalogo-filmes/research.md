# Pesquisa e decisões técnicas: Catálogo de Filmes

## D1 — Controllers em vez de Minimal APIs
- **Decisão**: usar `[ApiController]` com `ControllerBase`.
- **Motivo**: exigência do enunciado; `[ApiController]` já devolve 400 com
  `ValidationProblemDetails` para JSON malformado ou tipos inválidos.
- **Alternativa rejeitada**: Minimal APIs (fora do requisito).

## D2 — Persistência em memória
- **Decisão**: `List<Filme>` em `FilmeRepository`, registrado como Singleton, com `lock`.
- **Motivo**: o enunciado proíbe banco de dados/EF e exige que os dados persistam entre
  requisições. Scoped/Transient recriariam a lista a cada requisição.
- **Alternativa rejeitada**: `ConcurrentDictionary` — também funcionaria, mas o plano pede
  `List<Filme>` explicitamente.

## D3 — Geração do identificador
- **Decisão**: contador inteiro `_proximoId` no repositório, incrementado dentro do `lock`.
  O repositório atribui o id via `Filme.DefinirId`, que lança exceção se o id já tiver sido
  definido.
- **Motivo**: mantém o `Id` imutável depois de atribuído e evita reutilização de ids.

## D4 — Validação no domínio + exceções
- **Decisão**: a entidade valida suas invariantes e lança `DomainException`; o serviço lança
  `FilmeNaoEncontradoException` e `FilmeDuplicadoException`. Um `IExceptionHandler`
  (ASP.NET Core 8+) converte as exceções em `ProblemDetails`.
- **Motivo**: um único ponto de tradução HTTP; controllers ficam finos.
- **Alternativa rejeitada**: DataAnnotations nos DTOs — duplicaria a regra fora do domínio.

## D5 — OpenAPI
- **Decisão**: pacote `Microsoft.AspNetCore.OpenApi` (`AddOpenApi` + `MapOpenApi`),
  documento em `/openapi/v1.json` no ambiente Development.
- **Motivo**: suporte nativo do .NET 10, sem Swashbuckle.

## D6 — Comparação de duplicidade
- **Decisão**: `string.Equals(a, b, StringComparison.OrdinalIgnoreCase)` sobre os valores
  já aparados (`Trim`).
- **Motivo**: atende "ignorando maiúsculas e minúsculas" sem depender de cultura.

## D7 — Formato da solução
- **Decisão**: `dotnet new sln` do .NET 10 gera `CatalogoFilmes.slnx` (formato XML novo).
