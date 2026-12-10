# Especificação da Funcionalidade: Catálogo de Filmes

**Branch da funcionalidade**: `001-catalogo-filmes`
**Criada em**: 2026-12-10
**Status**: Clarificada
**Entrada**: "Desenvolva um sistema de gerenciamento de filmes de um catálogo. Considere todos
os atributos, operações e regras de negócio da seção 3 do enunciado. Defina requisitos
funcionais, histórias de usuário e critérios de aceitação. Não inclua avaliações, usuários ou
autenticação."

## Clarifications

### Sessão 2026-12-10 (`/speckit.clarify`)

- P: Espaços no início/fim de Titulo e Diretor devem ser mantidos? → R: Não. Os valores são
  armazenados sem espaços nas extremidades (`Trim`), e a comparação de duplicidade usa os
  valores já aparados.
- P: Qual é o "ano atual" usado na validação? → R: O ano da data corrente do servidor no
  momento da requisição (`DateTime.Now.Year`); o próprio ano atual é válido.
- P: Existe limite máximo de tamanho para Titulo e Diretor? → R: Não; o enunciado não
  define limite e a constituição proíbe regras fora do escopo.
- P: O PUT exige todos os campos ou permite atualização parcial? → R: Exige todos os campos
  (substituição completa, semântica REST do PUT). O `id` vem somente da rota; não existe
  campo `id` no corpo, garantindo que o identificador não seja alterado.
- P: Se `Disponivel` não for informado, qual o valor padrão? → R: `true`. O campo é
  opcional tanto no cadastro quanto na atualização; se omitido no JSON, assume `true`.
  (Corrigido após `/speckit.analyze`, achado A1.)
- P: Como os identificadores são gerados? → R: Inteiro sequencial iniciando em 1,
  incrementado a cada cadastro; ids de filmes excluídos não são reutilizados.
- P: A listagem possui ordenação? → R: Sim, por `Id` crescente (ordem de cadastro).
- P: Qual formato das mensagens de erro? → R: `ProblemDetails` (RFC 9457) com `title`,
  `status` e `detail` descrevendo a regra violada; para 400 de validação, o campo `errors`
  lista os campos inválidos.
- P: O catálogo inicia com filmes de exemplo? → R: Não, inicia vazio.

## Cenários de usuário e testes *(obrigatório)*

### História de usuário 1 — Cadastrar filme (Prioridade: P1)

Como responsável pelo catálogo, quero cadastrar um novo filme informando título, diretor,
ano de lançamento e disponibilidade, para que ele passe a fazer parte do catálogo.

**Por que esta prioridade**: sem cadastro não existe catálogo; é a base das demais operações.

**Teste independente**: enviar um POST com dados válidos e verificar o retorno 201 com o
filme criado e seu identificador gerado.

**Critérios de aceitação**:

1. **Dado** dados válidos, **quando** o filme é cadastrado, **então** o sistema retorna
   201 Created, o header `Location` aponta para `/api/filmes/{id}` e o corpo contém o filme
   com `id` gerado automaticamente.
2. **Dado** título ou diretor vazio, nulo ou com apenas espaços, **quando** o cadastro é
   solicitado, **então** o sistema retorna 400 Bad Request e nada é gravado.
3. **Dado** ano de lançamento menor ou igual a zero, ou maior que o ano atual, **quando** o
   cadastro é solicitado, **então** o sistema retorna 400 Bad Request.
4. **Dado** que já existe um filme com o mesmo título e diretor (ignorando maiúsculas e
   minúsculas), **quando** o cadastro é solicitado, **então** o sistema retorna 409 Conflict.
5. **Dado** que o cliente envia um `id` no corpo, **quando** o filme é cadastrado,
   **então** o valor é ignorado e o sistema gera o identificador.

---

### História de usuário 2 — Listar filmes (Prioridade: P1)

Como responsável pelo catálogo, quero listar todos os filmes cadastrados para ter uma visão
geral do catálogo.

**Teste independente**: GET em `/api/filmes` com e sem registros.

**Critérios de aceitação**:

1. **Dado** filmes cadastrados, **quando** a listagem é solicitada, **então** o sistema
   retorna 200 OK com todos os filmes.
2. **Dado** nenhum filme cadastrado, **quando** a listagem é solicitada, **então** o sistema
   retorna 200 OK com uma lista vazia (`[]`).

---

### História de usuário 3 — Consultar filme por identificador (Prioridade: P2)

Como responsável pelo catálogo, quero consultar um filme pelo identificador para ver seus
dados.

**Critérios de aceitação**:

1. **Dado** um identificador existente, **quando** a consulta é feita, **então** o sistema
   retorna 200 OK com os dados do filme.
2. **Dado** um identificador inexistente, **quando** a consulta é feita, **então** o sistema
   retorna 404 Not Found.

---

### História de usuário 4 — Atualizar filme (Prioridade: P2)

