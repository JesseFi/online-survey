# 📊 OnlineSurvey - Sistema de Pesquisas Online

API REST para criação e gerenciamento de pesquisas online com estatísticas em tempo real.

---

## 💡 Sobre o Projeto

OnlineSurvey é uma API desenvolvida em .NET 9 que permite criar pesquisas com perguntas de múltipla escolha e coletar respostas.

O sistema foi desenvolvido seguindo boas práticas de arquitetura em camadas, com foco em organização, manutenibilidade e escalabilidade.

### Principais Funcionalidades

- ✅ Criar e gerenciar pesquisas
- ✅ Adicionar perguntas com alternativas
- ✅ Controlar status (Rascunho → Publicada → Encerrada)
- ✅ Coletar respostas dos usuários
- ✅ Gerar estatísticas automáticas (contagens e percentuais)
- ✅ API REST completa e documentada

---

## 🛠️ Tecnologias Utilizadas

- **.NET 9.0** - Framework principal
- **ASP.NET Core** - Web API REST
- **Entity Framework Core 9.0** - ORM para acesso a dados
- **SQLite** - Banco de dados
- **Swagger/OpenAPI** - Documentação interativa da API

---

## 🏗️ Arquitetura

O projeto segue uma **arquitetura em camadas**:

```
API Layer          → Controllers REST
Application Layer  → Services com lógica de negócio
Domain Layer       → Entidades e enums
Data Layer         → Entity Framework Core + SQLite
```

### Decisões Arquiteturais

- **Sem Repository Pattern**: DbContext usado diretamente nos Services para simplicidade
- **DTOs por Entidade**: Organização clara com um arquivo DTO por entidade
- **Rotas Aninhadas**: URLs refletem a hierarquia do domínio
- **Validações nos Services**: Regras de negócio centralizadas

📖 **Documentação completa**: Veja [ARQUITETURA_FINAL.md](docs/ARQUITETURA_FINAL.md)

---

## 🚀 Como Executar

### Pré-requisitos

- [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)

### Passos

1. **Clone o repositório**
```bash
git clone <url-do-repositorio>
cd OnlineSurvey
```

2. **Restaurar dependências**
```bash
dotnet restore
```

3. **Aplicar migrations (criar banco de dados)**
```bash
dotnet ef database update --project OnlineSurvey.Data
```

4. **Executar o projeto**
```bash
dotnet run --project OnlineSurvey
```

5. **Acessar a documentação**
```
https://localhost:7102/swagger
```

---

## 📖 Endpoints Principais

### Pesquisas
```http
GET    /api/surveys              # Lista todas as pesquisas
POST   /api/surveys              # Cria nova pesquisa
GET    /api/surveys/{id}         # Busca pesquisa
PUT    /api/surveys/{id}         # Atualiza pesquisa
DELETE /api/surveys/{id}         # Remove pesquisa
POST   /api/surveys/{id}/publish # Publica pesquisa
POST   /api/surveys/{id}/close   # Encerra pesquisa
```

### Perguntas
```http
GET    /api/surveys/{surveyId}/questions     # Lista perguntas
POST   /api/surveys/{surveyId}/questions     # Cria pergunta
PUT    /api/questions/{id}                   # Atualiza pergunta
DELETE /api/questions/{id}                   # Remove pergunta
```

### Alternativas
```http
GET    /api/questions/{questionId}/alternatives     # Lista alternativas
POST   /api/questions/{questionId}/alternatives     # Cria alternativa
PUT    /api/alternatives/{id}                       # Atualiza alternativa
DELETE /api/alternatives/{id}                       # Remove alternativa
```

### Respostas e Estatísticas
```http
POST   /api/answers                           # Registra resposta
GET    /api/answers/stats/survey/{surveyId}  # Estatísticas da pesquisa
GET    /api/answers/stats/question/{id}      # Estatísticas da pergunta
```

---

## 💡 Exemplo de Uso

### 1. Criar uma Pesquisa
```http
POST /api/surveys
Content-Type: application/json

{
  "title": "Pesquisa de Satisfação 2024",
  "description": "Avalie nossos serviços"
}
```

### 2. Adicionar Pergunta
```http
POST /api/surveys/{surveyId}/questions
Content-Type: application/json

{
  "statement": "Como você avalia nosso atendimento?"
}
```

### 3. Adicionar Alternativas
```http
POST /api/questions/{questionId}/alternatives
Content-Type: application/json

{
  "description": "Excelente"
}
```

### 4. Publicar Pesquisa
```http
POST /api/surveys/{surveyId}/publish
```

### 5. Registrar Resposta
```http
POST /api/answers
Content-Type: application/json

{
  "questionId": "...",
  "alternativeId": "..."
}
```
---

## 🗄️ Modelo de Dados

```
Survey (Pesquisa)
  └── Question (Pergunta)
        └── Alternative (Alternativa)

Answer (Resposta) → Question + Alternative
```

### Entidades

- **Survey**: Pesquisa com título, descrição e status
- **Question**: Pergunta vinculada a uma pesquisa
- **Alternative**: Alternativa de resposta para uma pergunta
- **Answer**: Resposta de um usuário

### Status da Pesquisa

- **Draft** (Rascunho) - Pode ser editada
- **Published** (Publicada) - Aceita respostas, não pode ser editada
- **Closed** (Encerrada) - Não aceita mais respostas

---

## 📁 Estrutura do Projeto

```
OnlineSurvey/
├── OnlineSurvey/              # API (Controllers)
├── OnlineSurvey.Application/  # Services + DTOs
├── OnlineSurvey.Domain/       # Entidades + Enums
└── OnlineSurvey.Data/         # EF Core + Migrations
```

---

## 📚 Documentação

- **[ArquiteturaOnlineSurvey.md](OnlineSurvey/ArquiteturaOnlineSurvey.md)** - Documentação arquitetural completa
- **[Diagrama de Contexto - C4 Model](OnlineSurvey/DiagramaContexto.puml)** - Diagramas de contexto
- **[Diagrama de Container - C4 Model](OnlineSurvey/DiagramaContainer.puml)** - Diagrama de container
- **Swagger UI** - Documentação interativa em `/swagger`

---

## 🔒 Regras de Negócio

- ✅ Pesquisa precisa ter perguntas com alternativas para ser publicada
- ✅ Não pode editar pesquisa encerrada
- ✅ Não pode deletar alternativa que já possui respostas
- ✅ Só pode responder pesquisas publicadas
- ✅ Alternativa deve pertencer à pergunta informada

---

## 🚀 Melhorias Futuras

- [ ] Autenticação JWT
- [ ] Paginação de resultados
- [ ] Cache com Redis
- [ ] Testes unitários (xUnit)
- [ ] Migração para SQL Server/PostgreSQL
- [ ] Upload de imagens
- [ ] Sistema de notificações
- [ ] Exportação de dados (Excel/PDF)

---

## 👨‍💻 Desenvolvimento

Este projeto foi desenvolvido como demonstração de competências em:

- Arquitetura de software em camadas
- Desenvolvimento de APIs REST com .NET
- Entity Framework Core e modelagem de dados
- Boas práticas e padrões de projeto (SOLID, DI, DTO)
- Documentação técnica e diagramas C4

---

## 📄 Licença

Projeto desenvolvido para fins educacionais.
