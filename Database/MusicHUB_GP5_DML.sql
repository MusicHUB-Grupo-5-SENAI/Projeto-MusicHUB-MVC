USE MusicHubDB_GP5_2DT;
GO

-- =============================================
-- 1. USUÁRIOS DE TESTE
-- =============================================

INSERT INTO Usuario (Nome, Email, SenhaHash)
VALUES (
    'Admin MusicHUB',
    'admin@musichub.com',
    'AQAAAAIAAYagAAAAEIlMxwqC7V5G9C8RU+4MQWPHkRS3e94nmqOnEu9jkKQy6caPEw/SGqFkOk8USvqOAg=='
);

INSERT INTO Administrador (NIF, IdUsuario)
VALUES ('1234567', SCOPE_IDENTITY());
GO

INSERT INTO Usuario (Nome, Email, SenhaHash)
VALUES (
    'Aluno Teste',
    'aluno@alunosenai.com',
    'AQAAAAIAAYagAAAAEIlMxwqC7V5G9C8RU+4MQWPHkRS3e94nmqOnEu9jkKQy6caPEw/SGqFkOk8USvqOAg=='
);

INSERT INTO Ouvinte (Celular, DataNascimento, IdUsuario)
VALUES ('11999999999', '2005-05-10', SCOPE_IDENTITY());
GO


-- =============================================
-- 2. GÊNEROS MUSICAIS
-- =============================================

INSERT INTO GeneroMusical (Nome) VALUES
(N'Funk'),
(N'Trap'),
(N'Sertanejo'),
(N'Pagode'),
(N'Pop'),
(N'Hip Hop'),
(N'Phonk'),
(N'Afrobeats');
GO


-- =============================================
-- 3. ARTISTAS
-- =============================================

INSERT INTO Artista (Nome, Nacionalidade, ImagemArtista) VALUES

(N'MC Kevin', N'Brasileira', N'/imgs/mc-kevin.png'),
(N'MC IG', N'Brasileira', N'/imgs/Artistas-Mc-ig.png'),
(N'MC Lele JP', N'Brasileira', N'/imgs/mc-lele.png'),
(N'MC Poze do Rodo', N'Brasileira', N'/imgs/mc-poze.png'),
(N'MC Leozinho ZS', N'Brasileira', N'/imgs/mc-leozinhoZS.png'),
(N'Veigh', N'Brasileira', N'/imgs/m-veigh.png'),
(N'Supernova Ent', N'Brasileira', N'/imgs/m-supernova.png'),
(N'Ghard', N'Brasileira', N'/imgs/m-ghard.png'),
(N'Vulgo FK', N'Brasileira', N'/imgs/m-vulgoFK.png'),
(N'Matuê', N'Brasileira', N'/imgs/artistas-matuezao.png'),
(N'Zé Neto & Cristiano', N'Brasileira', N'/imgs/m-zeNeto&Cristiano.png'),
(N'Marília Mendonça', N'Brasileira', N'/imgs/artistas-Marilia_Mendonca.png'),
(N'Henrique & Juliano', N'Brasileira', N'/imgs/m-Henrique&Juliano.png'),
(N'MC Jacaré', N'Brasileira', N'/imgs/mc-jacare.png'),
(N'MC Negão Original', N'Brasileira', N'/imgs/mc-negao-original.png'),
(N'DJ Japa NK', N'Brasileira', N'/imgs/m-dj-japaNK.png'),
(N'Maiara & Maraísa', N'Brasileira', N'/imgs/m-Maiara&Maraisa.png'),
(N'Luan Santana', N'Brasileira', N'/imgs/m-luan-santana.png'),
(N'Péricles', N'Brasileira', N'/imgs/artistas-periclao_novo.png'),
(N'Michael Jackson', N'Estadunidense', N'/imgs/artistas-Michael_Jackson.png'),

(N'KayBlack', N'Brasileira', N'/imgs/m-kayblack.png'),
(N'Marquinhos no Beat', N'Brasileira', N'/imgs/m-Marquinho-no-Beat.png'),
(N'Wall Hein', N'Brasileira', N'/imgs/m-wall-hein.png'),
(N'Nagalli', N'Brasileira', N'/imgs/m-nagalli.png'),

(N'Borges', N'Brasileira', N'/imgs/artistas-borges.png'),
(N'MC Cabelinho', N'Brasileira', N'/imgs/artistas-mc_cabelinho.png'),
(N'MC PH', N'Brasileira', N'/imgs/artistas-mc_ph.png'),
(N'G.A', N'Brasileira', N'/imgs/artistas-ga.png'),
(N'MC Morena', N'Brasileira', N'/imgs/artistas-mc_morena.png'),
(N'Gustavo Mioto', N'Brasileira', N'/imgs/artistas-gustavo_mioto.png'),
(N'Jorge e Mateus', N'Brasileira', N'/imgs/artistas-jorge_e_mateus.png'),
(N'MC Jvila', N'Brasileira', N'/imgs/artistas-mc_jvila.png'),
(N'MC Willian', N'Brasileira', N'/imgs/artistas-mc_willian.png'),
(N'MC Meno K', N'Brasileira', N'/imgs/artistas-mc_meno_k.png'),
(N'DJ Guh Mix', N'Brasileira', N'/imgs/artistas-dj_guh_mix.png'),

