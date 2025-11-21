# Microserviço de Créditos Constituídos

Microserviço desenvolvido em .NET 8.0 para consulta e integração de créditos constituídos, seguindo os princípios de Clean Architecture.

## 📋 Descrição

Este microserviço oferece APIs RESTful para integração e consulta de créditos constituídos, utilizando mensageria (Kafka) para processamento assíncrono e PostgreSQL para persistência de dados.

## 🏗️ Arquitetura

A solução segue os princípios de **Clean Architecture**, com separação clara de responsabilidades:

- **Domain**: Entidades, interfaces, value objects e regras de negócio
- **Application**: Casos de uso, DTOs, serviços de aplicação e mappers
- **Infrastructure**: EF Core, repositórios, clientes de mensageria (Kafka) e configurações
- **Api**: Controllers, health checks e configuração da API
- **Worker**: BackgroundService para consumo de mensagens Kafka

## 🛠️ Stack Tecnológica

- **.NET 8.0** - Framework principal
- **Entity Framework Core 8.0** - ORM para acesso a dados
- **PostgreSQL 15** - Banco de dados relacional
- **Kafka (Confluent)** - Mensageria para processamento assíncrono
- **Docker & Docker Compose** - Containerização e orquestração
- **xUnit + Moq** - Testes unitários

## 📁 Estrutura do Projeto

```
CreditosConstituidos.sln
├── src/
│   ├── CreditosConstituidos.Domain/          # Camada de domínio
│   ├── CreditosConstituidos.Application/     # Camada de aplicação
│   ├── CreditosConstituidos.Infrastructure/   # Camada de infraestrutura
│   ├── CreditosConstituidos.Api/             # API REST
│   └── CreditosConstituidos.Worker/          # Background Worker
└── tests/
    └── CreditosConstituidos.Tests/            # Testes unitários
```

## 🚀 Como Executar

### Pré-requisitos

- Docker e Docker Compose instalados
- .NET 8.0 SDK (para desenvolvimento local)

### Executando com Docker Compose

1. Clone o repositório:
```bash
git clone <repository-url>
cd desafio_API
```

2. Execute o docker-compose:
```bash
docker-compose up -d
```

Isso irá subir todos os serviços:
- **API** na porta 8080
- **PostgreSQL** na porta 5432
- **Kafka** na porta 9092
- **Zookeeper** na porta 2181
- **Kafka UI** na porta 8081
- **Worker** (background service)

3. Aguarde alguns segundos para todos os serviços iniciarem e as migrations serem aplicadas.

4. Acesse:
   - **API Swagger**: http://localhost:8080/swagger
   - **Kafka UI**: http://localhost:8081
   - **Health Check (Liveness)**: http://localhost:8080/self
   - **Health Check (Readiness)**: http://localhost:8080/ready

### Executando Localmente (Desenvolvimento)

1. Configure o PostgreSQL e Kafka localmente ou use Docker apenas para esses serviços:
```bash
docker-compose up -d postgres zookeeper kafka
```

2. Configure as variáveis de ambiente ou ajuste o `appsettings.json`:
```json
{
  "ConnectionStrings": {
    "PostgreSQL": "Host=localhost;Port=5432;Database=creditos_constituidos;Username=postgres;Password=postgres"
  },
  "Kafka": {
    "BootstrapServers": "localhost:9092",
    "TopicName": "integrar-credito-constituido-entry"
  }
}
```

3. Execute as migrations:
```bash
dotnet ef database update --project src/CreditosConstituidos.Infrastructure --startup-project src/CreditosConstituidos.Api
```

4. Execute a API:
```bash
cd src/CreditosConstituidos.Api
dotnet run
```

5. Execute o Worker (em outro terminal):
```bash
cd src/CreditosConstituidos.Worker
dotnet run
```

## 📡 Endpoints da API

### POST /api/creditos/integrar-credito-constituido

Publica mensagens no Kafka para processamento assíncrono.

**Request:**
```json
[
  {
    "numeroCredito": "123456",
    "numeroNfse": "7891011",
    "dataConstituicao": "2024-02-25",
    "valorIssqn": 1500.75,
    "tipoCredito": "ISSQN",
    "simplesNacional": "Sim",
    "aliquota": 5.0,
    "valorFaturado": 30000.00,
    "valorDeducao": 5000.00,
    "baseCalculo": 25000.00
  }
]
```

**Response:** `202 Accepted`
```json
{
  "success": true
}
```

### GET /api/creditos/{numeroNfse}

Retorna lista de créditos por número de NFS-e.

