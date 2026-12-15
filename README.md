# Learning C#

Exercícios e exemplos feitos durante meus estudos de **C# e Programação Orientada a Objetos**.

O projeto é uma aplicação console em **.NET 10**, organizada em uma pasta por tópico.

## Tópicos

### Fundamentos
| Pasta | Conteúdo |
|---|---|
| [`vetores`](curso/vetores) / [`exvetores`](curso/exvetores) | Vetores (arrays), exercício de estacionamento/quartos |
| [`matrizes`](curso/matrizes) | Matrizes e exercícios (soma de pares) |
| [`listas`](curso/listas) / [`ex_lista`](curso/ex_lista) | `List<T>` e exercícios com funcionários e produtos |
| [`foreach`](curso/foreach) | Laço `foreach` |
| [`modparametros`](curso/modparametros) | Modificadores de parâmetros: `params`, `ref`, `out` |
| [`nullable`](curso/nullable) | Tipos anuláveis (`int?`, `??`) |
| [`struct`](curso/struct) | Structs vs. classes |
| [`garbage_collector`](curso/garbage_collector) | Memória e garbage collector |
| [`TopicosEspeciais`](curso/TopicosEspeciais) | `var`, `switch-case`, operador ternário, funções de string |

### Orientação a Objetos
| Pasta | Conteúdo |
|---|---|
| [`EnumComp`](curso/EnumComp) | Enumerações e composição (pedidos, funcionários, posts) |
| [`HerancaPolimorfismo`](curso/HerancaPolimorfismo) | Herança, `virtual`/`override`, polimorfismo (contas, produtos, funcionários) |
| [`Abstracao`](curso/Abstracao) | Classes e métodos abstratos (contas, formas geométricas) |
| [`Excecao`](curso/Excecao) | Tratamento de exceções e exceções personalizadas (reservas) |
| [`Interface`](curso/Interface) | Interfaces, inversão de dependência (aluguel de carros) e herança múltipla (impressora/scanner) |

### Tópicos avançados
| Pasta | Conteúdo |
|---|---|
| [`Arquivos`](curso/Arquivos) | Manipulação de arquivos: `File`, `FileStream`, `StreamReader`, bloco `using` |
| [`Generics`](curso/Generics) | Generics, `HashSet`, `SortedSet`, `Dictionary`, `Equals` e `GetHashCode` |
| [`ExtensionMethod`](curso/ExtensionMethod) | Métodos de extensão para `string` e `DateTime` |

### Próximos passos
- [ ] Lambda, delegates e LINQ

## Como executar

Cada exercício tem o próprio método `Main`. Para não haver conflito entre eles, o código dos exercícios fica **comentado** (`/* ... */`).

1. Abra o arquivo `Program.cs` do exercício desejado e remova os comentários `/*` e `*/`.
2. Execute:
   ```bash
   cd curso
   dotnet run
   ```
3. Comente o exercício de novo antes de passar para o próximo.

**Requisito:** [.NET 10 SDK](https://dotnet.microsoft.com/download)
