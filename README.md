# Task Management API

API REST para gerenciamento de tarefas, desenvolvida em C# com ASP.NET Core e Entity Framework Core. O projeto permite cadastrar, consultar, editar, excluir e alterar o status de tarefas, com persistência em SQLite, documentação interativa via Swagger UI e testes automatizados de integração.

## 🚀 Funcionalidades

- Cadastro de tarefas com status inicial `Pending` e data de criação em UTC.
- Listagem e consulta individual por identificador.
- Atualização de título e descrição, preservando a data de criação e o status.
- Alteração independente de status e exclusão de tarefas.
- Validação de dados de entrada por DTOs e Data Annotations.
- Documentação OpenAPI e interface Swagger UI, com resumos e descrições dos seis endpoints e valores de status permitidos.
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

A aplicação utiliza `net10.0` e pode ser executada a partir do código-fonte em versões compatíveis de Windows, macOS e Linux, desde que o ambiente .NET esteja instalado corretamente.

- [.NET 10 SDK (LTS)](https://dotnet.microsoft.com/download/dotnet/10.0), na arquitetura do computador (x64 ou Arm64, conforme o sistema). Ambiente utilizado no desenvolvimento: SDK 10.0.404. Não é necessário instalar exatamente esse patch; utilize uma versão atualizada do SDK 10.
- Acesso às fontes NuGet para restaurar os pacotes e a ferramenta local, caso ainda não estejam no cache.
- Git, somente se optar por clonar o repositório.
- Navegador para acessar o Swagger UI.
- Permissão de escrita na pasta do projeto para compilação e atualização do banco SQLite.

O SDK 10 inclui os runtimes .NET e ASP.NET Core 10. Uma instalação que contenha apenas o .NET 11 (ou apenas o .NET 8 ou 9) não atende aos requisitos de execução padrão deste projeto. Versões diferentes do .NET podem coexistir.

### 1. Instalar o SDK conforme o sistema operacional

| Sistema | Orientação oficial |
| --- | --- |
| Windows | [Instalação no Windows](https://learn.microsoft.com/pt-br/dotnet/core/install/windows) — selecione o SDK 10 para x64 ou Arm64, conforme o computador. |
| macOS | [Instalação no macOS](https://learn.microsoft.com/pt-br/dotnet/core/install/macos) — selecione Arm64 para Apple Silicon ou x64 para Intel. |
| Linux | [Instalação no Linux](https://learn.microsoft.com/pt-br/dotnet/core/install/linux) — siga as instruções da distribuição e arquitetura para o SDK 10. |

#### Alternativas por gerenciador de pacotes

**Windows (WinGet, se disponível):**

```powershell
winget install Microsoft.DotNet.SDK.10
```

**macOS (Homebrew, se já instalado):**

```bash
brew install --cask dotnet-sdk@10
```

Consulte o [pacote oficial do Homebrew](https://formulae.brew.sh/cask/dotnet-sdk%4010). O pacote versionado instala o SDK 10; outras versões podem coexistir. Se o Homebrew indicar conflitos, utilize o instalador oficial da Microsoft e confira o caminho do executável utilizado pelo terminal. Não é necessário instalar Homebrew para executar o projeto.

**Linux:** siga a [instalação oficial por distribuição](https://learn.microsoft.com/pt-br/dotnet/core/install/linux). A configuração dos repositórios e os comandos variam conforme a distribuição, a versão e a arquitetura. Selecione explicitamente o SDK 10, não apenas a versão mais recente disponível.

### 2. Conferir o ambiente antes da execução

Abra um terminal e execute os comandos individualmente:

```bash
dotnet --list-sdks
```

Confirme que há um SDK `10.0.xxx` instalado. Se o comando `dotnet` não for encontrado ou o SDK 10 estiver ausente, instale-o conforme a seção anterior e reabra o terminal.

```bash
dotnet --list-runtimes
```

Confirme a presença dos dois runtimes abaixo (a versão de manutenção pode variar):

- `Microsoft.NETCore.App 10.0.x`
- `Microsoft.AspNetCore.App 10.0.x`

**Se algum dos runtimes acima estiver ausente, não prossiga para a execução da API ou das migrations.** Mesmo que o computador possua o .NET 11, é necessário disponibilizar os runtimes da versão 10 para este projeto, na configuração padrão.

#### Como instalar os componentes ausentes

1. Acesse a [página oficial de download do .NET 10](https://dotnet.microsoft.com/en-us/download/dotnet/10.0).
2. Na seção **SDK (Build apps)**, escolha uma versão atualizada do SDK 10 e siga a orientação correspondente:
   - **Windows:** na coluna **Installers**, selecione x64 ou Arm64, conforme a arquitetura do computador, e execute o instalador.
   - **macOS:** na coluna **Installers**, selecione **Arm64 (Apple Silicon)** para Macs com processador Apple ou **x64 (Intel)** para Macs Intel. Abra o arquivo `.pkg` baixado e conclua a instalação.
   - **Linux:** utilize as instruções do gerenciador de pacotes para sua distribuição e arquitetura, instalando o SDK 10 conforme a [documentação oficial](https://learn.microsoft.com/pt-br/dotnet/core/install/linux).
3. O SDK inclui os runtimes `Microsoft.NETCore.App` e `Microsoft.AspNetCore.App` da versão correspondente. Não é necessário desinstalar outras versões do .NET.
4. Feche e reabra o terminal. Confira novamente os SDKs:

```bash
dotnet --list-sdks
```

5. Confira novamente os runtimes:

```bash
dotnet --list-runtimes
```

Exemplo de resultado válido (caminhos omitidos; os números de manutenção podem variar):

```text
Microsoft.AspNetCore.App 10.0.15
Microsoft.NETCore.App 10.0.15
```

6. Prossiga para **Como executar** somente depois de confirmar o SDK 10 e os dois runtimes 10.0.x.

Se os runtimes continuarem ausentes após a instalação, execute:

```bash
dotnet --info
```

Verifique a arquitetura e o caminho da instalação utilizada pelo terminal. Pode haver instalações do .NET em caminhos ou arquiteturas diferentes. No macOS/Linux, identifique também o executável utilizado:

```bash
which dotnet
```

No Windows, utilize:

```powershell
where.exe dotnet
```

Consulte as orientações oficiais do seu sistema antes de prosseguir. Não altere a versão alvo do projeto para contornar a falta de runtime.

O comando `dotnet --version` pode mostrar um SDK mais recente quando há várias versões instaladas; isso não substitui a conferência dos runtimes. O comando `dotnet restore` restaura dependências NuGet, e `dotnet tool restore` restaura ferramentas locais; nenhum deles instala os runtimes do .NET ausentes.

O SQLite é disponibilizado pelas dependências NuGet do projeto; não é necessário instalar um servidor de banco de dados. A ferramenta `sqlite3` de linha de comando é opcional, apenas para inspeção direta do banco.

## ▶️ Como executar

### 1. Obter o código-fonte e abrir o terminal

- **GitHub:** utilize **Code → Download ZIP** e extraia os arquivos ou clone o [repositório](https://github.com/diuelmoura/Task-Management-API). O banco SQLite não é versionado e deverá ser criado pelas migrations.
- **ZIP de entrega:** extraia o arquivo `Task-Management-API-Diuel-Moura.zip`. Esse pacote contém o banco `src/TaskManagement.Api/tasks.db` já inicializado.

Abra o terminal na pasta extraída ou clonada que contém `TaskManagement.slnx`, `dotnet-tools.json`, `src/` e `tests/`. Execute os próximos comandos nessa pasta. Não é necessário utilizar PowerShell, Git Bash ou um IDE específico: o mesmo fluxo da CLI .NET é aplicável nos três sistemas, respeitando a instalação e a configuração local.

**Importante:** execute as etapas na ordem indicada, um comando de cada vez. Se um comando obrigatório falhar, corrija o problema antes de continuar. O Swagger abrir não garante que o banco esteja preparado.

### 2. Restaurar as dependências NuGet

```bash
dotnet restore TaskManagement.slnx
```

Esse comando prepara as dependências da API e do projeto de testes. Embora `dotnet build` e `dotnet run` normalmente realizem a restauração implicitamente, a etapa é explicitada para facilitar o diagnóstico de erros.

### 3. Preparar o banco de dados

**Execute esta etapa tanto para o GitHub quanto para o ZIP de entrega (fluxo recomendado).** Para o GitHub, ela é obrigatória na primeira execução; para o ZIP com banco íntegro e atualizado, funciona como conferência adicional. Assim, o mesmo roteiro atende aos dois tipos de entrega.

Restaure a ferramenta local de migrations declarada em `dotnet-tools.json`:

```bash
dotnet tool restore
```

Verifique a ferramenta restaurada (versão esperada: 10.0.15):

```bash
dotnet ef --version
```

Crie ou atualize o banco:

```bash
dotnet ef database update --project src/TaskManagement.Api
```

O EF Core cria `src/TaskManagement.Api/tasks.db` quando necessário e aplica somente as migrations pendentes. Se o banco já estiver atualizado, a mensagem esperada é `No migrations were applied. The database is already up to date.`

A primeira aplicação da migration deve informar `Applying migration '20261205175208_InitialCreate'` e finalizar com `Done.`. Um banco recém-criado contém a tabela `Tasks`, mas nenhuma tarefa cadastrada. Não há seed de tarefas.

**Não prossiga se a migration falhar.** Um arquivo `tasks.db` existente não garante a presença das tabelas. Opcionalmente, caso a ferramenta `sqlite3` esteja instalada, confira as tabelas:

```bash
sqlite3 -readonly src/TaskManagement.Api/tasks.db ".tables"
```

A tabela `Tasks` deve aparecer, juntamente com as tabelas de controle do EF Core. Se a migration informar que o banco está atualizado, mas a API continuar sem a tabela, confira se ambos os processos utilizam o mesmo arquivo e a mesma configuração de conexão. Não exclua o banco sem backup.

### 4. Compilar a solução

```bash
dotnet build TaskManagement.slnx
```

Resultado esperado: compilação bem-sucedida da API e do projeto de testes. Essa verificação explícita é recomendada, embora `dotnet run` também compile por padrão.

### 5. Preparar o certificado HTTPS de desenvolvimento

```bash
dotnet dev-certs https --trust
```

Execute em ambiente local e aceite a confirmação do sistema, se solicitada. A confiança do certificado no Linux pode depender da distribuição e do navegador. Se houver problemas, consulte a [documentação oficial de HTTPS no ASP.NET Core](https://learn.microsoft.com/pt-br/aspnet/core/security/enforcing-ssl?view=aspnetcore-10.0). Não é necessário desabilitar verificações de segurança do navegador.

### 6. Executar a API

```bash
dotnet run --project src/TaskManagement.Api --launch-profile https
```

O perfil `https` utiliza o ambiente `Development`, necessário para disponibilizar a documentação interativa. Aguarde a mensagem `Application started` e confira a URL HTTPS indicada em `Now listening on`. Mantenha o terminal aberto durante o uso da API.

Com o servidor em execução, acesse:

- Swagger UI: <https://localhost:7296/swagger/index.html>
- Documento OpenAPI: <https://localhost:7296/openapi/v1.json>

Se o navegador não abrir automaticamente, acesse a URL manualmente. Encerre a aplicação com `Ctrl + C`.

### 7. Validar a primeira requisição

No Swagger, expanda `GET /api/Tasks`, clique em **Try it out** e depois em **Execute**. O resultado esperado é HTTP `200 OK`.

- GitHub / banco recém-criado: `[]` (lista vazia, comportamento normal).
- ZIP de entrega: a lista reflete os registros incluídos no banco.

Em seguida, crie uma tarefa usando o exemplo de POST na seção **Endpoints REST**. Use o ID retornado para testar as operações individuais. Abrir o Swagger não substitui essa verificação.

### 8. Executar os testes automatizados (opcional para iniciar a API)

```bash
dotnet test TaskManagement.slnx
```

Resultado esperado: 16 testes aprovados, 0 falhas e 0 ignorados.

### 🔧 Solução de problemas

| Mensagem ou sintoma | Orientação |
| --- | --- |
| `You must install or update .NET to run this application` ou `Framework: Microsoft.NETCore.App, version 10.0.0` | Confirme a presença do runtime .NET 10 e do ASP.NET Core 10 com `dotnet --list-runtimes`. Instale o SDK 10 na arquitetura correta, se necessário. Ter somente o .NET 11 não é suficiente. |
| `dotnet ef` não encontrado | Na raiz do projeto, execute `dotnet tool restore` e depois `dotnet ef --version`. |
| `No migrations were applied` | Mensagem normal quando o banco já está atualizado. |
| `no such table: Tasks` | Encerre a API com Ctrl+C, execute a etapa 3 de migrations até concluir com sucesso e reinicie a API. Se persistir, confira o caminho do banco utilizado pelo EF Core e pela aplicação. |
| GET retorna `[]` com HTTP 200 | Comportamento esperado em um banco recém-criado. Cadastre uma tarefa pelo POST. |
| PATCH retorna HTTP 400 | Utilize um número inteiro entre os valores 0, 1 e 2, sem aspas; confira a sintaxe JSON e a mensagem de validação. |
| Erro de certificado HTTPS | Execute `dotnet dev-certs https --trust` e consulte as orientações para o sistema e navegador. |
| Porta em uso | Encerre a outra instância que estiver utilizando a porta ou ajuste o perfil de inicialização e utilize a nova URL exibida no terminal. |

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
| 0 | `Pending` (Pendente) |
| 1 | `InProgress` (Em andamento) |
| 2 | `Completed` (Concluída) |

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

O exemplo acima altera somente o status para `Completed`. Para definir `Pending`, envie `0`; para `InProgress`, envie `1`. Use valores numéricos sem aspas. A descrição do PATCH no Swagger também apresenta os três valores permitidos.

**Exemplo de status inválido:**

```json
{
  "status": 99
}
```

Resultado: HTTP `400 Bad Request`, com a mensagem de validação no campo `errors.Status`:

```text
Invalid task status. Allowed values: 0 (Pending), 1 (InProgress), 2 (Completed).
```

JSON malformado pode gerar uma mensagem de desserialização diferente. O editor JSON do Swagger aceita digitação livre, mas a API rejeita os valores inválidos.

**Roteiro funcional sugerido:**

| Ordem | Operação | HTTP esperado |
| --- | --- | --- |
| 1 | GET — listar tarefas | 200 |
| 2 | POST — criar uma tarefa de teste | 201 |
| 3 | GET por ID — consultar a tarefa criada | 200 |
| 4 | PUT — editar título e descrição | 200 |
| 5 | PATCH — alterar status para 2 | 200 |
| 6 | PATCH — tentar status 99 | 400 |
| 7 | GET por ID — confirmar que o status continua 2 | 200 |
| 8 | DELETE — excluir apenas a tarefa de teste | 204 |
| 9 | GET por ID — confirmar exclusão | 404 |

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

Resultado validado no desenvolvimento: **16 aprovados, 0 falhas e 0 ignorados**, em sucessivas execuções no Windows, inclusive após as melhorias na documentação OpenAPI e nas mensagens de validação. Também foram realizados testes manuais HTTP com cURL e Swagger UI e verificações de persistência com SQLite. Os testes automatizados verificam a camada de serviços; não são testes de integração do pipeline HTTP completo.

### Validação em diferentes ambientes

- **Windows:** compilação, execução da API, testes manuais e 16 testes automatizados validados; a versão anterior do pacote também foi executada após extração independente na mesma máquina.
- **macOS ARM64:** compilação, inicialização do servidor, acesso ao Swagger, criação do banco por migrations e listagem inicial validados em outra máquina antes das últimas melhorias de documentação. A suíte automatizada e a versão atualizada do pacote ainda não foram confirmadas nesse ambiente.
- **Linux:** execução prevista em distribuições e arquiteturas suportadas pelo .NET 10; não validada diretamente.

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
