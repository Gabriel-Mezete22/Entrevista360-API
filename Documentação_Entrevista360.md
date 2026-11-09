# Entrevista360 API

API do Entrevista360, sistema de apoio a processos seletivos. O recrutador cadastra vagas com critérios de avaliação, registra os candidatos, envia a transcrição de cada entrevista e atribui notas por critério. Com as notas lançadas, a API gera um comparativo entre os candidatos da vaga.

## Sumário

1. [Visão geral](#1-visão-geral)
2. [Como rodar](#2-como-rodar)
3. [Convenções](#3-convenções)
4. [Exemplo de uso](#4-exemplo-de-uso)
5. [Endpoints](#5-endpoints)
6. [Regras de negócio](#6-regras-de-negócio)
7. [Códigos de resposta](#7-códigos-de-resposta)
8. [Melhorias a serem implementadas](#8-melhorias-a-serem-implementadas)

## 1. Visão geral

### Tecnologias

- .NET 10 / ASP.NET Core (Controllers)
- Entity Framework Core com SQL Server
- Swagger (Swashbuckle)

### Estrutura da solução

A solução `Entrevista360.slnx` tem quatro projetos:

| Projeto | Responsabilidade |
|---|---|
| Api | Controllers, DTOs de entrada/saída e validação dos dados recebidos. |
| Aplicacao | Regras de negócio, normalização dos dados e cálculo de status. |
| Dominio | Entidades (`Vaga`, `Criterio`, `Candidato`, `Entrevista`, `Avaliacao`, `Usuario`) e enums. |
| Repositorio | `DbContext`, mapeamento das tabelas, migrations e consultas com EF Core. |

Fluxo de uma requisição:

```
Controller (Api) -> Aplicacao -> Repositorio -> SQL Server
```

### Modelo de dados

```
Vaga 1 --- N Criterio
Vaga 1 --- N Entrevista
Candidato 1 --- N Entrevista
Entrevista 1 --- 0..1 Avaliacao
Avaliacao 1 --- N AvaliacaoCriterio (nota de cada critério)
```

- Uma vaga possui vários critérios, cada um com um peso de 1 a 5.
- Uma entrevista relaciona um candidato a uma vaga e armazena a transcrição.
- Cada entrevista tem no máximo uma avaliação, com uma nota de 0 a 10 por critério.
- `Usuario` representa quem acessa o sistema e não se relaciona com as demais tabelas.

## 2. Como rodar

### Pré-requisitos

- .NET SDK 10
- SQL Server
- Ferramenta do EF Core (`dotnet tool install --global dotnet-ef`), para aplicar as migrations

### Configuração

Configurações lidas pela API (em `Api/appsettings.json`, `appsettings.Development.json` ou variáveis de ambiente):

| Chave | Descrição |
|---|---|
| `ConnectionStrings:Padrao` | String de conexão do SQL Server. |
| `Cors:Origens` | Origens autorizadas a chamar a API pelo navegador (ex.: endereço do front-end). |

Exemplo (valores fictícios):

```json
{
  "ConnectionStrings": {
    "Padrao": "Server=localhost;Database=Entrevista360;User Id=...;Password=...;TrustServerCertificate=True"
  },
  "Cors": {
    "Origens": [ "http://localhost:5173" ]
  }
}
```

### Banco de dados

```bash
dotnet ef database update --project Repositorio --startup-project Api
```

### Execução

```bash
dotnet run --project Api
```

Endereços padrão:

- `http://localhost:5124`
- `https://localhost:7168` (perfil https)

Em ambiente de desenvolvimento o Swagger fica em `/swagger`. O arquivo [Api/Api.http](Api/Api.http) tem requisições de exemplo para o REST Client do VS Code.

## 3. Convenções

- Todas as rotas começam com `/api`.
- Corpo das requisições em JSON, exceto o envio de entrevista (`multipart/form-data`).
- Campos em camelCase (`idVaga`, `notaGeral`, `criadaEm`).
- Enums trafegam como texto: `"status": "Aberta"`.
- Datas em UTC, formato ISO 8601 (`2026-11-06T14:30:00Z`).
- Ids são inteiros gerados pelo banco. Rotas com `{id}` só aceitam números, então `/api/vagas/abc` retorna 404.
- E-mails são salvos em minúsculas e campos opcionais em branco são gravados como `null`.

### Status

| Enum | Valores | Observação |
|---|---|---|
| `StatusVaga` | `Aberta`, `Encerrada` | Apenas vagas abertas recebem entrevistas. |
| `StatusEntrevista` | `Enviada`, `Avaliada` | Passa para `Avaliada` quando todos os critérios da vaga têm nota. |

## 4. Exemplo de uso

Sequência típica de chamadas:

1. Criar conta e fazer login

```http
POST /api/autenticacao/registrar
{ "nome": "Ana Recrutadora", "email": "ana@exemplo.com", "senha": "senha-segura-123" }
```

```http
POST /api/autenticacao/login
{ "email": "ana@exemplo.com", "senha": "senha-segura-123" }
```

2. Criar a vaga com os critérios

```http
POST /api/vagas
{
  "titulo": "Desenvolvedor(a) .NET Júnior",
  "descricao": "Atuação em APIs REST com C# e SQL Server.",
  "criterios": [
    { "nome": "Comunicação", "descricao": "Explica ideias com clareza.", "peso": 3 },
    { "nome": "Conhecimento técnico", "descricao": "Domina C#, SQL e APIs REST.", "peso": 5 }
  ]
}
```

3. Cadastrar o candidato

```http
POST /api/candidatos
{ "nome": "Bruno Souza", "email": "bruno@exemplo.com" }
```

4. Enviar a transcrição da entrevista

```bash
curl -X POST http://localhost:5124/api/entrevistas \
  -F idVaga=1 \
  -F idCandidato=1 \
  -F arquivo=@entrevista.txt
```

5. Lançar as notas

```http
PUT /api/entrevistas/1/avaliacao
{
  "parecer": "Boa comunicação, precisa aprofundar em SQL.",
  "notas": [
    { "idCriterio": 1, "nota": 8,   "justificativa": "Respostas claras e objetivas." },
    { "idCriterio": 2, "nota": 6.5, "justificativa": "Conhece o básico de SQL." }
  ]
}
```

Com os dois critérios avaliados, a entrevista fica `Avaliada` e a nota geral é `(8*3 + 6,5*5) / (3+5) = 7,06`.

6. Consultar o comparativo da vaga

```http
GET /api/vagas/1/comparativo
```

Para encerrar a vaga, basta um `PUT /api/vagas/1` com `"status": "Encerrada"`.

## 5. Endpoints

| Método | Rota | Descrição |
|---|---|---|
| POST | `/api/autenticacao/registrar` | Cria usuário |
| POST | `/api/autenticacao/login` | Valida e-mail e senha |
| GET | `/api/vagas` | Lista vagas (resumo) |
| GET | `/api/vagas/{id}` | Detalha vaga e critérios |
| POST | `/api/vagas` | Cria vaga |
| PUT | `/api/vagas/{id}` | Atualiza título, descrição e status |
| DELETE | `/api/vagas/{id}` | Exclui vaga sem entrevistas |
| POST | `/api/vagas/{idVaga}/criterios` | Adiciona critério |
| PUT | `/api/vagas/{idVaga}/criterios/{id}` | Atualiza critério |
| DELETE | `/api/vagas/{idVaga}/criterios/{id}` | Remove critério sem notas |
| GET | `/api/vagas/{id}/comparativo` | Comparativo dos candidatos da vaga |
| GET | `/api/candidatos` | Lista candidatos |
| GET | `/api/candidatos/{id}` | Detalha candidato |
| POST | `/api/candidatos` | Cria candidato |
| PUT | `/api/candidatos/{id}` | Atualiza candidato |
| DELETE | `/api/candidatos/{id}` | Exclui candidato sem entrevistas |
| GET | `/api/entrevistas` | Lista entrevistas (filtro opcional por vaga) |
| GET | `/api/entrevistas/{id}` | Detalha entrevista |
| POST | `/api/entrevistas` | Envia entrevista |
| DELETE | `/api/entrevistas/{id}` | Exclui entrevista |
| GET | `/api/entrevistas/{id}/avaliacao` | Consulta avaliação |
| PUT | `/api/entrevistas/{id}/avaliacao` | Cria ou substitui avaliação |

### 5.1 Autenticação

#### POST /api/autenticacao/registrar

Cria um usuário. A senha é armazenada com hash PBKDF2-SHA256.

| Campo | Tipo | Obrigatório | Validação |
|---|---|---|---|
| `nome` | string | sim | até 150 caracteres |
| `email` | string | sim | formato de e-mail, até 200 caracteres, único |
| `senha` | string | sim | 8 a 100 caracteres |

Respostas:

- `201 Created`
  ```json
  { "nome": "Ana Recrutadora", "email": "ana@exemplo.com" }
  ```
- `400 Bad Request`: dados inválidos.
- E-mail já cadastrado: ver [seção 8](#8-melhorias-a-serem-implementadas).

#### POST /api/autenticacao/login

Valida as credenciais. A comparação do e-mail não diferencia maiúsculas de minúsculas.

| Campo | Tipo | Obrigatório |
|---|---|---|
| `email` | string | sim |
| `senha` | string | sim |

Respostas:

- `200 OK`
  ```json
  { "nome": "Ana Recrutadora", "email": "ana@exemplo.com" }
  ```
- `401 Unauthorized`. A mensagem é a mesma para e-mail inexistente e senha errada:
  ```json
  { "mensagem": "E-mail ou senha inválidos." }
  ```

### 5.2 Vagas

#### GET /api/vagas

Lista as vagas ordenadas da mais recente para a mais antiga.

`200 OK`

```json
[
  {
    "id": 1,
    "titulo": "Desenvolvedor(a) .NET Júnior",
    "status": "Aberta",
    "quantidadeCriterios": 2,
    "quantidadeEntrevistas": 3,
    "criadaEm": "2026-11-06T14:30:00Z"
  }
]
```

#### GET /api/vagas/{id}

Retorna a vaga com os critérios, na ordem em que foram cadastrados.

`200 OK`

```json
{
  "id": 1,
  "titulo": "Desenvolvedor(a) .NET Júnior",
  "descricao": "Atuação em APIs REST com C# e SQL Server.",
  "status": "Aberta",
  "criadaEm": "2026-11-06T14:30:00Z",
  "criterios": [
    { "id": 1, "nome": "Comunicação", "descricao": "Explica ideias com clareza.", "peso": 3 },
    { "id": 2, "nome": "Conhecimento técnico", "descricao": "Domina C#, SQL e APIs REST.", "peso": 5 }
  ]
}
```

`404 Not Found` se a vaga não existir.

#### POST /api/vagas

Cria uma vaga. O status inicial é sempre `Aberta`.

| Campo | Tipo | Obrigatório | Validação |
|---|---|---|---|
| `titulo` | string | sim | até 150 caracteres |
| `descricao` | string | sim | até 4000 caracteres |
| `criterios` | lista | não | critérios podem ser incluídos depois |

Campos de cada critério:

| Campo | Tipo | Obrigatório | Validação |
|---|---|---|---|
| `nome` | string | sim | até 100 caracteres, sem repetição na mesma vaga (case-insensitive) |
| `descricao` | string | não | até 500 caracteres |
| `peso` | int | sim | 1 a 5 |

Respostas:

- `201 Created`: retorna a vaga no mesmo formato do `GET /api/vagas/{id}`.
- `400 Bad Request`: dados inválidos.

#### PUT /api/vagas/{id}

Atualiza título, descrição e status. É usado para encerrar ou reabrir a vaga. Critérios são alterados pelas rotas de critério.

| Campo | Tipo | Obrigatório | Validação |
|---|---|---|---|
| `titulo` | string | sim | até 150 caracteres |
| `descricao` | string | sim | até 4000 caracteres |
| `status` | string | sim | `Aberta` ou `Encerrada` |

Respostas: `204 No Content`, `404 Not Found` ou `400 Bad Request`.

#### DELETE /api/vagas/{id}

Exclui a vaga junto com seus critérios. Só funciona se a vaga não tiver entrevistas; caso tenha, a vaga deve ser encerrada primeiro.

Respostas: `204 No Content` ou `404 Not Found`.

#### POST /api/vagas/{idVaga}/criterios

Adiciona um critério à vaga. Corpo com `nome`, `descricao` e `peso`.

- `201 Created`
  ```json
  { "id": 3, "nome": "Trabalho em equipe", "descricao": null, "peso": 2 }
  ```
- `404 Not Found`: vaga não encontrada.

#### PUT /api/vagas/{idVaga}/criterios/{id}

Atualiza nome, descrição e peso do critério. Mesmo corpo do POST.

Respostas: `204 No Content`, ou `404 Not Found` se a vaga não existir ou o critério não pertencer a ela.

#### DELETE /api/vagas/{idVaga}/criterios/{id}

Remove o critério, desde que ele não tenha nota em nenhuma avaliação.

Respostas: `204 No Content`, ou `404 Not Found` se a vaga não existir ou o critério não pertencer a ela.

#### GET /api/vagas/{id}/comparativo

Lista os candidatos entrevistados para a vaga com as notas de cada critério. A ordenação coloca primeiro os avaliados, da maior para a menor nota geral, e depois os que ainda não têm avaliação.

O array `notas` segue a mesma ordem do array `criterios`. Critério sem nota vem como `null`.

`200 OK`

```json
{
  "idVaga": 1,
  "tituloVaga": "Desenvolvedor(a) .NET Júnior",
  "criterios": [
    { "id": 1, "nome": "Comunicação", "descricao": "Explica ideias com clareza.", "peso": 3 },
    { "id": 2, "nome": "Conhecimento técnico", "descricao": "Domina C#, SQL e APIs REST.", "peso": 5 }
  ],
  "candidatos": [
    {
      "idEntrevista": 1,
      "idCandidato": 1,
      "nomeCandidato": "Bruno Souza",
      "status": "Avaliada",
      "notaGeral": 7.06,
      "notas": [8.0, 6.5]
    },
    {
      "idEntrevista": 2,
      "idCandidato": 2,
      "nomeCandidato": "Carla Lima",
      "status": "Enviada",
      "notaGeral": null,
      "notas": [null, null]
    }
  ]
}
```

`404 Not Found` se a vaga não existir.

### 5.3 Candidatos

#### GET /api/candidatos

Lista os candidatos em ordem alfabética.

`200 OK`

```json
[
  { "id": 1, "nome": "Bruno Souza", "email": "bruno@exemplo.com", "criadoEm": "2026-11-06T14:35:00Z" }
]
```

#### GET /api/candidatos/{id}

Retorna o candidato no mesmo formato acima, ou `404 Not Found`.

#### POST /api/candidatos

| Campo | Tipo | Obrigatório | Validação |
|---|---|---|---|
| `nome` | string | sim | até 150 caracteres |
| `email` | string | não | formato de e-mail, até 200 caracteres |

O e-mail de candidato não precisa ser único.

Respostas: `201 Created` (com header `Location`) ou `400 Bad Request`.

#### PUT /api/candidatos/{id}

Mesmo corpo do POST. Os dados são substituídos, então se `email` não for enviado ele fica `null`.

Respostas: `204 No Content`, `404 Not Found` ou `400 Bad Request`.

#### DELETE /api/candidatos/{id}

Exclui o candidato, desde que ele não tenha entrevistas.

Respostas: `204 No Content` ou `404 Not Found`.

### 5.4 Entrevistas

#### GET /api/entrevistas

Lista as entrevistas da mais recente para a mais antiga.

| Query | Tipo | Descrição |
|---|---|---|
| `idVaga` | int | Opcional. Filtra pela vaga: `/api/entrevistas?idVaga=1` |

`200 OK`

```json
[
  {
    "id": 1,
    "idVaga": 1,
    "tituloVaga": "Desenvolvedor(a) .NET Júnior",
    "idCandidato": 1,
    "nomeCandidato": "Bruno Souza",
    "status": "Avaliada",
    "transcricao": "Entrevistador: Conte um pouco sobre você...",
    "dataEnvio": "2026-11-06T15:00:00Z",
    "notaGeral": 7.06
  }
]
```

#### GET /api/entrevistas/{id}

Retorna a entrevista no mesmo formato acima, ou `404 Not Found`.

#### POST /api/entrevistas

Cadastra uma entrevista. Usa `multipart/form-data` por causa do upload de arquivo.

A transcrição deve ser enviada de uma única forma: texto no campo `transcricao` ou arquivo `.txt` no campo `arquivo`. Enviar os dois, ou nenhum, gera erro de validação.

| Campo | Tipo | Obrigatório | Validação |
|---|---|---|---|
| `idVaga` | int | sim | vaga existente, aberta e com ao menos um critério |
| `idCandidato` | int | sim | candidato existente |
| `transcricao` | texto | um dos dois | não pode ser vazio |
| `arquivo` | arquivo | um dos dois | extensão `.txt` |

A transcrição aceita até 200.000 caracteres.

```bash
# texto
curl -X POST http://localhost:5124/api/entrevistas \
  -F idVaga=1 -F idCandidato=1 \
  -F "transcricao=Entrevistador: Conte um pouco sobre você..."

# arquivo
curl -X POST http://localhost:5124/api/entrevistas \
  -F idVaga=1 -F idCandidato=1 \
  -F arquivo=@entrevista.txt
```

Respostas:

- `201 Created`: entrevista criada com status `Enviada`, com header `Location`.
- `400 Bad Request`: vaga ou candidato não informados, texto e arquivo enviados juntos (ou nenhum dos dois), ou arquivo com extensão diferente de `.txt`.
- Vaga encerrada, vaga sem critérios, vaga ou candidato inexistente e transcrição acima do limite: ver [seção 8](#8-melhorias-a-serem-implementadas).

#### DELETE /api/entrevistas/{id}

Exclui a entrevista e a avaliação vinculada a ela.

Respostas: `204 No Content` ou `404 Not Found`.

### 5.5 Avaliação

#### GET /api/entrevistas/{id}/avaliacao

Retorna todos os critérios da vaga com a nota e a justificativa lançadas para a entrevista. Se a entrevista ainda não foi avaliada, as notas vêm `null`.

`200 OK`

```json
{
  "entrevista": {
    "id": 1,
    "idVaga": 1,
    "tituloVaga": "Desenvolvedor(a) .NET Júnior",
    "idCandidato": 1,
    "nomeCandidato": "Bruno Souza",
    "status": "Avaliada",
    "transcricao": "Entrevistador: Conte um pouco sobre você...",
    "dataEnvio": "2026-11-06T15:00:00Z",
    "notaGeral": 7.06
  },
  "parecer": "Boa comunicação, precisa aprofundar em SQL.",
  "notaGeral": 7.06,
  "criteriosAvaliados": 2,
  "totalCriterios": 2,
  "atualizadaEm": "2026-11-06T16:10:00Z",
  "criterios": [
    {
      "idCriterio": 1,
      "nomeCriterio": "Comunicação",
      "descricaoCriterio": "Explica ideias com clareza.",
      "peso": 3,
      "nota": 8.0,
      "justificativa": "Respostas claras e objetivas."
    },
    {
      "idCriterio": 2,
      "nomeCriterio": "Conhecimento técnico",
      "descricaoCriterio": "Domina C#, SQL e APIs REST.",
      "peso": 5,
      "nota": 6.5,
      "justificativa": "Conhece o básico de SQL."
    }
  ]
}
```

`404 Not Found` se a entrevista não existir.

#### PUT /api/entrevistas/{id}/avaliacao

Cria ou atualiza a avaliação. Pode ser chamado várias vezes, o que permite salvar uma avaliação parcial e completar depois.

| Campo | Tipo | Obrigatório | Validação |
|---|---|---|---|
| `parecer` | string | não | até 2000 caracteres |
| `notas` | lista | sim | pode ser vazia |
| `notas[].idCriterio` | int | sim | deve pertencer à vaga da entrevista |
| `notas[].nota` | decimal | não | 0 a 10, arredondada para 2 casas; `null` significa sem nota |
| `notas[].justificativa` | string | não | até 1000 caracteres |

O PUT substitui a avaliação. Critérios que não forem enviados, ou forem enviados com `nota: null`, perdem a nota que tinham. O mesmo vale para o `parecer`. Por isso, na edição, é preciso mandar todas as notas que devem continuar salvas.

Respostas:

- `200 OK`: retorna a avaliação atualizada, no mesmo formato do GET.
- `400 Bad Request`: nota fora do intervalo, texto acima do limite ou `notas` ausente.
- `404 Not Found`: entrevista não encontrada.
- Critério de outra vaga ou repetido na lista: ver [seção 8](#8-melhorias-a-serem-implementadas).

## 6. Regras de negócio

As regras abaixo estão implementadas na camada `Aplicacao`.

### Nota geral

Média ponderada pelos pesos, considerando apenas os critérios que já têm nota:

```
notaGeral = soma(nota * peso) / soma(peso)    (arredondada para 2 casas)
```

Exemplo com Comunicação (peso 3) = 8 e Conhecimento técnico (peso 5) = 6,5:

```
(8 * 3 + 6,5 * 5) / (3 + 5) = 56,5 / 8 = 7,06
```

Sem nenhuma nota, `notaGeral` é `null`.

A nota geral não é gravada no banco, é calculada na consulta. Por isso, alterar o peso de um critério muda a nota geral das entrevistas já avaliadas daquela vaga.

### Status da entrevista

Recalculado a cada `PUT /api/entrevistas/{id}/avaliacao`:

- todos os critérios da vaga com nota: `Avaliada`;
- caso contrário: `Enviada`.

Se uma nota for removida numa edição, a entrevista volta para `Enviada`.

### Exclusões

| Registro | Pode ser excluído quando | Alternativa |
|---|---|---|
| Vaga | não tem entrevistas | encerrar a vaga |
| Critério | não tem notas lançadas | manter o critério |
| Candidato | não tem entrevistas | manter o candidato |
| Entrevista | sempre (a avaliação é excluída junto) | - |

Excluir uma vaga também exclui seus critérios.

### Critérios

- Peso entre 1 e 5, validado no DTO e por check constraint no banco.
- Nome único dentro da vaga, sem diferenciar maiúsculas e minúsculas.

### Entrevistas

- A vaga precisa estar aberta e ter pelo menos um critério.
- Vaga e candidato precisam existir.
- Transcrição não pode ser vazia nem passar de 200.000 caracteres.
- Não há restrição para o mesmo candidato ter mais de uma entrevista na mesma vaga.

### Usuários

- E-mail único, sem diferenciar maiúsculas e minúsculas.
- Senha com no mínimo 8 caracteres, armazenada somente como hash.

## 7. Códigos de resposta

| Código | Situação |
|---|---|
| 200 OK | Consulta ou atualização com retorno. |
| 201 Created | Registro criado (geralmente com header `Location`). |
| 204 No Content | Atualização ou exclusão sem retorno. |
| 400 Bad Request | Falha na validação dos dados enviados. |
| 401 Unauthorized | Login com credenciais inválidas. |
| 404 Not Found | Registro não encontrado. |
| 500 Internal Server Error | Erro inesperado. Atualmente também ocorre em violações de regra de negócio (ver seção 8). |

Erros de validação seguem o padrão Problem Details do ASP.NET Core:

```json
{
  "type": "https://tools.ietf.org/html/rfc9110#section-15.5.1",
  "title": "One or more validation errors occurred.",
  "status": 400,
  "errors": {
    "Peso": [ "O peso deve estar entre 1 e 5." ],
    "Titulo": [ "Informe o título da vaga." ]
  }
}
```

## 8. Melhorias a serem implementadas

### Regras de negócio retornando 500

As validações da camada `Aplicacao` lançam `InvalidOperationException`. Como não existe um handler para essa exceção, ela é tratada pelo `UseExceptionHandler` padrão e o cliente recebe 500 sem a mensagem de erro.

Casos afetados:

- registro com e-mail já cadastrado;
- criação de vaga ou critério com nome de critério repetido;
- exclusão de vaga ou candidato com entrevistas, ou de critério com notas;
- envio de entrevista para vaga inexistente, encerrada ou sem critérios, para candidato inexistente, ou com transcrição vazia ou acima de 200.000 caracteres;
- avaliação com critério de outra vaga ou critério repetido.

Correção prevista: implementar um `IExceptionHandler` que converta `InvalidOperationException` em 400 (ou 409) com a mensagem no campo `detail`.

### Ausência de autenticação nos endpoints

O login apenas valida as credenciais e não gera token. Os demais endpoints não exigem autenticação. Para um ambiente de produção seria necessário adicionar JWT ou cookie de autenticação e proteger as rotas com `[Authorize]`.

### Outros pontos

- Se um critério for adicionado a uma vaga que já tem entrevistas avaliadas, elas continuam com status `Avaliada` até a avaliação ser salva novamente.
- `GET /api/entrevistas` retorna a transcrição completa de cada entrevista, e nenhuma listagem tem paginação.
- O exemplo 6 do `Api.http` envia um arquivo `.mp3`, mas a API só aceita `.txt`, então essa requisição retorna 400.
- O Swagger só é habilitado no ambiente de desenvolvimento.
