USE dbPedidos;
GO

CREATE OR ALTER PROCEDURE dbo.sp_ListarPedidosPorFecha
    @fecha_inicio datetime,
    @fecha_fin datetime
AS
BEGIN
    SET NOCOUNT ON;

    IF @fecha_inicio IS NULL OR @fecha_fin IS NULL
    BEGIN
        RAISERROR('Las fechas de inicio y fin son obligatorias.', 16, 1);
        RETURN;
    END;

    IF @fecha_inicio > @fecha_fin
    BEGIN
        RAISERROR('La fecha inicial no puede ser posterior a la fecha final.', 16, 1);
        RETURN;
    END;

    SELECT
        pe.idpedido,
        per.nombre AS cliente,
        pe.fecha,
        pe.total,
        pe.estado
    FROM dbo.pedido AS pe
    INNER JOIN dbo.persona AS per
        ON per.idpersona = pe.idcliente
    WHERE pe.fecha >= @fecha_inicio
      AND pe.fecha < DATEADD(DAY, 1, @fecha_fin)
    ORDER BY pe.fecha, pe.idpedido;
END;
GO