(N'Brandão85', N'Brasileira', N'/imgs/artistas-brandao85.png'),
(N'Teto', N'Brasileira', N'/imgs/artistas-teto.png'),
(N'kouth', N'Brasileira', N'/imgs/artistas-kouth.png'),
(N'Cashley', N'Não informada', N'/imgs/artistas-cashley.png'),
(N'N.A.N.A.', N'Não informada', N'/imgs/artistas-nana.png'),
(N'FAB GODAMN', N'Não informada', N'/imgs/artistas-fab_godamn.png'),
(N'okie', N'Não informada', N'/imgs/artistas-okie.png'),
(N'Phl Notunrboy', N'Brasileira', N'/imgs/artistas-phl_notunrboy.png'),
(N'LPT Zlatan', N'Não informada', N'/imgs/artistas-lpt_zlatan.png'),
(N'BNYX', N'Estadunidense', N'/imgs/artistas-bnyx.png'),
(N'Azul Wynter', N'Não informada', N'/imgs/artistas-azul_wynter.png'),
(N'Bryan Yepes', N'Não informada', N'/imgs/artistas-bryan_yepes.png'),
(N'Niink', N'Brasileira', N'/imgs/artistas-niink.png'),
(N'Dfideliz', N'Brasileira', N'/imgs/artistas-dfideliz.png'),
(N'CJota', N'Brasileira', N'/imgs/artistas-cjota.png'),
(N'Menor MC', N'Brasileira', N'/imgs/artistas-menor_mc.png'),
(N'Leviano', N'Brasileira', N'/imgs/artistas-leviano.png'),
(N'MC Hariel', N'Brasileira', N'/imgs/artistas-mc_hariel.png'),
(N'Recayd Mob', N'Brasileira', N'/imgs/artistas-recayd_mob.png'),
(N'MC Igu', N'Brasileira', N'/imgs/artistas-mc_igu.png'),
(N'Jé Santiago', N'Brasileira', N'/imgs/artistas-je_santiago.png'),
(N'Derek', N'Brasileira', N'/imgs/artistas-derek.png'),
(N'Matheus & Kauan', N'Brasileira', N'/imgs/artistas-matheus_e_kauan.png'),
(N'MC Ryan SP', N'Brasileira', N'/imgs/artistas-mc_ryan_sp.png'),
(N'Nilo', N'Brasileira', N'/imgs/artistas-nilo.png'),
(N'Boladin 211', N'Brasileira', N'/imgs/artistas-boladin_211.png'),
(N'MC Luuky', N'Brasileira', N'/imgs/artistas-mc_luuky.png'),
(N'éoTGL', N'Brasileira', N'/imgs/artistas-eotgl.png'),
(N'Racionais MC''s', N'Brasileira', N'/imgs/artistas-racionais_mcs.png'),
(N'Ferrugem', N'Brasileira', N'/imgs/artistas-ferrugem.png');
GO


-- =============================================
-- 4. ÁLBUNS
-- =============================================

INSERT INTO Album (TituloAlbum, ImagemAlbum, DataLancamento) VALUES
(N'Contradições', N'/imgs/aside_direito-Sal_e_pimenta.png', '2023-03-30'),
(N'333', N'/imgs/album-333.png', '2024-09-09'),
(N'XTRANHO', N'/imgs/musica_recomenda-Backstage.png', '2025-12-10'),
(N'Máquina do Tempo', N'/imgs/album-maquina-do-tempo.png', '2020-09-10');
GO


-- =============================================
-- 5. RELACIONAMENTO ENTRE ARTISTAS E ÁLBUNS
-- =============================================

INSERT INTO ArtistaAlbum (IdArtista, IdAlbum)
SELECT A.IdArtista, AL.IdAlbum
FROM Artista A
CROSS JOIN Album AL
WHERE
(
    A.Nome = N'KayBlack'
    AND AL.TituloAlbum = N'Contradições'
)
OR
(
    A.Nome = N'Matuê'
    AND AL.TituloAlbum IN (
        N'333',
        N'XTRANHO',
        N'Máquina do Tempo'
    )
);
GO


-- =============================================
-- 6. MÚSICAS AVULSAS
-- =============================================

INSERT INTO Musica (
    NomeMusica,
    DuracaoSegundos,
    ImagemMusica,
    ArquivoMusica,
    DataLancamento,
    IdAlbum
) VALUES

