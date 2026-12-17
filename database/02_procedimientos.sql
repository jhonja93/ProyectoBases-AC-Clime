/*
  AC-Clima: procedimientos almacenados.

  Se pueden volver a ejecutar (CREATE OR ALTER, SQL Server 2016 SP1+).
  Los nombres y parámetros de los originales de 2015 se mantienen, porque
  la capa de datos los usa así. Errores corregidos respecto de 2015:
    - Los spinsertar_* devuelven el id generado en el parámetro OUTPUT.
    - spinsertar_empleado no insertaba la cédula (clave primaria).
    - spinsertar_vehiculo declaraba el cliente como OUTPUT.
    - speliminar_vehiculo y speliminar_factura recibían la clave como int.
    - sqmostrar_proveedor -> spmostrar_proveedor; faltaba spbuscar_cliente.
    - spinsertar_detalle_orden insertaba 4 columnas con 3 valores.
*/

USE acClimaDB;
GO

/* =====================================================================
   Cliente
   ===================================================================== */

CREATE OR ALTER PROC spmostrar_cliente
AS
    SELECT TOP 100 * FROM cliente ORDER BY apellido_cli ASC;
GO

CREATE OR ALTER PROC spbuscar_cliente_nombre @textobuscar varchar(50)
AS
    SELECT * FROM cliente WHERE nombre_cli LIKE @textobuscar + '%';
GO

CREATE OR ALTER PROC spbuscar_cliente_apellidos @textobuscar varchar(50)
AS
    SELECT * FROM cliente WHERE apellido_cli LIKE @textobuscar + '%';
GO

CREATE OR ALTER PROC spbuscar_cliente_num_documento @textobuscar varchar(50)
AS
    SELECT * FROM cliente WHERE numero_documento LIKE @textobuscar + '%';
GO

-- La capa de datos busca por número de documento con este nombre.
CREATE OR ALTER PROC spbuscar_cliente @textobuscar varchar(50)
AS
    SELECT * FROM cliente WHERE numero_documento LIKE @textobuscar + '%';
GO

CREATE OR ALTER PROC spinsertar_cliente
    @idcliente int OUTPUT,
    @nombre varchar(20), @apellido varchar(20),
    @tipo_documento varchar(10), @numero_documento varchar(15),
    @tipo varchar(15), @correo varchar(50),
    @telefono varchar(15), @direccion varchar(50)
AS
BEGIN
    INSERT INTO cliente (nombre_cli, apellido_cli, tipo_documento, numero_documento,
                         tipo_cli, correo_cli, telefono_cli, direccion_cli)
    VALUES (@nombre, @apellido, @tipo_documento, @numero_documento,
            @tipo, @correo, @telefono, @direccion);
    SET @idcliente = SCOPE_IDENTITY();
END
GO

CREATE OR ALTER PROC speditar_cliente
    @idcliente int,
    @nombre varchar(20), @apellido varchar(20),
    @tipo_documento varchar(10), @numero_documento varchar(15),
    @tipo varchar(15), @correo varchar(50),
    @telefono varchar(15), @direccion varchar(50)
AS
    UPDATE cliente SET nombre_cli = @nombre, apellido_cli = @apellido,
           tipo_documento = @tipo_documento, numero_documento = @numero_documento,
           tipo_cli = @tipo, correo_cli = @correo,
           telefono_cli = @telefono, direccion_cli = @direccion
    WHERE id_cliente = @idcliente;
GO

CREATE OR ALTER PROC speliminar_cliente @idcliente int
AS
BEGIN
    IF EXISTS (SELECT 1 FROM vehiculo WHERE idCliente1 = @idcliente)
        THROW 50001, 'No se puede eliminar: el cliente tiene vehículos registrados.', 1;
    DELETE FROM cliente WHERE id_cliente = @idcliente;
END
GO

/* =====================================================================
   Vehículo
   ===================================================================== */

-- Vehículos con el nombre de su dueño.
CREATE OR ALTER VIEW vw_vehiculo
AS
    SELECT v.*, c.nombre_cli + ' ' + c.apellido_cli AS cliente, c.numero_documento
    FROM vehiculo v JOIN cliente c ON c.id_cliente = v.idCliente1;
