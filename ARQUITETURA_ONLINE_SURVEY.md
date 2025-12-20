# 🏗️ Documentação Arquitetural - OnlineSurvey

## 📋 Visão Geral

OnlineSurvey é uma API REST desenvolvida em .NET 9 para gerenciamento de pesquisas online. O sistema permite criar pesquisas com perguntas de múltipla escolha, coletar respostas e gerar estatísticas em tempo real.

---

## 🎯 Objetivos do Sistema

- Permitir criação e gerenciamento de pesquisas (surveys)
- Adicionar perguntas com múltiplas alternativas
- Controlar ciclo de vida das pesquisas (Rascunho → Publicada → Encerrada)
- Coletar respostas de usuários
- Gerar estatísticas automaticamente (contagens e percentuais)

---

## 🏛️ Arquitetura do Sistema

### Tipo de Arquitetura: **Arquitetura em Camadas (Layered Architecture)**

O sistema foi estruturado em **4 camadas principais**:

```
┌─────────────────────────────────────┐
│     API Layer (Presentation)        │  ← Controllers
├─────────────────────────────────────┤
│     Application Layer                │  ← Services + DTOs
├─────────────────────────────────────┤
│     Domain Layer                     │  ← Entities + Enums
├─────────────────────────────────────┤
│     Data Layer                       │  ← DbContext + Migrations
└─────────────────────────────────────┘
           │
           ▼
    ┌─────────────┐
    │   SQLite    │
    └─────────────┘
```

---

## 📦 Camadas do Sistema

### 1️⃣ **API Layer (OnlineSurvey)**

**Responsabilidade:** Expor endpoints REST e tratar requisições HTTP

**Componentes:**
- **Controllers**
  - `SurveysController` - Gerencia pesquisas
  - `QuestionsController` - Gerencia perguntas
  - `AlternativesController` - Gerencia alternativas
  - `AnswersController` - Gerencia respostas e estatísticas

**Decisões:**
- ✅ Uso de `[ApiController]` para validação automática
- ✅ Rotas aninhadas refletindo hierarquia do domínio
- ✅ Documentação automática com Swagger/OpenAPI
- ✅ Retorno padronizado (200, 201, 204, 400, 404)

---

### 2️⃣ **Application Layer (OnlineSurvey.Application)**

**Responsabilidade:** Lógica de negócio e coordenação

**Componentes:**

**Services:**
- `SurveyService` - Regras de negócio de pesquisas
- `QuestionService` - Regras de negócio de perguntas
- `AlternativeService` - Regras de negócio de alternativas
- `AnswerService` - Regras de negócio de respostas + estatísticas

**DTOs (Data Transfer Objects):**
- `SurveyDTO` - Request/Response de surveys
- `QuestionDTO` - Request/Response de questions
- `AlternativeDTO` - Request/Response de alternatives
- `AnswerDTO` - Request/Response de answers + estatísticas

**Decisões:**
- ✅ Um arquivo DTO por entidade para organização
- ✅ Services contêm validações de negócio
- ✅ Mapeamento de Entity → DTO nos Services
- ✅ Injeção de dependência via interfaces

---

### 3️⃣ **Domain Layer (OnlineSurvey.Domain)**

**Responsabilidade:** Entidades de domínio e regras fundamentais

**Componentes:**

**Entities:**
- `Survey` - Representa uma pesquisa
- `Question` - Representa uma pergunta
- `Alternative` - Representa uma alternativa
- `Answer` - Representa uma resposta de usuário

**Enums:**
- `SurveyStatus` - Draft, Published, Closed

**Decisões:**
- ✅ Entidades anêmicas (sem lógica, apenas dados)
- ✅ Relacionamentos definidos via propriedades de navegação
- ✅ Sem dependências externas (camada pura)

---

### 4️⃣ **Data Layer (OnlineSurvey.Data)**

**Responsabilidade:** Persistência e acesso a dados

**Componentes:**
- `AppDbContext` - Contexto do Entity Framework Core
- `Migrations` - Versionamento do schema do banco