(N'Terapia', 212,
N'/imgs/musica-recomenda-Terapia.png',
N'/audios/musicas/musica-recomenda-Terapia.mp3',
GETDATE(), NULL),

(N'TMOIG', 176,
N'/imgs/musica-recomenda-TMOIG.png',
N'/audios/musicas/musica-recomenda-TMOIG.mp3',
GETDATE(), NULL),

(N'Famoso Ímã', 218,
N'/imgs/musica-recomenda-Famoso-Ima.png',
N'/audios/musicas/musica-recomenda-Famoso-Ima.mp3',
GETDATE(), NULL),

(N'Artista Genérico', 151,
N'/imgs/musica_recomenda-Artista_generico.png',
N'/audios/musicas/musica_recomenda-Artista_generico.mp3',
GETDATE(), NULL),

(N'Ícones Globais', 167,
N'/imgs/musica_recomenda-Icones_globais.png',
N'/audios/musicas/musica_recomenda-Icones_globais.mp3',
GETDATE(), NULL),

(N'Largado às Traças', 235,
N'/imgs/musica_recomenda-Largado_as_tracas.png',
N'/audios/musicas/musica_recomenda-Largado_as_tracas.mp3',
GETDATE(), NULL),

(N'Infiel', 201,
N'/imgs/musica_recomenda-infiel.png',
N'/audios/musicas/musica_recomenda-infiel.mp3',
GETDATE(), NULL),

(N'Vidinha de Balada', 186,
N'/imgs/musica_recomenda-Vidinha_de_balada.png',
N'/audios/musicas/musica_recomenda-Vidinha_de_balada.mp3',
GETDATE(), NULL),

(N'Carnívoro', 216,
N'/imgs/novidades_semana-Carnivoro.png',
N'/audios/musicas/novidades_semana-Carnivoro.mp3',
GETDATE(), NULL),

(N'Sorriso no Rosto', 148,
N'/imgs/novidades_semana-Sorriso_no_rosto.png',
N'/audios/musicas/novidades_semana-Sorriso_no_rosto.mp3',
GETDATE(), NULL),

(N'Medo Bobo', 175,
N'/imgs/novidades_semana-Medo_bobo.png',
N'/audios/musicas/novidades_semana-Medo_bobo.mp3',
GETDATE(), NULL),

(N'Te Esperando', 278,
N'/imgs/novidades_semana-Te_esperando.png',
N'/audios/musicas/novidades_semana-Te_esperando.mp3',
GETDATE(), NULL),

(N'Invisível pt.2', 158,
N'/imgs/aside_direito-Invisel_PT2.png',
N'/audios/musicas/invisivel-pt2.mp3',
GETDATE(), NULL),

(N'Loucura', 180,
N'/imgs/aside_direito-Loucura.png',
N'/audios/musicas/Loucura.mp3',
GETDATE(), NULL),

(N'Ballena', 180,
N'/imgs/aside_direito-ballena.png',
N'/audios/musicas/Ballena.mp3',
GETDATE(), NULL),

(N'Novo balanço', 180,
N'/imgs/aside_direito-Novo_balanco.png',
N'/audios/musicas/Novo_balanco.mp3',
GETDATE(), NULL),

(N'Pros menor da nova', 180,
N'/imgs/aside_direito-Pros_menor_da_nova.png',
N'/audios/musicas/Pros_menor_da_nova.mp3',
GETDATE(), NULL),

(N'Anti-Amor - Ao Vivo', 180,
N'/imgs/musica_recomenda-Anti-amor.png',
N'/audios/musicas/Anti-amor.mp3',
GETDATE(), NULL),

(N'Vou pela madrugada', 180,
N'/imgs/musica_recomenda-Vou_pela_madrugada.png',
N'/audios/musicas/Vou_pela_madrugada.mp3',
GETDATE(), NULL),

(N'Anos Luz', 264,
N'/imgs/Album-anoz-luz.png',
N'/audios/musicas/Anos_Luz.mp3',
'2017-12-31', NULL),

(N'Os Menino da Nova', 137,
N'/imgs/aside_direito-Os_menino_da_nova.png',
N'/audios/musicas/Os_menino_da_nova.mp3',
'2025-01-01', NULL),

(N'CONFISSÕES PT1', 213,
N'/imgs/musica_recomenda-Confissoes-PT1.png',
N'/audios/musicas/Confissoes_PT1.mp3',
'2024-01-01', NULL),

(N'Cupido', 162,
N'/imgs/musica_recomenda-Cupido.png',
N'/audios/musicas/Cupido.mp3',
'2020-01-01', NULL),

(N'Esqueça-Me Se For Capaz', 169,
N'/imgs/musica_recomenda-Esqueca-me.png',
N'/audios/musicas/Esqueca_me_se_for_capaz.mp3',
'2021-11-12', NULL),