GO

CREATE OR ALTER PROC spmostrar_vehiculo
AS
    SELECT TOP 100 * FROM vw_vehiculo ORDER BY placa_veh;
GO

CREATE OR ALTER PROC spbuscar_vehiculo_placa @textobuscar varchar(8)
AS
    SELECT * FROM vw_vehiculo WHERE placa_veh LIKE @textobuscar + '%';
GO

CREATE OR ALTER PROC spbuscar_vehiculo_chasis @textobuscar varchar(17)
AS
    SELECT * FROM vw_vehiculo WHERE num_chasis LIKE @textobuscar + '%';
GO

CREATE OR ALTER PROC spbuscar_vehiculo_cliente @textobuscar varchar(50)
AS
    SELECT * FROM vw_vehiculo
    WHERE cliente LIKE '%' + @textobuscar + '%' OR numero_documento LIKE @textobuscar + '%';
GO

-- Vehículos de un cliente (recibe el id del cliente).
CREATE OR ALTER PROC spbuscar_vehiculo_cedula @textobuscar int
AS
    SELECT * FROM vw_vehiculo WHERE idCliente1 = @textobuscar;
GO

CREATE OR ALTER PROC spbuscar_vehiculo_marca_modelo
    @textobuscar1 varchar(50), @textobuscar2 varchar(50)
AS
    SELECT * FROM vehiculo
    WHERE marca_veh LIKE @textobuscar1 + '%' AND modelo_veh LIKE @textobuscar2 + '%';
GO

CREATE OR ALTER PROC spinsertar_vehiculo
    @placa_veh varchar(8), @num_chasis varchar(17),
    @marca varchar(10), @modelo varchar(10), @idcliente int
AS
    INSERT INTO vehiculo (placa_veh, num_chasis, marca_veh, modelo_veh, idCliente1)
    VALUES (@placa_veh, @num_chasis, @marca, @modelo, @idcliente);
GO

CREATE OR ALTER PROC speditar_vehiculo
    @placa_veh varchar(8), @num_chasis varchar(17),
    @marca varchar(10), @modelo varchar(10), @idcliente int = NULL
AS
    UPDATE vehiculo SET num_chasis = @num_chasis, marca_veh = @marca, modelo_veh = @modelo,
           idCliente1 = COALESCE(@idcliente, idCliente1)
    WHERE placa_veh = @placa_veh;
GO

CREATE OR ALTER PROC speliminar_vehiculo @placa_veh varchar(8)
AS
BEGIN
    IF EXISTS (SELECT 1 FROM ordenTrabajo WHERE placa_veh1 = @placa_veh)
        THROW 50002, 'No se puede eliminar: el vehículo tiene órdenes de trabajo.', 1;
    DELETE FROM vehiculo WHERE placa_veh = @placa_veh;
END
GO

/* =====================================================================
   Empleado
   ===================================================================== */

CREATE OR ALTER PROC spmostrar_empleado
AS
    SELECT TOP 100 * FROM empleado ORDER BY apellido_empl, nombre_empl;
GO

CREATE OR ALTER PROC spbuscar_empleado_nombre @textobuscar varchar(50)
AS
    SELECT * FROM empleado WHERE nombre_empl LIKE @textobuscar + '%';
GO

CREATE OR ALTER PROC spbuscar_empleado_apellido @textobuscar varchar(50)
AS
    SELECT * FROM empleado WHERE apellido_empl LIKE @textobuscar + '%';
GO

CREATE OR ALTER PROC spbuscar_empleado_cedula @textobuscar varchar(50)
AS
    SELECT * FROM empleado WHERE cedula_empl LIKE @textobuscar + '%';
GO

CREATE OR ALTER PROC spinsertar_empleado
    @cedula_empl varchar(10), @nombre_empl varchar(20), @apellido_empl varchar(20),
    @telefono_empl varchar(15), @direccion_empl varchar(50)
AS
    INSERT INTO empleado (cedula_empl, nombre_empl, apellido_empl, telefono_empl, direccion_empl)
    VALUES (@cedula_empl, @nombre_empl, @apellido_empl,
            NULLIF(@telefono_empl, ''), @direccion_empl);
