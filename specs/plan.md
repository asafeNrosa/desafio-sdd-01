# Plano técnico

## Contexto
Implementa specs/spec.md respeitando specs/constitution.md: API que gera senhas fortes, guarda cada uma com um GUID e permite consultá-la depois.

## Arquitetura
- Solução em src/ com dois projetos:
  - src/PasswordGenerator.Api (Minimal API)
  - src/PasswordGenerator.Tests (xUnit)
- Camadas dentro da Api:
  - Endpoints/  mapeiam rotas e chamam o serviço (sem regra de negócio)
  - Services/   PasswordGenerator (gera) e PasswordService (gera, persiste e consulta)
  - Data/       AppDbContext (EF Core + SQLite) e entidade PasswordEntry

## Decisões
- D-01: .NET 10 + C# + Minimal API. Justificativa: stack sugerida no desafio e prevista na constituição.
- D-02: SQLite com EF Core e migrations. Justificativa: RF-02 exige persistir a senha; SQLite não precisa de servidor e é simples para um app lúdico.
- D-03: Aleatoriedade com RandomNumberGenerator. Justificativa: segura e já incluída no .NET, sem dependência nova (constituição).
- D-04: Geração em 3 passos: sorteia 1 caractere de cada categoria (RN-04), completa o restante com o conjunto total de caracteres permitidos e embaralha com Fisher-Yates. Justificativa: garante RN-01 a RN-05 sem tentativa e erro.
- D-05: Conjunto de caracteres: maiúsculas, minúsculas, dígitos e especiais !@#$%^&*()-_=+[]{};:,.? (sem espaço). Justificativa: RN-02 e RN-03.
- D-06: Tamanho padrão 16, válido de 16 a 64. Justificativa: RN-01 e RN-05.
- D-07: A senha é guardada em texto puro. Justificativa: RF-04 exige devolver a mesma senha, o que um hash não permite; o enunciado dispensa criptografia neste app lúdico.
- D-08: Validação de tamanho no serviço/validador; o endpoint converte a falha em 400 com ProblemDetails. Justificativa: constituição (regra fora do endpoint; erro de validação = 400).
- D-09: GUID gerado com Guid.NewGuid() ao criar o registro. Justificativa: RF-02 e RN-07.
- D-10: Testes de integração com WebApplicationFactory e SQLite em memória. Justificativa: constituição exige teste de integração por endpoint sem depender de arquivo de banco.

## Modelo de dados
PasswordEntry
- Id: Guid (chave primária)
- Value: string (a senha)
- CreatedAtUtc: DateTime (UTC)

## Contratos
POST /passwords
- Corpo opcional: { "length": 24 }  (padrão 16; válido de 16 a 64)
- 201 Created: { "id": "<guid>", "password": "<senha>" }
- 400 Bad Request: ProblemDetails (tamanho inválido)

GET /passwords/{id}
- 200 OK: { "id": "<guid>", "password": "<senha>", "createdAtUtc": "<data>" }
- 400 Bad Request: ProblemDetails (id fora do formato GUID)
- 404 Not Found: ProblemDetails (id inexistente)

## Riscos
- R-01: Senha em texto puro no banco. Aceito: app lúdico, não vai para produção.
- R-02: Sem autenticação, quem tiver o GUID lê a senha. Aceito: fora de escopo.
- R-03: Banco SQLite em arquivo local não escala. Aceito: uso didático.