(N'Mlks de Sp', 195,
N'/imgs/musica_recomenda-Mlks_de_SP.png',
N'/audios/musicas/Mlks_de_SP.mp3',
'2018-01-01', NULL),

(N'O Nosso Santo Bateu (Ao Vivo)', 158,
N'/imgs/musica_recomenda-O_nosso_santo.png',
N'/audios/musicas/O_nosso_santo_bateu.mp3',
'2016-01-01', NULL),

(N'Sexta Feira Hoje Tem', 387,
N'/imgs/musica_recomenda-Sexta_hoje_tem.png',
N'/audios/musicas/Sexta_feira_hoje_tem.mp3',
'2024-01-01', NULL),

(N'VEGANO', 206,
N'/imgs/musica_recomenda-Vegano.png',
N'/audios/musicas/Vegano.mp3',
'2024-01-01', NULL);
GO


-- =============================================
-- 7. MÚSICAS DO ÁLBUM CONTRADIÇÕES
-- =============================================

INSERT INTO Musica (
    NomeMusica,
    DuracaoSegundos,
    ImagemMusica,
    ArquivoMusica,
    DataLancamento,
    IdAlbum
)
SELECT
    V.Nome,
    V.Duracao,
    A.ImagemAlbum,
    '/audios/musicas/' + V.Arquivo,
    A.DataLancamento,
    A.IdAlbum
FROM (VALUES
    (N'Desejos', 128, 'Desejos.mp3'),
    (N'Segredo', 104, 'Segredo.mp3'),
    (N'Preferida', 130, 'Preferida.mp3'),
    (N'Sal e Pimenta', 206, 'Sal_e_Pimenta.mp3'),
    (N'Superficial', 136, 'Superficial.mp3'),
    (N'Melhor Só', 229, 'Melhor_So.mp3'),
    (N'C''est la vie (Bônus)', 124, 'Cest_la_vie.mp3')
) V(Nome, Duracao, Arquivo)
CROSS JOIN Album A
WHERE A.TituloAlbum = N'Contradições';
GO


-- =============================================
-- 8. MÚSICAS DO ÁLBUM 333
-- =============================================

INSERT INTO Musica (
    NomeMusica,
    DuracaoSegundos,
    ImagemMusica,
    ArquivoMusica,
    DataLancamento,
    IdAlbum
)
SELECT
    V.Nome,
    V.Duracao,
    A.ImagemAlbum,
    '/audios/musicas/' + V.Arquivo,
    A.DataLancamento,
    A.IdAlbum
FROM (VALUES
    (N'Crack com Mussilon', 154, 'Crack_com_Mussilon.mp3'),
    (N'Imagina esse cenário', 155, 'Imagina_esse_cenario.mp3'),
    (N'Isso é Sério', 285, 'Isso_e_Serio.mp3'),
    (N'1993', 127, '1993.mp3'),
    (N'4Tal', 204, '4Tal.mp3'),
    (N'O Som', 312, 'O_Som.mp3'),
    (N'04AM', 199, '04AM.mp3'),
    (N'Castlevania', 230, 'Castlevania.mp3'),
    (N'V de Vilão', 146, 'V_de_Vilao.mp3'),
    (N'Maria', 204, 'Maria.mp3'),
    (N'333', 324, '333.mp3'),
    (N'Like This!', 208, 'Like_This.mp3')
) V(Nome, Duracao, Arquivo)
CROSS JOIN Album A
WHERE A.TituloAlbum = N'333';
GO


-- =============================================
-- 9. MÚSICAS DO ÁLBUM XTRANHO
-- =============================================

INSERT INTO Musica (
    NomeMusica,
    DuracaoSegundos,
    ImagemMusica,
    ArquivoMusica,
    DataLancamento,
    IdAlbum
)
SELECT
    V.Nome,
    V.Duracao,
    A.ImagemAlbum,
    '/audios/musicas/' + V.Arquivo,
    A.DataLancamento,
    A.IdAlbum
FROM (VALUES
    (N'REI TUÊ', 143, 'REI_TUE.mp3'),
    (N'TALKING BOUT', 152, 'TALKING_BOUT.mp3'),
    (N'MEU CEMITÉRIO', 207, 'MEU_CEMITERIO.mp3'),
    (N'ÍCONE FASHION', 152, 'ICONE_FASHION.mp3'),
    (N'AUTOBAHN', 185, 'AUTOBAHN.mp3'),
    (N'NANANANA', 43, 'NANANANA.mp3'),
    (N'FACAS E MACHADOS', 112, 'FACAS_E_MACHADOS.mp3'),
    (N'ALTERADO', 193, 'ALTERADO.mp3'),
    (N'PENSAMENTOS PERIGOSOS', 214, 'PENSAMENTOS_PERIGOSOS.mp3'),
    (N'XTRANHO', 213, 'XTRANHO.mp3'),
    (N'BACKSTAGE', 139, 'musica_recomenda-Backstage.mp3'),
    (N'TODAS AS LUZES', 153, 'TODAS_AS_LUZES.mp3'),
    (N'OS MELHORES', 155, 'OS_MELHORES.mp3')
) V(Nome, Duracao, Arquivo)
CROSS JOIN Album A
WHERE A.TituloAlbum = N'XTRANHO';
GO