GO

CREATE OR ALTER PROC speditar_empleado
    @cedula_empl varchar(10), @nombre_empl varchar(20), @apellido_empl varchar(20),
    @telefono_empl varchar(15), @direccion_empl varchar(50)
AS
    UPDATE empleado SET nombre_empl = @nombre_empl, apellido_empl = @apellido_empl,
           telefono_empl = NULLIF(@telefono_empl, ''),
           direccion_empl = @direccion_empl
    WHERE cedula_empl = @cedula_empl;
GO

CREATE OR ALTER PROC speliminar_empleado @cedula_empl varchar(10)
AS
BEGIN
    IF EXISTS (SELECT 1 FROM servicio WHERE cedula_empl1 = @cedula_empl)
        THROW 50003, 'No se puede eliminar: el empleado es responsable de servicios.', 1;
    DELETE FROM empleado WHERE cedula_empl = @cedula_empl;
END
GO

/* =====================================================================
   Proveedor
   ===================================================================== */

CREATE OR ALTER PROC spmostrar_proveedor
AS
    SELECT TOP 100 * FROM proveedor ORDER BY id_proveedor DESC;
GO

CREATE OR ALTER PROC spbuscar_proveedor @textobuscar varchar(50)
AS
    SELECT * FROM proveedor WHERE nombre_prov LIKE @textobuscar + '%';
GO

CREATE OR ALTER PROC spbuscar_proveedor_responsable @textobuscar varchar(25)
AS
    SELECT * FROM proveedor WHERE responsable LIKE @textobuscar + '%';
GO

CREATE OR ALTER PROC spinsertar_proveedor
    @idproveedor int OUTPUT, @nombreprov varchar(15), @responsable varchar(25),
    @telefonoprov varchar(12), @direccionprov varchar(50)
AS
BEGIN
    INSERT INTO proveedor (nombre_prov, responsable, telefono_prov, direccion_prov)
    VALUES (@nombreprov, @responsable, @telefonoprov, @direccionprov);
    SET @idproveedor = SCOPE_IDENTITY();
END
GO

CREATE OR ALTER PROC speditar_proveedor
    @idproveedor int, @nombreprov varchar(15), @responsable varchar(25),
    @telefonoprov varchar(12), @direccionprov varchar(50)
AS
    UPDATE proveedor SET nombre_prov = @nombreprov, responsable = @responsable,
           telefono_prov = @telefonoprov, direccion_prov = @direccionprov
    WHERE id_proveedor = @idproveedor;
GO

CREATE OR ALTER PROC speliminar_proveedor @idproveedor int
AS
    DELETE FROM proveedor WHERE id_proveedor = @idproveedor;
GO

/* =====================================================================
   Repuesto
   ===================================================================== */

CREATE OR ALTER PROC spmostrar_repuesto
AS
    SELECT TOP 100 * FROM repuesto ORDER BY nombre;
GO

CREATE OR ALTER PROC spbuscar_repuesto_nombre @textobuscar varchar(50)
AS
    SELECT * FROM repuesto WHERE nombre LIKE @textobuscar + '%';
GO

CREATE OR ALTER PROC spbuscar_repuesto_marca @textobuscar varchar(50)
AS
    SELECT * FROM repuesto WHERE marca LIKE @textobuscar + '%';
GO

CREATE OR ALTER PROC spinsertar_repuesto
    @idrepuesto int OUTPUT, @nombre varchar(25), @marca varchar(15),
    @descripcion varchar(256), @precio_venta money,
    @stock_inicial int, @stock_actual int
AS
BEGIN
    INSERT INTO repuesto (nombre, marca, descripcion, precio_venta, stock_inicial, stock_actual)
    VALUES (@nombre, @marca, @descripcion, @precio_venta, @stock_inicial, @stock_actual);
    SET @idrepuesto = SCOPE_IDENTITY();
END
GO

CREATE OR ALTER PROC speditar_repuesto
    @idrepuesto int, @nombre varchar(25), @marca varchar(15),
    @descripcion varchar(256), @precio_venta money,
    @stock_inicial int, @stock_actual int
