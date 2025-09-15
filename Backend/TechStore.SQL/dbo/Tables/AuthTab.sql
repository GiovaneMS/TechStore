-- Tabela de AutenticaÃ§Ã£o dos UsuÃ¡rios
CREATE TABLE AuthTab (
    AuthId INT PRIMARY KEY IDENTITY(1,1),
    UsuId INT NOT NULL UNIQUE,
    UsuEmail VARCHAR(255) NOT NULL UNIQUE,
    UsuSenha NVARCHAR(MAX) NOT NULL, -- Senha armazenada com hash
    UsuUltLogin DATETIME2,
    RefreshToken NVARCHAR(MAX) NULL,
    RefreshTokenExpiryTime DATETIME2 NULL,
    PasswordResetToken NVARCHAR(MAX) NULL,
    ResetTokenExpiry DATETIME2 NULL,
    FOREIGN KEY (UsuId) REFERENCES UsuTab(UsuId)
);