**Response:** `200 OK`
```json
[
  {
    "numeroCredito": "123456",
    "numeroNfse": "7891011",
    "dataConstituicao": "2024-02-25",
    "valorIssqn": 1500.75,
    "tipoCredito": "ISSQN",
    "simplesNacional": "Sim",
    "aliquota": 5.0,
    "valorFaturado": 30000.00,
    "valorDeducao": 5000.00,
    "baseCalculo": 25000.00
  }
]
```

### GET /api/creditos/credito/{numeroCredito}

Retorna um único crédito por número de crédito.

**Response:** `200 OK` ou `404 Not Found`

### Health Checks

- **GET /self** - Liveness check (retorna 200 OK se o serviço está no ar)
- **GET /ready** - Readiness check (valida conexão com banco e Kafka)

## 🔄 Fluxo de Processamento

1. **API recebe requisição** → POST `/api/creditos/integrar-credito-constituido`
2. **API publica mensagens** → Uma mensagem por crédito no tópico `integrar-credito-constituido-entry`
3. **Worker consome mensagens** → A cada 500ms, verifica novas mensagens
4. **Worker processa** → Desserializa, valida e persiste no banco (um a um)
5. **Consultas GET** → Publicam eventos de auditoria no tópico `consulta-auditoria`

## 🧪 Testes

Execute os testes unitários:

```bash
dotnet test
```

Os testes incluem:
- Testes de domínio (validações de regras de negócio)
- Testes de serviços (com mocks usando Moq)
- Testes de repositórios (usando In-Memory Database)

## 📊 Banco de Dados

### Tabela: `credito`

```sql
CREATE TABLE credito
(
    id BIGINT GENERATED BY DEFAULT AS IDENTITY,
    numero_credito VARCHAR(50) NOT NULL,
    numero_nfse VARCHAR(50) NOT NULL,
    data_constituicao DATE NOT NULL,
    valor_issqn DECIMAL(15, 2) NOT NULL,
    tipo_credito VARCHAR(50) NOT NULL,
    simples_nacional BOOLEAN NOT NULL,
    aliquota DECIMAL(5, 2) NOT NULL,
    valor_faturado DECIMAL(15, 2) NOT NULL,
    valor_deducao DECIMAL(15, 2) NOT NULL,
    base_calculo DECIMAL(15, 2) NOT NULL
);
```

As migrations são aplicadas automaticamente na inicialização da API.

## 🔧 Variáveis de Ambiente

### API e Worker

- `ConnectionStrings__PostgreSQL` - String de conexão do PostgreSQL
- `Kafka__BootstrapServers` - Servidores Kafka (ex: `kafka:9092`)
- `Kafka__TopicName` - Nome do tópico principal (padrão: `integrar-credito-constituido-entry`)
- `Kafka__AuditoriaTopicName` - Nome do tópico de auditoria (padrão: `consulta-auditoria`)
- `Kafka__GroupId` - Group ID do consumer (padrão: `creditos-constituidos-worker`)
- `ASPNETCORE_ENVIRONMENT` - Ambiente (Development/Production)

## 📝 Observações Importantes

1. **Conversão SimplesNacional**: A API recebe string ("Sim"/"Não") e converte para boolean no domínio
2. **Processamento Assíncrono**: A API não grava diretamente no banco; apenas publica mensagens no Kafka
3. **Worker**: Processa mensagens a cada 500ms e persiste créditos um a um (não em bulk)
4. **Auditoria**: Consultas GET publicam eventos de auditoria automaticamente

## 🏛️ Padrões e Boas Práticas

- **SOLID**: Separação de responsabilidades, inversão de dependências
- **Clean Architecture**: Camadas bem definidas e desacopladas
- **Repository Pattern**: Abstração do acesso a dados
- **Dependency Injection**: Uso nativo do ASP.NET Core
- **Health Checks**: Monitoramento de saúde do serviço
- **Testes Unitários**: Cobertura de domínio, serviços e repositórios

## 📄 Documentação Adicional

### Documentos de Teste

- **[TESTE_ROTEIRO.md](./TESTE_ROTEIRO.md)** - Roteiro completo de testes com comandos para subir containers e testar todos os endpoints
- **[TESTE_PASSO_A_PASSO.md](./TESTE_PASSO_A_PASSO.md)** - Detalhamento de cada teste com requests, responses esperados e validações específicas

### Guia do Projeto

- **[GUIA_PROJETO.md](./GUIA_PROJETO.md)** - Guia completo do projeto com arquitetura detalhada, decisões técnicas, padrões implementados e respostas para perguntas de entrevistas

### Scripts de Teste Rápido

- **PowerShell:** `.\testar-api.ps1` (Windows)
- **Bash:** `./testar-api.sh` (Linux/Mac)

Execute os scripts para testes automatizados básicos.

## 📄 Licença

Este projeto foi desenvolvido como parte de um desafio técnico.