AS
    UPDATE repuesto SET nombre = @nombre, marca = @marca, descripcion = @descripcion,
           precio_venta = @precio_venta, stock_inicial = @stock_inicial,
           stock_actual = @stock_actual
    WHERE id_repuesto = @idrepuesto;
GO

CREATE OR ALTER PROC speliminar_repuesto @idrepuesto int
AS
BEGIN
    IF EXISTS (SELECT 1 FROM detalle_orden WHERE id_repuesto1 = @idrepuesto)
        THROW 50004, 'No se puede eliminar: el repuesto se usó en órdenes de trabajo.', 1;
    DELETE FROM repuesto_proveedor WHERE id_repuesto2 = @idrepuesto;
    DELETE FROM repuesto WHERE id_repuesto = @idrepuesto;
END
GO

/* =====================================================================
   Servicio (catálogo)
   ===================================================================== */

CREATE OR ALTER PROC spmostrar_servicio
AS
    SELECT s.id_servicio, s.descripcion_serv, s.costo_serv, s.cedula_empl1,
           e.nombre_empl + ' ' + e.apellido_empl AS tecnico
    FROM servicio s JOIN empleado e ON e.cedula_empl = s.cedula_empl1
    ORDER BY s.descripcion_serv;
GO

CREATE OR ALTER PROC spbuscar_servicio_descripcion @textobuscar varchar(50)
AS
    SELECT s.id_servicio, s.descripcion_serv, s.costo_serv, s.cedula_empl1,
           e.nombre_empl + ' ' + e.apellido_empl AS tecnico
    FROM servicio s JOIN empleado e ON e.cedula_empl = s.cedula_empl1
    WHERE s.descripcion_serv LIKE '%' + @textobuscar + '%'
    ORDER BY s.descripcion_serv;
GO

CREATE OR ALTER PROC spinsertar_servicio
    @idservicio int OUTPUT, @descripcion varchar(256), @costo money, @cedula_empl varchar(10)
AS
BEGIN
    INSERT INTO servicio (descripcion_serv, costo_serv, cedula_empl1)
    VALUES (@descripcion, @costo, @cedula_empl);
    SET @idservicio = SCOPE_IDENTITY();
END
GO

CREATE OR ALTER PROC speditar_servicio
    @idservicio int, @descripcion varchar(256), @costo money, @cedula_empl varchar(10)
AS
    UPDATE servicio SET descripcion_serv = @descripcion, costo_serv = @costo,
           cedula_empl1 = @cedula_empl
    WHERE id_servicio = @idservicio;
GO

CREATE OR ALTER PROC speliminar_servicio @idservicio int
AS
BEGIN
    IF EXISTS (SELECT 1 FROM detalleServicios WHERE id_servicio1 = @idservicio)
        THROW 50005, 'No se puede eliminar: el servicio se usó en órdenes de trabajo.', 1;
    DELETE FROM servicio WHERE id_servicio = @idservicio;
END
GO

/* =====================================================================
   Orden de trabajo
   ===================================================================== */

-- Recalcula el costo de la orden: repuestos + servicios.
CREATE OR ALTER PROC sprecalcular_costo_orden @idorden varchar(15)
AS
    UPDATE ordenTrabajo SET costo =
        ISNULL((SELECT SUM(d.cantidad * d.precio_unitario)
                FROM detalle_orden d WHERE d.id_ordenTrabajo1 = @idorden), 0)
      + ISNULL((SELECT SUM(ds.cantidad_serv * s.costo_serv)
                FROM detalleServicios ds JOIN servicio s ON s.id_servicio = ds.id_servicio1
                WHERE ds.id_ordenTrabajo3 = @idorden), 0)
    WHERE id_ordenTrabajo = @idorden;
GO

-- Columnas para los listados de órdenes.
CREATE OR ALTER VIEW vw_orden_trabajo
AS
    SELECT o.id_ordenTrabajo, o.estado, o.fecha_in, o.fecha_out, o.placa_veh1,
           v.marca_veh, v.modelo_veh, c.id_cliente,
           c.nombre_cli + ' ' + c.apellido_cli AS cliente,
           o.descripcion, o.costo, o.adelanto, o.costo - o.adelanto AS saldo
    FROM ordenTrabajo o
    JOIN vehiculo v ON v.placa_veh = o.placa_veh1
    JOIN cliente c ON c.id_cliente = v.idCliente1;
