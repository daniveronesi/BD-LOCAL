# Banco de Dados Local – Projeto C# WinForms

Esta pasta contém um projeto WinForms exemplo pronto para uso com SQL Server LocalDB.
O ZIP inclui:
- Projeto .NET 6 WinForms (Program.cs, Form1.cs, Designer)
- Script para criar o banco (create_db.bat e create_db.sql)
- Pasta `Data/` (inicialmente vazia) onde o .mdf será criado
- README com instruções

## Como usar

1. Tenha o .NET 6 SDK e Visual Studio 2022 (opcional) instalados.
2. Tenha o SQL Server LocalDB instalado (normalmente vem com Visual Studio).
3. Execute `create_db.bat` (duplo clique) para criar o arquivo `Data\MeuBancoDeDados.mdf` e a tabela `Produtos`.
   - O script vai usar `sqlcmd` para se conectar à instância `(localdb)\MSSQLLocalDB`.
   - Se `sqlcmd` não estiver no PATH, instale o SQL Server Command Line Utilities ou execute via PowerShell com permissões.
4. Abra o projeto `BancoLocal.csproj` no Visual Studio e rode (F5). A aplicação busca o MDF em `|DataDirectory|\MeuBancoDeDados.mdf`.
5. Use o formulário para inserir, editar e excluir produtos. Os dados ficam persistidos no arquivo .mdf.

## Observações

- Caso prefira não usar LocalDB, migre para SQLite (arquivo .db) e ajuste o código de conexão.
- Se o script de criação falhar, verifique permissões e se existe instância LocalDB `(localdb)\MSSQLLocalDB`.
