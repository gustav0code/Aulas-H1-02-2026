# Respostas — Atividade SDD (Catálogo de Filmes)

Aluno(s): Gustavo Ferreira Santos 049854

---

## Questão 1 — Conceitos de SDD

**Spec-Driven Development (SDD)**, ou desenvolvimento orientado por especificações, é uma
forma de desenvolver software em que a **especificação é o artefato principal** e o código é
uma consequência dela. Antes de pedir qualquer código à IA, o desenvolvedor escreve (com
ajuda da própria IA) documentos que dizem *o que* o sistema deve fazer, *por que* e *com
quais restrições*: princípios do projeto, requisitos, histórias de usuário, critérios de
aceitação, plano técnico e lista de tarefas. A IA então implementa seguindo esses
documentos, que ficam versionados junto com o código.

**Principais características**

- A especificação vem antes do código e é a "fonte da verdade"; se o requisito muda, muda-se
  primeiro a especificação.
- O processo é dividido em etapas (princípios → requisitos → plano → tarefas →
  implementação), cada uma revisada por uma pessoa antes de seguir.
- Separa o **o quê** (spec, sem detalhes de tecnologia) do **como** (plano técnico).
- Os documentos são arquivos Markdown no repositório, então ficam no Git, podem ser
  revisados e servem de contexto permanente para a IA.
- Critérios de aceitação verificáveis permitem conferir se o código gerado está certo.

**Diferença para o desenvolvimento só com prompts ("vibe coding")**

Com apenas prompts, o desenvolvedor escreve um pedido curto ("faça uma API de filmes") e a
IA preenche sozinha tudo o que não foi dito: escolhe a arquitetura, inventa regras, decide os
códigos HTTP. O contexto fica perdido no histórico do chat, cada novo prompt pode contradizer
o anterior e é difícil saber se o resultado está completo, porque não existe uma referência
para comparar. No SDD as decisões são tomadas explicitamente pelo desenvolvedor, registradas
e reaproveitadas em todas as etapas, e a IA trabalha dentro de limites definidos.

**Duas vantagens do SDD**

1. **Previsibilidade e qualidade do código gerado**: como requisitos, regras de negócio e
   arquitetura estão escritos, a IA tem menos espaço para "inventar" e o resultado pode ser
   conferido contra os critérios de aceitação (nesta atividade, cada código HTTP do
   enunciado virou um critério testado).
2. **Rastreabilidade e manutenção**: cada trecho de código pode ser ligado a uma tarefa, que
   está ligada a um requisito. A documentação fica sempre atualizada porque é ela que gera o
   código, o que facilita o trabalho em equipe, a revisão e futuras alterações.

---

## Questão 2 — GitHub Spec Kit

O GitHub Spec Kit é um kit de ferramentas (CLI `specify` + comandos para agentes de IA como
o Copilot) que organiza o SDD em etapas. A finalidade de cada uma:

| Etapa | Comando | Finalidade |
|-------|---------|-----------|
| **Constitution** | `/speckit.constitution` | Define os **princípios inegociáveis** do projeto (padrões de código, arquitetura, testes, padronização HTTP, o que está fora do escopo). Gera `.specify/memory/constitution.md`, consultado por todas as etapas seguintes. |
| **Specify** | `/speckit.specify` | Descreve **o que** será construído e **por quê**, sem falar de tecnologia: histórias de usuário, requisitos funcionais, regras, casos de borda e critérios de aceitação. Gera `specs/<feature>/spec.md`. |
| **Plan** | `/speckit.plan` | Define **como** construir: linguagem, framework, estrutura de projetos, modelo de dados, contratos da API e decisões técnicas, verificando se o plano respeita a constituição. Gera `plan.md`, `data-model.md`, `contracts/`, `research.md`, `quickstart.md`. |
| **Tasks** | `/speckit.tasks` | Quebra o plano em **tarefas pequenas, ordenadas e rastreáveis**, agrupadas por história de usuário, indicando dependências e o que pode ser feito em paralelo. Gera `tasks.md`. |
| **Implement** | `/speckit.implement` | A IA **executa as tarefas** na ordem definida, gerando o código de acordo com spec, plano e constituição. |

(Também existem etapas de apoio: `/speckit.clarify`, que faz perguntas para eliminar
ambiguidades da spec, e `/speckit.analyze`, que procura inconsistências entre os documentos
antes da implementação.)

**Por que definir princípios, requisitos e planejamento antes do código?**

Porque a IA gera código a partir do contexto que recebe: se o contexto é vago, ela
preenche as lacunas com suposições — que podem estar erradas ou mudar a cada execução.
Definindo antes:

- os **princípios** impedem que a IA tome decisões contrárias ao projeto (ex.: usar Entity
  Framework, colocar regra de negócio no controller, criar autenticação fora do escopo);
- os **requisitos** garantem que nada fique de fora e que todos saibam quando o trabalho
  está pronto (critérios de aceitação);
- o **planejamento** fixa a arquitetura e as dependências, evitando retrabalho;
- erros encontrados nos documentos custam muito menos para corrigir do que erros no código
  (nesta atividade, o `/speckit.analyze` encontrou 5 problemas ainda nos documentos).

---

## Questão 3 — Arquitetura de software

**Responsabilidades das camadas**

- **Domínio (`CatalogoFilmes.Domain`)**: é o núcleo do sistema. Contém as entidades e as
  regras de negócio puras — aqui, a entidade `Filme`, que só pode ser criada/alterada com
  título e diretor válidos e ano entre 1 e o ano atual, e cujo `Id` não pode ser alterado.
  Também define as **interfaces** dos repositórios (`IFilmeRepository`). Não depende de
  nenhuma outra camada nem de frameworks.