GO

CREATE OR ALTER PROC spmostrar_orden_trabajo
AS
    SELECT TOP 200 * FROM vw_orden_trabajo ORDER BY fecha_in DESC, id_ordenTrabajo DESC;
GO

CREATE OR ALTER PROC spbuscar_orden_trabajo_placa @textobuscar varchar(8)
AS
    SELECT * FROM vw_orden_trabajo WHERE placa_veh1 LIKE @textobuscar + '%'
    ORDER BY fecha_in DESC;
GO

CREATE OR ALTER PROC spbuscar_orden_trabajo_estado @estado varchar(15)
AS
    SELECT * FROM vw_orden_trabajo WHERE estado = @estado ORDER BY fecha_in DESC;
GO

CREATE OR ALTER PROC spbuscar_orden_trabajo_id @idorden varchar(15)
AS
    SELECT * FROM vw_orden_trabajo WHERE id_ordenTrabajo = @idorden;
GO

-- Crea una orden. El código se genera: OT-00001, OT-00002, ...
CREATE OR ALTER PROC spinsertar_orden_trabajo
    @idorden varchar(15) OUTPUT,
    @placa varchar(8), @fecha_in date, @fecha_out date,
    @descripcion varchar(256), @adelanto money
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRAN;
        DECLARE @siguiente int =
            ISNULL((SELECT MAX(CAST(SUBSTRING(id_ordenTrabajo, 4, 10) AS int))
                    FROM ordenTrabajo WITH (UPDLOCK, HOLDLOCK)
                    WHERE id_ordenTrabajo LIKE 'OT-%'), 0) + 1;
        SET @idorden = 'OT-' + RIGHT('00000' + CAST(@siguiente AS varchar(10)), 5);
        INSERT INTO ordenTrabajo (id_ordenTrabajo, fecha_in, fecha_out, hora_in, costo,
                                  descripcion, placa_veh1, estado, adelanto)
        VALUES (@idorden, @fecha_in, @fecha_out, GETDATE(), 0,
                @descripcion, @placa, 'Pendiente', @adelanto);
    COMMIT;
END
GO

CREATE OR ALTER PROC speditar_orden_trabajo
    @idorden varchar(15), @fecha_out date, @descripcion varchar(256),
    @adelanto money, @estado varchar(15)
AS
    UPDATE ordenTrabajo SET fecha_out = @fecha_out, descripcion = @descripcion,
           adelanto = @adelanto, estado = @estado,
           hora_out = CASE WHEN @estado = 'Entregada' AND hora_out IS NULL
                           THEN GETDATE() ELSE hora_out END
    WHERE id_ordenTrabajo = @idorden;
GO

-- Borra la orden. Los repuestos usados vuelven al stock.
CREATE OR ALTER PROC speliminar_orden_trabajo @idorden varchar(15)
AS
BEGIN
    SET XACT_ABORT ON;
    BEGIN TRAN;
        UPDATE r SET stock_actual = r.stock_actual + d.cantidad
        FROM repuesto r JOIN detalle_orden d ON d.id_repuesto1 = r.id_repuesto
        WHERE d.id_ordenTrabajo1 = @idorden;
        DELETE FROM ordenTrabajo WHERE id_ordenTrabajo = @idorden;  -- detalles en cascada
    COMMIT;
END
GO

/* =====================================================================
   Detalle de orden: repuestos usados
   ===================================================================== */

CREATE OR ALTER PROC spmostrar_detalle_orden @idorden varchar(15)
AS
    SELECT d.id_repuesto1 AS id_repuesto, r.nombre, r.marca, d.cantidad,
           d.precio_unitario, d.cantidad * d.precio_unitario AS importe
    FROM detalle_orden d JOIN repuesto r ON r.id_repuesto = d.id_repuesto1
    WHERE d.id_ordenTrabajo1 = @idorden
    ORDER BY r.nombre;
GO

