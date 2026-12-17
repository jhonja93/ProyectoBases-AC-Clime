/*
  AC-Clima: esquema de la base de datos (SQL Server).

  Basado en el script original de 2015 (creacionDB.sql), con estos cambios:
    - Se puede volver a ejecutar: solo crea lo que no existe.
    - ordenTrabajo: columnas estado y adelanto.
    - detalle_orden: precio_unitario (precio al momento de la venta) y
      clave primaria (orden, repuesto).
    - detalleServicios: clave primaria (orden, servicio).
    - servicio: id_servicio es identity, como las demás tablas.
    - Los detalles se borran en cascada al borrar una orden de trabajo.
*/

IF DB_ID('acClimaDB') IS NULL
    CREATE DATABASE acClimaDB;
GO

USE acClimaDB;
GO

-- Cliente
IF OBJECT_ID('cliente') IS NULL
CREATE TABLE cliente (
    id_cliente       int IDENTITY(1,1) NOT NULL,
    nombre_cli       varchar(20)  NOT NULL,
    apellido_cli     varchar(20)  NOT NULL,
    tipo_documento   varchar(10)  NOT NULL,
    numero_documento varchar(15)  NULL,
    tipo_cli         varchar(15)  NOT NULL,
    correo_cli       varchar(50)  NULL,
    telefono_cli     varchar(15)  NULL,
    direccion_cli    varchar(50)  NULL,
    CONSTRAINT PK_Cliente PRIMARY KEY (id_cliente)
);
GO

-- Repuesto
IF OBJECT_ID('repuesto') IS NULL
CREATE TABLE repuesto (
    id_repuesto   int IDENTITY(1,1) NOT NULL,
    marca         varchar(15)  NULL,
    descripcion   varchar(256) NULL,
    nombre        varchar(25)  NOT NULL,
    precio_venta  money        NOT NULL,
    stock_inicial int          NOT NULL,
    stock_actual  int          NOT NULL,   -- se descuenta al usar el repuesto en una orden
    CONSTRAINT PK_Repuesto PRIMARY KEY (id_repuesto),
    CONSTRAINT CK_Repuesto_Stock CHECK (stock_actual >= 0)
);
GO

-- Proveedor
IF OBJECT_ID('proveedor') IS NULL
CREATE TABLE proveedor (
    id_proveedor   int IDENTITY(1,1) NOT NULL,
    nombre_prov    varchar(15) NOT NULL,
    responsable    varchar(25) NOT NULL,
    telefono_prov  varchar(12) NULL,
    direccion_prov varchar(50) NULL,
    CONSTRAINT PK_Proveedor PRIMARY KEY (id_proveedor)
);
GO

-- Empleado
IF OBJECT_ID('empleado') IS NULL
CREATE TABLE empleado (
    cedula_empl    varchar(10) NOT NULL,
    nombre_empl    varchar(20) NOT NULL,
    apellido_empl  varchar(20) NOT NULL,
    telefono_empl  varchar(15) NULL,
    direccion_empl varchar(50) NULL,
    CONSTRAINT PK_Empleado PRIMARY KEY (cedula_empl)
);
GO

-- Vehículo
IF OBJECT_ID('vehiculo') IS NULL
CREATE TABLE vehiculo (
    placa_veh  varchar(8)  NOT NULL,
    num_chasis varchar(17) NULL,
    modelo_veh varchar(10) NULL,
    marca_veh  varchar(10) NULL,
    idCliente1 int         NOT NULL,
    CONSTRAINT PK_Vehiculo PRIMARY KEY (placa_veh),
    CONSTRAINT FK_Cliente1 FOREIGN KEY (idCliente1) REFERENCES cliente (id_cliente)
);
GO

-- Orden de trabajo
IF OBJECT_ID('ordenTrabajo') IS NULL
CREATE TABLE ordenTrabajo (
    id_ordenTrabajo varchar(15)   NOT NULL,
    fecha_in        date          NOT NULL,
    fecha_out       date          NOT NULL,   -- fecha de entrega estimada
    hora_in         smalldatetime NULL,
    hora_out        smalldatetime NULL,
    costo           money         NOT NULL,   -- se recalcula con los repuestos y servicios
    descripcion     varchar(256)  NULL,
    placa_veh1      varchar(8)    NOT NULL,
    estado          varchar(15)   NOT NULL CONSTRAINT DF_Orden_Estado DEFAULT ('Pendiente'),
    adelanto        money         NOT NULL CONSTRAINT DF_Orden_Adelanto DEFAULT (0),
    CONSTRAINT PK_OrdenTrabajo PRIMARY KEY (id_ordenTrabajo),
    CONSTRAINT FK_Vehiculo1 FOREIGN KEY (placa_veh1) REFERENCES vehiculo (placa_veh),
    CONSTRAINT CK_Orden_Estado CHECK (estado IN ('Pendiente', 'En proceso', 'Terminada', 'Entregada')),
    CONSTRAINT CK_Orden_Fechas CHECK (fecha_out >= fecha_in)
);
GO

