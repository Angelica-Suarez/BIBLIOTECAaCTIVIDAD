-- Script de base de datos: Biblioteca
-- Ejecutar en MySQL antes de correr la Web API

CREATE DATABASE IF NOT EXISTS biblioteca;
USE biblioteca;

CREATE TABLE Autor (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    Nombre VARCHAR(100) NOT NULL
);

CREATE TABLE Categoria (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    Nombre VARCHAR(100) NOT NULL
);

CREATE TABLE Libro (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    Titulo VARCHAR(150) NOT NULL,
    Descripcion VARCHAR(500),
    IdAutor INT NOT NULL,
    IdCategoria INT NOT NULL,

    FOREIGN KEY (IdAutor) REFERENCES Autor(Id),
    FOREIGN KEY (IdCategoria) REFERENCES Categoria(Id)
);

-- Datos de ejemplo (opcional, para probar la API)
INSERT INTO Autor (Nombre) VALUES ('GABRIEL GARCIA MARQUEZ'), ('J.K. ROWLING');
INSERT INTO Categoria (Nombre) VALUES ('NOVELA'), ('FANTASIA');
INSERT INTO Libro (Titulo, Descripcion, IdAutor, IdCategoria)
VALUES ('CIEN AÑOS DE SOLEDAD', 'Novela emblemática del realismo mágico', 1, 1),
       ('HARRY POTTER Y LA PIEDRA FILOSOFAL', 'Primer libro de la saga Harry Potter', 2, 2);
