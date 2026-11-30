# Tarefas

| ID | Tarefa | Origem | Depende de | Concluída quando |
|---|---|---|---|---|
| T-01 | Criar projeto e estrutura de pastas (solução, projetos Api e Tests, pastas Endpoints, Services e Data) | Constituição, D-01 | | Projeto compila sem erros nem warnings |
| T-02 | Modelar `PasswordEntry`, `AppDbContext` (SQLite) e a migration inicial | RF-02, D-02, D-09 | T-01 | Migration aplica e cria a tabela no banco |
| T-03 | Implementar `PasswordGenerator` (tamanho, categorias, sem espaço) com testes de unidade | RF-01, RF-05, RN-01 a RN-05, D-03 a D-06 | T-01 | Testes de unidade cobrem CA-01 e CA-02 e passam |
| T-04 | Implementar `PasswordService` (gerar e salvar, consultar por Id) com testes de unidade | RF-02, RF-03, RF-04, RN-06, RN-07, D-07 | T-02, T-03 | Salvar e consultar devolvem a mesma senha |
| T-05 | Criar `POST /passwords` com validação de tamanho e resposta 201 | RF-01, RF-03, RF-05, CB-01 a CB-03, D-08 | T-04 | Teste de integração retorna 201 com `id` e `password`; tamanho inválido retorna 400 com ProblemDetails |
| T-06 | Criar `GET /passwords/{id}` com 400 e 404 | RF-04, CB-04, CB-05, D-08 | T-04 | Retorna 200 para existente, 404 para inexistente e 400 para id inválido |
| T-07 | Completar testes de integração dos dois endpoints (caminho feliz e erros) | Constituição (Qualidade), CA-03 a CA-07, D-10 | T-05, T-06 | Todos os testes de integração passam |
| T-08 | Verificação final: build limpo, todos os testes e a API rodando | Constituição (Qualidade) | T-07 | `dotnet build -warnaserror` e `dotnet test` passam e a API sobe sem erros |
