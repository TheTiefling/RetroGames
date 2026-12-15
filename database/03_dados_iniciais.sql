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
