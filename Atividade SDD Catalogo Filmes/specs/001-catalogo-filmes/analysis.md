# Relatório de análise (`/speckit.analyze`)

**Artefatos analisados**: `constitution.md`, `spec.md`, `plan.md`, `data-model.md`,
`contracts/filmes-api.md`, `tasks.md`
**Data**: 2026-12-10

## Achados

| ID | Categoria | Severidade | Local | Descrição | Correção aplicada |
|----|-----------|-----------|-------|-----------|-------------------|
| A1 | Ambiguidade | Média | spec.md › Clarifications | A resposta sobre `Disponivel` dizia que o campo era "obrigatório" no PUT e ao mesmo tempo que assumia `true` se omitido — contraditório. | Texto reescrito: o campo é opcional nos dois DTOs, com padrão `true`. |
| A2 | Lacuna de cobertura | Média | spec.md › Casos de borda | "Identificadores negativos ou zero na rota" estava listado sem resultado esperado. | Definido: tratado como inexistente → 404. |
| A3 | Lacuna de cobertura | Média | spec.md › Requisitos | JSON malformado/corpo ausente aparecia só no contrato, sem requisito funcional correspondente. | Adicionado **RF-016** (400 para corpo ausente/malformado ou tipos inválidos). |
| A4 | Inconsistência plano × tarefas | Alta | plan.md › Concorrência × tasks.md T018/T024/T026 | O plano exige que verificação de duplicidade + gravação sejam atômicas (lock no serviço), mas nenhuma tarefa mencionava isso. | T018, T024 e T026 passaram a citar o lock de escrita. |
| A5 | Subespecificação | Baixa | tasks.md T032 | O plano cita "script de verificação", mas nenhuma tarefa o cria. | T032 detalhado: roteiro executado via script PowerShell `scripts/verificar-api.ps1`. |
| A6 | Constituição | — | Todos | Nenhuma violação dos princípios I–X encontrada (dependências entre projetos, DTOs, DI, escopo). | — |

## Cobertura requisitos → tarefas

| Requisito | Tarefas |
|-----------|---------|
| RF-001 Cadastrar | T010, T018, T019 |
| RF-002 Id automático | T012 |
| RF-003 Listar / lista vazia | T020, T021 |
| RF-004 Consultar | T022, T023 |
| RF-005 Atualizar | T024, T025 |
| RF-006 Excluir | T026, T027 |
| RF-007 Id imutável | T010 (`DefinirId`), T013 (`AtualizarFilmeDto` sem Id) |
| RF-008 Título/diretor obrigatórios | T010 |
| RF-009 Faixa do ano | T010 |
| RF-010 Duplicidade | T011, T012, T018, T024 |
| RF-011 Dados entre requisições | T012, T017 (Singleton) |
| RF-012 Códigos de erro / ProblemDetails | T014, T016, T017 |
| RF-013 Trim | T010 |
| RF-014 Ids sequenciais | T012 |
| RF-015 Ordenação | T020 |
| RF-016 Corpo inválido → 400 | T017 (`[ApiController]`) |
| CS-004 OpenAPI | T017, T029 |

**Requisitos sem tarefa**: 0 · **Tarefas sem requisito**: 0 (T028–T034 são de
documentação/verificação exigidas pela constituição, princípio IX).

## Conclusão

Após as correções A1–A5, os artefatos estão consistentes e a implementação pode começar
(`/speckit.implement`).