**Decisões:**
- ✅ Entity Framework Core como ORM
- ✅ SQLite como banco de dados
- ✅ Code First com Migrations
- ✅ Relacionamentos cascata configurados

---

## 🔄 Fluxo de Dados

### Exemplo: Criar uma Resposta

```
1. HTTP POST /api/answers
   │
   ▼
2. AnswersController.Create()
   │
   ▼
3. AnswerService.CreateAsync()
   │ ├─ Valida se question existe
   │ ├─ Valida se survey está ativa
   │ ├─ Valida se alternative pertence à question
   │ └─ Cria entidade Answer
   │
   ▼
4. DbContext.Answers.AddAsync()
   │
   ▼
5. DbContext.SaveChangesAsync()
   │
   ▼
6. EF Core → SQL INSERT
   │
   ▼
7. SQLite (Persiste)
   │
   ▼
8. Answer → AnswerResponse (DTO)
   │
   ▼
9. HTTP 201 Created + JSON
```

---

## 🔧 Decisões Arquiteturais

### 1. **Por que NÃO usar Repository Pattern?**

**Decisão:** Usar DbContext diretamente nos Services

**Justificativa:**
- ✅ Entity Framework Core já é uma abstração (Repository Pattern seria redundante)
- ✅ Reduz complexidade desnecessária
- ✅ Aumenta produtividade (menos código boilerplate)
- ✅ Facilita uso de recursos avançados do EF (Include, ThenInclude, GroupBy)
- ✅ Para projetos pequenos/médios, Repository adiciona overhead sem benefícios

**Trade-off aceito:**
- Services ficam acoplados ao EF Core
- Testes unitários precisam de InMemory Database

---

### 2. **Por que Arquitetura em Camadas?**

**Justificativa:**
- ✅ Separação clara de responsabilidades
- ✅ Facilita manutenção e evolução
- ✅ Permite testes independentes por camada
- ✅ Padrão amplamente conhecido e documentado
- ✅ Adequado para o escopo do projeto

---

### 3. **Por que DTOs por Entidade?**

**Decisão:** Um arquivo DTO por entidade (SurveyDTO, QuestionDTO, etc)

**Justificativa:**
- ✅ Organização: fácil encontrar DTOs relacionados
- ✅ Manutenção: mudanças em Survey afetam apenas SurveyDTO
- ✅ Evita duplicação de código
- ✅ Clara separação de contextos (Request vs Response vs Detail)

---

### 4. **Por que Rotas Aninhadas?**

**Decisão:** 
```
/api/surveys/{surveyId}/questions
/api/questions/{questionId}/alternatives
```

**Justificativa:**
- ✅ Reflete hierarquia do domínio (Survey → Question → Alternative)
- ✅ URLs auto-documentadas
- ✅ Mais RESTful
- ✅ Facilita validação de relacionamentos
- ✅ Deixa clara a dependência entre recursos

---

### 5. **Por que SQLite?**

**Justificativa:**
- ✅ Zero configuração (arquivo único)
- ✅ Ideal para desenvolvimento e demonstração
- ✅ Facilmente substituível por SQL Server/PostgreSQL em produção
- ✅ Performance adequada para o escopo
- ✅ Portável e auto-contido

---

### 6. **Por que .NET 9?**

**Justificativa:**
- ✅ Versão mais recente e moderna
- ✅ Performance otimizada
- ✅ Suporte LTS (Long Term Support)
- ✅ Recursos modernos do C# 12
- ✅ Ecossistema maduro e documentação ampla

---

## 📊 Modelo de Dados

### Diagrama de Entidades

```
┌─────────────────────┐
│      Survey         │
├─────────────────────┤
│ Id: Guid            │
│ Title: string       │
│ Description: string │
│ Status: enum        │
│ CreatedAt: DateTime │
│ ClosedAt: DateTime? │
└──────────┬──────────┘
           │ 1
           │
           │ N
┌──────────▼──────────┐
│     Question        │
├─────────────────────┤
│ Id: Guid            │
│ SurveyId: Guid      │
│ Statement: string   │
└──────────┬──────────┘
           │ 1
           │
           │ N
┌──────────▼──────────┐
│    Alternative      │
├─────────────────────┤
│ Id: Guid            │
│ QuestionId: Guid    │
│ Description: string │
└─────────────────────┘

┌─────────────────────┐
│      Answer         │
├─────────────────────┤
│ Id: Guid            │
│ QuestionId: Guid    │──┐
│ AlternativeId: Guid │  │ N:1
│ AnsweredAt: DateTime│  │
│ AnswerText: string? │  │
└─────────────────────┘  │
                         │
                 ┌───────▼────────┐
                 │   Question     │
                 │   Alternative  │
                 └────────────────┘
```

