# Constituição do projeto

## Stack
- Linguagem e runtime: C# com .NET 10.
- API: Minimal API (sem controllers).
- Persistência: SQLite com Entity Framework Core.
- Testes: xUnit.
- Nenhuma dependência nova entra sem justificativa escrita no plan.md.

## Arquitetura
- Endpoint não acessa o banco diretamente; sempre chama um serviço de aplicação.
- Regra de negócio não vive no endpoint nem no handler HTTP.
- Camadas: Endpoints -> Services -> Data (DbContext).
- Aleatoriedade usa RandomNumberGenerator, nunca System.Random.

## Qualidade
- Toda regra de negócio tem ao menos um teste de unidade.
- Todo endpoint tem ao menos um teste de integração de caminho feliz.
- Erro de validação sempre retorna 400 com ProblemDetails.
- O projeto compila sem erros e sem warnings (dotnet build -warnaserror).
- Todos os testes passam antes de cada commit.

## Convenções
- PascalCase para tipos e métodos; camelCase para variáveis locais.
- Métodos assíncronos terminam com Async.
- Nullable reference types habilitado.
- Datas e horas sempre em UTC.
- Senhas nunca aparecem em logs.
- Mensagens de commit seguem o padrão: tipo(T-XX): descrição (ex.: feat(T-03): gerador de senha).

## Governança
- A spec é a fonte de verdade; mudança de requisito altera a spec antes do código.
- Cada tarefa gera um commit; commit de código inclui a atualização das specs, se algo mudou.
- A IA implementa uma tarefa por vez e não altera arquivos fora do escopo dela.
- A IA não inventa requisitos que não estejam na spec.
- Toda fase (spec, plano, tarefas) é revisada por uma pessoa antes da próxima.
