Projeto Hands-on: Plataforma de Assinaturas SaaS (B2B)

Pensa num sistema que empresas usam para gerenciar planos, usuários, pagamentos e notificações.
É simples de explicar numa entrevista, mas rico em decisões arquiteturais.

Stack

Backend: .NET 8 / .NET 6

Frontend: Angular 15+ (mas serve 8+)

DB: SQL Server + (extra) Cosmos DB

Cloud: Azure App Service, Azure Functions, Key Vault

Mensageria: Azure Service Bus ou RabbitMQ

CI/CD: GitHub Actions ou Azure DevOps

Infra: Docker (+ opcional Kubernetes)

1️⃣ Backend (.NET) – o que praticar
Domínio

Modela algo assim:

Company

User

Subscription

Plan

Invoice

Payment

👉 Aqui já dá pra mostrar DDD light:

Entities

Value Objects (Money, Email)

Services de domínio

API RESTful

CRUD de empresas, usuários e planos

Endpoint de assinatura:

POST /subscriptions/activate


Boas práticas que entrevistador ama ouvir:

Versionamento de API (/api/v1)

DTOs separados de entidades

Response padrão (ProblemDetails)

Entity Framework Core

Migrations

Índices

Soft delete

Transactions

Query otimizada (AsNoTracking, Includes conscientes)

2️⃣ Arquitetura (parte que mais pesa pra Senior)

Implementa Clean Architecture ou algo próximo:

/Domain
/Application
/Infrastructure
/API


Demonstra:

Dependency Inversion

Interfaces no Core

Infra desacoplada

📌 Treina explicar:

“Se amanhã eu trocar SQL Server por Cosmos DB, o impacto é mínimo.”

3️⃣ Integrações & Cloud (Azure)
Azure App Service

API publicada

Config via environment variables

Azure Key Vault

Connection strings

Secrets de API externa (ex: gateway de pagamento fake)

Azure Functions

Cria uma Function tipo:

Enviar e-mail quando assinatura é criada

Processar cobrança recorrente

👉 Excelente pra mostrar event-driven architecture

4️⃣ Mensageria (diferencial forte)

Fluxo exemplo:

API cria assinatura

Publica evento SubscriptionCreated

Consumer:

Envia e-mail

Gera invoice

Atualiza status

Pode usar:

Azure Service Bus OU

RabbitMQ local (Docker)

Na entrevista você fala:

“Uso mensageria pra desacoplar processos e garantir resiliência.”

💥 Senior vibes instantâneas.

5️⃣ Frontend (Angular)
Funcionalidades

Login

Dashboard de assinaturas

CRUD de planos

Histórico de pagamentos

Práticas importantes

Services separados

Interceptors (auth / erro)

Reactive Forms

Guards

Lazy loading de módulos

Extra:

Tratamento global de erros

Loading state centralizado

6️⃣ Testes (obrigatório pra senior)
Backend

Unit tests (xUnit / NUnit)

Testes de Service e Domain

Mocks com Moq

Testes de integração com banco em memória

Frontend

Testes básicos de component

Service com HttpTestingController

Treina falar:

“Cobertura onde faz sentido, foco em regras de negócio.”

7️⃣ CI/CD
Pipeline básico

Build

Test

Docker build

Deploy automático

Com:

GitHub Actions ou

Azure DevOps

Mesmo simples, isso pontua muito.

8️⃣ Docker & (opcional) Kubernetes
Docker

API

Angular

SQL Server

RabbitMQ

Kubernetes (se sobrar tempo)

Deployment simples

Service

ConfigMap / Secret

Não precisa ser expert — mostrar noção já ajuda.

9️⃣ Como vender isso na entrevista

Treina responder assim:

“Eu costumo praticar criando um SaaS completo. Uso Clean Architecture no backend, mensageria pra desacoplamento, Azure pra cloud nativa e CI/CD desde o início.”

Isso mostra:
✅ Arquitetura
✅ Cloud
✅ Código limpo
✅ Mentalidade de produto
✅ Senioridade real

Se quiser, no próximo passo eu posso:

Montar o backlog desse projeto (tipo Jira)

Criar perguntas de entrevista baseadas nesse projeto

Ou montar um roteiro de explicação de arquitetura pra entrevista

Só me dizer qual você quer atacar primeiro 🚀