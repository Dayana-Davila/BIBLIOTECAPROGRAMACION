USE BibliotecaDB;
GO

SELECT * FROM Usuarios;
SELECT * FROM Categorias;
SELECT * FROM Libros;
SELECT * FROM Prestamos;
SELECT * FROM Login;

DELETE FROM Prestamos WHERE IdUsuario = IdUsuario
DELETE FROM Usuarios WHERE IdUsuario = IdUsuario