Como responsável pelo catálogo, quero atualizar os dados de um filme (inclusive a
disponibilidade) para manter o catálogo correto.

**Critérios de aceitação**:

1. **Dado** um filme existente e dados válidos, **quando** a atualização é solicitada,
   **então** o sistema retorna 204 No Content e os novos dados passam a ser retornados nas
   consultas.
2. **Dado** um identificador inexistente, **quando** a atualização é solicitada, **então** o
   sistema retorna 404 Not Found.
3. **Dado** dados inválidos (mesmas regras do cadastro), **quando** a atualização é
   solicitada, **então** o sistema retorna 400 Bad Request e o filme permanece inalterado.
4. **Dado** que outro filme já possui o mesmo título e diretor (ignorando maiúsculas e
   minúsculas), **quando** a atualização é solicitada, **então** o sistema retorna
   409 Conflict.
5. **Dado** que a atualização mantém o título e diretor do próprio filme, **quando** é
   solicitada, **então** não é considerada duplicidade (204).
6. O identificador do filme nunca é alterado pela atualização.

---

### História de usuário 5 — Excluir filme (Prioridade: P3)

Como responsável pelo catálogo, quero excluir um filme que não faz mais parte do catálogo.

**Critérios de aceitação**:

1. **Dado** um identificador existente, **quando** a exclusão é solicitada, **então** o
   sistema retorna 204 No Content e o filme não aparece mais na listagem.
2. **Dado** um identificador inexistente, **quando** a exclusão é solicitada, **então** o
   sistema retorna 404 Not Found.

---

### Casos de borda

- Título/diretor com espaços nas extremidades (ex.: `"  Matrix  "`).
- Ano de lançamento exatamente igual ao ano atual (válido) e ao ano atual + 1 (inválido).
- Corpo da requisição ausente ou JSON malformado → 400 (RF-016).
- Requisições simultâneas de cadastro com o mesmo título/diretor → apenas uma é aceita; as
  demais recebem 409.
- Identificadores negativos ou zero na rota → tratados como inexistentes (404).

## Requisitos *(obrigatório)*

### Requisitos funcionais

- **RF-001**: O sistema DEVE permitir cadastrar filmes com Titulo, Diretor, AnoLancamento e
  Disponivel.
- **RF-002**: O sistema DEVE gerar automaticamente o identificador (`Id`) de cada filme.
- **RF-003**: O sistema DEVE permitir listar todos os filmes, retornando lista vazia quando
  não houver registros.
- **RF-004**: O sistema DEVE permitir consultar um filme pelo identificador.
- **RF-005**: O sistema DEVE permitir atualizar Titulo, Diretor, AnoLancamento e Disponivel
  de um filme existente.
- **RF-006**: O sistema DEVE permitir excluir um filme existente.
- **RF-007**: O sistema NÃO DEVE permitir alterar o identificador de um filme.
- **RF-008**: Titulo e Diretor DEVEM ser obrigatórios e não podem conter apenas espaços.
- **RF-009**: AnoLancamento DEVE ser maior que zero e não superior ao ano atual.
- **RF-010**: O sistema NÃO DEVE permitir dois filmes com o mesmo Titulo e Diretor,
  ignorando maiúsculas e minúsculas, tanto no cadastro quanto na atualização de outro filme.
- **RF-011**: Os dados DEVEM permanecer entre requisições enquanto a aplicação estiver em
  execução, podendo ser perdidos ao reiniciá-la.
- **RF-012**: Respostas de erro: 400 (dados inválidos), 404 (filme inexistente),
  409 (duplicidade), no formato `ProblemDetails`.
- **RF-013**: Titulo e Diretor DEVEM ser armazenados sem espaços nas extremidades.
- **RF-014**: Identificadores DEVEM ser sequenciais a partir de 1 e não reutilizados.
- **RF-015**: A listagem DEVE ser ordenada por `Id` crescente.
- **RF-016**: Corpo ausente, JSON malformado ou com tipos inválidos DEVE retornar
  400 Bad Request.

### Fora do escopo

- Avaliações, usuários, autenticação/autorização, interface gráfica, banco de dados,
  paginação, filtros e busca.

### Entidades principais

- **Filme**: item do catálogo. Atributos: `Id` (int, identificador único), `Titulo`
  (string), `Diretor` (string), `AnoLancamento` (int), `Disponivel` (bool).

## Critérios de sucesso *(obrigatório)*

- **CS-001**: Todas as cinco operações (cadastrar, listar, consultar, atualizar, excluir)
  retornam os códigos HTTP de sucesso definidos (200, 200, 201, 204, 204).
- **CS-002**: 100% das violações de regra de negócio retornam o código de erro definido
  (400, 404 ou 409) sem alterar o estado do catálogo.
- **CS-003**: Um filme cadastrado continua disponível em requisições seguintes enquanto a
  aplicação estiver em execução.
- **CS-004**: A API é documentada por um documento OpenAPI acessível em desenvolvimento.
