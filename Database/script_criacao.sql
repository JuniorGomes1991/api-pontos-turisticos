CREATE DATABASE CatalogoTurismoDB;
GO
USE CatalogoTurismoDB;
GO

CREATE TABLE PontoTuristico (
    IdPontoTuristico INT PRIMARY KEY IDENTITY(1,1),
    Nome VARCHAR(100) NOT NULL,
    Descricao VARCHAR(MAX) NOT NULL,
    Cidade VARCHAR(100) NOT NULL,
    TempoVisita INT NOT NULL CHECK (TempoVisita > 0),
    ImagemCapa VARCHAR(MAX) NULL
);

CREATE TABLE Categoria (
    IdCategoria INT PRIMARY KEY IDENTITY(1,1),
    Nome VARCHAR(50) NOT NULL UNIQUE
);

CREATE TABLE PontoTuristicoCategoria (
    IdPontoTuristico INT NOT NULL,
    IdCategoria INT NOT NULL,
    CONSTRAINT PK_PontoTuristicoCategoria PRIMARY KEY (IdPontoTuristico, IdCategoria),
    CONSTRAINT FK_PTC_PontoTuristico FOREIGN KEY (IdPontoTuristico) REFERENCES PontoTuristico(IdPontoTuristico) ON DELETE CASCADE,
    CONSTRAINT FK_PTC_Categoria FOREIGN KEY (IdCategoria) REFERENCES Categoria(IdCategoria) ON DELETE CASCADE
);

CREATE TABLE Usuario (
    IdUsuario INT PRIMARY KEY IDENTITY(1,1),
    Nome VARCHAR(100) NOT NULL,
    Email VARCHAR(50) NOT NULL UNIQUE,
    Senha VARCHAR(255) NOT NULL,
    TipoUsuario VARCHAR(20) NOT NULL CHECK (TipoUsuario IN ('Admin', 'Usuario')),
    Ativo BIT NOT NULL DEFAULT 1,
    FotoPerfil VARCHAR(MAX) NULL
);
GO

CREATE TRIGGER trg_SoftDeleteUsuario
ON Usuario
INSTEAD OF DELETE
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE Usuario SET Ativo = 0 WHERE IdUsuario IN (SELECT IdUsuario FROM deleted);
END;
GO

INSERT INTO Categoria (Nome) VALUES ('Cultura'), ('Natureza'), ('História'), ('Lazer');
INSERT INTO Usuario (Nome, Email, Senha, TipoUsuario, Ativo)
VALUES ('Administrador', 'admin@turismo.com', '$2a$11$rBn2G8K9z5J3vL1wX7qM8eO4pY6tU2iA9sD5fG8hJ1kL4zX7cV0bN', 'Admin', 1);
GO
