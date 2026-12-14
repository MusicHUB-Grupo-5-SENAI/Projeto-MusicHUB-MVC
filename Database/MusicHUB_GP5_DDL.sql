CREATE DATABASE MusicHubDB_GP5_2DT;
GO

USE MusicHubDB_GP5_2DT;
GO

-- =============================================
-- 1. USUÁRIOS E PERFIS (1:1 com Usuario)
-- =============================================

CREATE TABLE Usuario (
    IdUsuario INT IDENTITY (1, 1) PRIMARY KEY,
    Nome VARCHAR(100) NOT NULL,
    Email VARCHAR(150) NOT NULL UNIQUE,
    SenhaHash VARCHAR(255) NOT NULL,
    DataCadastro DATETIME NOT NULL DEFAULT GETDATE(),
    ImagemUsuario VARCHAR(255) NULL,
    Excluido BIT NOT NULL DEFAULT 0
);
GO

CREATE TABLE Administrador (
    IdAdministrador INT IDENTITY (1, 1) PRIMARY KEY,
    NIF VARCHAR(20) NOT NULL UNIQUE,
    IdUsuario INT NOT NULL UNIQUE,
    CONSTRAINT FK_Administrador_Usuario FOREIGN KEY (IdUsuario) REFERENCES Usuario (IdUsuario)
);
GO

CREATE TABLE Ouvinte (
    IdOuvinte INT IDENTITY (1, 1) PRIMARY KEY,
    Celular VARCHAR(20) NULL,
    DataNascimento DATE NULL,
    IdUsuario INT NOT NULL UNIQUE,
    CONSTRAINT FK_Ouvinte_Usuario FOREIGN KEY (IdUsuario) REFERENCES Usuario (IdUsuario)
);
GO

-- =============================================
-- 2. CATÁLOGO GLOBAL (Gerenciado por ADMs no Controller)
-- =============================================

CREATE TABLE Artista (
    IdArtista INT IDENTITY (1, 1) PRIMARY KEY,
    Nome VARCHAR(50) NOT NULL,
    Nacionalidade VARCHAR(50) NOT NULL,
    ImagemArtista VARCHAR(255) NULL
);
GO

CREATE TABLE Album (
    IdAlbum INT IDENTITY (1, 1) PRIMARY KEY,
    ImagemAlbum VARCHAR(255) NOT NULL,
    TituloAlbum VARCHAR(150) NOT NULL,
    DataLancamento DATE NOT NULL
);
GO

CREATE TABLE GeneroMusical (
    IdGeneroMusical INT IDENTITY (1, 1) PRIMARY KEY,
    Nome VARCHAR(50) NOT NULL UNIQUE
);
GO

CREATE TABLE Musica (
    IdMusica INT IDENTITY (1, 1) PRIMARY KEY,
    ImagemMusica VARCHAR(255) NOT NULL,
    ArquivoMusica VARCHAR(255) NOT NULL,
    NomeMusica VARCHAR(100) NOT NULL,
    DataLancamento DATE NOT NULL,
    DuracaoSegundos INT NOT NULL CHECK (DuracaoSegundos > 0),
    IdAlbum INT NULL,
    CONSTRAINT FK_Musica_Album FOREIGN KEY (IdAlbum) REFERENCES Album (IdAlbum) ON DELETE SET NULL
);
GO

CREATE TABLE Estacao (
    IdEstacao INT IDENTITY (1, 1) PRIMARY KEY,
    NomeEstacao VARCHAR(100) NOT NULL,
    ImagemEstacao VARCHAR(255) NOT NULL
);
GO

-- =============================================
-- 3. CONTEÚDO DO OUVINTE
-- =============================================

CREATE TABLE Playlist (
    IdPlaylist INT IDENTITY (1, 1) PRIMARY KEY,
    NomePlaylist VARCHAR(100) NOT NULL,
    DescricaoPlaylist VARCHAR(200) NULL,
    ImagemPlaylist VARCHAR(255) NOT NULL DEFAULT 'default_playlist.png',
    IdOuvinte INT NOT NULL,
    CONSTRAINT FK_Playlist_Ouvinte FOREIGN KEY (IdOuvinte) REFERENCES Ouvinte (IdOuvinte) ON DELETE CASCADE
);
GO

-- =============================================
-- 4. ASSOCIATIVAS PURAS (Chave Composta — não geram Model .cs)
-- =============================================

CREATE TABLE MusicaGeneroMusical (
    IdMusica INT NOT NULL,
    IdGeneroMusical INT NOT NULL,
    PRIMARY KEY (IdMusica, IdGeneroMusical),
    CONSTRAINT FK_MusicaGenero_Musica FOREIGN KEY (IdMusica) REFERENCES Musica (IdMusica) ON DELETE CASCADE,
    CONSTRAINT FK_MusicaGenero_Genero FOREIGN KEY (IdGeneroMusical) REFERENCES GeneroMusical (IdGeneroMusical) ON DELETE CASCADE
);
GO

CREATE TABLE PlaylistMusica (
    IdPlaylist INT NOT NULL,
    IdMusica INT NOT NULL,
    PRIMARY KEY (IdPlaylist, IdMusica),
    CONSTRAINT FK_PlaylistMusica_Playlist FOREIGN KEY (IdPlaylist) REFERENCES Playlist (IdPlaylist) ON DELETE CASCADE,
    CONSTRAINT FK_PlaylistMusica_Musica FOREIGN KEY (IdMusica) REFERENCES Musica (IdMusica) ON DELETE CASCADE
);
GO