-- =============================================
-- 10. MÚSICAS DO ÁLBUM MÁQUINA DO TEMPO
-- =============================================

INSERT INTO Musica (
    NomeMusica,
    DuracaoSegundos,
    ImagemMusica,
    ArquivoMusica,
    DataLancamento,
    IdAlbum
)
SELECT
    V.Nome,
    V.Duracao,
    A.ImagemAlbum,
    '/audios/musicas/' + V.Arquivo,
    A.DataLancamento,
    A.IdAlbum
FROM (VALUES
    (N'Cogulândia', 120, 'Cogulandia.mp3'),
    (N'Antes', 169, 'Antes.mp3'),
    (N'Gorilla Roxo', 165, 'Gorilla_Roxo.mp3'),
    (N'Vem Chapar', 165, 'Vem_Chapar.mp3'),
    (N'777-666', 164, '777-666.mp3'),
    (N'É Sal', 157, 'E_Sal.mp3'),
    (N'Máquina do Tempo', 230, 'Maquina_do_Tempo.mp3')
) V(Nome, Duracao, Arquivo)
CROSS JOIN Album A
WHERE A.TituloAlbum = N'Máquina do Tempo';
GO


-- =============================================
-- 11. RELACIONAMENTO ENTRE ARTISTAS E MÚSICAS
-- =============================================

INSERT INTO ArtistaMusica (IdArtista, IdMusica)
SELECT DISTINCT A.IdArtista, M.IdMusica
FROM (VALUES

    -- Terapia
    (N'MC Kevin', N'Terapia'),

    -- TMOIG
    (N'MC IG', N'TMOIG'),

    -- Famoso Ímã
    (N'MC Lele JP', N'Famoso Ímã'),
    (N'MC Poze do Rodo', N'Famoso Ímã'),
    (N'MC Leozinho ZS', N'Famoso Ímã'),

    -- Artista Genérico
    (N'Veigh', N'Artista Genérico'),
    (N'Supernova Ent', N'Artista Genérico'),

    -- Ícones Globais
    (N'Ghard', N'Ícones Globais'),
    (N'Vulgo FK', N'Ícones Globais'),
    (N'Supernova Ent', N'Ícones Globais'),

    -- Largado às Traças
    (N'Zé Neto & Cristiano', N'Largado às Traças'),

    -- Infiel
    (N'Marília Mendonça', N'Infiel'),

    -- Vidinha de Balada
    (N'Henrique & Juliano', N'Vidinha de Balada'),

    -- Carnívoro
    (N'MC Jacaré', N'Carnívoro'),
    (N'MC Lele JP', N'Carnívoro'),
    (N'MC Negão Original', N'Carnívoro'),
    (N'DJ Japa NK', N'Carnívoro'),

    -- Sorriso no Rosto
    (N'MC IG', N'Sorriso no Rosto'),

    -- Medo Bobo
    (N'Maiara & Maraísa', N'Medo Bobo'),

    -- Te Esperando
    (N'Luan Santana', N'Te Esperando'),

    -- Invisível pt.2
    (N'Veigh', N'Invisível pt.2'),

    -- Loucura
    (N'Borges', N'Loucura'),
    (N'MC Cabelinho', N'Loucura'),
    (N'Veigh', N'Loucura'),

    -- Ballena
    (N'Vulgo FK', N'Ballena'),
    (N'MC PH', N'Ballena'),
    (N'Veigh', N'Ballena'),

    -- Novo balanço
    (N'Veigh', N'Novo balanço'),

    -- Pros menor da nova
    (N'G.A', N'Pros menor da nova'),
    (N'Veigh', N'Pros menor da nova'),
    (N'MC Morena', N'Pros menor da nova'),
    (N'Supernova Ent', N'Pros menor da nova'),

    -- Anti-Amor
    (N'Gustavo Mioto', N'Anti-Amor - Ao Vivo'),
    (N'Jorge e Mateus', N'Anti-Amor - Ao Vivo'),

    -- Vou pela madrugada
    (N'MC Negão Original', N'Vou pela madrugada'),
    (N'MC Jvila', N'Vou pela madrugada'),
    (N'MC Willian', N'Vou pela madrugada'),
    (N'DJ Japa NK', N'Vou pela madrugada'),
    (N'MC Meno K', N'Vou pela madrugada'),
    (N'DJ Guh Mix', N'Vou pela madrugada'),

    -- Anos Luz
    (N'Matuê', N'Anos Luz'),

    -- Os Menino da Nova
    (N'Supernova Ent', N'Os Menino da Nova'),
    (N'Niink', N'Os Menino da Nova'),
    (N'Veigh', N'Os Menino da Nova'),
    (N'G.A', N'Os Menino da Nova'),
    (N'Ghard', N'Os Menino da Nova'),

    -- CONFISSÕES PT1
    (N'Nagalli', N'CONFISSÕES PT1'),
    (N'Dfideliz', N'CONFISSÕES PT1'),
    (N'CJota', N'CONFISSÕES PT1'),
    (N'Menor MC', N'CONFISSÕES PT1'),
    (N'Leviano', N'CONFISSÕES PT1'),

    -- Cupido
    (N'MC Hariel', N'Cupido'),

    -- Esqueça-Me Se For Capaz
    (N'Marília Mendonça', N'Esqueça-Me Se For Capaz'),
    (N'Maiara & Maraísa', N'Esqueça-Me Se For Capaz'),

    -- Mlks de Sp
    (N'Recayd Mob', N'Mlks de Sp'),
    (N'Dfideliz', N'Mlks de Sp'),
    (N'MC Igu', N'Mlks de Sp'),
    (N'Jé Santiago', N'Mlks de Sp'),
    (N'Derek', N'Mlks de Sp'),

    -- O Nosso Santo Bateu
    (N'Matheus & Kauan', N'O Nosso Santo Bateu (Ao Vivo)'),

    -- Sexta Feira Hoje Tem
    (N'MC Ryan SP', N'Sexta Feira Hoje Tem'),
    (N'MC IG', N'Sexta Feira Hoje Tem'),
    (N'DJ Japa NK', N'Sexta Feira Hoje Tem'),
    (N'Nilo', N'Sexta Feira Hoje Tem'),
    (N'Boladin 211', N'Sexta Feira Hoje Tem'),
    (N'MC Luuky', N'Sexta Feira Hoje Tem'),
    (N'MC Negão Original', N'Sexta Feira Hoje Tem'),

    -- VEGANO
    (N'Derek', N'VEGANO'),
    (N'éoTGL', N'VEGANO')

) V(Artista, Musica)
INNER JOIN Artista A ON A.Nome = V.Artista
INNER JOIN Musica M ON M.NomeMusica = V.Musica;
GO


