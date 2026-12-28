-- INSERCION DE DATOS

INSERT INTO Usuario (id_rol, nombre, email, telefono, dni, fecha_nacimiento, estado, contraseña, apellido)
VALUES (1, 'Gimnasio', 'gymmaster@gmail.com', '3794556789', '12345678', '2010-05-20', 1, 'propietario', 'Gymmaster');
SELECT * FROM Usuario

-- NUEVO ADMIN Y COACH
INSERT INTO Usuario (id_rol, nombre, email, telefono, dni, fecha_nacimiento, estado, contraseña, apellido)
VALUES (2, 'Juan', 'juanperez@gmail.com', '3794442314', '44444444', '2000-10-15', 1, 'administrador', 'Perez');

INSERT INTO Usuario (id_rol, nombre, email, telefono, dni, fecha_nacimiento, estado, contraseña, apellido)
VALUES (3, 'Pablo', 'pablogomez@gmail.com', '3794114567', '55555555', '2005-03-30', 1, 'profesor', 'Gomez');

-- Insertar datos en la tabla Membresia
INSERT INTO Membresia (nombre, duracion, fecha_creacion, costo, estado)
VALUES 
('Mensual', 30, GETDATE(), 50.00, 1),
('Trimestral', 90, GETDATE(), 120.00, 1),
('Anual', 365, GETDATE(), 450.00, 1);

-- Insertar datos en la tabla PlanEntrenamiento
INSERT INTO PlanEntrenamiento (nombre, fechaInicio, fechaFin, cantSeries, estado)
VALUES 
('Plan de Fuerza', '2024-01-01', '2024-03-31', 12, 1),
('Plan de Resistencia', '2024-01-15', '2024-04-15', 10, 1);

-- Insertar datos en la tabla Ejercicio
INSERT INTO Ejercicio (nombre, repeticiones, tiempo)
VALUES 
('Sentadillas', 15, 30),
('Flexiones', 12, 20),
('Dominadas', 10, 15),
('Correr', 0, 1800); -- 1800 segundos = 30 minutos

-- Insertar datos en la tabla Plan_Ejercicio
INSERT INTO Plan_Ejercicio (id_plan, id_ejercicio)
VALUES 
(1, 1), -- Plan de Fuerza con Sentadillas
(1, 2), -- Plan de Fuerza con Flexiones
(2, 3), -- Plan de Resistencia con Dominadas
(2, 4); -- Plan de Resistencia con Correr

-- Insertar datos en la tabla Alumno
INSERT INTO Alumno (id_usuario, id_membresia, id_plan, nombre, apellido, email, telefono, foto, dni, fecha_nacimiento, contacto_emergencia, sexo, observaciones, estado)
VALUES 
(1, 1, 1, 'Juan', 'Pérez', 'juan@example.com', '123456789', NULL, '12345678', '1990-01-01', '555-1234', 'Masculino', NULL, 1),
(2, 2, 2, 'María', 'González', 'maria@example.com', '987654321', NULL, '87654321', '1992-02-02', '555-5678', 'Femenino', NULL, 1),
(3, 1, 1, 'Pedro', 'López', 'pedro@example.com', '456789123', NULL, '23456789', '1985-03-03', '555-8765', 'Masculino', NULL, 1),
(3, 3, 2, 'Ana', 'Ramírez', 'ana@example.com', '321654987', NULL, '34567890', '1988-04-04', '555-4321', 'Femenino', NULL, 1);

-- Insertar Medios de pago
INSERT INTO MedioDePago (nombre, comision, fechaCreacion, estado)
VALUES ('Tarjeta de Crédito', 2.50, GETDATE(), 1),
       ('Transferencia Bancaria', 0.00, GETDATE(), 1),
       ('Paypal', 3.00, GETDATE(), 1),
       ('Efectivo', 0.00, GETDATE(), 1);

