--CREATE PROCEDURES

USE ConsultorioDB;

GO

--LOGEAR USUARIO
ALTER PROCEDURE sp_LogearUser
@Correo NVARCHAR(50),
@Password NVARCHAR(50)
AS
BEGIN
BEGIN TRY

SELECT COUNT(*) AS LoginExitoso FROM Usuario WHERE Correo=@Correo AND Passaword=@Password;

END TRY
BEGIN CATCH

THROW;

END CATCH
END

GO

--CREAR NUEVO MEDICO
CREATE PROCEDURE sp_NuevoMedico
@Nombre NVARCHAR(50),
@Apellido NVARCHAR(50),
@Matricula NVARCHAR(50),
@Especialidad NVARCHAR(50)
AS
BEGIN
BEGIN TRY
BEGIN TRANSACTION

IF EXISTS(SELECT 1 FROM Medico WHERE Matricula=@Matricula)
BEGIN
RAISERROR('Error la matricula ya se encuentra registrada en el sistema',16,1);
ROLLBACK TRANSACTION
RETURN;
END

INSERT INTO Medico(Nombre,Apellido,Matricula,Especialidad)
VALUES(@Nombre,@Apellido,@Matricula,@Especialidad);

COMMIT TRANSACTION
END TRY
BEGIN CATCH

END CATCH
END

GO
--NUEVA ESPECIALIDAD
CREATE PROCEDURE sp_NewEspecialidad
@Nombre NVARCHAR(50),
@Descripcion NVARCHAR(50),
@Estado BIT
AS
BEGIN
BEGIN TRY
BEGIN TRANSACTION

IF EXISTS(SELECT 1 FROM EspecialidadMedica WHERE Nombre=@Nombre)
BEGIN
RAISERROR('La especialidad ya existe en la base de datos',16,1);
ROLLBACK TRANSACTION
RETURN;
END

INSERT INTO EspecialidadMedica(Nombre,Descripcion,Estado)
VALUES(@Nombre,@Descripcion,@Estado);

COMMIT TRANSACTION
END TRY
BEGIN CATCH

ROLLBACK TRANSACTION
THROW;

END CATCH
END

GO
--NUEVO PACIENTE
ALTER PROCEDURE sp_CreateNewPaciente
@Nombre NVARCHAR(50),
@Apellido NVARCHAR(50),
@DNI NVARCHAR(20),
@Direccion NVARCHAR(50),
@Telefono NVARCHAR(50),
@FechaNacimiento DATE,
@Activo BIT
AS
BEGIN
BEGIN TRY
BEGIN TRANSACTION

IF EXISTS(SELECT 1 FROM Paciente WHERE Dni=@DNI)
BEGIN
RAISERROR('El dni ingresado ya se encuentra registrado en nuestra base de datos',16,1);
ROLLBACK TRANSACTION
RETURN;
END

IF EXISTS(SELECT 1 FROM Paciente WHERE Telefono=@Telefono)
BEGIN
RAISERROR('El telefono ingresado ya se encuentra registrado en nuestra base de datos',16,1);
ROLLBACK TRANSACTION
RETURN;
END

INSERT INTO Paciente(Nombre,Apellido,Dni,Telefono,Direccion,FechaNacimiento,Activo)
VALUES(@Nombre,@Apellido,@DNI,@Telefono,@Direccion,@FechaNacimiento,@Activo);

COMMIT TRANSACTION
END TRY
BEGIN CATCH

ROLLBACK TRANSACTION
THROW;

END CATCH
END

GO

CREATE PROCEDURE sp_FiltrarEspecialidad
@IdEspecialidad INT
AS
BEGIN
BEGIN TRY

SELECT Nombre FROM EspecialidadMedica WHERE IdEspecialidad=@IdEspecialidad;

END TRY
BEGIN CATCH

THROW;

END CATCH
END

GO

ALTER PROCEDURE sp_EliminarMedico
@idMedico INT
AS
BEGIN
BEGIN TRY
BEGIN TRANSACTION

IF NOT EXISTS(SELECT 1 FROM Medico WHERE idMedico=@idMedico)
BEGIN
RAISERROR('Error no se pudo encontrar al medico en la base de datos',16,1);
ROLLBACK TRANSACTION
RETURN;
END

DELETE FROM Medico WHERE idMedico=@idMedico;

COMMIT TRANSACTION
END TRY
BEGIN CATCH

THROW;

END CATCH
END

GO

CREATE PROCEDURE sp_InabilitarPaciente
@IdPaciente INT
AS
BEGIN
BEGIN TRY
BEGIN TRANSACTION

IF EXISTS(SELECT 1 FROM Paciente WHERE IdPaciente=@IdPaciente AND Activo=0)
BEGIN
RAISERROR('Error el paciente ya se encuentra inabilitado en nuestra base de datos',16,1);
ROLLBACK TRANSACTION
RETURN;
END

