# ContabilFlow

**Sistema de gestão contábil para escritórios de contabilidade.**

O ContabilFlow é um projeto de desenvolvimento de software voltado à gestão integrada de escritórios contábeis. Seu objetivo é centralizar processos administrativos, contábeis, fiscais e financeiros em uma única plataforma.

O projeto está sendo desenvolvido com C# e ASP.NET Core, utilizando modelagem de domínio e regras de negócio para orientar sua evolução.

---

## 🎯 Objetivos

- Centralizar a gestão de clientes e empresas.
- Organizar processos e rotinas contábeis.
- Facilitar o controle de documentos e obrigações.
- Gerenciar usuários e permissões de acesso.
- Integrar atividades administrativas, fiscais e financeiras.

## 🧩 Módulos previstos

| Módulo | Descrição |
|---|---|
| Administração | Escritórios, usuários e permissões |
| Clientes e Empresas | Cadastro e relacionamento |
| Documentos | Gestão documental |
| Contábil | Processos contábeis |
| Fiscal | Rotinas e obrigações fiscais |
| Departamento Pessoal | Gestão de rotinas trabalhistas |
| Tarefas e Obrigações | Controle de atividades e prazos |
| Financeiro e Contratos | Gestão financeira e contratual |
| Relatórios | Indicadores e informações gerenciais |

## 🏗️ Arquitetura

O sistema está sendo estruturado com base em princípios de organização de domínio e separação de responsabilidades.

```mermaid
flowchart TD
    A[Usuários] --> B[ContabilFlow API]

    B --> C[Administração]
    B --> D[Clientes e Empresas]
    B --> E[Documentos]
    B --> F[Contábil e Fiscal]
    B --> G[Departamento Pessoal]
    B --> H[Tarefas e Obrigações]
    B --> I[Financeiro e Contratos]
    B --> J[Relatórios]
```

*Diagrama conceitual dos módulos previstos.*

## 🛠️ Tecnologias

**Atualmente utilizadas:**
- C#
- .NET 10
- ASP.NET Core Web API
- Visual Studio
- Swagger / OpenAPI
- Git e GitHub

**Planejadas:**
- Entity Framework Core
- Banco de dados relacional
- ASP.NET Core Identity
- Controle de autorização e permissões

## 📌 Estado atual do desenvolvimento

### Concluído
- Estrutura inicial da API.
- Configuração inicial do Swagger e OpenAPI.
- Entidade `EscritorioContabil`.
- Entidade `Usuario`.
- Regras de negócio e validações iniciais.
- Testes manuais dos principais comportamentos.

### Em andamento
- Revisão das validações da entidade `Usuario`.
- Ampliação dos testes manuais.
- Consolidação do domínio do módulo Administração.

### Próximas etapas
- Perfis de acesso.
- Permissões de usuários.
- Gestão de clientes e empresas.
- Implementação dos demais módulos.

## 📂 Estrutura do projeto

```text
ContabilFlow/
└── ContabilFlow.API/
    ├── Domain/
    │   └── Administracao/
    ├── Tests/
    ├── Program.cs
    └── ContabilFlow.API.csproj
```

*A estrutura será ampliada conforme a arquitetura e os módulos forem implementados.*

## 🚀 Objetivo do projeto

Construir uma plataforma contábil integrada, organizada, segura e preparada para evoluir conforme as necessidades dos escritórios de contabilidade.

---

**ContabilFlow — Tecnologia a serviço da contabilidade.**
