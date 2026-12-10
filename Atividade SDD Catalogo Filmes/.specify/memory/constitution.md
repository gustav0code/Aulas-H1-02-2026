# Constituição do Projeto CatalogoFilmes

**Versão**: 1.0.0 | **Ratificada em**: 2026-12-10 | **Última alteração**: 2026-12-10

Este documento define os princípios inegociáveis que guiam a especificação, o planejamento
e a implementação do CatalogoFilmes. Qualquer artefato (spec, plan, tasks ou código) que
contrarie estes princípios deve ser corrigido antes de prosseguir.

## Princípios

### I. Código simples (KISS / YAGNI)
- O código DEVE ser o mais simples possível para atender aos requisitos.
- NÃO DEVEM ser adicionadas bibliotecas, camadas ou abstrações sem necessidade comprovada
  pela especificação (sem MediatR, AutoMapper, FluentValidation, Entity Framework etc.).
- Nomes de classes, métodos e propriedades DEVEM ser claros e em português, alinhados à
  linguagem do domínio (Filme, Titulo, Diretor, AnoLancamento, Disponivel).

### II. Separação de responsabilidades
- A solução DEVE ser organizada em quatro projetos: `CatalogoFilmes.Domain`,
  `CatalogoFilmes.Application`, `CatalogoFilmes.Infrastructure` e `CatalogoFilmes.API`.
- Cada camada só pode conhecer as camadas permitidas:
  - Domain → não depende de nenhum outro projeto.
  - Application → depende apenas de Domain.
  - Infrastructure → depende apenas de Domain.
  - API → depende de Application e Infrastructure (esta última apenas para registrar a
    implementação na injeção de dependência).
- Controllers NÃO DEVEM conter regras de negócio nem acessar o repositório diretamente.

### III. DDD simplificado
- A entidade `Filme` DEVE proteger seu próprio estado: setters privados, criação e
  alteração por meio de construtor/métodos que validam as invariantes.
- Regras de negócio intrínsecas à entidade (campos obrigatórios, faixa do ano) DEVEM ficar
  no domínio.
- Regras que dependem de outros registros (duplicidade) DEVEM ser coordenadas pelo serviço
  de aplicação usando o repositório.

### IV. Repository Pattern
- A interface `IFilmeRepository` DEVE ficar no domínio; sua implementação `FilmeRepository`
  DEVE ficar na infraestrutura.
- A persistência DEVE ser em memória (`List<Filme>`), sem banco de dados.
- Os dados DEVEM permanecer entre requisições (repositório registrado como Singleton) e o
  acesso concorrente à lista DEVE ser protegido (lock).

### V. Injeção de dependência
- Todas as dependências DEVEM ser recebidas via construtor e registradas no contêiner de DI
  do ASP.NET Core em `Program.cs`.
- Nenhuma classe deve instanciar manualmente serviços ou repositórios (`new`) fora da
  configuração de DI.

### VI. DTOs na fronteira
- A API NÃO DEVE expor nem receber a entidade de domínio diretamente.
- DEVEM existir DTOs de entrada (criação/atualização) e de saída (resposta), definidos na
  camada Application.

### VII. Validação de regras de negócio
- Toda entrada DEVE ser validada antes de alterar o estado do sistema.
- Violações de regra DEVEM ser sinalizadas com exceções específicas do domínio/aplicação
  e traduzidas para códigos HTTP em um único ponto da API.

### VIII. Padronização HTTP
- Os endpoints DEVEM seguir REST sob a rota `/api/filmes`.
- Códigos de sucesso: GET 200, POST 201 (com header `Location`), PUT 204, DELETE 204.
- Códigos de erro: 400 para dados inválidos, 404 para recurso inexistente, 409 para
  duplicidade.
- Erros DEVEM ser retornados no formato `ProblemDetails` (RFC 9457).

### IX. Documentação
- A API DEVE expor documento OpenAPI (`/openapi/v1.json`) em ambiente de desenvolvimento.
- O repositório DEVE conter README.md com instruções de execução e os artefatos do Spec Kit.

### X. Escopo controlado
- NÃO DEVEM ser implementadas funcionalidades fora da especificação: sem autenticação,
  usuários, avaliações, paginação, busca, interface gráfica ou banco de dados.

## Restrições técnicas
- Plataforma: .NET 10, ASP.NET Core Web API com Controllers.
- Controle de versão: Git, com commits que reflitam cada etapa do fluxo SDD.

## Governança
- Esta constituição prevalece sobre qualquer outro artefato do projeto.
- Alterações exigem atualização da versão (SemVer) e revisão dos artefatos dependentes
  (spec.md, plan.md, tasks.md).
- Toda revisão de código deve verificar a conformidade com os princípios acima.