UPDATE Paciente SET Activo=0 WHERE IdPaciente=@IdPaciente;

COMMIT TRANSACTION
END TRY
BEGIN CATCH

IF @@TRANCOUNT>0
ROLLBACK TRANSACTION

THROW;

END CATCH
END

GO

CREATE PROCEDURE sp_InabilitarEspecialidad
@IdEspecialidad INT
AS
BEGIN
BEGIN TRY
BEGIN TRANSACTION

IF NOT EXISTS(SELECT 1 FROM EspecialidadMedica WHERE IdEspecialidad=@IdEspecialidad)
BEGIN
RAISERROR('Error no se puedo encontrar la especialidad en nuestra base de datos',16,1);
ROLLBACK TRANSACTION
RETURN;
END

UPDATE EspecialidadMedica SET Activa=0 WHERE IdEspecialidad=@IdEspecialidad;

COMMIT TRANSACTION
END TRY
BEGIN CATCH

IF @@TRANCOUNT>0
ROLLBACK TRANSACTION
THROW;

END CATCH
END

GO

CREATE PROCEDURE sp_NewTurno
@idTurno INT,
@idPaciente INT,
@idMedico INT,
@FechaHora DATE,
@Estado BIT
AS
BEGIN
BEGIN TRY
BEGIN TRANSACTION

IF NOT EXISTS(SELECT 1 FROM Paciente WHERE IdPaciente=@idPaciente)
BEGIN
RAISERROR('Error no pudimos encontrar al paciente seleccionado en nuestra base de datos',16,1)
ROLLBACK TRANSACTION
RETURN;
END

IF NOT EXISTS(SELECT 1 FROM Medico WHERE idMedico=@idMedico)
BEGIN
RAISERROR('Error no pudimos encontrar al medico seleccionado en nuestra base de datos',16,1)
ROLLBACK TRANSACTION
RETURN;
END

INSERT INTO Turno(idTurno,idPaciente,idMedico,FechaHora,Estado)
VALUES(@idTurno,@idPaciente,@idMedico,@FechaHora,@Estado);

COMMIT TRANSACTION
END TRY
BEGIN CATCH

IF @@TRANCOUNT>0
ROLLBACK TRANSACTION
THROW;

END CATCH
END

GO

ALTER PROCEDURE sp_FiltrarMedicosPorEspecialidad
@IdEspecialidad INT
AS
BEGIN
BEGIN TRY
BEGIN TRANSACTION

IF NOT EXISTS(SELECT 1 FROM EspecialidadMedica WHERE IdEspecialidad=@IdEspecialidad)
BEGIN
RAISERROR('Error especialidad no encontrada en la base de datos',16,1);
ROLLBACK TRANSACTION
RETURN;
END

SELECT Nombre FROM EspecialidadMedica WHERE IdEspecialidad=@IdEspecialidad;
COMMIT TRANSACTION
	
END TRY
BEGIN CATCH
IF @@TRANCOUNT>0
ROLLBACK TRANSACTION
THROW;

END CATCH
END

GO

CREATE PROCEDURE sp_MedicosEspecializados
@NombreEspecialidad NVARCHAR(50)
AS
BEGIN
BEGIN TRY
BEGIN TRANSACTION

SELECT * FROM Medico WHERE Especialidad=@NombreEspecialidad;

COMMIT TRANSACTION
END TRY
BEGIN CATCH

IF @@TRANCOUNT>1
ROLLBACK TRANSACTION
RETURN;

END CATCH
END

GO

ALTER PROCEDURE sp_NewTurnoNet
@IdPaciente INT,
@IdMedico INT,
@Fecha DATETIME,
@Estado BIT,
@Precio DECIMAL
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        BEGIN TRANSACTION;

        -- Validar paciente
        IF NOT EXISTS(SELECT 1 FROM Paciente WHERE IdPaciente=@IdPaciente)
            THROW 50001, 'Error: el paciente no fue encontrado', 1;

        -- Validar médico
        IF NOT EXISTS(SELECT 1 FROM Medico WHERE IdMedico=@IdMedico)
            THROW 50002, 'Error: el medico no fue encontrado', 1;

        -- Validar conflicto de turno
        IF EXISTS(SELECT 1 FROM Turno WHERE IdMedico=@IdMedico AND FechaHora=@Fecha)
            THROW 50003, 'Ya existe un turno asignado para este médico en esta fecha y hora', 1;

        -- Insertar turno
        INSERT INTO Turno(IdPaciente, IdMedico, FechaHora, Estado,Costo)
        VALUES(@IdPaciente, @IdMedico, @Fecha, @Estado,@Precio);

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;

        THROW; -- relanza el error original
    END CATCH