-- =============================================
-- 12. ARTISTAS PRINCIPAIS DOS ÁLBUNS
-- =============================================

INSERT INTO ArtistaMusica (IdArtista, IdMusica)
SELECT AA.IdArtista, M.IdMusica
FROM ArtistaAlbum AA
INNER JOIN Musica M ON M.IdAlbum = AA.IdAlbum;
GO


-- =============================================
-- 13. PARTICIPAÇÕES NO ÁLBUM CONTRADIÇÕES
-- =============================================

INSERT INTO ArtistaMusica (IdArtista, IdMusica)
SELECT A.IdArtista, M.IdMusica
FROM Artista A
CROSS JOIN Musica M
INNER JOIN Album AL ON AL.IdAlbum = M.IdAlbum
WHERE AL.TituloAlbum = N'Contradições'
AND
(
    (
        A.Nome = N'Marquinhos no Beat'
        AND M.NomeMusica IN (
            N'Desejos',
            N'Segredo',
            N'Superficial',
            N'Melhor Só',
            N'C''est la vie (Bônus)'
        )
    )
    OR
    (
        A.Nome = N'Wall Hein'
        AND M.NomeMusica <> N'Sal e Pimenta'
    )
    OR
    (
        A.Nome IN (
            N'Veigh',
            N'Vulgo FK',
            N'Nagalli'
        )
        AND M.NomeMusica = N'Sal e Pimenta'
    )
);
GO


-- =============================================
-- 14. PARTICIPAÇÕES NOS ÁLBUNS DO MATUÊ
-- =============================================

INSERT INTO ArtistaMusica (IdArtista, IdMusica)
SELECT DISTINCT A.IdArtista, M.IdMusica
FROM (VALUES

    -- 333

    (N'Veigh', N'Imagina esse cenário'),
    (N'Brandão85', N'Isso é Sério'),
    (N'Teto', N'4Tal'),

    -- XTRANHO

    (N'kouth', N'ÍCONE FASHION'),
    (N'Cashley', N'AUTOBAHN'),
    (N'N.A.N.A.', N'NANANANA'),
    (N'FAB GODAMN', N'FACAS E MACHADOS'),
    (N'okie', N'FACAS E MACHADOS'),
    (N'Phl Notunrboy', N'ALTERADO'),
    (N'LPT Zlatan', N'PENSAMENTOS PERIGOSOS'),
    (N'Brandão85', N'XTRANHO'),
    (N'BNYX', N'BACKSTAGE'),
    (N'Azul Wynter', N'BACKSTAGE'),
    (N'Bryan Yepes', N'BACKSTAGE')

) V(Artista, Musica)
INNER JOIN Artista A ON A.Nome = V.Artista
INNER JOIN Musica M ON M.NomeMusica = V.Musica;
GO


