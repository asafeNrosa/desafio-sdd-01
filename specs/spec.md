# Gerador de Senhas Fortes

## Problema
Pessoas criam senhas fracas ou repetidas. Falta um serviço que gere senhas fortes e permita recuperá-las depois por um identificador.

## Objetivo
Oferecer duas operações: gerar uma senha forte (guardando-a) e consultar essa senha por um identificador único (GUID).

## Usuários
- Pessoa desenvolvedora que consome a API para obter e consultar senhas.

## Histórias
- H-01: Como consumidor da API, quero gerar uma senha forte para usá-la em um cadastro.
- H-02: Como consumidor da API, quero consultar uma senha gerada antes, usando seu identificador.

## Requisitos funcionais
- RF-01: O sistema gera uma senha forte quando solicitado.
- RF-02: Toda senha gerada é armazenada e associada a um identificador único (GUID).
- RF-03: A resposta da geração retorna o identificador e a senha.
- RF-04: O sistema permite consultar a senha pelo identificador e devolve o identificador, a senha e a data de criação em UTC. A consulta pode ser repetida sem limite e não remove a senha.
- RF-05: O consumidor pode informar o tamanho desejado da senha.

## Regras de negócio
- RN-01: A senha tem no mínimo 16 caracteres.
- RN-02: A senha contém caracteres especiais, entre os permitidos: !@#$%^&*()-_=+[]{};:,.?
- RN-03: A senha não contém espaço em branco.
- RN-04: A senha contém ao menos 1 letra maiúscula, 1 minúscula, 1 dígito e 1 caractere especial.
- RN-05: Sem tamanho informado, a senha tem 16 caracteres; o máximo permitido é 64.
- RN-06: A senha pode repetir caracteres; a única restrição de composição é a de categorias mínimas (RN-04).
- RN-07: Cada pedido de geração cria um novo identificador e uma nova senha; nunca reutiliza os anteriores.

## Casos de borda
- CB-01: Tamanho menor que 16 é rejeitado com erro de validação.
- CB-02: Tamanho maior que 64 é rejeitado com erro de validação.
- CB-03: Tamanho que não é número inteiro é rejeitado com erro de validação.
- CB-04: Identificador fora do formato GUID é rejeitado com erro de validação.
- CB-05: Identificador válido que não existe retorna "não encontrado".
- Em todo erro de validação, a mensagem tem título e detalhe claros.

## Fora de escopo
- Autenticação e autorização.
- Expiração ou exclusão de senhas.
- Criptografia ou hash da senha armazenada (app lúdico, sem recursos de segurança por ora).
- Limite de requisições e interface web.

## Critérios de aceite
- CA-01 (RF-01, RN-01 a RN-04): sem tamanho informado, a senha retornada tem 16 caracteres, sem espaço, com maiúscula, minúscula, dígito e especial.
- CA-02 (RF-05, RN-05): com tamanho 32, a senha retornada tem exatamente 32 caracteres.
- CA-03 (RF-02, RF-03, RN-07): após gerar, a resposta traz um GUID válido e a senha; duas gerações seguidas retornam GUIDs diferentes.
- CA-04 (RF-04): consultar o GUID retornado devolve a mesma senha gerada, com o identificador e a data de criação em UTC.
- CA-05 (CB-01, CB-02, CB-03): tamanho 8, 100 ou "abc" retorna erro de validação (400).
- CA-06 (CB-04): identificador "abc" retorna erro de validação (400).
- CA-07 (CB-05): GUID válido inexistente retorna não encontrado (404).
