# CadastroBD — ADO.NET e Entity Framework Core
- Dois projetos em C# integrados ao PostgreSQL, ambos implementando CRUD de Clientes via Console.
- O segundo projeto foi criado do zero utilizando Entity Framework Core.

# Objetivo
- Demonstrar duas abordagens distintas para acesso a dados em C#:  
  1. Conexão direta via **ADO.NET**  
  2. Abstração via **Entity Framework Core (ORM)**  
- Consolidar fundamentos de POO, CRUD e boas práticas de versionamento com GitHub.

# Tecnologias e Conceitos
- C# (.NET 8)
- PostgreSQL
- ADO.NET (Npgsql)
- Entity Framework Core
- Repository Pattern
- Migrations
- Programação Orientada a Objetos
- Git/GitHub com controle de branches

# Funcionalidades
- Inserir, listar, atualizar e excluir clientes.  
- No ADO.NET: comandos SQL manuais via Npgsql.  
- No EF Core: CRUD via repositórios e contexto de banco.  
- Criação automática de tabelas com migrations (EF Core).  
- Menus interativos em console.

# Prints de Execução

## ADO.NET
- Listar Clientes:
<img width="334" height="232" alt="image" src="https://github.com/user-attachments/assets/885d8329-39e9-462d-a938-a8a4649904f3" />

- Adicionar Cliente:
<img width="263" height="228" alt="image" src="https://github.com/user-attachments/assets/2559d597-b8eb-4399-89c1-4362582e5be4" />

- Atualizar Cliente:
<img width="379" height="253" alt="image" src="https://github.com/user-attachments/assets/957037ec-ee7f-4fc6-bee6-88d5da4202c5" />

- Excluir Cliente:
<img width="360" height="192" alt="image" src="https://github.com/user-attachments/assets/bacaaa6e-88ac-4b40-b71a-d237814eb222" />

- Tabela após operações:
<img width="305" height="80" alt="image" src="https://github.com/user-attachments/assets/8da69dd8-75c7-46a8-b34b-020d9e842603" />

## Entity Framework Core
- Listar Clientes:  
<img width="302" height="234" alt="{4EF3D504-0FD8-447C-AB24-A52930948AC1}" src="https://github.com/user-attachments/assets/7305444e-96c9-45e6-b70d-76c43f67bd04" />

- Adicionar Cliente:  
<img width="315" height="489" alt="{C69080E8-3FCB-44ED-99D6-476686F9B325}" src="https://github.com/user-attachments/assets/9ce3fb53-7569-4f63-9cd7-127893f0d558" />

- Atualizar Cliente:  
<img width="380" height="512" alt="{C21BB081-B9F0-41AC-84BB-439BDD2A636B}" src="https://github.com/user-attachments/assets/d02e759a-b4b3-416d-9d5d-64c1b6845d8d" />

- Excluir Cliente:  
<img width="380" height="429" alt="{8BEC2DC9-7ADC-41E2-81B7-8B7D33F8CC97}" src="https://github.com/user-attachments/assets/00696da7-6dd9-48ab-9134-a90429bfb046" />

# Histórico do Projeto
- **Versão 1:** CRUD com ADO.NET.  
- **Versão 2:** Novo projeto desenvolvido do zero com Entity Framework Core.  
- **Versionamento:** mantido no mesmo repositório, controlado por branches (`ado-net` e `ef-core`) e Pull Request documentando a evolução.