### Relacionamentos

| Relacionamento | Tipo | Cascade Delete |
|----------------|------|----------------|
| Survey → Question | 1:N | ✅ Sim |
| Question → Alternative | 1:N | ✅ Sim |
| Question → Answer | 1:N | ❌ Não |
| Alternative → Answer | 1:N | ❌ Não |

---

## 🔒 Regras de Negócio

### Status da Survey

```
Draft (Rascunho)
    ↓ [Publish]
Published (Publicada)
    ↓ [Close]
Closed (Encerrada)
```

**Transições:**
- Draft → Published: Requer pelo menos 1 question com alternatives
- Published → Closed: Permitido a qualquer momento
- Closed → Published: **NÃO PERMITIDO** (irreversível)

### Validações Principais

| Operação | Validação |
|----------|-----------|
| Publicar Survey | • Precisa ter ≥1 question<br>• Todas questions precisam ter alternatives |
| Editar Survey | • Status ≠ Closed |
| Adicionar Question | • Survey.Status ≠ Closed |
| Editar Question | • Survey.Status ≠ Closed |
| Deletar Alternative | • Não pode ter respostas vinculadas |
| Criar Answer | • Survey.Status = Published<br>• Alternative pertence à Question |

---

## 🛡️ Segurança e Validações

### Validação em Camadas

1. **Controller Level**
   - Validação de modelo via `[ApiController]`
   - Validação de tipos e nullability via C# 12

2. **Service Level**
   - Validação de regras de negócio
   - Validação de relacionamentos
   - Lançamento de exceções tipadas

3. **Database Level**
   - Constraints de chave estrangeira
   - Índices para performance
   - Relacionamentos cascata

### Tratamento de Erros

```csharp
try {
    await _service.CreateAsync(request);
}
catch (KeyNotFoundException ex)     → 404 Not Found
catch (InvalidOperationException)   → 400 Bad Request
catch (ArgumentException)           → 400 Bad Request
```

---

## 📈 Escalabilidade

### Limitações Atuais

- **SQLite**: Adequado para ~100k registros
- **Sem Cache**: Queries diretas ao banco
- **Sem Paginação**: Lista completa de resultados
- **Sem Rate Limiting**: Sem controle de requisições

### Melhorias Futuras (Roadmap)

1. **Cache**: Redis para queries frequentes
2. **Paginação**: PagedList para grandes volumes
3. **Database**: Migrar para SQL Server/PostgreSQL
4. **Autenticação**: JWT para controle de acesso
5. **Logging**: Serilog para auditoria
6. **Monitoring**: Health checks e métricas

---

## 🧪 Testes

### Estratégia Atual

**Testes Manuais:**
- Swagger UI para testes interativos
- HTTP Client (arquivo .http)
- Postman/Insomnia

### Estratégia Futura (Recomendado)

**Testes Unitários:**
```csharp
// xUnit + InMemory Database
public class SurveyServiceTests
{
    [Fact]
    public async Task Create_ValidSurvey_ReturnsSuccess()
    {
        // Arrange
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase("TestDb")
            .Options;
        
        // Act & Assert
        ...
    }
}
```

**Testes de Integração:**
```csharp
// WebApplicationFactory<Program>
public class SurveysControllerTests : IClassFixture<WebApplicationFactory<Program>>
{
    [Fact]
    public async Task GetAll_ReturnsOkResult()
    {
        // Arrange
        var client = _factory.CreateClient();
        
        // Act
        var response = await client.GetAsync("/api/surveys");
        
        // Assert
        response.EnsureSuccessStatusCode();
    }
}
```

