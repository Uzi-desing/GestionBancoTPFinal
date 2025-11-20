# GestionBancoTPFinal
Query para la base de datos SQLServer:

CREATE DATABASE Banco

USE Banco

CREATE TABLE Banco (
idBanco INT PRIMARY KEY IDENTITY(1,1),
NroSucursal VARCHAR(10) UNIQUE NOT NULL,
Nombre VARCHAR(100) NOT NULL
);

CREATE TABLE Persona (
    idPersona INT PRIMARY KEY IDENTITY(1,1),
    Dni VARCHAR(20) UNIQUE NOT NULL,
    Nombre VARCHAR(100) NOT NULL,
    Apellido VARCHAR(100) NOT NULL,
    Telefono VARCHAR(20),
    Estado BIT NOT NULL DEFAULT 1,
    idBanco INT NOT NULL,
    CONSTRAINT FK_Persona_Banco FOREIGN KEY (idBanco)
        REFERENCES Banco(idBanco)
        ON DELETE CASCADE 
);

CREATE TABLE Credito (
    idCredito INT PRIMARY KEY IDENTITY(1,1),
    NroCredito VARCHAR(50) UNIQUE NOT NULL,
    Monto DECIMAL(10, 2) NOT NULL,
    Intereses DECIMAL(10, 2),
    Cuotas INT NOT NULL,
    Estado BIT NOT NULL DEFAULT 1,
    idPersona INT NOT NULL,
    CONSTRAINT FK_Credito_Persona FOREIGN KEY (idPersona)
        REFERENCES Persona(idPersona)
        ON DELETE CASCADE
);

CREATE TABLE Usuarios (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Usuario NVARCHAR(100) NOT NULL,
    Passwords NVARCHAR(100) NOT NULL
);


INSERT Banco (NroSucursal, Nombre)
VALUES ('3869', 'Banco Galicia');
