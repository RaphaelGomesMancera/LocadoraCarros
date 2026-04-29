# 🚗 Locadora de Carros API - Checkpoint 2

Este projeto é uma API desenvolvida em .NET 9 para o gerenciamento e cálculo de locações de veículos. O sistema permite o cadastro de automóveis e realiza o cálculo automático de subtotal, descontos e valor final com base no período de locação.

### 👤 Identificação
* **Nome:** Raphael Gomes Mancera
* **RM:** 562279
* **Instituição:** FIAP
* **Curso:** Análise e Desenvolvimento de Sistemas

---

## 🛠️ Tecnologias Utilizadas
* **Framework:** .NET 9.0 (ASP.NET Core Web API)
* **ORM:** Entity Framework Core
* **Banco de Dados:** Oracle (via `Oracle.EntityFrameworkCore`)
* **Documentação:** Swagger (OpenAPI)
* **Padrão Arquitetural:** MVC (Models, DTOs, Controllers)

---

## ⚙️ Funcionalidades e Regras de Negócio
O sistema implementa as seguintes regras de cálculo de locação:

| Período (Dias) | Desconto Aplicado |
| :--- | :--- |
| De 1 a 2 dias | 0% (Sem desconto) |
| De 3 a 6 dias | 5% de desconto |
| 7 dias ou mais | 10% de desconto |

---

## 📂 Estrutura do Projeto
* **`/Controllers`**: Endpoints para CRUD de Carros e lógica de cálculo de locação.
* **`/Data`**: Contexto do Banco de Dados (`AppDbContext`).
* **`/Models`**: Entidades do domínio (Carro).
* **`/DTOs`**: Objetos de transferência de dados para requisições.
* **`/Migrations`**: Histórico de versões do banco de dados.

---

## 🚀 Como Executar o Projeto

1. **Configurar a Connection String:**
   No arquivo `appsettings.json`, insira suas credenciais do banco Oracle:
   ```json
   "OracleConnection": "Data Source=(DESCRIPTION=(ADDRESS=(PROTOCOL=TCP)(HOST=oracle.fiap.com.br)(PORT=1521))(CONNECT_DATA=(SERVICE_NAME=orcl)));User Id=RM562279;Password=SUA_SENHA;"

   2. Restaurar Dependências:
   dotnet restore

   3. Executar Migrations:
   dotnet ef database update

   4. Rodar a API:
   dotnet run