CREATE TABLE ArtistaGeneroMusical (
    IdArtista INT NOT NULL,
    IdGeneroMusical INT NOT NULL,
    PRIMARY KEY (IdArtista, IdGeneroMusical),
    CONSTRAINT FK_ArtistaGeneroMusical_Artista FOREIGN KEY (IdArtista) REFERENCES Artista (IdArtista) ON DELETE CASCADE,
    CONSTRAINT FK_ArtistaGeneroMusical_GeneroMusical FOREIGN KEY (IdGeneroMusical) REFERENCES GeneroMusical (IdGeneroMusical) ON DELETE CASCADE
);
GO

CREATE TABLE ArtistaMusica (
    IdArtista INT NOT NULL,
    IdMusica INT NOT NULL,
    PRIMARY KEY (IdArtista, IdMusica),
    CONSTRAINT FK_ArtistaMusica_Artista FOREIGN KEY (IdArtista) REFERENCES Artista (IdArtista) ON DELETE CASCADE,
    CONSTRAINT FK_ArtistaMusica_Musica FOREIGN KEY (IdMusica) REFERENCES Musica (IdMusica) ON DELETE CASCADE
);
GO

CREATE TABLE ArtistaAlbum (
    IdArtista INT NOT NULL,
    IdAlbum INT NOT NULL,
    PRIMARY KEY (IdArtista, IdAlbum),
    CONSTRAINT FK_ArtistaAlbum_Artista FOREIGN KEY (IdArtista) REFERENCES Artista (IdArtista) ON DELETE CASCADE,
    CONSTRAINT FK_ArtistaAlbum_Album FOREIGN KEY (IdAlbum) REFERENCES Album (IdAlbum) ON DELETE CASCADE
);
GO

CREATE TABLE EstacaoGeneroMusical (
    IdEstacao INT NOT NULL,
    IdGeneroMusical INT NOT NULL,
    PRIMARY KEY (IdEstacao, IdGeneroMusical),
    CONSTRAINT FK_EstacaoGenero_Estacao FOREIGN KEY (IdEstacao) REFERENCES Estacao (IdEstacao) ON DELETE CASCADE,
    CONSTRAINT FK_EstacaoGenero_Genero FOREIGN KEY (IdGeneroMusical) REFERENCES GeneroMusical (IdGeneroMusical) ON DELETE CASCADE
);
GO

CREATE TABLE EstacaoMusica (
    IdEstacao INT NOT NULL,
    IdMusica INT NOT NULL,
    PRIMARY KEY (IdEstacao, IdMusica),
    CONSTRAINT FK_EstacaoMusica_Estacao FOREIGN KEY (IdEstacao) REFERENCES Estacao (IdEstacao) ON DELETE CASCADE,
    CONSTRAINT FK_EstacaoMusica_Musica FOREIGN KEY (IdMusica) REFERENCES Musica (IdMusica) ON DELETE CASCADE
);
GO

-- =============================================
-- 5. FAVORITOS / SEGUIR (IDENTITY + UNIQUE — geram Model .cs)
-- =============================================

CREATE TABLE FavoritoMusica (
    IdFavoritoMusica INT IDENTITY (1, 1) PRIMARY KEY,
    IdOuvinte INT NOT NULL,
    IdMusica INT NOT NULL,
    CONSTRAINT FK_FavoritoMusica_Ouvinte FOREIGN KEY (IdOuvinte) REFERENCES Ouvinte (IdOuvinte) ON DELETE CASCADE,
    CONSTRAINT FK_FavoritoMusica_Musica FOREIGN KEY (IdMusica) REFERENCES Musica (IdMusica) ON DELETE CASCADE,
    CONSTRAINT UQ_FavoritoMusica UNIQUE (IdOuvinte, IdMusica)
);
GO

CREATE TABLE FavoritoArtista (
    IdFavoritoArtista INT IDENTITY (1, 1) PRIMARY KEY,
    IdOuvinte INT NOT NULL,
    IdArtista INT NOT NULL,
    CONSTRAINT FK_FavoritoArtista_Ouvinte FOREIGN KEY (IdOuvinte) REFERENCES Ouvinte (IdOuvinte) ON DELETE CASCADE,
    CONSTRAINT FK_FavoritoArtista_Artista FOREIGN KEY (IdArtista) REFERENCES Artista (IdArtista) ON DELETE CASCADE,
    CONSTRAINT UQ_FavoritoArtista UNIQUE (IdOuvinte, IdArtista)
);
GO

CREATE TABLE FavoritoAlbum (
    IdFavoritoAlbum INT IDENTITY (1, 1) PRIMARY KEY,
    IdOuvinte INT NOT NULL,
    IdAlbum INT NOT NULL,
    CONSTRAINT FK_FavoritoAlbum_Ouvinte FOREIGN KEY (IdOuvinte) REFERENCES Ouvinte (IdOuvinte) ON DELETE CASCADE,
    CONSTRAINT FK_FavoritoAlbum_Album FOREIGN KEY (IdAlbum) REFERENCES Album (IdAlbum) ON DELETE CASCADE,
    CONSTRAINT UQ_FavoritoAlbum UNIQUE (IdOuvinte, IdAlbum)
);
GO

CREATE TABLE FavoritoEstacao (
    IdFavoritoEstacao INT IDENTITY (1, 1) PRIMARY KEY,
    IdOuvinte INT NOT NULL,
    IdEstacao INT NOT NULL,
    CONSTRAINT FK_FavoritoEstacao_Ouvinte FOREIGN KEY (IdOuvinte) REFERENCES Ouvinte (IdOuvinte) ON DELETE CASCADE,
    CONSTRAINT FK_FavoritoEstacao_Estacao FOREIGN KEY (IdEstacao) REFERENCES Estacao (IdEstacao) ON DELETE CASCADE,
    CONSTRAINT UQ_FavoritoEstacao UNIQUE (IdOuvinte, IdEstacao)
);
GO