END

GO

CREATE PROCEDURE sp_CerrarTurno
@idTurno INT
AS
BEGIN
BEGIN TRY
BEGIN TRANSACTION
IF NOT EXISTS(SELECT 1 FROM Turno WHERE idTurno=@idTurno)
THROW 50001,'Error el turno no fue encontrado en la base de datos',1;

UPDATE Turno SET Estado=0 WHERE idTurno=@idTurno;

COMMIT TRANSACTION
END TRY
BEGIN CATCH

IF @@TRANCOUNT>0
ROLLBACK TRANSACTION
THROW;

END CATCH
END

GO

CREATE PROCEDURE sp_EditarMedicoList
@IdMedico INT,
@Nombre NVARCHAR(50) =NULL,
@Apellido NVARCHAR(50)=NULL,
@Matricula NVARCHAR(50)=NULL,
@Especialidad NVARCHAR(50)=NULL
AS
BEGIN
BEGIN TRY
BEGIN TRANSACTION

IF NOT EXISTS(SELECT 1 FROM Medico WHERE idMedico=@IdMedico)
THROW 50001,'Error al encontrar al medico en la base de datos',1;

UPDATE Medico SET Nombre=ISNULL(@Nombre,Nombre), Apellido=ISNULL(@Apellido,Apellido), Matricula=ISNULL(@Matricula,Matricula),Especialidad=ISNULL(@Especialidad,Especialidad) WHERE idMedico=@IdMedico;

COMMIT TRANSACTION
END TRY
BEGIN CATCH

IF @@TRANCOUNT>0
ROLLBACK TRANSACTION
THROW;

END CATCH
END

GO

ALTER PROCEDURE sp_EditPaciente
@IdPaciente INT,
@Nombre NVARCHAR(50)=NULL,
@Apellido NVARCHAR(50)=NULL,
@Nacimiento DATE=NULL,
@Telefono NVARCHAR(50)=NULL,
@Direccion NVARCHAR(50)=NULL,
@Dni NVARCHAR(20)=NULL
AS
BEGIN
BEGIN TRY
BEGIN TRANSACTION

IF NOT EXISTS(SELECT 1 FROM Paciente WHERE IdPaciente=@IdPaciente)
THROW 50001,'Error no se pudo encontrar el paciente en la base de datos',1;

UPDATE Paciente SET Nombre=ISNULL(@Nombre,Nombre),Apellido=ISNULL(@Apellido,Apellido),FechaNacimiento=ISNULL(@Nacimiento,FechaNacimiento),Telefono=ISNULL(@Telefono,Telefono),Direccion=ISNULL(@Direccion,Direccion),Dni=ISNULL(@Dni,Dni) WHERE IdPaciente=@IdPaciente;

COMMIT TRANSACTION
END TRY
BEGIN CATCH

IF @@TRANCOUNT>0
ROLLBACK TRANSACTION
THROW;

END CATCH
END

GO


ALTER PROCEDURE sp_EditEspecialidad
@IdEspecialidad INT,
@Nombre NVARCHAR(50)=NULL,
@Descripcion NVARCHAR(50)=NULL
AS
BEGIN
BEGIN TRY
BEGIN TRANSACTION

IF NOT EXISTS(SELECT 1 FROM EspecialidadMedica WHERE IdEspecialidad=@IdEspecialidad)
THROW 50001,'Error no se pudo encontrar la especialidad en la base de datos',1;

UPDATE EspecialidadMedica SET Nombre=ISNULL(@Nombre,Nombre),Descripcion=ISNULL(@Descripcion,Descripcion)WHERE IdEspecialidad=@IdEspecialidad;

COMMIT TRANSACTION
END TRY
BEGIN CATCH

IF @@TRANCOUNT>0
ROLLBACK TRANSACTION
THROW;

END CATCH
END

GO

ALTER PROCEDURE sp_EditarTurno
@IdTurno INT,
@FechaHorario DATETIME=NULL,
@IdMedico INT=NULL
AS
BEGIN
BEGIN TRY
BEGIN TRANSACTION

IF NOT EXISTS(SELECT 1 FROM Turno WHERE idTurno=@IdTurno)
THROW 50001,'Error turno no encontrado en la base de datos',1;

UPDATE Turno SET FechaHora=ISNULL(@FechaHorario,FechaHora),idMedico=ISNULL(@IdMedico,idMedico) WHERE idTurno=@IdTurno;

COMMIT TRANSACTION
END TRY
BEGIN CATCH

IF @@TRANCOUNT>0
ROLLBACK TRANSACTION
THROW;


END CATCH
END

GO

--FILTRO SEMANAL
ALTER PROCEDURE sp_ReporteSemanalMedic
    @FechaReferenciaSemanal DATE
