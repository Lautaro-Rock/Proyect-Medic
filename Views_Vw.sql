--VIEWS
USE ConsultorioDB;
GO
--LISTAR ESPECIALIDADES
ALTER VIEW Vw_EspecialidadesMedicas AS
SELECT
EM.IdEspecialidad AS Identificador,
EM.Nombre AS Especialidad,
EM.Estado,
EM.Descripcion AS Informacion,
EM.Activa
FROM EspecialidadMedica AS EM;

GO

SELECT * FROM Vw_EspecialidadesMedicas;

GO

--LISTAR MEDICOS
CREATE VIEW Vw_ListarMedicoNET AS
SELECT
M.idMedico AS Identificador,
M.Nombre AS Nombre,
M.Apellido AS Apellido,
M.Matricula AS Matricula,
M.Especialidad AS Especialidad
FROM Medico AS M;

GO

SELECT * FROM Vw_ListarMedicoNET;

GO

--LISTAR PACIENTES
ALTER VIEW Vw_ListarPacientesNET AS
SELECT
P.IdPaciente AS Identificador,
P.Nombre,
P.Apellido,
P.Dni,
P.FechaNacimiento AS Nacimiento, 
P.Telefono,
P.Direccion,
P.Activo 
FROM Paciente AS P;

GO

SELECT * FROM Vw_ListarPacientesNET;

GO

ALTER VIEW Vw_ListarTurnos AS
SELECT
    T.idTurno AS Identificador,
    P.Nombre AS Paciente,
    M.Nombre AS Medico,
    T.FechaHora AS Turno,
    T.Estado,
    E.Nombre AS Especialidad,
	T.Costo AS Costo
FROM Turno AS T
INNER JOIN Paciente AS P
    ON P.IdPaciente = T.idPaciente
INNER JOIN Medico AS M 
    ON M.idMedico = T.idMedico
INNER JOIN EspecialidadMedica AS E
    ON E.Nombre = M.Especialidad
WHERE T.Estado = 1;


GO

SELECT * FROM Vw_ListarTurnos;

GO

ALTER VIEW Vw_ReporteSemanal AS
SELECT
    T.idTurno AS Identificador,
    CONCAT(P.Nombre,' ',P.Apellido) AS Paciente,
    M.Nombre AS Medico,
    M.Especialidad,
    T.FechaHora AS Turno,
    T.Costo,
    SUM(T.Costo) OVER (ORDER BY T.idTurno DESC) AS Acumulado
FROM Turno AS T
INNER JOIN Paciente AS P ON T.idPaciente = P.IdPaciente
INNER JOIN Medico AS M ON T.idMedico = M.idMedico;


GO

SELECT * FROM Vw_ReporteSemanal;

go

SELECT CAST(T.FechaHora AS DATE) AS Dia, T.idTurno, T.Costo
FROM Turno AS T
WHERE CAST(T.FechaHora AS DATE) = '2025-08-26'

GO

CREATE VIEW Vw_ReporteNet AS
SELECT 
idHistorial AS Identificador,
CONCAT(P.Nombre,' ',P.Apellido) AS Nombre,
H.FechaConsulta,
H.Diagnostico,
H.Tratamiento
FROM Historial AS H
INNER JOIN Paciente AS P ON H.idPaciente=P.IdPaciente;

GO

SELECT * FROM Vw_ReporteNet;





