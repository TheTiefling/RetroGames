-- Verificacao dos dados iniciais do RetroGames.
USE retrogames;

SELECT 'plataformas' AS entidade, COUNT(*) AS quantidade FROM tb_plataforma
UNION ALL SELECT 'generos', COUNT(*) FROM tb_genero
UNION ALL SELECT 'jogos', COUNT(*) FROM tb_jogo
UNION ALL SELECT 'usuarios', COUNT(*) FROM tb_usuario
UNION ALL SELECT 'pedidos', COUNT(*) FROM tb_pedido;

SELECT 'jogos_inativos' AS verificacao, COUNT(*) AS quantidade
FROM tb_jogo WHERE st_ativo = 0
UNION ALL
SELECT 'jogos_com_estoque_zero', COUNT(*)
FROM tb_jogo WHERE qt_estoque = 0;

SELECT co_seq_jogo, no_jogo, qt_estoque, st_ativo
FROM tb_jogo
WHERE st_ativo = 0 OR qt_estoque = 0
ORDER BY no_jogo;
