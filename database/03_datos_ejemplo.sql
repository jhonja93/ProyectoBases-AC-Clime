/*
  AC-Clima: datos de ejemplo para probar el sistema.
  Solo se cargan si la base está vacía. Los nombres y datos son ficticios.
*/

USE acClimaDB;
GO

IF EXISTS (SELECT 1 FROM cliente)
BEGIN
    PRINT 'La base ya tiene datos; no se cargan los de ejemplo.';
    SET NOEXEC ON;
END
GO

SET NOCOUNT ON;

INSERT INTO empleado (cedula_empl, nombre_empl, apellido_empl, telefono_empl, direccion_empl) VALUES
('0912345678', 'Carlos', 'Mendoza', '0991234567', 'Av. 9 de Octubre 100'),
('0923456789', 'Lucía', 'Paredes', '0987654321', 'Cdla. Kennedy Mz. 5'),
('0934567890', 'Andrés', 'Villacís', '0976543210', 'Urdesa Central');

INSERT INTO cliente (nombre_cli, apellido_cli, tipo_documento, numero_documento, tipo_cli, correo_cli, telefono_cli, direccion_cli) VALUES
('María', 'Rodríguez', 'Cedula', '0911111111', 'Natural', 'maria@example.com', '0991111111', 'Alborada 3a etapa'),
('José', 'Castillo', 'Cedula', '0922222222', 'Natural', 'jose@example.com', '0992222222', 'Samanes 4'),
('Transportes', 'del Litoral', 'RUC', '0990000000001', 'Juridico', 'flota@example.com', '042000000', 'Vía a Daule km 10');

INSERT INTO vehiculo (placa_veh, num_chasis, modelo_veh, marca_veh, idCliente1) VALUES
('GBA-1234', '9BWZZZ377VT004251', 'Aveo', 'Chevrolet', 1),
('GSC-5678', 'KMHCT41DAEU123456', 'Accent', 'Hyundai', 2),
('GTL-0001', 'JTDBR32E720012345', 'Hilux', 'Toyota', 3),
('GTL-0002', 'JTDBR32E720067890', 'Hilux', 'Toyota', 3);

INSERT INTO repuesto (nombre, marca, descripcion, precio_venta, stock_inicial, stock_actual) VALUES
('Compresor A/C', 'Denso', 'Compresor 10S17C', 285.00, 5, 5),
('Gas R134a (lb)', 'Dupont', 'Refrigerante por libra', 12.50, 60, 60),
('Filtro de cabina', 'Bosch', 'Filtro antipolen', 18.00, 20, 20),
('Válvula de expansión', 'Valeo', 'Válvula TXV', 42.00, 8, 8),
('Electroventilador', 'Valeo', 'Ventilador del condensador', 120.00, 3, 3),
('Aceite PAG 46', 'Idemitsu', 'Aceite para compresor (250 ml)', 15.00, 4, 4);

INSERT INTO proveedor (nombre_prov, responsable, telefono_prov, direccion_prov) VALUES
('FrioPartes', 'Ana Torres', '042111111', 'Av. Quito 1200'),
('ClimaAuto', 'Pedro León', '042222222', 'Av. Machala 800');

INSERT INTO repuesto_proveedor (id_repuesto2, id_proveedor1, precio_compra, fecha_ingreso) VALUES
(1, 1, 210.00, '2026-10-01'), (2, 2, 8.00, '2026-10-05'), (3, 2, 11.00, '2026-10-05');

INSERT INTO servicio (descripcion_serv, costo_serv, cedula_empl1) VALUES
('Diagnóstico del sistema de A/C', 15.00, '0912345678'),
('Recarga de gas refrigerante', 35.00, '0912345678'),
('Cambio de compresor', 80.00, '0923456789'),
('Limpieza de evaporador', 40.00, '0934567890'),
('Búsqueda y reparación de fugas', 50.00, '0923456789');

-- Órdenes de ejemplo, usando los procedimientos (así se descuenta el
-- stock y se calculan los costos como en el sistema).
DECLARE @o1 varchar(15), @o2 varchar(15), @o3 varchar(15), @f varchar(10);

EXEC spinsertar_orden_trabajo @o1 OUTPUT, 'GBA-1234', '2026-11-03', '2026-11-05', 'No enfría; posible fuga', 20;
EXEC spinsertar_detalle_servicio @o1, 1, '2026-11-03', 1;
EXEC spinsertar_detalle_servicio @o1, 5, '2026-11-04', 1;
EXEC spinsertar_detalle_servicio @o1, 2, '2026-11-04', 1;
EXEC spinsertar_detalle_orden @o1, 2, 2;
EXEC spinsertar_detalle_orden @o1, 4, 1;
EXEC speditar_orden_trabajo @o1, '2026-11-05', 'No enfría; fuga en válvula', 20, 'Entregada';
EXEC spgenerar_factura @f OUTPUT, @o1, 0, 15;

EXEC spinsertar_orden_trabajo @o2 OUTPUT, 'GTL-0001', '2026-12-01', '2026-12-04', 'Compresor ruidoso', 100;
EXEC spinsertar_detalle_servicio @o2, 1, '2026-12-01', 1;
EXEC spinsertar_detalle_servicio @o2, 3, '2026-12-02', 1;
EXEC spinsertar_detalle_orden @o2, 1, 1;
EXEC spinsertar_detalle_orden @o2, 6, 1;
EXEC spinsertar_detalle_orden @o2, 2, 2;
EXEC speditar_orden_trabajo @o2, '2026-12-04', 'Compresor ruidoso; se reemplazó', 100, 'Terminada';
EXEC spgenerar_factura @f OUTPUT, @o2, 1, 15;   -- cotización

EXEC spinsertar_orden_trabajo @o3 OUTPUT, 'GSC-5678', '2026-12-15', '2026-12-16', 'Mal olor al encender', 0;
EXEC spinsertar_detalle_servicio @o3, 4, '2026-12-15', 1;
EXEC spinsertar_detalle_orden @o3, 3, 1;
EXEC speditar_orden_trabajo @o3, '2026-12-16', 'Mal olor al encender', 0, 'En proceso';

PRINT 'Datos de ejemplo cargados.';
GO

SET NOEXEC OFF;
GO