-- Agrega repuestos a una orden: valida y descuenta el stock. Si el
-- repuesto ya estaba en la orden, suma la cantidad.
CREATE OR ALTER PROC spinsertar_detalle_orden
    @idorden_trabajo varchar(15), @idrepuesto int, @cantidad int
AS
BEGIN
    SET XACT_ABORT ON;
    IF @cantidad <= 0
        THROW 50010, 'La cantidad debe ser mayor que cero.', 1;
    BEGIN TRAN;
        DECLARE @stock int, @precio money;
        SELECT @stock = stock_actual, @precio = precio_venta
        FROM repuesto WITH (UPDLOCK) WHERE id_repuesto = @idrepuesto;
        IF @stock IS NULL
            THROW 50011, 'El repuesto no existe.', 1;
        IF @stock < @cantidad
        BEGIN
            DECLARE @msg nvarchar(200) = CONCAT('Stock insuficiente: quedan ', @stock, ' unidades.');
            THROW 50012, @msg, 1;
        END

        UPDATE repuesto SET stock_actual = stock_actual - @cantidad WHERE id_repuesto = @idrepuesto;

        IF EXISTS (SELECT 1 FROM detalle_orden
                   WHERE id_ordenTrabajo1 = @idorden_trabajo AND id_repuesto1 = @idrepuesto)
            UPDATE detalle_orden SET cantidad = cantidad + @cantidad
            WHERE id_ordenTrabajo1 = @idorden_trabajo AND id_repuesto1 = @idrepuesto;
        ELSE
            INSERT INTO detalle_orden (id_ordenTrabajo1, id_repuesto1, cantidad, precio_unitario)
            VALUES (@idorden_trabajo, @idrepuesto, @cantidad, @precio);

        EXEC sprecalcular_costo_orden @idorden_trabajo;
    COMMIT;
END
GO

-- Quita un repuesto de la orden y lo devuelve al stock.
CREATE OR ALTER PROC speliminar_detalle_orden
    @idorden_trabajo varchar(15), @idrepuesto int
AS
BEGIN
    SET XACT_ABORT ON;
    BEGIN TRAN;
        UPDATE r SET stock_actual = r.stock_actual + d.cantidad
        FROM repuesto r JOIN detalle_orden d ON d.id_repuesto1 = r.id_repuesto
        WHERE d.id_ordenTrabajo1 = @idorden_trabajo AND d.id_repuesto1 = @idrepuesto;
        DELETE FROM detalle_orden
        WHERE id_ordenTrabajo1 = @idorden_trabajo AND id_repuesto1 = @idrepuesto;
        EXEC sprecalcular_costo_orden @idorden_trabajo;
    COMMIT;
END
GO

/* =====================================================================
   Detalle de servicios aplicados
   ===================================================================== */

CREATE OR ALTER PROC spmostrar_detalle_servicio @idorden varchar(15)
AS
    SELECT ds.id_servicio1 AS id_servicio, s.descripcion_serv, ds.fecha_serv,
           ds.cantidad_serv, s.costo_serv, ds.cantidad_serv * s.costo_serv AS importe,
           e.nombre_empl + ' ' + e.apellido_empl AS tecnico
    FROM detalleServicios ds
    JOIN servicio s ON s.id_servicio = ds.id_servicio1
    JOIN empleado e ON e.cedula_empl = s.cedula_empl1
    WHERE ds.id_ordenTrabajo3 = @idorden
    ORDER BY ds.fecha_serv;
GO

CREATE OR ALTER PROC spinsertar_detalle_servicio
    @idorden_trabajo varchar(15), @idservicio int, @fecha date, @cantidad int
AS
BEGIN
    SET XACT_ABORT ON;
    IF @cantidad <= 0
        THROW 50013, 'La cantidad debe ser mayor que cero.', 1;
    BEGIN TRAN;
        IF EXISTS (SELECT 1 FROM detalleServicios
                   WHERE id_ordenTrabajo3 = @idorden_trabajo AND id_servicio1 = @idservicio)
            UPDATE detalleServicios SET cantidad_serv = cantidad_serv + @cantidad, fecha_serv = @fecha
            WHERE id_ordenTrabajo3 = @idorden_trabajo AND id_servicio1 = @idservicio;
        ELSE
            INSERT INTO detalleServicios (id_ordenTrabajo3, id_servicio1, fecha_serv, cantidad_serv)
            VALUES (@idorden_trabajo, @idservicio, @fecha, @cantidad);
        EXEC sprecalcular_costo_orden @idorden_trabajo;
    COMMIT;
