SET NAMES 'utf8mb4';
CREATE DATABASE IF NOT EXISTS aulajdbc;
USE aulajdbc;

CREATE TABLE IF NOT EXISTS categorias (
    id BIGINT PRIMARY KEY AUTO_INCREMENT,
    nome VARCHAR(255) NOT NULL
);

INSERT INTO categorias (nome) VALUES
('Eletrônicos'),
('Livros'),
('Alimentos'),
('Romance'),
('Ficção Científica'),
('História'),
('Tecnologia');

CREATE TABLE IF NOT EXISTS produtos (
    id BIGINT PRIMARY KEY AUTO_INCREMENT,
    nome VARCHAR(255) NOT NULL,
    preco DOUBLE NOT NULL,
    estoque INT NOT NULL,
    id_categoria BIGINT,
    FOREIGN KEY (id_categoria) REFERENCES categorias(id)
);

INSERT INTO produtos (nome, preco, estoque, id_categoria) VALUES
('Dom Casmurro', 35.90, 10, 4),
('Senhora', 29.90, 8, 4),
('O Cortiço', 32.00, 5, 4),
('Duna', 59.90, 12, 5),
('Fundação', 49.90, 7, 5),
('Sapiens', 54.90, 15, 6),
('Clean Code', 89.90, 6, 7),
('The Pragmatic Programmer', 99.90, 4, 7);