-- =============================================
-- 15. GÊNEROS DAS MÚSICAS AVULSAS
-- =============================================

INSERT INTO MusicaGeneroMusical (
    IdMusica,
    IdGeneroMusical
)
SELECT M.IdMusica, G.IdGeneroMusical
FROM (VALUES

    (N'Terapia', N'Funk'),
    (N'TMOIG', N'Funk'),
    (N'Famoso Ímã', N'Funk'),
    (N'Artista Genérico', N'Trap'),
    (N'Ícones Globais', N'Trap'),
    (N'Largado às Traças', N'Sertanejo'),
    (N'Infiel', N'Sertanejo'),
    (N'Vidinha de Balada', N'Sertanejo'),
    (N'Carnívoro', N'Funk'),
    (N'Sorriso no Rosto', N'Funk'),
    (N'Medo Bobo', N'Sertanejo'),
    (N'Te Esperando', N'Sertanejo'),
    (N'Invisível pt.2', N'Trap'),
    (N'Loucura', N'Trap'),
    (N'Ballena', N'Trap'),
    (N'Novo balanço', N'Trap'),
    (N'Pros menor da nova', N'Trap'),
    (N'Anti-Amor - Ao Vivo', N'Sertanejo'),
    (N'Vou pela madrugada', N'Funk'),
    (N'Anos Luz', N'Trap'),
    (N'Os Menino da Nova', N'Trap'),
    (N'CONFISSÕES PT1', N'Trap'),
    (N'Cupido', N'Funk'),
    (N'Esqueça-Me Se For Capaz', N'Sertanejo'),
    (N'Mlks de Sp', N'Trap'),
    (N'O Nosso Santo Bateu (Ao Vivo)', N'Sertanejo'),
    (N'Sexta Feira Hoje Tem', N'Funk'),
    (N'VEGANO', N'Trap')

) V(Musica, Genero)
INNER JOIN Musica M ON M.NomeMusica = V.Musica
INNER JOIN GeneroMusical G ON G.Nome = V.Genero;
GO


-- =============================================
-- 16. GÊNEROS DAS MÚSICAS DOS ÁLBUNS
-- =============================================

INSERT INTO MusicaGeneroMusical (
    IdMusica,
    IdGeneroMusical
)
SELECT M.IdMusica, G.IdGeneroMusical
FROM Musica M
INNER JOIN Album A ON A.IdAlbum = M.IdAlbum
CROSS JOIN GeneroMusical G
WHERE G.Nome = N'Trap'
AND A.TituloAlbum IN (
    N'Contradições',
    N'333',
    N'XTRANHO',
    N'Máquina do Tempo'
);
GO


-- =============================================
-- 17. RELACIONAMENTO ENTRE ARTISTAS E GÊNEROS
-- =============================================

INSERT INTO ArtistaGeneroMusical (
    IdArtista,
    IdGeneroMusical
)
SELECT DISTINCT
    AM.IdArtista,
    MG.IdGeneroMusical
FROM ArtistaMusica AM
INNER JOIN MusicaGeneroMusical MG
    ON MG.IdMusica = AM.IdMusica;
GO


-- ARTISTAS SEM MÚSICAS CADASTRADAS

INSERT INTO ArtistaGeneroMusical (
    IdArtista,
    IdGeneroMusical
)
SELECT A.IdArtista, G.IdGeneroMusical
FROM (VALUES
    (N'Péricles', N'Pagode'),
    (N'Michael Jackson', N'Pop'),
    (N'Racionais MC''s', N'Hip Hop'),
    (N'Ferrugem', N'Pagode')
) V(Artista, Genero)
INNER JOIN Artista A ON A.Nome = V.Artista
INNER JOIN GeneroMusical G ON G.Nome = V.Genero
WHERE NOT EXISTS (
    SELECT 1
    FROM ArtistaGeneroMusical AG
    WHERE AG.IdArtista = A.IdArtista
    AND AG.IdGeneroMusical = G.IdGeneroMusical
);
GO


-- =============================================
-- 18. ESTAÇÕES
-- =============================================

INSERT INTO Estacao (NomeEstacao, ImagemEstacao) VALUES
(N'Trap e Funk', N'/imgs/trap_e_funk-grupo_estacoes.png'),
(N'Sertanejo e Pagode', N'/imgs/sertanejo_e_pagode-grupo_estacoes.png'),
(N'Trap e Pop', N'/imgs/trap_e_pop-grupo_estacoes.png'),
(N'Pop e Hip Hop', N'/imgs/pop_e_hip_hop-grupo_estacoes.png');
GO


-- =============================================
-- 19. RELACIONAMENTO ENTRE ESTAÇÕES E GÊNEROS
-- =============================================

