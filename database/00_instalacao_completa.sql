-- RetroGames | Instalacao consolidada
-- Script idempotente e nao destrutivo: nao executa DROP nem apaga registros.
-- Execute uma vez no ambiente MySQL autorizado, usando um usuario com permissao de CREATE/ALTER.


-- ============================================================
-- INICIO: 01_criar_banco.sql
-- ============================================================
-- RetroGames - estrutura base, segura para reexecucao.
-- Nao apaga banco, tabelas ou registros existentes.
SET NAMES utf8mb4 COLLATE utf8mb4_unicode_ci;
CREATE DATABASE IF NOT EXISTS retrogames
    CHARACTER SET utf8mb4
    COLLATE utf8mb4_unicode_ci;
USE retrogames;

CREATE TABLE IF NOT EXISTS tb_condicao_jogo (
    co_condicao_jogo INT NOT NULL PRIMARY KEY,
    ds_condicao_jogo VARCHAR(100) NOT NULL UNIQUE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE IF NOT EXISTS tb_perfil (
    co_perfil INT NOT NULL PRIMARY KEY,
    ds_perfil VARCHAR(50) NOT NULL UNIQUE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE IF NOT EXISTS tb_plataforma (
    co_seq_plataforma INT NOT NULL AUTO_INCREMENT PRIMARY KEY,
    no_plataforma VARCHAR(100) NOT NULL UNIQUE,
    no_fabricante VARCHAR(100) NOT NULL,
    nu_ano_lancamento INT NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE IF NOT EXISTS tb_genero (
    co_seq_genero INT NOT NULL AUTO_INCREMENT PRIMARY KEY,
    no_genero VARCHAR(100) NOT NULL UNIQUE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE IF NOT EXISTS tb_jogo (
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
    CONSTRAINT fk_jogo_plataforma FOREIGN KEY (co_plataforma)
        REFERENCES tb_plataforma(co_seq_plataforma),
    CONSTRAINT fk_jogo_condicao FOREIGN KEY (co_condicao_jogo)
        REFERENCES tb_condicao_jogo(co_condicao_jogo)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE IF NOT EXISTS tb_jogo_genero (
    co_jogo INT NOT NULL,
    co_genero INT NOT NULL,
    PRIMARY KEY (co_jogo, co_genero),
    CONSTRAINT fk_jogogenero_jogo FOREIGN KEY (co_jogo)
        REFERENCES tb_jogo(co_seq_jogo),
    CONSTRAINT fk_jogogenero_genero FOREIGN KEY (co_genero)
        REFERENCES tb_genero(co_seq_genero)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE IF NOT EXISTS tb_usuario (
    co_seq_usuario INT NOT NULL AUTO_INCREMENT PRIMARY KEY,
    no_usuario VARCHAR(150) NOT NULL,
    ds_email VARCHAR(150) NOT NULL UNIQUE,
    ds_senha_hash VARCHAR(255) NOT NULL,
    st_ativo BOOLEAN NOT NULL DEFAULT TRUE,
    dt_cadastro DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    co_perfil INT NOT NULL,
    CONSTRAINT fk_usuario_perfil FOREIGN KEY (co_perfil)
        REFERENCES tb_perfil(co_perfil)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- FIM: 01_criar_banco.sql


-- ============================================================
-- INICIO: 02_modulo_compras.sql
-- ============================================================
-- RetroGames - tabelas do modulo de compras. Reexecutavel e nao destrutivo.
SET NAMES utf8mb4 COLLATE utf8mb4_unicode_ci;
USE retrogames;

CREATE TABLE IF NOT EXISTS tb_situacao_pedido (
    co_situacao_pedido INT NOT NULL PRIMARY KEY,
    ds_situacao_pedido VARCHAR(50) NOT NULL UNIQUE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

INSERT IGNORE INTO tb_situacao_pedido (co_situacao_pedido, ds_situacao_pedido) VALUES
    (1, 'Pendente'),
    (2, 'Pago'),
    (3, 'Enviado'),
    (4, 'Cancelado');

CREATE TABLE IF NOT EXISTS tb_pedido (
    co_seq_pedido INT NOT NULL AUTO_INCREMENT PRIMARY KEY,
    dt_pedido DATETIME NOT NULL,
    vl_total DECIMAL(10,2) NOT NULL,
    co_usuario INT NOT NULL,
    co_situacao_pedido INT NOT NULL,
    CONSTRAINT fk_pedido_usuario FOREIGN KEY (co_usuario)
        REFERENCES tb_usuario(co_seq_usuario),
    CONSTRAINT fk_pedido_situacao FOREIGN KEY (co_situacao_pedido)
        REFERENCES tb_situacao_pedido(co_situacao_pedido)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE IF NOT EXISTS tb_item_pedido (
    co_seq_item_pedido INT NOT NULL AUTO_INCREMENT PRIMARY KEY,
    qt_item INT NOT NULL,
    vl_unitario DECIMAL(10,2) NOT NULL,
    co_pedido INT NOT NULL,
    co_jogo INT NOT NULL,
    UNIQUE KEY uq_item_pedido_jogo (co_pedido, co_jogo),
    CONSTRAINT fk_item_pedido_pedido FOREIGN KEY (co_pedido)
        REFERENCES tb_pedido(co_seq_pedido),
    CONSTRAINT fk_item_pedido_jogo FOREIGN KEY (co_jogo)
        REFERENCES tb_jogo(co_seq_jogo)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- FIM: 02_modulo_compras.sql


-- ============================================================
-- INICIO: 03_dados_iniciais.sql
-- ============================================================
-- RetroGames - carga inicial idempotente.
-- Insere somente dados de catalogo ausentes; nao cria usuarios nem altera senhas.
SET NAMES utf8mb4 COLLATE utf8mb4_unicode_ci;
USE retrogames;

INSERT IGNORE INTO tb_condicao_jogo (co_condicao_jogo, ds_condicao_jogo) VALUES
    (1, 'Novo'),
    (2, 'Usado'),
    (3, 'Recondicionado');

INSERT IGNORE INTO tb_perfil (co_perfil, ds_perfil) VALUES
    (1, 'Administrador'),
    (2, 'Cliente');

INSERT IGNORE INTO tb_plataforma (no_plataforma, no_fabricante, nu_ano_lancamento) VALUES
    ('Dreamcast', 'Sega', 1998),
    ('Game Boy Advance', 'Nintendo', 2001),
    ('Mega Drive', 'Sega', 1988),
    ('Nintendo 64', 'Nintendo', 1996),
    ('PlayStation 1', 'Sony', 1994),
    ('Super Nintendo', 'Nintendo', 1990);

INSERT IGNORE INTO tb_genero (no_genero) VALUES
    ('Ação e Aventura'),
    ('Corrida'),
    ('Esportes'),
    ('Estratégia'),
    ('Luta'),
    ('Plataforma'),
    ('RPG'),
    ('Tiro');

-- Cada linha tem um nome de jogo e sua plataforma. A combinacao nome/plataforma
-- e usada para evitar duplicacao quando este script for executado novamente.
INSERT INTO tb_jogo
    (no_jogo, ds_jogo, nu_ano_lancamento, vl_preco, qt_estoque, st_ativo,
     dt_cadastro, co_plataforma, co_condicao_jogo)
SELECT s.nome, s.descricao, s.ano, s.preco, s.estoque, s.ativo, UTC_TIMESTAMP(), p.co_seq_plataforma, s.condicao
FROM (
    SELECT 'Sonic Adventure' AS nome, 'Aventura 3D da Sega com personagens e fases variadas.' AS descricao, 1998 AS ano, 129.90 AS preco, 5 AS estoque, 1 AS ativo, 2 AS condicao, 'Dreamcast' AS plataforma
    UNION ALL SELECT 'Crazy Taxi', 'Jogo arcade de direcao em que o jogador transporta passageiros contra o relogio.', 1999, 89.90, 5, 1, 2, 'Dreamcast'
    UNION ALL SELECT 'Soulcalibur', 'Jogo de luta com combate baseado em armas.', 1998, 99.90, 4, 1, 2, 'Dreamcast'
    UNION ALL SELECT 'Pokemon Emerald', 'RPG de captura e treinamento de criaturas na regiao de Hoenn.', 2004, 189.90, 3, 1, 2, 'Game Boy Advance'
    UNION ALL SELECT 'Metroid Fusion', 'Aventura de exploracao e acao em ficcao cientifica.', 2002, 159.90, 2, 1, 2, 'Game Boy Advance'
    UNION ALL SELECT 'Golden Sun', 'RPG com exploracao, puzzles e batalhas por turnos.', 2001, 149.90, 4, 1, 2, 'Game Boy Advance'
    UNION ALL SELECT 'Sonic the Hedgehog 2', 'Plataforma classico de velocidade com Sonic e Tails.', 1992, 79.90, 0, 1, 2, 'Mega Drive'
    UNION ALL SELECT 'Streets of Rage 2', 'Beat em up cooperativo ambientado em uma cidade dominada pelo crime.', 1992, 99.90, 6, 1, 2, 'Mega Drive'
    UNION ALL SELECT 'Golden Axe', 'Acao e fantasia medieval com combate corpo a corpo.', 1989, 69.90, 2, 1, 2, 'Mega Drive'
    UNION ALL SELECT 'Phantasy Star IV', 'RPG futurista com batalhas por turnos.', 1993, 139.90, 3, 1, 2, 'Mega Drive'
    UNION ALL SELECT 'Super Mario 64', 'Aventura de plataforma em tres dimensoes.', 1996, 149.90, 5, 1, 2, 'Nintendo 64'
    UNION ALL SELECT 'The Legend of Zelda: Ocarina of Time', 'Aventura de acao em Hyrule com exploracao e puzzles.', 1998, 179.90, 3, 1, 2, 'Nintendo 64'
    UNION ALL SELECT 'Mario Kart 64', 'Corrida de kart com personagens do universo Mario.', 1996, 129.90, 4, 1, 2, 'Nintendo 64'
    UNION ALL SELECT 'GoldenEye 007', 'Jogo de tiro em primeira pessoa baseado em espionagem.', 1997, 119.90, 2, 1, 2, 'Nintendo 64'
    UNION ALL SELECT 'Final Fantasy VII', 'RPG com narrativa em torno de Cloud e da corporacao Shinra.', 1997, 119.90, 3, 1, 2, 'PlayStation 1'
    UNION ALL SELECT 'Castlevania: Symphony of the Night', 'Acao e exploracao em um castelo repleto de segredos.', 1997, 169.90, 2, 1, 2, 'PlayStation 1'
    UNION ALL SELECT 'Tekken 3', 'Jogo de luta com elenco amplo de personagens.', 1998, 99.90, 5, 1, 2, 'PlayStation 1'
    UNION ALL SELECT 'Metal Gear Solid', 'Acao e espionagem com foco em infiltracao.', 1998, 139.90, 2, 1, 2, 'PlayStation 1'
    UNION ALL SELECT 'Dino Crisis', 'Sobrevivencia e acao em uma instalacao tomada por dinossauros.', 1999, 129.90, 2, 0, 3, 'PlayStation 1'
    UNION ALL SELECT 'Super Mario World', 'Plataforma 2D com Mario, Yoshi e diversos mundos.', 1990, 99.90, 6, 1, 2, 'Super Nintendo'
    UNION ALL SELECT 'The Legend of Zelda: A Link to the Past', 'Aventura de acao e RPG em Hyrule.', 1991, 119.90, 4, 1, 2, 'Super Nintendo'
    UNION ALL SELECT 'Chrono Trigger', 'RPG sobre viagens no tempo e diferentes epocas.', 1995, 199.90, 3, 1, 2, 'Super Nintendo'
    UNION ALL SELECT 'Donkey Kong Country', 'Plataforma com cenarios pre-renderizados e exploracao.', 1994, 89.90, 5, 1, 2, 'Super Nintendo'
) AS s
INNER JOIN tb_plataforma p ON p.no_plataforma = s.plataforma
WHERE NOT EXISTS (
    SELECT 1 FROM tb_jogo j
    WHERE j.no_jogo = s.nome AND j.co_plataforma = p.co_seq_plataforma
);

-- Relacionamentos de genero: cada jogo recebe de um a tres generos.
INSERT IGNORE INTO tb_jogo_genero (co_jogo, co_genero)
SELECT j.co_seq_jogo, g.co_seq_genero
FROM (
    SELECT 'Sonic Adventure' AS jogo, 'Ação e Aventura' AS genero UNION ALL SELECT 'Sonic Adventure', 'Plataforma'
    UNION ALL SELECT 'Crazy Taxi', 'Corrida' UNION ALL SELECT 'Crazy Taxi', 'Esportes'
    UNION ALL SELECT 'Soulcalibur', 'Luta'
    UNION ALL SELECT 'Pokemon Emerald', 'RPG' UNION ALL SELECT 'Pokemon Emerald', 'Estratégia'
    UNION ALL SELECT 'Metroid Fusion', 'Ação e Aventura' UNION ALL SELECT 'Metroid Fusion', 'Plataforma'
    UNION ALL SELECT 'Golden Sun', 'RPG' UNION ALL SELECT 'Golden Sun', 'Estratégia'
    UNION ALL SELECT 'Sonic the Hedgehog 2', 'Plataforma'
    UNION ALL SELECT 'Streets of Rage 2', 'Ação e Aventura' UNION ALL SELECT 'Streets of Rage 2', 'Luta'
    UNION ALL SELECT 'Golden Axe', 'Ação e Aventura' UNION ALL SELECT 'Golden Axe', 'Luta'
    UNION ALL SELECT 'Phantasy Star IV', 'RPG' UNION ALL SELECT 'Phantasy Star IV', 'Estratégia'
    UNION ALL SELECT 'Super Mario 64', 'Plataforma'
    UNION ALL SELECT 'The Legend of Zelda: Ocarina of Time', 'Ação e Aventura' UNION ALL SELECT 'The Legend of Zelda: Ocarina of Time', 'RPG'
    UNION ALL SELECT 'Mario Kart 64', 'Corrida'
    UNION ALL SELECT 'GoldenEye 007', 'Tiro' UNION ALL SELECT 'GoldenEye 007', 'Ação e Aventura'
    UNION ALL SELECT 'Final Fantasy VII', 'RPG' UNION ALL SELECT 'Final Fantasy VII', 'Estratégia'
    UNION ALL SELECT 'Castlevania: Symphony of the Night', 'Ação e Aventura' UNION ALL SELECT 'Castlevania: Symphony of the Night', 'Plataforma'
    UNION ALL SELECT 'Tekken 3', 'Luta'
    UNION ALL SELECT 'Metal Gear Solid', 'Ação e Aventura' UNION ALL SELECT 'Metal Gear Solid', 'Tiro'
    UNION ALL SELECT 'Dino Crisis', 'Ação e Aventura' UNION ALL SELECT 'Dino Crisis', 'Tiro'
    UNION ALL SELECT 'Super Mario World', 'Plataforma'
    UNION ALL SELECT 'The Legend of Zelda: A Link to the Past', 'Ação e Aventura' UNION ALL SELECT 'The Legend of Zelda: A Link to the Past', 'RPG'
    UNION ALL SELECT 'Chrono Trigger', 'RPG' UNION ALL SELECT 'Chrono Trigger', 'Estratégia'
    UNION ALL SELECT 'Donkey Kong Country', 'Plataforma'
) AS mapa
INNER JOIN tb_jogo j ON j.no_jogo = mapa.jogo
INNER JOIN tb_genero g ON g.no_genero = mapa.genero;

-- FIM: 03_dados_iniciais.sql


-- ============================================================
-- INICIO: 04_utf8mb4.sql
-- ============================================================
-- Normaliza o charset das tabelas existentes sem apagar os dados.
-- Execute depois de 01_criar_banco.sql e 02_modulo_compras.sql.
SET NAMES utf8mb4 COLLATE utf8mb4_unicode_ci;
USE retrogames;
ALTER DATABASE retrogames CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
ALTER TABLE tb_condicao_jogo CONVERT TO CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
ALTER TABLE tb_perfil CONVERT TO CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
ALTER TABLE tb_plataforma CONVERT TO CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
ALTER TABLE tb_genero CONVERT TO CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
ALTER TABLE tb_jogo CONVERT TO CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
ALTER TABLE tb_jogo_genero CONVERT TO CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
ALTER TABLE tb_usuario CONVERT TO CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
ALTER TABLE tb_situacao_pedido CONVERT TO CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
ALTER TABLE tb_pedido CONVERT TO CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
ALTER TABLE tb_item_pedido CONVERT TO CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;

-- FIM: 04_utf8mb4.sql
