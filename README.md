# Task Management API

API REST para gerenciamento de tarefas, desenvolvida em C# com ASP.NET Core e Entity Framework Core. O projeto permite cadastrar, consultar, editar, excluir e alterar o status de tarefas, com persistência em SQLite, documentação interativa via Swagger UI e testes automatizados de integração.

## 🚀 Funcionalidades

- Cadastro de tarefas com status inicial `Pending` e data de criação em UTC.
- Listagem e consulta individual por identificador.
- Atualização de título e descrição, preservando a data de criação e o status.
- Alteração independente de status e exclusão de tarefas.
- Validação de dados de entrada por DTOs e Data Annotations.
- Documentação OpenAPI e interface Swagger UI.
- Testes automatizados com xUnit e SQLite em memória.

## 🛠️ Tecnologias

| Tecnologia | Versão / finalidade |
| --- | --- |
| C# / .NET | .NET 10 (LTS) |
| ASP.NET Core | Web API com Controllers |
| Entity Framework Core | 10.0.15 |
| SQLite | Banco de dados relacional local |
| Microsoft.AspNetCore.OpenApi | 10.0.15 |
| Swashbuckle.AspNetCore.SwaggerUI | 11.0.1 |
| xUnit | 2.9.3 |
| Git | Controle de versão |

## 📋 Pré-requisitos

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0). Ambiente utilizado: SDK 10.0.404.
- Git, caso a obtenção do código seja por clonagem do repositório.
- Navegador para acessar o Swagger UI.

O SQLite é disponibilizado pelas dependências NuGet do projeto; não é necessário instalar um servidor de banco de dados. A ferramenta `sqlite3` de linha de comando é opcional, apenas para inspeção direta do banco.

## ▶️ Como executar

Obtenha o código pelo botão **Code → Download ZIP** do GitHub ou clone o repositório pela URL indicada na página do projeto. Se estiver utilizando o ZIP de entrega, extraia-o primeiro. Abra um terminal na raiz do projeto, onde se encontra `TaskManagement.slnx`.

**1. Restaurar dependências e ferramenta local do EF Core:**

```bash
dotnet restore TaskManagement.slnx
dotnet tool restore
```

**2. Criar ou atualizar o banco de dados:**

```bash
dotnet ef database update --project src/TaskManagement.Api
```

O comando aplica as migrations existentes e cria o banco quando necessário. O arquivo `src/TaskManagement.Api/tasks.db` é gerado localmente e não é versionado no Git. O ZIP de entrega poderá conter uma cópia do banco já inicializado; nesse caso, a atualização aplica somente migrations ainda pendentes.

**3. Compilar:**

```bash
dotnet build TaskManagement.slnx
```

**4. Executar a API:**

```bash
dotnet run --project src/TaskManagement.Api --launch-profile https
```

Com o servidor em execução, acesse:

- Swagger UI: <https://localhost:7296/swagger/index.html>
- Documento OpenAPI: <https://localhost:7296/openapi/v1.json>

O perfil `https` utiliza o ambiente `Development`, necessário para disponibilizar a documentação interativa. Se o navegador não abrir automaticamente, acesse a URL manualmente. Se o certificado HTTPS de desenvolvimento ainda não for confiável, em ambiente local execute `dotnet dev-certs https --trust` e aceite a confirmação do sistema, quando disponível. Encerre a aplicação com `Ctrl + C`.

## 📡 Endpoints REST

| Método | Rota | Operação | Respostas principais |
| --- | --- | --- | --- |
| GET | `/api/tasks` | Listar tarefas | 200 |
| GET | `/api/tasks/{id}` | Consultar por ID | 200, 404 |
| POST | `/api/tasks` | Cadastrar tarefa | 201, 400 |
| PUT | `/api/tasks/{id}` | Atualizar título e descrição | 200, 400, 404 |
| PATCH | `/api/tasks/{id}/status` | Alterar status | 200, 400, 404 |
| DELETE | `/api/tasks/{id}` | Excluir tarefa | 204, 404 |

A resposta de criação (`201 Created`) inclui o recurso cadastrado e o cabeçalho `Location`. Requisições inválidas retornam `400 Bad Request`, e a consulta de um recurso inexistente retorna `404 Not Found`.

### Modelo e status

| Campo | Tipo | Regra |
| --- | --- | --- |
| `id` | Inteiro | Gerado pelo banco |
| `title` | String | Obrigatório; até 150 caracteres |
| `description` | String | Opcional; até 1.000 caracteres |
| `createdAt` | DateTime | Definido pela aplicação em UTC |
| `status` | Enum | `0`, `1` ou `2` |

| Valor | Status |
| --- | --- |
| 0 | `Pending` |
| 1 | `InProgress` |
| 2 | `Completed` |