INSERT INTO EstacaoGeneroMusical (
    IdEstacao,
    IdGeneroMusical
)
SELECT E.IdEstacao, G.IdGeneroMusical
FROM (VALUES

    (N'Trap e Funk', N'Trap'),
    (N'Trap e Funk', N'Funk'),

    (N'Sertanejo e Pagode', N'Sertanejo'),
    (N'Sertanejo e Pagode', N'Pagode'),

    (N'Trap e Pop', N'Trap'),
    (N'Trap e Pop', N'Pop'),

    (N'Pop e Hip Hop', N'Pop'),
    (N'Pop e Hip Hop', N'Hip Hop')

) V(Estacao, Genero)
INNER JOIN Estacao E ON E.NomeEstacao = V.Estacao
INNER JOIN GeneroMusical G ON G.Nome = V.Genero;
GO


-- =============================================
-- 20. RELACIONAMENTO ENTRE ESTAÇÕES E MÚSICAS
-- =============================================

-- Cada estação recebe todas as músicas que
-- possuem pelo menos um dos seus gêneros.

INSERT INTO EstacaoMusica (IdEstacao, IdMusica)
SELECT DISTINCT
    EG.IdEstacao,
    MG.IdMusica
FROM EstacaoGeneroMusical EG
INNER JOIN MusicaGeneroMusical MG
    ON MG.IdGeneroMusical = EG.IdGeneroMusical
WHERE NOT EXISTS (
    SELECT 1
    FROM EstacaoMusica EM
    WHERE EM.IdEstacao = EG.IdEstacao
    AND EM.IdMusica = MG.IdMusica
);
GO


-- =============================================
-- 21. CONFERÊNCIA FINAL
-- =============================================

SELECT COUNT(*) AS TotalUsuarios FROM Usuario;

SELECT COUNT(*) AS TotalAdministradores FROM Administrador;

SELECT COUNT(*) AS TotalOuvintes FROM Ouvinte;

SELECT COUNT(*) AS TotalArtistas FROM Artista;

SELECT COUNT(*) AS TotalMusicas FROM Musica;

SELECT COUNT(*) AS TotalAlbuns FROM Album;

SELECT COUNT(*) AS TotalGeneros FROM GeneroMusical;

SELECT COUNT(*) AS TotalEstacoes FROM Estacao;
GO


-- =============================================
-- CONFERIR ÁLBUNS E QUANTIDADE DE MÚSICAS
-- =============================================

SELECT
    A.IdAlbum,
    A.TituloAlbum,
    COUNT(M.IdMusica) AS TotalMusicas,
    SUM(M.DuracaoSegundos) AS DuracaoTotalSegundos
FROM Album A
LEFT JOIN Musica M ON M.IdAlbum = A.IdAlbum
GROUP BY A.IdAlbum, A.TituloAlbum
ORDER BY A.IdAlbum;
GO


-- =============================================
-- CONFERIR MÚSICAS DAS ESTAÇÕES
-- =============================================

SELECT
    E.IdEstacao,
    E.NomeEstacao,
    COUNT(DISTINCT EM.IdMusica) AS TotalMusicas
FROM Estacao E
LEFT JOIN EstacaoMusica EM
    ON EM.IdEstacao = E.IdEstacao
GROUP BY E.IdEstacao, E.NomeEstacao
ORDER BY E.IdEstacao;
GO


-- =============================================
-- CONFERIR ARTISTAS
-- =============================================

SELECT
    IdArtista,
    Nome,
    Nacionalidade,
    ImagemArtista
FROM Artista
ORDER BY Nome;
GO


-- =============================================
-- CONFERIR MÚSICAS
-- =============================================

SELECT
    M.IdMusica,
    M.NomeMusica,
    M.DuracaoSegundos,
    M.ImagemMusica,
    M.ArquivoMusica,
    A.TituloAlbum
FROM Musica M
LEFT JOIN Album A ON A.IdAlbum = M.IdAlbum
ORDER BY M.IdMusica;
GO


-- =============================================
-- CONFERIR MÚSICAS SEM ARTISTAS
-- =============================================

SELECT M.IdMusica, M.NomeMusica
FROM Musica M
WHERE NOT EXISTS (
    SELECT 1 FROM ArtistaMusica AM
    WHERE AM.IdMusica = M.IdMusica
);
GO


-- =============================================
-- CONFERIR MÚSICAS SEM GÊNEROS
-- =============================================

SELECT M.IdMusica, M.NomeMusica
FROM Musica M
WHERE NOT EXISTS (
    SELECT 1 FROM MusicaGeneroMusical MG
    WHERE MG.IdMusica = M.IdMusica
);
GO


-- =============================================
-- CONFERIR ARTISTAS SEM IMAGENS
-- =============================================

SELECT IdArtista, Nome, ImagemArtista
FROM Artista
WHERE ImagemArtista IS NULL
OR ImagemArtista = '';
GO