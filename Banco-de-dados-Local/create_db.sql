-- Script para criar o banco e a tabela Produtos em LocalDB
-- Substitua REPLACE_PATH_HERE e REPLACE_PATH_LOG pelos caminhos desejados

CREATE DATABASE [MeuBancoDeDados]
ON (NAME = N'MeuBancoDeDados', FILENAME = N'REPLACE_PATH_HERE')
LOG ON (NAME = N'MeuBancoDeDados_log', FILENAME = N'REPLACE_PATH_LOG');
GO

USE [MeuBancoDeDados];
GO

CREATE TABLE Produtos (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Nome NVARCHAR(100) NOT NULL,
    Quantidade INT NOT NULL
);
GO
