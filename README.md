# GS

## Descrição do Projeto
O **EcoWork Space** é uma API RESTful desenvolvida como parte do desafio "Repensando hoje as profissões do amanhã".

Focada na gestão inteligente de espaços de trabalho híbridos (Coworking Corporativo), a solução permite o gerenciamento de **Estações de Trabalho** e **Reservas**. O objetivo é otimizar o uso do escritório físico, reduzindo custos e a pegada de carbono, garantindo que os recursos sejam utilizados apenas quando necessário.

## O que utilizamos

* **C# .NET 8.0** (LTS)
* **ASP.NET Core Web API**
* **Entity Framework Core**
* **Oracle Database**
* **Swagger UI** (Documentação Interativa)

## Funcionalidades

A API implementa práticas RESTful e versionamento de rotas (`/api/v1/`).

## 1️ Estações de Trabalho 
Gerencia as mesas e salas disponíveis no escritório.
* **GET:** Lista todas as estações cadastradas e seus status.
* **POST:** Cadastra uma nova estação (Define código, se possui computador e disponibilidade).
* **DELETE:** Remove uma estação do sistema.

## 2️ Reservas 
Sistema de agendamento para colaboradores.
* **GET:** Visualiza a lista de reservas efetuadas.
* **POST:** Efetua uma nova reserva.
  * *Validação Automática:* O sistema verifica se a estação existe e se está marcada como disponível antes de aceitar a reserva.

##  Como Rodar o Projeto

1. **Pré-requisitos:**
   - Visual Studio 2022 e .NET 8 SDK.
2. **Configuração:**
   - No arquivo `appsettings.json`, insira suas credenciais do Oracle (RM e Senha).
3. **Banco de Dados:**
   - Abra o Console do Gerenciador de Pacotes.
   - Execute o comando: `Update-Database` para criar as tabelas.
4. **Execução:**
   - Pressione `F5`. O Swagger abrirá automaticamente no navegador para testes.

## Grupo
* Filipe Menezes - RM:98765
* Henrique Canali Cuzato - RM: 551326
* Pedro Henrique Salvitti - RM:88166
