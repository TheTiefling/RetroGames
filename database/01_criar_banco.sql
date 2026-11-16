DROP DATABASE IF EXISTS retrogames;
CREATE DATABASE retrogames CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
USE retrogames;

CREATE TABLE tb_condicao_jogo (
    co_condicao_jogo INT NOT NULL PRIMARY KEY,
    ds_condicao_jogo VARCHAR(100) NOT NULL UNIQUE
);

CREATE TABLE tb_perfil (
    co_perfil INT NOT NULL PRIMARY KEY,
    ds_perfil VARCHAR(50) NOT NULL UNIQUE
);

CREATE TABLE tb_plataforma (
    co_seq_plataforma INT NOT NULL AUTO_INCREMENT PRIMARY KEY,
    no_plataforma VARCHAR(100) NOT NULL UNIQUE,
    no_fabricante VARCHAR(100) NOT NULL,
    nu_ano_lancamento INT NOT NULL
);

CREATE TABLE tb_genero (
    co_seq_genero INT NOT NULL AUTO_INCREMENT PRIMARY KEY,
    no_genero VARCHAR(100) NOT NULL UNIQUE
);

CREATE TABLE tb_jogo (
    co_seq_jogo INT NOT NULL AUTO_INCREMENT PRIMARY KEY,
    no_jogo VARCHAR(150) NOT NULL,
    ds_jogo VARCHAR(1000) NULL,
    nu_ano_lancamento INT NOT NULL,
    vl_preco DECIMAL(10, 2) NOT NULL,
    qt_estoque INT NOT NULL,
    st_ativo BOOLEAN NOT NULL DEFAULT TRUE,
    dt_cadastro DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    co_plataforma INT NOT NULL,
    co_condicao_jogo INT NOT NULL,
    INDEX idx_jogo_nome (no_jogo),
    CONSTRAINT fk_jogo_plataforma FOREIGN KEY (co_plataforma) REFERENCES tb_plataforma(co_seq_plataforma),
    CONSTRAINT fk_jogo_condicao FOREIGN KEY (co_condicao_jogo) REFERENCES tb_condicao_jogo(co_condicao_jogo)
);

CREATE TABLE tb_jogo_genero (
    co_jogo INT NOT NULL,
    co_genero INT NOT NULL,
    PRIMARY KEY (co_jogo, co_genero),
    CONSTRAINT fk_jogogenero_jogo FOREIGN KEY (co_jogo) REFERENCES tb_jogo(co_seq_jogo),
    CONSTRAINT fk_jogogenero_genero FOREIGN KEY (co_genero) REFERENCES tb_genero(co_seq_genero)
);

CREATE TABLE tb_usuario (
    co_seq_usuario INT NOT NULL AUTO_INCREMENT PRIMARY KEY,
    no_usuario VARCHAR(150) NOT NULL,
    ds_email VARCHAR(150) NOT NULL UNIQUE,
    ds_senha_hash VARCHAR(255) NOT NULL,
    st_ativo BOOLEAN NOT NULL DEFAULT TRUE,
    dt_cadastro DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    co_perfil INT NOT NULL,
    CONSTRAINT fk_usuario_perfil FOREIGN KEY (co_perfil) REFERENCES tb_perfil(co_perfil)
);