END
GO

CREATE OR ALTER PROC speliminar_detalle_servicio
    @idorden_trabajo varchar(15), @idservicio int
AS
BEGIN
    SET XACT_ABORT ON;
    BEGIN TRAN;
        DELETE FROM detalleServicios
        WHERE id_ordenTrabajo3 = @idorden_trabajo AND id_servicio1 = @idservicio;
        EXEC sprecalcular_costo_orden @idorden_trabajo;
    COMMIT;
END
GO

/* =====================================================================
   Factura
   ===================================================================== */

CREATE OR ALTER VIEW vw_factura
AS
    SELECT f.codigo, f.fecha_emision,
           CASE f.esCotizacion WHEN 1 THEN 'Cotización' ELSE 'Factura' END AS tipo,
           f.id_ordenTrabajo2 AS id_orden, o.placa_veh1 AS placa,
           c.nombre_cli + ' ' + c.apellido_cli AS cliente, c.numero_documento,
           f.subtotal, CAST(f.iva AS money) AS iva, f.total
    FROM factura f
    JOIN ordenTrabajo o ON o.id_ordenTrabajo = f.id_ordenTrabajo2
    JOIN vehiculo v ON v.placa_veh = o.placa_veh1
    JOIN cliente c ON c.id_cliente = v.idCliente1;
GO

CREATE OR ALTER PROC spmostrar_factura
AS
    SELECT TOP 200 * FROM vw_factura ORDER BY fecha_emision DESC, codigo DESC;
GO

CREATE OR ALTER PROC spbuscar_factura_codigo @textobuscar varchar(10)
AS
    SELECT * FROM vw_factura WHERE codigo LIKE @textobuscar + '%';
GO

CREATE OR ALTER PROC spbuscar_factura_cliente @textobuscar varchar(50)
AS
    SELECT * FROM vw_factura
    WHERE cliente LIKE '%' + @textobuscar + '%' OR numero_documento LIKE @textobuscar + '%';
GO

-- Genera la factura (o cotización) de una orden a partir de sus
-- repuestos y servicios. Código: F-00001 para facturas, C-00001 para
-- cotizaciones. Solo puede haber una factura por orden.
CREATE OR ALTER PROC spgenerar_factura
    @codigo varchar(10) OUTPUT,
    @idorden varchar(15), @es_cotizacion int, @porcentaje_iva float
AS
BEGIN
    SET XACT_ABORT ON;
    SET NOCOUNT ON;
    IF NOT EXISTS (SELECT 1 FROM ordenTrabajo WHERE id_ordenTrabajo = @idorden)
        THROW 50020, 'La orden de trabajo no existe.', 1;
    IF @es_cotizacion = 0 AND EXISTS (SELECT 1 FROM factura
                                      WHERE id_ordenTrabajo2 = @idorden AND esCotizacion = 0)
        THROW 50021, 'Esta orden ya tiene una factura.', 1;

    BEGIN TRAN;
        EXEC sprecalcular_costo_orden @idorden;
        DECLARE @subtotal money = (SELECT costo FROM ordenTrabajo WHERE id_ordenTrabajo = @idorden);
        IF @subtotal <= 0
            THROW 50022, 'La orden no tiene repuestos ni servicios para facturar.', 1;
        DECLARE @iva money = ROUND(@subtotal * @porcentaje_iva / 100, 2);
        DECLARE @prefijo char(2) = CASE WHEN @es_cotizacion = 1 THEN 'C-' ELSE 'F-' END;
        DECLARE @siguiente int =
            ISNULL((SELECT MAX(CAST(SUBSTRING(codigo, 3, 10) AS int))
                    FROM factura WITH (UPDLOCK, HOLDLOCK)
                    WHERE codigo LIKE @prefijo + '%'), 0) + 1;
        SET @codigo = @prefijo + RIGHT('00000' + CAST(@siguiente AS varchar(10)), 5);
        INSERT INTO factura (codigo, fecha_emision, iva, subtotal, total, id_ordenTrabajo2, esCotizacion)
        VALUES (@codigo, CAST(GETDATE() AS date), @iva, @subtotal, @subtotal + @iva,
                @idorden, @es_cotizacion);
    COMMIT;
