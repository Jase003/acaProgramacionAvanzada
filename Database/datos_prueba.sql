-- Datos de prueba para probar el ingreso. Ejecutar SOLO en una BD local de pruebas.
INSERT INTO Categorias (Nombre) VALUES ('General');

INSERT INTO Productos (CodigoSKU, Nombre, Descripcion, IdCategoria, Activo)
SELECT 'SKU-001', 'Resma de papel carta', 'Paquete x500 hojas', IdCategoria, 1 FROM Categorias WHERE Nombre = 'General'
UNION ALL
SELECT 'SKU-002', 'Bolígrafo azul', 'Caja x12', IdCategoria, 1 FROM Categorias WHERE Nombre = 'General'
UNION ALL
SELECT 'SKU-003', 'Cinta de embalar', 'Rollo 48 mm', IdCategoria, 1 FROM Categorias WHERE Nombre = 'General';
