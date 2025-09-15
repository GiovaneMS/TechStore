-- Tabela de Compras (Pedidos)
CREATE TABLE ComTab (
    ComId INT PRIMARY KEY IDENTITY(1,1),
    ComPesId INT NOT NULL, -- Cliente
    ComDtaCad DATETIME2 NOT NULL DEFAULT GETDATE(),
    ComDtaEdit DATETIME2,
    ComStatus INT NOT NULL, -- 0: Criado, 1: Pago, 2: Cancelado
    ComVlr DECIMAL(18, 2) NOT NULL,
    ComDtaFin DATETIME2, -- Data de finalizaÃ§Ã£o (pagamento)
    ComDtaCan DATETIME2, -- Data de cancelamento
    CadUsuId INT NOT NULL,
    EditUsuId INT,
    FOREIGN KEY (ComPesId) REFERENCES PesTab(PesId),
    FOREIGN KEY (CadUsuId) REFERENCES UsuTab(UsuId),
    FOREIGN KEY (EditUsuId) REFERENCES UsuTab(UsuId)
);