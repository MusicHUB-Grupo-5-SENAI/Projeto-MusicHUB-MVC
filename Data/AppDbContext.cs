using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Projeto_MusicHUB_MVC_1.Models;

namespace Projeto_MusicHUB_MVC_1.Data;

public partial class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Administrador> Administrador { get; set; }

    public virtual DbSet<Album> Album { get; set; }

    public virtual DbSet<Artista> Artista { get; set; }

    public virtual DbSet<ArtistaAlbum> ArtistaAlbum { get; set; }

    public virtual DbSet<ArtistaGeneroMusical> ArtistaGeneroMusical { get; set; }

    public virtual DbSet<ArtistaMusica> ArtistaMusica { get; set; }

    public virtual DbSet<Estacao> Estacao { get; set; }

    public virtual DbSet<EstacaoGeneroMusical> EstacaoGeneroMusical { get; set; }

    public virtual DbSet<EstacaoMusica> EstacaoMusica { get; set; }

    public virtual DbSet<FavoritoAlbum> FavoritoAlbum { get; set; }

    public virtual DbSet<FavoritoArtista> FavoritoArtista { get; set; }

    public virtual DbSet<FavoritoMusica> FavoritoMusica { get; set; }

    public virtual DbSet<GeneroMusical> GeneroMusical { get; set; }

    public virtual DbSet<Musica> Musica { get; set; }

    public virtual DbSet<MusicaGeneroMusical> MusicaGeneroMusical { get; set; }

    public virtual DbSet<Playlist> Playlist { get; set; }

    public virtual DbSet<PlaylistMusica> PlaylistMusica { get; set; }

    public virtual DbSet<Usuario> Usuario { get; set; }

    public virtual DbSet<UsuarioMusica> UsuarioMusica { get; set; }
    public object Estacoes { get; internal set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Administrador>(entity =>
        {
            entity.HasKey(e => e.IdAdministrador).HasName("PK__Administ__2B3E34A830483990");

            entity.HasIndex(e => e.LoginAdm, "UQ__Administ__EFD63C02B2D3AF85").IsUnique();

            entity.Property(e => e.LoginAdm)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.SenhaHash)
                .HasMaxLength(255)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Album>(entity =>
        {
            entity.HasKey(e => e.IdAlbum).HasName("PK__Album__BF9C2A228525CE9B");

            entity.Property(e => e.ImagemAlbum)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.TituloAlbum)
                .HasMaxLength(150)
                .IsUnicode(false);

            entity.HasOne(d => d.IdAdministradorNavigation).WithMany(p => p.Album)
                .HasForeignKey(d => d.IdAdministrador)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Album_Administrador");
        });

        modelBuilder.Entity<Artista>(entity =>
        {
            entity.HasKey(e => e.IdArtista).HasName("PK__Artista__0A2C192571E194B5");

            entity.Property(e => e.ImagemArtista)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.NomeArtista)
                .HasMaxLength(100)
                .IsUnicode(false);

            entity.HasOne(d => d.IdAdministradorNavigation).WithMany(p => p.Artista)
                .HasForeignKey(d => d.IdAdministrador)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Artista_Administrador");
        });

        modelBuilder.Entity<ArtistaAlbum>(entity =>
        {
            entity.HasKey(e => e.IdArtistaAlbum).HasName("PK__ArtistaA__FF77F930FD7FCA78");

            entity.HasIndex(e => new { e.IdArtista, e.IdAlbum }, "UQ_ArtistaAlbum").IsUnique();

            entity.HasOne(d => d.IdAlbumNavigation).WithMany(p => p.ArtistaAlbum)
                .HasForeignKey(d => d.IdAlbum)
                .HasConstraintName("FK_ArtistaAlbum_Album");

            entity.HasOne(d => d.IdArtistaNavigation).WithMany(p => p.ArtistaAlbum)
                .HasForeignKey(d => d.IdArtista)
                .HasConstraintName("FK_ArtistaAlbum_Artista");
        });

        modelBuilder.Entity<ArtistaGeneroMusical>(entity =>
        {
            entity.HasKey(e => e.IdArtistaGeneroMusical).HasName("PK__ArtistaG__1D6F61A72D1137C2");

            entity.HasIndex(e => new { e.IdArtista, e.IdGeneroMusical }, "UQ_ArtistaGeneroMusical").IsUnique();

            entity.HasOne(d => d.IdArtistaNavigation).WithMany(p => p.ArtistaGeneroMusical)
                .HasForeignKey(d => d.IdArtista)
                .HasConstraintName("FK_ArtistaGeneroMusical_Artista");

            entity.HasOne(d => d.IdGeneroMusicalNavigation).WithMany(p => p.ArtistaGeneroMusical)
                .HasForeignKey(d => d.IdGeneroMusical)
                .HasConstraintName("FK_ArtistaGeneroMusical_GeneroMusical");
        });

        modelBuilder.Entity<ArtistaMusica>(entity =>
        {
            entity.HasKey(e => e.IdArtistaMusica).HasName("PK__ArtistaM__582EC33DFD4AEF95");

            entity.HasIndex(e => new { e.IdArtista, e.IdMusica }, "UQ_ArtistaMusica").IsUnique();

            entity.HasOne(d => d.IdArtistaNavigation).WithMany(p => p.ArtistaMusica)
                .HasForeignKey(d => d.IdArtista)
                .HasConstraintName("FK_ArtistaMusica_Artista");

            entity.HasOne(d => d.IdMusicaNavigation).WithMany(p => p.ArtistaMusica)
                .HasForeignKey(d => d.IdMusica)
                .HasConstraintName("FK_ArtistaMusica_Musica");
        });

        modelBuilder.Entity<Estacao>(entity =>
        {
            entity.HasKey(e => e.IdEstacao).HasName("PK__Estacao__B64831FBEDB00C90");

            entity.Property(e => e.ImagemEstacao)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.NomeEstacao)
                .HasMaxLength(100)
                .IsUnicode(false);

            entity.HasOne(d => d.IdAdministradorNavigation).WithMany(p => p.Estacao)
                .HasForeignKey(d => d.IdAdministrador)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Estacao_Administrador");
        });

        modelBuilder.Entity<EstacaoGeneroMusical>(entity =>
        {
            entity.HasKey(e => e.IdEstacaoGeneroMusical).HasName("PK__EstacaoG__1D1099BE72BC4930");

            entity.HasIndex(e => new { e.IdEstacao, e.IdGeneroMusical }, "UQ_EstacaoGenero").IsUnique();

            entity.HasOne(d => d.IdEstacaoNavigation).WithMany(p => p.EstacaoGeneroMusical)
                .HasForeignKey(d => d.IdEstacao)
                .HasConstraintName("FK_EstacaoGenero_Estacao");

            entity.HasOne(d => d.IdGeneroMusicalNavigation).WithMany(p => p.EstacaoGeneroMusical)
                .HasForeignKey(d => d.IdGeneroMusical)
                .HasConstraintName("FK_EstacaoGenero_Genero");
        });

        modelBuilder.Entity<EstacaoMusica>(entity =>
        {
            entity.HasKey(e => e.IdEstacaoMusica).HasName("PK__EstacaoM__F96873A92FA5715E");

            entity.HasIndex(e => new { e.IdEstacao, e.IdMusica }, "UQ_EstacaoMusica").IsUnique();

            entity.HasOne(d => d.IdEstacaoNavigation).WithMany(p => p.EstacaoMusica)
                .HasForeignKey(d => d.IdEstacao)
                .HasConstraintName("FK_EstacaoMusica_Estacao");

            entity.HasOne(d => d.IdMusicaNavigation).WithMany(p => p.EstacaoMusica)
                .HasForeignKey(d => d.IdMusica)
                .HasConstraintName("FK_EstacaoMusica_Musica");
        });

        modelBuilder.Entity<FavoritoAlbum>(entity =>
        {
            entity.HasKey(e => e.IdFavoritoAlbum).HasName("PK__Favorito__D94E4B0A0D1BE497");

            entity.HasIndex(e => new { e.IdUsuario, e.IdAlbum }, "UQ_FavoritoAlbum").IsUnique();

            entity.HasOne(d => d.IdAlbumNavigation).WithMany(p => p.FavoritoAlbum)
                .HasForeignKey(d => d.IdAlbum)
                .HasConstraintName("FK_FavoritoAlbum_Album");

            entity.HasOne(d => d.IdUsuarioNavigation).WithMany(p => p.FavoritoAlbum)
                .HasForeignKey(d => d.IdUsuario)
                .HasConstraintName("FK_FavoritoAlbum_Usuario");
        });

        modelBuilder.Entity<FavoritoArtista>(entity =>
        {
            entity.HasKey(e => e.IdFavoritoArtista).HasName("PK__Favorito__85BEEA52C67CC13B");

            entity.HasIndex(e => new { e.IdUsuario, e.IdArtista }, "UQ_FavoritoArtista").IsUnique();

            entity.HasOne(d => d.IdArtistaNavigation).WithMany(p => p.FavoritoArtista)
                .HasForeignKey(d => d.IdArtista)
                .HasConstraintName("FK_FavoritoArtista_Artista");

            entity.HasOne(d => d.IdUsuarioNavigation).WithMany(p => p.FavoritoArtista)
                .HasForeignKey(d => d.IdUsuario)
                .HasConstraintName("FK_FavoritoArtista_Usuario");
        });

        modelBuilder.Entity<FavoritoMusica>(entity =>
        {
            entity.HasKey(e => e.IdFavoritoMusica).HasName("PK__Favorito__99C23178C32AFA9C");

            entity.HasIndex(e => new { e.IdUsuario, e.IdMusica }, "UQ_FavoritoMusica").IsUnique();

            entity.HasOne(d => d.IdMusicaNavigation).WithMany(p => p.FavoritoMusica)
                .HasForeignKey(d => d.IdMusica)
                .HasConstraintName("FK_FavoritoMusica_Musica");

            entity.HasOne(d => d.IdUsuarioNavigation).WithMany(p => p.FavoritoMusica)
                .HasForeignKey(d => d.IdUsuario)
                .HasConstraintName("FK_FavoritoMusica_Usuario");
        });

        modelBuilder.Entity<GeneroMusical>(entity =>
        {
            entity.HasKey(e => e.IdGeneroMusical).HasName("PK__GeneroMu__9E64F6D0D470D088");

            entity.HasIndex(e => e.Nome, "UQ__GeneroMu__7D8FE3B2B0A48A32").IsUnique();

            entity.Property(e => e.Nome)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Musica>(entity =>
        {
            entity.HasKey(e => e.IdMusica).HasName("PK__Musica__F026ACA7DA32F760");

            entity.Property(e => e.ArquivoMusica)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.ImagemMusica)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.NomeMusica)
                .HasMaxLength(100)
                .IsUnicode(false);

            entity.HasOne(d => d.IdAdministradorNavigation).WithMany(p => p.Musica)
                .HasForeignKey(d => d.IdAdministrador)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Musica_Administrador");

            entity.HasOne(d => d.IdAlbumNavigation).WithMany(p => p.Musica)
                .HasForeignKey(d => d.IdAlbum)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("FK_Musica_Album");
        });

        modelBuilder.Entity<MusicaGeneroMusical>(entity =>
        {
            entity.HasKey(e => e.IdMusicaGeneroMusical).HasName("PK__MusicaGe__6D36CC9B4FF11105");

            entity.HasIndex(e => new { e.IdMusica, e.IdGeneroMusical }, "UQ_MusicaGenero").IsUnique();

            entity.HasOne(d => d.IdGeneroMusicalNavigation).WithMany(p => p.MusicaGeneroMusical)
                .HasForeignKey(d => d.IdGeneroMusical)
                .HasConstraintName("FK_MusicaGenero_Genero");

            entity.HasOne(d => d.IdMusicaNavigation).WithMany(p => p.MusicaGeneroMusical)
                .HasForeignKey(d => d.IdMusica)
                .HasConstraintName("FK_MusicaGenero_Musica");
        });

        modelBuilder.Entity<Playlist>(entity =>
        {
            entity.HasKey(e => e.IdPlaylist).HasName("PK__Playlist__72ACF23B22022AFE");

            entity.Property(e => e.DescricaoPlaylist)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.ImagemPlaylist)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasDefaultValue("default_playlist.png");
            entity.Property(e => e.NomePlaylist)
                .HasMaxLength(100)
                .IsUnicode(false);

            entity.HasOne(d => d.IdUsuarioNavigation).WithMany(p => p.Playlist)
                .HasForeignKey(d => d.IdUsuario)
                .HasConstraintName("FK_Playlist_Usuario");
        });

        modelBuilder.Entity<PlaylistMusica>(entity =>
        {
            entity.HasKey(e => e.IdPlaylistMusica).HasName("PK__Playlist__2FB02E3A66E52649");

            entity.HasIndex(e => new { e.IdPlaylist, e.IdMusica }, "UQ_PlaylistMusica").IsUnique();

            entity.HasOne(d => d.IdMusicaNavigation).WithMany(p => p.PlaylistMusica)
                .HasForeignKey(d => d.IdMusica)
                .HasConstraintName("FK_PlaylistMusica_Musica");

            entity.HasOne(d => d.IdPlaylistNavigation).WithMany(p => p.PlaylistMusica)
                .HasForeignKey(d => d.IdPlaylist)
                .HasConstraintName("FK_PlaylistMusica_Playlist");
        });

        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.HasKey(e => e.IdUsuario).HasName("PK__Usuario__5B65BF97C060A2E1");

            entity.HasIndex(e => e.Email, "UQ__Usuario__A9D10534382CEC66").IsUnique();

            entity.Property(e => e.DataCadastro)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Email)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.ImagemUsuario)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.Nome)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.SenhaHash)
                .HasMaxLength(255)
                .IsUnicode(false);

            entity.HasOne(d => d.IdAdministradorNavigation).WithMany(p => p.Usuario)
                .HasForeignKey(d => d.IdAdministrador)
                .HasConstraintName("FK_Usuario_Administrador");
        });

        modelBuilder.Entity<UsuarioMusica>(entity =>
        {
            entity.HasKey(e => e.IdUsuarioMusica).HasName("PK__UsuarioM__C396BD6383749F1F");

            entity.HasIndex(e => new { e.IdUsuario, e.IdMusica, e.MesAno }, "UQ_UsuarioMusica").IsUnique();

            entity.Property(e => e.QtdePlays).HasDefaultValue(1);

            entity.HasOne(d => d.IdMusicaNavigation).WithMany(p => p.UsuarioMusica)
                .HasForeignKey(d => d.IdMusica)
                .HasConstraintName("FK_UsuarioMusica_Musica");

            entity.HasOne(d => d.IdUsuarioNavigation).WithMany(p => p.UsuarioMusica)
                .HasForeignKey(d => d.IdUsuario)
                .HasConstraintName("FK_UsuarioMusica_Usuario");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
