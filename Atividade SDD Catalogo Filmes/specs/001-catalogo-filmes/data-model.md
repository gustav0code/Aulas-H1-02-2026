# Modelo de dados: Catálogo de Filmes

## Entidade `Filme` (Domain)

| Atributo | Tipo | Regras |
|----------|------|--------|
| `Id` | `int` | Gerado pelo repositório (sequencial a partir de 1); setter privado; não pode ser alterado |
| `Titulo` | `string` | Obrigatório; não pode ser vazio nem só espaços; armazenado com `Trim` |
| `Diretor` | `string` | Obrigatório; não pode ser vazio nem só espaços; armazenado com `Trim` |
| `AnoLancamento` | `int` | `> 0` e `<= DateTime.Now.Year` |
| `Disponivel` | `bool` | Livre; padrão `true` |

**Comportamentos**

- `Filme(titulo, diretor, anoLancamento, disponivel)` — valida e cria.
- `Atualizar(titulo, diretor, anoLancamento, disponivel)` — valida tudo antes de alterar
  qualquer campo (sem atualização parcial em caso de erro).
- `DefinirId(int id)` — usado apenas pelo repositório; aceita uma única atribuição com
  valor positivo.

**Unicidade**: não podem existir dois filmes com o mesmo par (`Titulo`, `Diretor`),
comparação sem diferenciar maiúsculas/minúsculas.

## Interface `IFilmeRepository` (Domain)

```csharp
IReadOnlyList<Filme> ObterTodos();
Filme? ObterPorId(int id);
bool ExisteComTituloEDiretor(string titulo, string diretor, int? idIgnorado = null);
void Adicionar(Filme filme);
void Atualizar(Filme filme);
bool Remover(int id);
```

## DTOs (Application)

| DTO | Uso | Campos |
|-----|-----|--------|
| `CriarFilmeDto` | Corpo do POST | `Titulo`, `Diretor`, `AnoLancamento`, `Disponivel` (padrão `true`) |
| `AtualizarFilmeDto` | Corpo do PUT | `Titulo`, `Diretor`, `AnoLancamento`, `Disponivel` (padrão `true`) — sem `Id` |
| `FilmeDto` | Respostas | `Id`, `Titulo`, `Diretor`, `AnoLancamento`, `Disponivel` |

## Transições de estado

```text
(inexistente) --POST--> cadastrado --PUT--> cadastrado (dados novos)
                             └--DELETE--> removido (id não reutilizado)
```
