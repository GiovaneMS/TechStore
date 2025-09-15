-- CriaÃ§Ã£o do banco de dados (opcional, pode ser feito manualmente)
-- CREATE DATABASE TechStore;
-- GO

-- USE TechStore;
-- GO

-- Tabela de UsuÃ¡rios do Sistema
CREATE TABLE UsuTab (
    UsuId INT PRIMARY KEY IDENTITY(1,1),
    UsuNom NVARCHAR(200) NOT NULL,
    UsuDatNasc DATE NOT NULL,
    UsuCPF VARCHAR(11) NOT NULL UNIQUE,
    UsuCad DATETIME2 NOT NULL DEFAULT GETDATE()
);