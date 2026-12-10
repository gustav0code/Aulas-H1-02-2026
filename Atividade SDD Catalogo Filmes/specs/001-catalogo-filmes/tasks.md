# Tarefas: Catálogo de Filmes

**Entrada**: documentos em `specs/001-catalogo-filmes/`
**Pré-requisitos**: plan.md, spec.md, data-model.md, contracts/filmes-api.md

Formato: `[ID] [P?] [História] Descrição` — `[P]` = pode rodar em paralelo (arquivos
diferentes, sem dependência).

## Fase 1 — Setup (estrutura da solução)

- [x] T001 Criar a solução `CatalogoFilmes.slnx` na raiz
- [x] T002 [P] Criar projeto de biblioteca `CatalogoFilmes.Domain` (net10.0)
- [x] T003 [P] Criar projeto de biblioteca `CatalogoFilmes.Application` (net10.0)
- [x] T004 [P] Criar projeto de biblioteca `CatalogoFilmes.Infrastructure` (net10.0)
- [x] T005 [P] Criar projeto Web API `CatalogoFilmes.API` com Controllers (net10.0)
- [x] T006 Adicionar os quatro projetos à solução
- [x] T007 Configurar referências: Application→Domain, Infrastructure→Domain,
      API→Application, API→Infrastructure
- [x] T008 Remover arquivos de exemplo do template (WeatherForecast, Class1)

## Fase 2 — Fundação (Domain e Infrastructure; bloqueia as histórias)

- [x] T009 Criar `DomainException` em `CatalogoFilmes.Domain/Exceptions/DomainException.cs`
- [x] T010 Criar entidade `Filme` em `CatalogoFilmes.Domain/Entities/Filme.cs` com setters
      privados, validação de título/diretor (obrigatórios, sem só espaços, `Trim`), ano
      (> 0 e ≤ ano atual), método `Atualizar` e `DefinirId` de atribuição única
- [x] T011 Criar interface `IFilmeRepository` em
      `CatalogoFilmes.Domain/Repositories/IFilmeRepository.cs`
- [x] T012 Implementar `FilmeRepository` em
      `CatalogoFilmes.Infrastructure/Repositories/FilmeRepository.cs` com `List<Filme>`,
      `lock`, geração sequencial de id e cópias na leitura
- [x] T013 [P] Criar DTOs `CriarFilmeDto`, `AtualizarFilmeDto` e `FilmeDto` em
      `CatalogoFilmes.Application/DTOs/`
- [x] T014 [P] Criar `FilmeNaoEncontradoException` e `FilmeDuplicadoException` em
      `CatalogoFilmes.Application/Exceptions/`
- [x] T015 Criar interface `IFilmeService` em `CatalogoFilmes.Application/Services/`
- [x] T016 Criar `ExcecaoHandler` (`IExceptionHandler`) em
      `CatalogoFilmes.API/Handlers/ExcecaoHandler.cs` mapeando DomainException→400,
      FilmeNaoEncontradoException→404, FilmeDuplicadoException→409 em ProblemDetails
- [x] T017 Configurar `Program.cs`: Controllers, `AddProblemDetails`, `ExcecaoHandler`,
      `AddOpenApi`/`MapOpenApi`, DI de `IFilmeRepository` (Singleton) e `IFilmeService`
      (Scoped)

## Fase 3 — História 1: Cadastrar filme (P1)

- [x] T018 [US1] Implementar `FilmeService.Cadastrar` com verificação de duplicidade,
      verificação + gravação dentro do lock de escrita do serviço
- [x] T019 [US1] Implementar `POST /api/filmes` em `FilmesController` retornando 201 +
      `Location` (`CreatedAtAction`)

## Fase 4 — História 2: Listar filmes (P1)

- [x] T020 [US2] Implementar `FilmeService.Listar` (ordenado por id)
- [x] T021 [US2] Implementar `GET /api/filmes` (200, lista vazia quando não houver dados)

## Fase 5 — História 3: Consultar por id (P2)

- [x] T022 [US3] Implementar `FilmeService.ObterPorId` lançando 404 se inexistente
- [x] T023 [US3] Implementar `GET /api/filmes/{id:int}`

## Fase 6 — História 4: Atualizar filme (P2)

- [x] T024 [US4] Implementar `FilmeService.Atualizar` (404, validação, duplicidade
      ignorando o próprio id), dentro do lock de escrita
- [x] T025 [US4] Implementar `PUT /api/filmes/{id:int}` retornando 204

## Fase 7 — História 5: Excluir filme (P3)

- [x] T026 [US5] Implementar `FilmeService.Excluir` (404 se inexistente), dentro do lock
      de escrita
- [x] T027 [US5] Implementar `DELETE /api/filmes/{id:int}` retornando 204

## Fase 8 — Polimento e documentação

- [x] T028 [P] Criar `CatalogoFilmes.API/CatalogoFilmes.API.http` com o roteiro do quickstart
- [x] T029 [P] Documentar os endpoints com `ProducesResponseType` e comentários XML
- [x] T030 Fixar porta HTTP 5080 em `launchSettings.json`
- [x] T031 Executar `dotnet build` sem erros nem avisos
- [x] T032 Criar `scripts/verificar-api.ps1` que executa o roteiro do `quickstart.md`
      e confere os códigos HTTP; executar e registrar o resultado
- [x] T033 Criar `README.md` com instruções de execução
- [x] T034 Criar `respostas.md` com as questões teóricas e o relato final

## Dependências

- Fase 1 → Fase 2 → Fases 3–7 → Fase 8.
- T010 depende de T009; T012 depende de T010 e T011; T017 depende de T012, T015 e T016.
- As histórias 3–5 compartilham `FilmeService` e `FilmesController`, portanto são
  sequenciais entre si.