-- Repuestos usados en una orden
IF OBJECT_ID('detalle_orden') IS NULL
CREATE TABLE detalle_orden (
    id_ordenTrabajo1 varchar(15) NOT NULL,
    id_repuesto1     int         NOT NULL,
    cantidad         int         NOT NULL,
    precio_unitario  money       NOT NULL,
    CONSTRAINT PK_DetalleOrden PRIMARY KEY (id_ordenTrabajo1, id_repuesto1),
    CONSTRAINT FK_Respuesto1 FOREIGN KEY (id_repuesto1) REFERENCES repuesto (id_repuesto),
    CONSTRAINT FK_OrdenTrabajo1 FOREIGN KEY (id_ordenTrabajo1)
        REFERENCES ordenTrabajo (id_ordenTrabajo) ON DELETE CASCADE,
    CONSTRAINT CK_DetalleOrden_Cantidad CHECK (cantidad > 0)
);
GO

-- Repuestos comprados a proveedores
IF OBJECT_ID('repuesto_proveedor') IS NULL
CREATE TABLE repuesto_proveedor (
    id_repuesto2  int   NOT NULL,
    id_proveedor1 int   NOT NULL,
    precio_compra money NOT NULL,
    fecha_ingreso date  NOT NULL,
    CONSTRAINT FK_Repuesto2 FOREIGN KEY (id_repuesto2) REFERENCES repuesto (id_repuesto),
    CONSTRAINT FK_Proveedor1 FOREIGN KEY (id_proveedor1) REFERENCES proveedor (id_proveedor)
);
GO

-- Catálogo de servicios
IF OBJECT_ID('servicio') IS NULL
CREATE TABLE servicio (
    id_servicio      int IDENTITY(1,1) NOT NULL,
    costo_serv       money        NOT NULL,
    descripcion_serv varchar(256) NULL,
    cedula_empl1     varchar(10)  NOT NULL,   -- técnico responsable
    CONSTRAINT PK_Servicio PRIMARY KEY (id_servicio),
    CONSTRAINT FK_Empleado1 FOREIGN KEY (cedula_empl1) REFERENCES empleado (cedula_empl)
);
GO

-- Herramientas a cargo de un empleado
IF OBJECT_ID('herramienta') IS NULL
CREATE TABLE herramienta (
    id_herramienta   varchar(15)  NOT NULL,
    nombre_herr      varchar(30)  NOT NULL,
    cedula_empl2     varchar(10)  NOT NULL,
    descripcion_herr varchar(256) NULL,
    CONSTRAINT PK_Herramienta PRIMARY KEY (id_herramienta),
    CONSTRAINT FK_Empleado2 FOREIGN KEY (cedula_empl2) REFERENCES empleado (cedula_empl)
);
GO

-- Factura o cotización de una orden
IF OBJECT_ID('factura') IS NULL
CREATE TABLE factura (
    codigo           varchar(10) NOT NULL,
    fecha_emision    date        NOT NULL,
    iva              float       NOT NULL,   -- monto del IVA
    subtotal         money       NOT NULL,
    total            money       NOT NULL,
    id_ordenTrabajo2 varchar(15) NOT NULL,
    esCotizacion     int         NOT NULL,   -- 1 = cotización, 0 = factura
    CONSTRAINT PK_Factura PRIMARY KEY (codigo),
    CONSTRAINT FK_OrdenTrabajo2 FOREIGN KEY (id_ordenTrabajo2)
        REFERENCES ordenTrabajo (id_ordenTrabajo) ON DELETE CASCADE
);
GO

-- Servicios aplicados en una orden
IF OBJECT_ID('detalleServicios') IS NULL
CREATE TABLE detalleServicios (
    id_ordenTrabajo3 varchar(15) NOT NULL,
    id_servicio1     int         NOT NULL,
    fecha_serv       date        NOT NULL,   -- cuándo se aplicó
    cantidad_serv    int         NOT NULL,   -- cuántas veces se aplicó
    CONSTRAINT PK_DetalleServicios PRIMARY KEY (id_ordenTrabajo3, id_servicio1),
    CONSTRAINT FK_OrdenTrabajo3 FOREIGN KEY (id_ordenTrabajo3)
        REFERENCES ordenTrabajo (id_ordenTrabajo) ON DELETE CASCADE,
    CONSTRAINT FK_Servico FOREIGN KEY (id_servicio1) REFERENCES servicio (id_servicio),
    CONSTRAINT CK_DetalleServicios_Cantidad CHECK (cantidad_serv > 0)
);
GO
