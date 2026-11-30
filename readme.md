<img width="100%" alt="Halloween 2026" src="https://baltaio.blob.core.windows.net/static/images/v4/challenges/halloween-2026/banner.jpg" />

## 🎃 Halloween - Desafio 1

Oi, eu sou o Asafe Nogueira Rosa e este é o espaço onde compartilho minha jornada de aprendizado durante o desafio **Halloween 2026**, realizado pelo [balta.io](https://balta.io). 👻

Aqui você vai encontrar projetos, exercícios e códigos que estou desenvolvendo durante o desafio.

### Sobre este desafio
Neste desafio o objetivo é consolidar os fundamentos do Spec Driven Development, criando uma constituição, especificação, planejamento e tarefas manualmente para serem implementadas pela IA posteriormente.

#### O que foi implementado
- **Especificações em `specs/`:** `constitution.md`, `spec.md` (requisitos RF, regras RN, casos de borda CB e critérios de aceite CA), `plan.md` (decisões D-01 a D-10 com justificativa, modelo de dados, contratos e riscos) e `tasks.md` (tarefas T-01 a T-08 com origem, dependência e critério de conclusão).
- **API de senhas fortes em `src/`**, com .NET 10 e Minimal API, com dois endpoints:
  - `POST /passwords`: gera uma senha forte (padrão de 16 caracteres, aceita de 16 a 64), guarda no banco e retorna `201` com o `id` (GUID) e a senha.
  - `GET /passwords/{id}`: devolve `200` com o `id`, a senha e a data de criação em UTC; `400` para identificador fora do formato GUID e `404` para identificador inexistente.
- **Regras da senha:** mínimo de 16 caracteres, sem espaço em branco, com ao menos uma maiúscula, uma minúscula, um dígito e um caractere especial. A geração usa `RandomNumberGenerator` e embaralha o resultado com Fisher-Yates.
- **Arquitetura em camadas** (`Endpoints`, `Services`, `Data`): o endpoint não acessa o banco, só chama o serviço, e a regra de negócio fica fora do endpoint. Persistência com EF Core e SQLite, com a migration `InitialCreate`.
- **Erros de validação** retornam `400` com `ProblemDetails`.
- **Testes com xUnit:** de unidade (gerador de senha, serviço e migration) e de integração dos dois endpoints (`WebApplicationFactory` com SQLite em memória).
- **Fluxo SDD:** as tarefas T-01 a T-07 foram implementadas pela IA uma por vez, com um commit por tarefa.

#### Como executar
```bash
cd src
dotnet build -warnaserror
dotnet test

# criar o banco SQLite (uma vez) e subir a API
dotnet tool install --global dotnet-ef   # se ainda não tiver
dotnet ef database update --project PasswordGenerator.Api
dotnet run --project PasswordGenerator.Api
```

Neste processo eu aprendi:
* ✅ **Spec Driven Development (SDD)** inverte a ordem do desenvolvimento: a especificação é a fonte de verdade e o código é derivado dela. Se spec e código divergirem, a spec prevalece.
* ✅ **Pilar 1, intenção antes de implementação:** primeiro defino o quê e o porquê, sem tecnologia. Na prática, o `spec.md` não cita stack nenhuma (nada de .NET, SQLite ou EF Core); toda escolha técnica ficou no `plan.md`.
* ✅ **Pilar 2, especificação executável:** todo requisito nasce com critério de aceite que dá para testar. Na prática, cada RF e RN tem pelo menos um critério (CA-01 a CA-07) e cada critério aponta para uma tarefa. Exemplo: "senha forte" virou regras mensuráveis (mínimo de 16 caracteres, sem espaço, com maiúscula, minúscula, dígito e especial).
* ✅ **Pilar 3, contexto explícito:** nada de regra vivendo só na cabeça de alguém ou perdida no chat. Na prática, as decisões ficaram escritas e justificadas (D-01 a D-10 no plano), e as respostas da clarificação voltaram para a spec.
* ✅ **Pilar 4, portões de revisão:** uma pessoa valida cada fase antes da próxima. Na prática, usei a análise de consistência (rastreabilidade entre RF, RN, CB, CA, decisões e tarefas) antes de pedir qualquer código à IA.
* ✅ **Constituição:** são as regras que não quero repetir em todo prompt, e precisam ser verificáveis ("nenhum acesso a dados dentro do endpoint" é regra; "código limpo" é desejo).
* ✅ **Fluxo em fases:** constituição, spec, clarificação, plano, tarefas, análise e implementação, cada uma gerando um arquivo que alimenta a próxima. Tarefas boas são pequenas, ordenadas e verificáveis (T-01 a T-08, com origem, dependência e critério de conclusão).
* ✅ **Mudou o requisito?** Volta para a spec, nunca direto para o código, e spec e código evoluem no mesmo commit para a spec não virar documentação morta.

## Bagde
<img src="https://baltaio.blob.core.windows.net/static/images/v4/challenges/halloween-2026/01.png" width="200" />

## Problema
Pessoas criam senhas fracas ou repetidas. Falta um serviço que gere senhas fortes e permita recuperá-las depois por um identificador (GUID). Este projeto, de caráter didático, resolve isso com uma API de dois endpoints e serve para praticar o Spec Driven Development: primeiro constituição, spec, plano e tarefas, e só depois o código, gerado pela IA. Não deve ser usado em produção (a senha é guardada em texto puro, sem autenticação).

## Sobre o Halloween 2026
O desafio **Halloween 2026** consiste em implementar implementar o modelo Spec Driven Development de ponta a ponta, criando apps completas com IA.

### Veja meu progresso no desafio
[Incluir link para o repositório central]
