# Endereco API - Minimal API com SOLID

Este repositório contém uma Web API enxuta e de alta performance desenvolvida em **.NET** e **C#**, utilizando o conceito de **Minimal APIs**. O projeto foi estruturado com foco em boas práticas de mercado, extensibilidade e arquitetura limpa.

## 🚀 Tecnologias Utilizadas
- .NET / C#
- ASP.NET Core Minimal APIs
- Swagger (OpenAPI) para documentação

## 🧠 Princípios de Arquitetura e Design Patterns
- **SOLID**: 
  - *Single Responsibility Principle (SRP)*: Separação clara entre Domínio, Repositórios e Endpoints HTTP.
  - *Open/Closed Principle (OCP)*: Roteamento modularizado através de Extension Methods sem ferir a integridade do `Program.cs`.
  - *Dependency Inversion Principle (DIP)*: Uso do container nativo de Injeção de Dependência do .NET.
- **Repository Pattern**: Abstração da camada de persistência de dados.
- **Notification Pattern**: Validação de entidades diretamente no domínio, evitando o overhead de exceções.
- **Clean Code**: Métodos pequenos, expressivos e tipagem forte com C# Records.