END
GO

-- Líneas de la factura: repuestos y servicios de su orden.
CREATE OR ALTER PROC spmostrar_factura_detalle @codigo varchar(10)
AS
    SELECT 'Repuesto' AS tipo, r.nombre AS descripcion, d.cantidad,
           d.precio_unitario AS precio, d.cantidad * d.precio_unitario AS importe
    FROM factura f
    JOIN detalle_orden d ON d.id_ordenTrabajo1 = f.id_ordenTrabajo2
    JOIN repuesto r ON r.id_repuesto = d.id_repuesto1
    WHERE f.codigo = @codigo
    UNION ALL
    SELECT 'Servicio', s.descripcion_serv, ds.cantidad_serv, s.costo_serv,
           ds.cantidad_serv * s.costo_serv
    FROM factura f
    JOIN detalleServicios ds ON ds.id_ordenTrabajo3 = f.id_ordenTrabajo2
    JOIN servicio s ON s.id_servicio = ds.id_servicio1
    WHERE f.codigo = @codigo;
GO

CREATE OR ALTER PROC speliminar_factura @codigo varchar(10)
AS
    DELETE FROM factura WHERE codigo = @codigo;
GO

/* =====================================================================
   Reportes
   ===================================================================== */

CREATE OR ALTER PROC spreporte_ordenes_por_estado
AS
    SELECT estado, COUNT(*) AS ordenes, SUM(costo) AS monto, SUM(costo - adelanto) AS saldo_pendiente
    FROM ordenTrabajo GROUP BY estado
    ORDER BY CASE estado WHEN 'Pendiente' THEN 1 WHEN 'En proceso' THEN 2
                         WHEN 'Terminada' THEN 3 ELSE 4 END;
GO

CREATE OR ALTER PROC spreporte_stock_bajo @minimo int
AS
    SELECT id_repuesto, nombre, marca, stock_actual, stock_inicial, precio_venta
    FROM repuesto WHERE stock_actual <= @minimo
    ORDER BY stock_actual, nombre;
GO

CREATE OR ALTER PROC spreporte_ingresos_por_mes @desde date, @hasta date
AS
    SELECT FORMAT(fecha_emision, 'yyyy-MM') AS mes, COUNT(*) AS facturas,
           SUM(subtotal) AS subtotal, SUM(CAST(iva AS money)) AS iva, SUM(total) AS total
    FROM factura
    WHERE esCotizacion = 0 AND fecha_emision BETWEEN @desde AND @hasta
    GROUP BY FORMAT(fecha_emision, 'yyyy-MM')
    ORDER BY mes;
GO

CREATE OR ALTER PROC spreporte_servicios_mas_solicitados @desde date, @hasta date
AS
    SELECT s.descripcion_serv AS servicio, SUM(ds.cantidad_serv) AS veces,
           SUM(ds.cantidad_serv * s.costo_serv) AS monto
    FROM detalleServicios ds JOIN servicio s ON s.id_servicio = ds.id_servicio1
    WHERE ds.fecha_serv BETWEEN @desde AND @hasta
    GROUP BY s.descripcion_serv
    ORDER BY veces DESC, monto DESC;
GO

CREATE OR ALTER PROC spreporte_clientes_frecuentes @desde date, @hasta date
AS
    SELECT c.nombre_cli + ' ' + c.apellido_cli AS cliente, c.telefono_cli AS telefono,
           COUNT(*) AS ordenes, SUM(o.costo) AS monto
    FROM ordenTrabajo o
    JOIN vehiculo v ON v.placa_veh = o.placa_veh1
    JOIN cliente c ON c.id_cliente = v.idCliente1
    WHERE o.fecha_in BETWEEN @desde AND @hasta
    GROUP BY c.id_cliente, c.nombre_cli, c.apellido_cli, c.telefono_cli
    ORDER BY ordenes DESC, monto DESC;
GO