São permitidas transições entre os três estados. O endpoint PATCH exige um status válido e não altera as demais propriedades.

### Exemplos de uso

Pelo Swagger, expanda o endpoint, clique em **Try it out**, informe os dados e clique em **Execute**.

**Cadastrar tarefa — POST `/api/tasks`:**

```json
{
  "title": "Study ASP.NET Core",
  "description": "Learn about REST APIs"
}
```

**Atualizar tarefa — PUT `/api/tasks/{id}`:**

```json
{
  "title": "Study REST APIs",
  "description": "Understand CRUD operations"
}
```

**Alterar status — PATCH `/api/tasks/{id}/status`:**

```json
{
  "status": 2
}
```

Use o ID retornado pelo cadastro nas operações individuais. Opcionalmente, com o certificado HTTPS local confiável, consulte a API pelo terminal:

```bash
curl -i https://localhost:7296/api/tasks
```

## 🧱 Estrutura do projeto

```text
Task-Management-API/
├── src/
│   └── TaskManagement.Api/
│       ├── Controllers/
│       ├── Data/
│       ├── DTOs/
│       ├── Migrations/
│       ├── Models/
│       ├── Properties/
│       ├── Services/
│       ├── Program.cs
│       ├── appsettings.json
│       ├── appsettings.Development.json
│       └── TaskManagement.Api.csproj
├── tests/
│   └── TaskManagement.Api.Tests/
│       ├── TaskServiceTests.cs
│       └── TaskManagement.Api.Tests.csproj
├── .gitignore
├── dotnet-tools.json
├── TaskManagement.slnx
└── README.md
```

Estrutura simplificada: arquivos auxiliares e artefatos gerados não são exibidos.

- **Controllers:** roteamento HTTP, recebimento de DTOs e respostas HTTP.
- **Services:** regras de negócio, operações CRUD e alteração de status; contrato `ITaskService` e implementação `TaskService`.
- **DTOs:** contratos de entrada e saída e validação de dados.
- **Models:** entidade `TaskItem` e enum `TaskItemStatus`.
- **Data:** `AppDbContext`, configuração da entidade e acesso ao SQLite.
- **Migrations:** histórico de criação e evolução do esquema do banco.
- **Tests:** testes de integração da camada de serviços.

Fluxo de uma requisição: cliente HTTP → Controller → Service → EF Core → SQLite; o resultado retorna pela API através dos DTOs de resposta.

## ✅ Testes automatizados

Na raiz do projeto, com ou sem o servidor em execução:

```bash
dotnet test TaskManagement.slnx
```

Para exibir os nomes e resultados dos testes:

```bash
dotnet test TaskManagement.slnx --logger "console;verbosity=normal"
```

A suíte contém **16 casos de teste de integração**, incluindo cadastro, listagem, consulta de recurso inexistente, atualização, exclusão, três status válidos e cenários inválidos. Cada caso utiliza um banco SQLite em memória independente. O banco principal não é utilizado pela suíte.

Resultado validado no desenvolvimento: **16 aprovados, 0 falhas e 0 ignorados**, em duas execuções consecutivas. Também foram realizados testes manuais HTTP com cURL e Swagger UI e verificações de persistência com SQLite. Os testes automatizados verificam a camada de serviços; não são testes de integração do pipeline HTTP completo.

## 💡 Decisões técnicas

- **Separação de responsabilidades:** Controllers tratam HTTP; Services concentram regras de negócio; EF Core gerencia a persistência.
- **DTOs específicos:** evitam expor a entidade diretamente e restringem os campos modificáveis. A validação usa Data Annotations e verificações complementares no Service.
- **SQLite:** reduz a complexidade de configuração e facilita a execução local. Migrations permitem reproduzir a estrutura do banco.
- **Operações assíncronas:** acesso aos dados com métodos assíncronos do EF Core e propagação de `CancellationToken`.
- **OpenAPI nativo + Swagger UI:** reaproveita o gerador do ASP.NET Core, sem adicionar um segundo gerador de documentação.
- **Isolamento dos testes:** SQLite em memória com uma conexão por caso, preservando o banco da aplicação.
- **Versionamento incremental:** commits organizados por responsabilidade, com mensagens no formato Conventional Commits.

## 🔮 Melhorias futuras

- Paginação e filtros por status nas listagens.
- Testes automatizados do pipeline HTTP com `WebApplicationFactory`.
- Pipeline de CI para compilação e execução dos testes.
- Medição de cobertura de código e ampliação de cenários de validação.
- Autenticação e autorização, caso a aplicação evolua para uso multiusuário.

## 👨‍💻 Autor

**Diuel da Silva Moura**