---

## 📚 Padrões Utilizados

### Design Patterns

| Pattern | Onde | Justificativa |
|---------|------|---------------|
| **Dependency Injection** | Program.cs | Desacoplamento e testabilidade |
| **DTO Pattern** | Application Layer | Separação de concerns |
| **Service Layer** | Application | Centralizar lógica de negócio |
| **Repository (EF Core)** | Data Layer | EF Core já implementa |
| **Unit of Work (DbContext)** | Data Layer | Transações automáticas |

### Princípios SOLID

- ✅ **SRP**: Cada classe tem uma responsabilidade
- ✅ **OCP**: Services extensíveis via interfaces
- ✅ **LSP**: DTOs derivam de base adequada
- ✅ **ISP**: Interfaces específicas por Service
- ✅ **DIP**: Controllers dependem de abstrações (IServices)

---

## 🔄 Ciclo de Vida de uma Requisição

### Exemplo Completo: POST /api/surveys

```
1. Cliente envia HTTP POST /api/surveys
   Body: { "title": "Pesquisa 2024", "description": "..." }

2. ASP.NET Core Pipeline
   - Roteamento → SurveysController
   - Model Binding → SurveyRequest
   - Validação Automática

3. SurveysController.Create()
   - Recebe SurveyRequest (DTO)
   - Chama ISurveyService.CreateAsync()

4. SurveyService.CreateAsync()
   - Valida regras de negócio
   - Cria entidade Survey
   - Chama DbContext.Surveys.AddAsync()

5. DbContext
   - Adiciona ao ChangeTracker
   - SaveChangesAsync() → Gera SQL INSERT

6. SQLite
   - Executa INSERT
   - Retorna ID gerado

7. SurveyService
   - Mapeia Survey → SurveyResponse (DTO)
   - Retorna SurveyResponse

8. SurveysController
   - CreatedAtAction (201)
   - Serializa JSON
   - Adiciona Location header

9. Cliente recebe
   - Status: 201 Created
   - Location: /api/surveys/{id}
   - Body: SurveyResponse JSON
```

---

## 📊 Métricas do Projeto

### Estatísticas

- **Linguagem**: C# 12
- **Framework**: .NET 9.0
- **Camadas**: 4 (API, Application, Domain, Data)
- **Entidades**: 4 (Survey, Question, Alternative, Answer)
- **Controllers**: 4
- **Services**: 4
- **DTOs**: 15 (Request/Response por entidade)
- **Endpoints**: ~25

### Complexidade

- **Arquitetura**: Baixa/Média
- **Manutenibilidade**: Alta
- **Testabilidade**: Alta (com InMemory DB)
- **Escalabilidade**: Média (limitada pelo SQLite)

---

## 🎯 Conclusão

### Pontos Fortes

✅ Arquitetura clara e bem estruturada
✅ Separação de responsabilidades bem definida
✅ Código limpo e organizado
✅ Validações robustas de negócio
✅ Documentação automática com Swagger
✅ Facilmente extensível

### Limitações Conhecidas

⚠️ Sem autenticação/autorização
⚠️ Sem cache
⚠️ Sem paginação
⚠️ Sem testes unitários implementados
⚠️ SQLite limitado para produção

### Evolução Recomendada

1. Implementar autenticação JWT
2. Adicionar testes unitários (xUnit)
3. Implementar paginação
4. Adicionar cache (Redis)
5. Migrar para SQL Server/PostgreSQL
6. Implementar logging estruturado
7. Adicionar health checks

---

## 📖 Referências

- [.NET Documentation](https://docs.microsoft.com/dotnet/)
- [ASP.NET Core Best Practices](https://docs.microsoft.com/aspnet/core/)
- [Entity Framework Core](https://docs.microsoft.com/ef/core/)
- [RESTful API Design](https://restfulapi.net/)
- [C4 Model](https://c4model.com/)
- [SOLID Principles](https://en.wikipedia.org/wiki/SOLID)

---

**Documento criado para projeto acadêmico - OnlineSurvey System**
**Data:** Dezembro 2024
**Versão:** 1.0