- **Aplicação (`CatalogoFilmes.Application`)**: orquestra os **casos de uso** (cadastrar,
  listar, consultar, atualizar, excluir). Usa o domínio e as interfaces de repositório,
  aplica regras que envolvem vários registros (não permitir título + diretor duplicados),
  sinaliza "não encontrado" e converte entidades em **DTOs**, que são os objetos expostos para
  fora. Depende apenas do domínio.
- **Infraestrutura (`CatalogoFilmes.Infrastructure`)**: contém os detalhes técnicos de
  persistência e integração. Implementa as interfaces do domínio — aqui o `FilmeRepository`,
  que guarda os filmes em uma `List<Filme>` em memória com controle de concorrência. Se
  amanhã fosse usado um banco de dados, só esta camada mudaria.
- **Apresentação / API (`CatalogoFilmes.API`)**: recebe as requisições HTTP, delega para a
  camada de aplicação e transforma os resultados em respostas HTTP (200, 201, 204, 400, 404,
  409). Também é onde ficam a configuração, a **injeção de dependência** (ligando
  `IFilmeRepository` a `FilmeRepository`) e a documentação OpenAPI. Não contém regra de
  negócio.

**Repository Pattern**: o domínio declara *o que* precisa da persistência
(`IFilmeRepository`) e a infraestrutura diz *como* fazer (`FilmeRepository`). A aplicação
conversa só com a interface, recebida por injeção de dependência. Isso desacopla as regras
de negócio da tecnologia de armazenamento e facilita testes e trocas de implementação.

**Como o SDD ajuda a IA a respeitar essa arquitetura**

- A **constituição** registra as regras de dependência como princípios obrigatórios
  ("Domain não depende de nenhum projeto", "Controllers não acessam o repositório", "a
  interface fica no domínio e a implementação na infraestrutura"). Todas as etapas seguintes
  são verificadas contra ela.
- O **plano** descreve exatamente os quatro projetos, as referências entre eles, a pasta de
  cada classe e qual camada é responsável por cada regra (tabela "Mapeamento regra →
  camada"). A IA não precisa adivinhar onde colocar cada coisa.
- As **tarefas** apontam o arquivo e o projeto de cada item (ex.: "criar `IFilmeRepository`
  em `CatalogoFilmes.Domain/Repositories/`", "implementar `FilmeRepository` em
  `CatalogoFilmes.Infrastructure/Repositories/`").
- O **analyze** detecta divergências antes da implementação, e a revisão humana após o
  `implement` tem um documento objetivo para conferir se a arquitetura foi respeitada.

Sem esses documentos, é comum a IA gerar tudo em um único projeto, usar o `DbContext`
direto no controller ou colocar validações espalhadas — exatamente o que a especificação
evita.

---

## Relato final

**Dificuldades encontradas**

- Preparar o ambiente: o Spec Kit depende do `uv` (gerenciador Python), que não estava
  instalado; foi instalado via `pip` antes de instalar a CLI `specify`. Além disso, a versão
  atual da CLI não aceita mais a opção `--ai` do roteiro: foi preciso consultar
  `specify init --help` e usar `--integration copilot`. Os comandos do agente também
  mudaram de nome (`/speckit-specify` em vez de `/speckit.specify`).
- Escrever uma especificação completa sem detalhes de tecnologia exigiu pensar em casos que
  o enunciado não deixava claros (espaços nas pontas do título, valor padrão de
  `Disponivel`, id negativo na rota, JSON malformado). As perguntas do `/speckit.clarify`
  ajudaram a decidir esses pontos.
- Garantir que a verificação de duplicidade fosse segura com requisições simultâneas,
  já que a lista em memória é compartilhada (Singleton).

**Correções realizadas**

- *Nos documentos* (após `/speckit.analyze`): resposta contraditória sobre o campo
  `Disponivel` no PUT; caso de borda "id zero/negativo" sem resultado definido; falta de um
  requisito para JSON malformado (criado RF-016); tarefas que não citavam o lock de escrita
  exigido pelo plano; script de verificação citado no plano sem tarefa correspondente.
- *No código gerado*:
  - a atualização foi ajustada para validar os novos dados em um objeto temporário antes de
    alterar o filme gravado, evitando que um PUT inválido deixasse o filme em estado parcial
    e garantindo que a comparação de duplicidade usasse os valores já aparados (`Trim`);
  - o repositório passou a retornar cópias da lista na leitura, em vez da lista interna,
    para não expor a coleção compartilhada fora do `lock`;
  - foi adicionado um lock de escrita no serviço para tornar "verificar duplicidade + gravar"
    uma operação atômica;
  - o template do `dotnet new webapi` foi limpo (WeatherForecast, `Class1`, perfil HTTPS e
    `UseHttpsRedirection`) e a porta foi fixada em 5080, conforme o `quickstart.md`;
  - o script de verificação teve um caso corrigido: um POST sem `Content-Type` retorna 415,
    e não 400; o teste foi trocado para enviar corpo vazio/JSON inválido com
    `Content-Type: application/json`, que retorna 400 como especificado.

**Utilizaria SDD em projetos futuros?**

Sim. Para um CRUD pequeno o SDD parece trabalhoso no início, mas o ganho ficou claro: o
código gerado já saiu na arquitetura correta, todas as regras do enunciado viraram critérios
de aceitação testáveis (26 verificações passaram na primeira execução completa) e os
documentos servem como documentação do projeto. Em projetos maiores, ou em equipe, a
vantagem tende a ser ainda maior, porque as decisões ficam registradas e a IA sempre trabalha
com o mesmo contexto. Para protótipos descartáveis, um fluxo mais leve pode ser suficiente.
