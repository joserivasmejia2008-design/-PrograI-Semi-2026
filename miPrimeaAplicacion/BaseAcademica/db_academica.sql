IF DB_ID(N'db_academica') IS NULL
    CREATE DATABASE db_academica;
GO
USE db_academica;
GO
IF OBJECT_ID(N'dbo.alumnos',N'U') IS NULL
CREATE TABLE dbo.alumnos(idAlumno INT IDENTITY PRIMARY KEY,codigo VARCHAR(25) NOT NULL UNIQUE,nombre NVARCHAR(100) NOT NULL,direccion NVARCHAR(120),telefono VARCHAR(20),email VARCHAR(120));
IF OBJECT_ID(N'dbo.materias',N'U') IS NULL
CREATE TABLE dbo.materias(idMateria INT IDENTITY PRIMARY KEY,codigo INT NOT NULL UNIQUE,nombre NVARCHAR(100) NOT NULL,uv INT NOT NULL CHECK(uv>0));
IF OBJECT_ID(N'dbo.periodos',N'U') IS NULL
CREATE TABLE dbo.periodos(idPeriodo INT IDENTITY PRIMARY KEY,periodo NVARCHAR(40) NOT NULL,fecha DATE NOT NULL);
IF OBJECT_ID(N'dbo.docentes',N'U') IS NULL
CREATE TABLE dbo.docentes(idDocente INT IDENTITY PRIMARY KEY,codigo VARCHAR(25) NOT NULL UNIQUE,nombre NVARCHAR(100) NOT NULL,direccion NVARCHAR(120),telefono VARCHAR(20),email VARCHAR(120),escalafon NVARCHAR(60));
IF OBJECT_ID(N'dbo.matriculas',N'U') IS NULL
CREATE TABLE dbo.matriculas(idMatricula INT IDENTITY PRIMARY KEY,idAlumno INT NOT NULL REFERENCES dbo.alumnos(idAlumno),idPeriodo INT NOT NULL REFERENCES dbo.periodos(idPeriodo),fecha DATE NOT NULL,UNIQUE(idAlumno,idPeriodo));
GO
SELECT name,physical_name FROM sys.database_files;
GO
