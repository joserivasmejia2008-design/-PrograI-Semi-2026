-- Ejecutar en una base de desarrollo local. No guardar contraseñas en Git.
USE db_parcial2_1;
GO
DECLARE @usuario VARCHAR(35) = '$(UsuarioLocal)';
DECLARE @clave VARCHAR(35) = '$(ClaveLocal)';
IF LEN(@clave) < 12 OR @clave = '$' + '(ClaveLocal)'
    THROW 50000, 'Proporcione una clave local de al menos 12 caracteres mediante SQLCMD.', 1;
IF NOT EXISTS (SELECT 1 FROM dbo.usuarios_usis018804 WHERE usuario=@usuario)
    INSERT INTO dbo.usuarios_usis018804 (usuario,clave,nombre,direccion,telefono)
    VALUES (@usuario,@clave,'Usuario local',NULL,NULL);
GO