AS
BEGIN
BEGIN TRY
    SET DATEFIRST 1;  -- lunes primer día de la semana 

    DECLARE @InicioSemana DATE;
    SET @InicioSemana = DATEADD(DAY, 1 - DATEPART(WEEKDAY, @FechaReferenciaSemanal), @FechaReferenciaSemanal);

    DECLARE @FinDeLaSemana DATE;
    SET @FinDeLaSemana = DATEADD(DAY, 7 - DATEPART(WEEKDAY, @FechaReferenciaSemanal), @FechaReferenciaSemanal);

    SELECT 
        R.Identificador,
        R.Paciente,
        R.Medico,
        R.Especialidad,
        R.Turno,
        R.Costo,
        SUM(R.Costo) OVER(ORDER BY R.Identificador ASC) AS Acumulado
    FROM Vw_ReporteSemanal R
    WHERE R.Turno BETWEEN @InicioSemana AND @FinDeLaSemana
    ORDER BY R.Identificador ASC;
END TRY
BEGIN CATCH
    THROW;
END CATCH
END;

GO

--FILTRO MENSUAL
CREATE OR ALTER PROCEDURE sp_ReporteMensualBarberia
    @FechaReferencia DATE
AS
BEGIN
    BEGIN TRY
        -- Normalizamos al primer día del mes de la fecha recibida
        DECLARE @InicioMes DATE = DATEFROMPARTS(YEAR(@FechaReferencia), MONTH(@FechaReferencia), 1);
        DECLARE @FinMes DATE = EOMONTH(@FechaReferencia);

        -- Reporte: Total facturado por barbero y tipo de corte en el mes
        SELECT * FROM Vw_ReporteMensual WHERE Turno BETWEEN @InicioMes AND @FinMes ORDER BY Identificador DESC;
    END TRY
    BEGIN CATCH
        PRINT 'Error en el procedimiento almacenado: ' + ERROR_MESSAGE();
    END CATCH
END;
GO

ALTER PROCEDURE sp_ReporteMensual
@FechaReferencia DATE
AS
BEGIN
BEGIN TRY

   DECLARE @InicioMes DATE = DATEFROMPARTS(YEAR(@FechaReferencia), MONTH(@FechaReferencia), 1);
   DECLARE @FinMes DATE = EOMONTH(@FechaReferencia);

   SELECT * FROM Vw_ReporteSemanal WHERE TURNO BETWEEN @InicioMes AND @FinMes ORDER BY Identificador DESC;

END TRY
BEGIN CATCH

PRINT 'Error en el procedimiento almacenado: ' + ERROR_MESSAGE();

END CATCH
END

GO

ALTER PROCEDURE sp_ReporteAnual
@FechaReferencia DATE
AS
BEGIN
BEGIN TRY

DECLARE @InicioAnio DATE = DATEFROMPARTS(YEAR(@FechaReferencia), 1, 1);
DECLARE @FinAnio DATE = DATEFROMPARTS(YEAR(@FechaReferencia), 12, 31);

 SELECT * FROM Vw_ReporteSemanal WHERE TURNO BETWEEN @InicioAnio AND @FinAnio ORDER BY Identificador DESC;

END TRY
BEGIN CATCH

PRINT 'Error en el procedimiento almacenado: ' + ERROR_MESSAGE();

END CATCH
END;

GO

CREATE PROCEDURE sp_FiltrarDia
    @FechaReferencia DATE
AS
BEGIN
    BEGIN TRY
        SELECT *
        FROM Vw_ReporteSemanal
        WHERE CAST(Turno AS DATE) = @FechaReferencia
        ORDER BY Identificador DESC;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END


GO

ALTER PROCEDURE sp_DiagnosticoEditNET
@idHistorial INT,
@FechaConsulta DATE=NULL,
@Diagnostico NVARCHAR(100)=NULL,
@Tratamiento NVARCHAR(100)=NULL
AS
BEGIN
    BEGIN TRY
        BEGIN TRANSACTION;

UPDATE Historial SET FechaConsulta=ISNULL(@FechaConsulta,FechaConsulta),Diagnostico=ISNULL(@Diagnostico,Diagnostico),Tratamiento=ISNULL(@Tratamiento,Tratamiento);

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;

        THROW;
    END CATCH
END

GO

ALTER PROCEDURE sp_DiagnosticoNET
@IdPaciente INT,
@FechaConsulta DATE,
@Diagnostico NVARCHAR(100),
@Tratamiento NVARCHAR(100)
AS
BEGIN
    BEGIN TRY
        BEGIN TRANSACTION;

        INSERT INTO Historial(idPaciente, FechaConsulta, Diagnostico, Tratamiento)
        VALUES(@IdPaciente, @FechaConsulta, @Diagnostico, @Tratamiento);

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;

        THROW;
    END CATCH
END












