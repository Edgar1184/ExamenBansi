/* =============================================================================
 * @file        tblExamen_CRUD.sql
 * @author      Alex Galvan
 * @date        2026-03-21
 * @brief       Definición de tabla y procedimientos CRUD para la entidad Examen.
 * =============================================================================
 */


-- -----------------------------------------------------------------------------
-- @table       tblExamen
-- @brief       Almacena la información principal de los exámenes técnicos.
-- -----------------------------------------------------------------------------
CREATE TABLE tblExamen (
    idExamen INT PRIMARY KEY, --!< Identificador único (PK)
    Nombre VARCHAR(255),      --!< Nombre descriptivo del examen
    Descripcion VARCHAR(500)  --!< Detalles adicionales del contenido
);
GO


-- =============================================================================
-- @procedure   spAgregar
-- @brief       Inserta un nuevo registro en tblExamen previa validación de ID.
-- @param       @idExamen       ID único para el nuevo registro.
-- @param       @Nombre         Nombre del examen (Max 100 caracteres).
-- @param       @Descripcion    Descripción breve (Max 255 caracteres).
-- @param       @CodigoRetorno  [OUTPUT] 0: Éxito, -1: ID Duplicado, >0: Error SQL.
-- @param       @DescRetorno    [OUTPUT] Mensaje descriptivo del resultado.
-- =============================================================================CREATE PROCEDURE spAgregar
CREATE PROCEDURE spAgregar
    @idExamen          INT,
    @Nombre      VARCHAR(100),
    @Descripcion VARCHAR(255),
    @CodigoRetorno  INT          OUTPUT,
    @DescRetorno    VARCHAR(255) OUTPUT
AS
BEGIN
    BEGIN TRY
        -- Verificar que no exista ya ese Id
        IF EXISTS (SELECT 1 FROM tblExamen WHERE idExamen = @idExamen)
        BEGIN
            SET @CodigoRetorno = -1
            SET @DescRetorno   = 'Error: Ya existe un registro con ese Id.'
            RETURN
        END

        INSERT INTO tblExamen (idExamen, Nombre, Descripcion)
        VALUES (@idExamen, @Nombre, @Descripcion)

        SET @CodigoRetorno = 0
        SET @DescRetorno   = 'Registro insertado satisfactoriamente.'
    END TRY
    BEGIN CATCH
        SET @CodigoRetorno = ERROR_NUMBER()
        SET @DescRetorno   = ERROR_MESSAGE()
    END CATCH
END
GO


-- =============================================================================
-- @procedure   spActualizar
-- @brief       Modifica los datos de un examen existente filtrado por ID.
-- @param       @idExamen       ID del registro a modificar.
-- @param       @Nombre         Nuevo nombre del examen.
-- @param       @Descripcion    Nueva descripción del examen.
-- @param       @CodigoRetorno  [OUTPUT] 0: Éxito, -1: No encontrado.
-- @param       @DescRetorno    [OUTPUT] Confirmación o mensaje de error.
-- =============================================================================
CREATE PROCEDURE spActualizar
    @idExamen          INT,
    @Nombre      VARCHAR(100),
    @Descripcion VARCHAR(255),
    @CodigoRetorno  INT          OUTPUT,
    @DescRetorno    VARCHAR(255) OUTPUT
AS
BEGIN
    BEGIN TRY
        -- Verificar que exista el registro
        IF NOT EXISTS (SELECT 1 FROM tblExamen WHERE idExamen = @idExamen)
        BEGIN
            SET @CodigoRetorno = -1
            SET @DescRetorno   = 'Error: No existe un registro con ese Id.'
            RETURN
        END

        UPDATE tblExamen
        SET Nombre      = @Nombre,
            Descripcion = @Descripcion
        WHERE idExamen = @idExamen

        SET @CodigoRetorno = 0
        SET @DescRetorno   = 'Registro insertado satisfactoriamente.'
    END TRY
    BEGIN CATCH
        SET @CodigoRetorno = ERROR_NUMBER()
        SET @DescRetorno   = ERROR_MESSAGE()
    END CATCH
END
GO


-- =============================================================================
-- @procedure   spEliminar
-- @brief       Elimina físicamente un registro de la tabla tblExamen.
-- @param       @idExamen       ID del examen a eliminar.
-- @param       @CodigoRetorno  [OUTPUT] 0: Éxito, -1: No existe.
-- @param       @DescRetorno    [OUTPUT] Estado de la operación.
-- =============================================================================
CREATE PROCEDURE spEliminar
    @idExamen            INT,
    @CodigoRetorno  INT          OUTPUT,
    @DescRetorno    VARCHAR(255) OUTPUT
AS
BEGIN
    BEGIN TRY
        IF NOT EXISTS (SELECT 1 FROM tblExamen WHERE idExamen = @idExamen)
        BEGIN
            SET @CodigoRetorno = -1
            SET @DescRetorno   = 'Error: No existe un registro con ese Id.'
            RETURN
        END

        DELETE FROM tblExamen WHERE idExamen = @idExamen

        SET @CodigoRetorno = 0
        SET @DescRetorno   = 'Registro insertado satisfactoriamente.'
    END TRY
    BEGIN CATCH
        SET @CodigoRetorno = ERROR_NUMBER()
        SET @DescRetorno   = ERROR_MESSAGE()
    END CATCH
END
GO


-- =============================================================================
-- @procedure   spConsultar
-- @brief       Realiza una búsqueda filtrada por Nombre y/o Descripción (LIKE).
-- @param       @Nombre         (Opcional) Filtro por nombre.
-- @param       @Descripcion    (Opcional) Filtro por descripción.
-- @return      Retorna un Result Set con idExamen, Nombre y Descripcion.
-- =============================================================================
CREATE PROCEDURE spConsultar
    @Nombre      VARCHAR(100)  = NULL,
    @Descripcion VARCHAR(255)  = NULL
AS
BEGIN
    SELECT idExamen, Nombre, Descripcion
    FROM tblExamen
    WHERE
        (@Nombre      IS NULL OR Nombre      LIKE '%' + @Nombre      + '%')
    AND (@Descripcion IS NULL OR Descripcion LIKE '%' + @Descripcion + '%')
END
GO


-- =============================================================================
-- PRUEBAS PARA STORED PROCEDURES
-- =============================================================================
-- Probar spAgregar
DECLARE @cod INT, @desc VARCHAR(255)
EXEC spAgregar 1, 'Examen BANSI', 'Prueba de inserción', @cod OUTPUT, @desc OUTPUT
SELECT @cod AS Codigo, @desc AS Descripcion

-- Probar spConsultar
EXEC spConsultar @Nombre = 'Examen'

-- Probar spActualizar
DECLARE @cod INT, @desc VARCHAR(255)
EXEC spActualizar 1, 'Examen Modificado', 'Nueva descripción', @cod OUTPUT, @desc OUTPUT
SELECT @cod AS Codigo, @desc AS Descripcion

-- Probar spEliminar
DECLARE @cod INT, @desc VARCHAR(255)
EXEC spEliminar 1, @cod OUTPUT, @desc OUTPUT
SELECT @cod AS Codigo, @desc AS Descripcion