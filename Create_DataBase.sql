CREATE DATABASE ConsultorioDB;
GO
USE ConsultorioDB;
GO
CREATE TABLE Usuario(
IdUsuario INT IDENTITY(1,1) PRIMARY KEY,
Correo VARCHAR(100) NOT NULL UNIQUE,
Passaword NVARCHAR(100) NOT NULL
);

CREATE TABLE PACIENTE(
IdPaciente INT IDENTITY(1,1) PRIMARY KEY,
Dni NVARCHAR(20) NOT NULL UNIQUE,
Nombre NVARCHAR(50) NOT NULL,
Apellido NVARCHAR(50) NOT NULL,
FechaNacimiento DATE NULL,
Telefono NVARCHAR(20),
Direccion NVARCHAR(200)
);

CREATE TABLE Medico (
    idMedico INT IDENTITY(1,1) PRIMARY KEY,
    Nombre NVARCHAR(50) NOT NULL,
    Apellido NVARCHAR(50) NOT NULL,
    Especialidad NVARCHAR(100) NOT NULL,
    Matricula NVARCHAR(50) NOT NULL UNIQUE
);


CREATE TABLE Turno (
    idTurno INT IDENTITY(1,1) PRIMARY KEY,
    idPaciente INT NOT NULL,
    idMedico INT NOT NULL,
    FechaHora DATETIME NOT NULL,
    Estado NVARCHAR(20) NOT NULL DEFAULT 'Pendiente',
    CONSTRAINT FK_Turno_Paciente FOREIGN KEY (idPaciente) REFERENCES Paciente(idPaciente),
    CONSTRAINT FK_Turno_Medico FOREIGN KEY (idMedico) REFERENCES Medico(idMedico),
    CONSTRAINT CK_Turno_Estado CHECK (Estado IN ('Pendiente', 'Confirmado', 'Cancelado', 'Atendido'))
);


CREATE TABLE Historial (
    idHistorial INT IDENTITY(1,1) PRIMARY KEY,
    idTurno INT NOT NULL UNIQUE,
    FechaConsulta DATE NOT NULL,
    Diagnostico NVARCHAR(500) NULL,
    Tratamiento NVARCHAR(500) NULL,
    CONSTRAINT FK_Historial_Turno FOREIGN KEY (idTurno) REFERENCES Turno(idTurno)
);
CREATE TABLE EspecialidadMedica
(
    IdEspecialidad INT IDENTITY(1,1) PRIMARY KEY,  -- Identificador único
    Nombre NVARCHAR(100) NOT NULL,                 -- Nombre de la especialidad
    Descripcion NVARCHAR(255) NULL,                -- Descripción opcional
    Estado BIT NOT NULL DEFAULT 1                  -- 1=Activo, 0=Inactivo (para bajas lógicas)
);
CREATE TABLE Reporte
(
    IdReporte INT IDENTITY(1,1) PRIMARY KEY,  -- Id único autoincremental
    Paciente NVARCHAR(150) NOT NULL,          -- Nombre completo del paciente
    Medico NVARCHAR(150) NOT NULL,            -- Nombre completo del médico
    Especialidad NVARCHAR(100) NOT NULL,      -- Especialidad del médico
    Turno DATETIME NOT NULL,                   -- Fecha y hora del turno
    Costo DECIMAL(10,2) NOT NULL              -- Costo del turno
);
