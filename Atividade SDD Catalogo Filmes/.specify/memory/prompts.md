# Registro dos comandos e prompts utilizados no fluxo SDD

Este arquivo registra, em ordem, os comandos do GitHub Spec Kit e os prompts fornecidos em
cada etapa.

> Observação: na versão instalada da CLI (`specify-cli`, 2026-12), a opção `--ai` do
> enunciado foi substituída por `--integration`, e os comandos do agente passaram a se chamar
> `/speckit-constitution`, `/speckit-specify`, `/speckit-clarify`, `/speckit-plan`,
> `/speckit-tasks`, `/speckit-analyze` e `/speckit-implement` (com hífen). A tabela usa a
> nomenclatura do enunciado (`/speckit.xxx`).

| Etapa | Comando | Prompt / entrada | Artefato gerado |
|-------|---------|------------------|-----------------|
| 2 | `specify init --here --integration copilot --script ps` | — | `.specify/` (templates, scripts, workflows) e `.github/skills/speckit-*` |
| 3 | `/speckit.constitution` | Defina princípios de código simples, separação de responsabilidades, DDD, Repository Pattern, injeção de dependência, validação de regras de negócio, padronização HTTP e documentação. Não implemente funcionalidades fora do escopo. | `.specify/memory/constitution.md` |
| 4 | `/speckit.specify` | Desenvolva um sistema de gerenciamento de filmes de um catálogo. Considere todos os atributos, operações e regras de negócio da seção 3 deste enunciado (entidade Filme: Id, Titulo, Diretor, AnoLancamento, Disponivel; CRUD completo; título e diretor obrigatórios e sem apenas espaços; ano > 0 e <= ano atual; Id automático e imutável; sem duplicidade de título+diretor ignorando maiúsculas/minúsculas, inclusive na atualização; 404 para inexistente; 400 para inválido; 409 para duplicidade; 200 com lista vazia). Defina requisitos funcionais, histórias de usuário e critérios de aceitação. Não inclua avaliações, usuários ou autenticação. | `specs/001-catalogo-filmes/spec.md` |
| 5 | `/speckit.clarify` | Respostas às perguntas de ambiguidade (ver seção *Clarifications* do spec.md) | `spec.md` atualizado |
| 6 | `/speckit.plan` | Utilize .NET 10 e Controllers. Organize a solução nos quatro projetos definidos na seção 3.5, com DDD simplificado, DTOs e Repository Pattern. A interface fica no domínio e a implementação na infraestrutura. Utilize List<Filme> em memória, mantendo os dados entre requisições. Configure OpenAPI e os retornos HTTP do enunciado. Evite complexidade desnecessária. | `plan.md`, `research.md`, `data-model.md`, `contracts/`, `quickstart.md` |
| 7 | `/speckit.tasks` | — | `tasks.md` |
| 8 | `/speckit.analyze` | — | `analysis.md` + correções nos documentos |
| 9 | `/speckit.implement` | — | Solução `CatalogoFilmes.slnx` e os quatro projetos |
