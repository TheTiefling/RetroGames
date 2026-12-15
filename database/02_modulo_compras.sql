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
