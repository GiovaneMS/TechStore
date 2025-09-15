-- Tabela de Itens da Compra
CREATE TABLE ComIte (
    ComIteId INT PRIMARY KEY IDENTITY(1,1),
    ComId INT NOT NULL,
    ProId INT NOT NULL,
    ComIteQtd INT NOT NULL,
    ComIteDesc DECIMAL(18, 2) NOT NULL DEFAULT 0, -- Desconto no item
    ComIteDtaCad DATETIME2 NOT NULL DEFAULT GETDATE(),
    ComIteDtaEdi DATETIME2,
    CadUsuId INT NOT NULL,
    EditUsuId INT,
    FOREIGN KEY (ComId) REFERENCES ComTab(ComId),
    FOREIGN KEY (ProId) REFERENCES ProTab(ProId),
    FOREIGN KEY (CadUsuId) REFERENCES UsuTab(UsuId),
    FOREIGN KEY (EditUsuId) REFERENCES UsuTab(UsuId)
);