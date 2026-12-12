-- Base de datos para el catálogo de videojuegos
-- Ejecutar este script con un usuario con permisos para crear bases de datos.

CREATE DATABASE IF NOT EXISTS catalogo_videojuegos
	CHARACTER SET utf8mb4
	COLLATE utf8mb4_unicode_ci;

USE catalogo_videojuegos;

CREATE TABLE IF NOT EXISTS Usuarios (
	id INT NOT NULL AUTO_INCREMENT,
	nombre_usuario VARCHAR(50) NOT NULL,
	password VARCHAR(255) NOT NULL,
	PRIMARY KEY (id),
	UNIQUE KEY UQ_Usuarios_Nombre (nombre_usuario)
);

-- Usuarios de prueba. INSERT IGNORE evita duplicados si el script se ejecuta más de una vez.
INSERT IGNORE INTO Usuarios (nombre_usuario, password)
VALUES
	('admin', 'pass123'),
	('usuario', '1234');

CREATE TABLE IF NOT EXISTS Juegos (
	id INT NOT NULL AUTO_INCREMENT,
	titulo VARCHAR(100) NOT NULL,
	plataforma VARCHAR(50) NOT NULL,
	precio DECIMAL(10, 2) NOT NULL,
	imagen VARCHAR(255) NOT NULL,
	PRIMARY KEY (id)
);

-- Actualizar los seis registros creados en la primera versión del script.
UPDATE Juegos SET titulo = 'Diablo 2', plataforma = 'PC', precio = 14.99 WHERE imagen = 'game1.jpg';
UPDATE Juegos SET titulo = 'Din''s Curse', plataforma = 'PC', precio = 9.99 WHERE imagen = 'game2.jpg';
UPDATE Juegos SET titulo = 'Blackguards', plataforma = 'PC', precio = 19.99 WHERE imagen = 'game3.jpg';
UPDATE Juegos SET titulo = 'The Witcher: Enhanced Edition', plataforma = 'PC', precio = 4.99 WHERE imagen = 'game4.jpg';
UPDATE Juegos SET titulo = 'Baldur''s Gate 3', plataforma = 'PC', precio = 7.50 WHERE imagen = 'game5.png';
UPDATE Juegos SET titulo = 'Fallout', plataforma = 'PC', precio = 12.00 WHERE imagen = 'game6.jpg';

-- Crear también los seis primeros registros cuando la tabla estaba vacía.
INSERT INTO Juegos (titulo, plataforma, precio, imagen)
SELECT 'Diablo 2', 'PC', 14.99, 'game1.jpg'
WHERE NOT EXISTS (SELECT 1 FROM Juegos WHERE imagen = 'game1.jpg');

INSERT INTO Juegos (titulo, plataforma, precio, imagen)
SELECT 'Din''s Curse', 'PC', 9.99, 'game2.jpg'
WHERE NOT EXISTS (SELECT 1 FROM Juegos WHERE imagen = 'game2.jpg');

INSERT INTO Juegos (titulo, plataforma, precio, imagen)
SELECT 'Blackguards', 'PC', 19.99, 'game3.jpg'
WHERE NOT EXISTS (SELECT 1 FROM Juegos WHERE imagen = 'game3.jpg');

INSERT INTO Juegos (titulo, plataforma, precio, imagen)
SELECT 'The Witcher: Enhanced Edition', 'PC', 4.99, 'game4.jpg'
WHERE NOT EXISTS (SELECT 1 FROM Juegos WHERE imagen = 'game4.jpg');

INSERT INTO Juegos (titulo, plataforma, precio, imagen)
SELECT 'Baldur''s Gate 3', 'PC', 7.50, 'game5.png'
WHERE NOT EXISTS (SELECT 1 FROM Juegos WHERE imagen = 'game5.png');

INSERT INTO Juegos (titulo, plataforma, precio, imagen)
SELECT 'Fallout', 'PC', 12.00, 'game6.jpg'
WHERE NOT EXISTS (SELECT 1 FROM Juegos WHERE imagen = 'game6.jpg');

-- Añadir las seis carátulas restantes sin duplicarlas si el script se ejecuta otra vez.
INSERT INTO Juegos (titulo, plataforma, precio, imagen)
SELECT 'Divinity: Original Sin', 'PC', 5.99, 'game7.jpg'
WHERE NOT EXISTS (SELECT 1 FROM Juegos WHERE imagen = 'game7.jpg');

INSERT INTO Juegos (titulo, plataforma, precio, imagen)
SELECT 'Pillars of Eternity', 'PC', 3.49, 'game8.jpg'
WHERE NOT EXISTS (SELECT 1 FROM Juegos WHERE imagen = 'game8.jpg');

INSERT INTO Juegos (titulo, plataforma, precio, imagen)
SELECT 'Planescape: Torment', 'PC', 11.25, 'game9.jpg'
WHERE NOT EXISTS (SELECT 1 FROM Juegos WHERE imagen = 'game9.jpg');

INSERT INTO Juegos (titulo, plataforma, precio, imagen)
SELECT 'Dragon Age: Origins', 'PC', 2.99, 'game10.jpg'
WHERE NOT EXISTS (SELECT 1 FROM Juegos WHERE imagen = 'game10.jpg');

INSERT INTO Juegos (titulo, plataforma, precio, imagen)
SELECT 'Icewind Dale: Enhanced Edition', 'PC', 16.49, 'game11.jpg'
WHERE NOT EXISTS (SELECT 1 FROM Juegos WHERE imagen = 'game11.jpg');

INSERT INTO Juegos (titulo, plataforma, precio, imagen)
SELECT 'Konung 2', 'PC', 6.75, 'game12.jpg'
WHERE NOT EXISTS (SELECT 1 FROM Juegos WHERE imagen = 'game12.jpg');

