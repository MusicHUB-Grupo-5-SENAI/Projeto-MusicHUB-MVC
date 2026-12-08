using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Projeto_MusicHUB_MVC_1.Models;

namespace Projeto_MusicHUB_MVC_1.Data;

public partial class AppDbContext : DbContext
{
    public AppDbContext()
    {
    }

    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Administrador> Administrador { get; set; }

    public virtual DbSet<Album> Album { get; set; }

    public virtual DbSet<Artista> Artista { get; set; }

    public virtual DbSet<Estacao> Estacao { get; set; }

    public virtual DbSet<FavoritoAlbum> FavoritoAlbum { get; set; }

    public virtual DbSet<FavoritoArtista> FavoritoArtista { get; set; }

    public virtual DbSet<FavoritoEstacao> FavoritoEstacao { get; set; }

    public virtual DbSet<FavoritoMusica> FavoritoMusica { get; set; }

    public virtual DbSet<GeneroMusical> GeneroMusical { get; set; }

    public virtual DbSet<Musica> Musica { get; set; }

    public virtual DbSet<Ouvinte> Ouvinte { get; set; }

    public virtual DbSet<Playlist> Playlist { get; set; }

    public virtual DbSet<Usuario> Usuario { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Administrador>(entity =>
        {
            entity.HasKey(e => e.IdAdministrador).HasName("PK__Administ__2B3E34A85A55C531");

            entity.HasIndex(e => e.IdUsuario, "UQ__Administ__5B65BF96405B027E").IsUnique();

            entity.HasIndex(e => e.Nif, "UQ__Administ__C7DEC33010607B1B").IsUnique();

            entity.Property(e => e.Nif)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("NIF");

            entity.HasOne(d => d.IdUsuarioNavigation).WithOne(p => p.Administrador)
                .HasForeignKey<Administrador>(d => d.IdUsuario)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Administrador_Usuario");
        });

        modelBuilder.Entity<Album>(entity =>
        {
            entity.HasKey(e => e.IdAlbum).HasName("PK__Album__BF9C2A22E1E0E9A0");

            entity.Property(e => e.ImagemAlbum)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.TituloAlbum)
                .HasMaxLength(150)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Artista>(entity =>
        {
            entity.HasKey(e => e.IdArtista).HasName("PK__Artista__0A2C19252EAD738B");

            entity.Property(e => e.ImagemArtista)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.Nacionalidade)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Nome)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.HasMany(d => d.IdAlbum).WithMany(p => p.IdArtista)
                .UsingEntity<Dictionary<string, object>>(
                    "ArtistaAlbum",
                    r => r.HasOne<Album>().WithMany()
                        .HasForeignKey("IdAlbum")
                        .HasConstraintName("FK_ArtistaAlbum_Album"),
                    l => l.HasOne<Artista>().WithMany()
                        .HasForeignKey("IdArtista")
                        .HasConstraintName("FK_ArtistaAlbum_Artista"),
                    j =>
                    {
                        j.HasKey("IdArtista", "IdAlbum").HasName("PK__ArtistaA__31D5DB87FCAAE64C");
                    });

            entity.HasMany(d => d.IdGeneroMusical).WithMany(p => p.IdArtista)
                .UsingEntity<Dictionary<string, object>>(
                    "ArtistaGeneroMusical",
                    r => r.HasOne<GeneroMusical>().WithMany()
                        .HasForeignKey("IdGeneroMusical")
                        .HasConstraintName("FK_ArtistaGeneroMusical_GeneroMusical"),
                    l => l.HasOne<Artista>().WithMany()
                        .HasForeignKey("IdArtista")
                        .HasConstraintName("FK_ArtistaGeneroMusical_Artista"),
                    j =>
                    {
                        j.HasKey("IdArtista", "IdGeneroMusical").HasName("PK__ArtistaG__13CA5648AE7982A8");
                    });

            entity.HasMany(d => d.IdMusica).WithMany(p => p.IdArtista)
                .UsingEntity<Dictionary<string, object>>(
                    "ArtistaMusica",
                    r => r.HasOne<Musica>().WithMany()
                        .HasForeignKey("IdMusica")
                        .HasConstraintName("FK_ArtistaMusica_Musica"),
                    l => l.HasOne<Artista>().WithMany()
                        .HasForeignKey("IdArtista")
                        .HasConstraintName("FK_ArtistaMusica_Artista"),
                    j =>
                    {
                        j.HasKey("IdArtista", "IdMusica").HasName("PK__ArtistaM__652E73EFDF4C3F83");
                    });
        });

        modelBuilder.Entity<Estacao>(entity =>
        {
            entity.HasKey(e => e.IdEstacao).HasName("PK__Estacao__B64831FB9E1861A9");

            entity.Property(e => e.ImagemEstacao)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.NomeEstacao)
                .HasMaxLength(100)
                .IsUnicode(false);

            entity.HasMany(d => d.IdGeneroMusical).WithMany(p => p.IdEstacao)
                .UsingEntity<Dictionary<string, object>>(
                    "EstacaoGeneroMusical",
                    r => r.HasOne<GeneroMusical>().WithMany()
                        .HasForeignKey("IdGeneroMusical")
                        .HasConstraintName("FK_EstacaoGenero_Genero"),
                    l => l.HasOne<Estacao>().WithMany()
                        .HasForeignKey("IdEstacao")
                        .HasConstraintName("FK_EstacaoGenero_Estacao"),
                    j =>
                    {
                        j.HasKey("IdEstacao", "IdGeneroMusical").HasName("PK__EstacaoG__AFAE7E964B845D0B");
                    });

            entity.HasMany(d => d.IdMusica).WithMany(p => p.IdEstacao)
                .UsingEntity<Dictionary<string, object>>(
                    "EstacaoMusica",
                    r => r.HasOne<Musica>().WithMany()
                        .HasForeignKey("IdMusica")
                        .HasConstraintName("FK_EstacaoMusica_Musica"),
                    l => l.HasOne<Estacao>().WithMany()
                        .HasForeignKey("IdEstacao")
                        .HasConstraintName("FK_EstacaoMusica_Estacao"),
                    j =>
                    {
                        j.HasKey("IdEstacao", "IdMusica").HasName("PK__EstacaoM__D94A5B315F3B8249");
                    });
        });

        modelBuilder.Entity<FavoritoAlbum>(entity =>
        {
            entity.HasKey(e => e.IdFavoritoAlbum).HasName("PK__Favorito__D94E4B0A94B28914");

            entity.HasIndex(e => new { e.IdOuvinte, e.IdAlbum }, "UQ_FavoritoAlbum").IsUnique();

            entity.HasOne(d => d.IdAlbumNavigation).WithMany(p => p.FavoritoAlbum)
                .HasForeignKey(d => d.IdAlbum)
                .HasConstraintName("FK_FavoritoAlbum_Album");

            entity.HasOne(d => d.IdOuvinteNavigation).WithMany(p => p.FavoritoAlbum)
                .HasForeignKey(d => d.IdOuvinte)
                .HasConstraintName("FK_FavoritoAlbum_Ouvinte");
        });

        modelBuilder.Entity<FavoritoArtista>(entity =>
        {
            entity.HasKey(e => e.IdFavoritoArtista).HasName("PK__Favorito__85BEEA52A068E73D");

            entity.HasIndex(e => new { e.IdOuvinte, e.IdArtista }, "UQ_FavoritoArtista").IsUnique();

            entity.HasOne(d => d.IdArtistaNavigation).WithMany(p => p.FavoritoArtista)
                .HasForeignKey(d => d.IdArtista)
                .HasConstraintName("FK_FavoritoArtista_Artista");

            entity.HasOne(d => d.IdOuvinteNavigation).WithMany(p => p.FavoritoArtista)
                .HasForeignKey(d => d.IdOuvinte)
                .HasConstraintName("FK_FavoritoArtista_Ouvinte");
        });

        modelBuilder.Entity<FavoritoEstacao>(entity =>
        {
            entity.HasKey(e => e.IdFavoritoEstacao).HasName("PK__Favorito__B216BEA3CA85C4AD");

            entity.HasIndex(e => new { e.IdOuvinte, e.IdEstacao }, "UQ_FavoritoEstacao").IsUnique();

            entity.HasOne(d => d.IdEstacaoNavigation).WithMany(p => p.FavoritoEstacao)
                .HasForeignKey(d => d.IdEstacao)
                .HasConstraintName("FK_FavoritoEstacao_Estacao");

            entity.HasOne(d => d.IdOuvinteNavigation).WithMany(p => p.FavoritoEstacao)
                .HasForeignKey(d => d.IdOuvinte)
                .HasConstraintName("FK_FavoritoEstacao_Ouvinte");
        });

        modelBuilder.Entity<FavoritoMusica>(entity =>
        {
            entity.HasKey(e => e.IdFavoritoMusica).HasName("PK__Favorito__99C23178ADE1DC42");

            entity.HasIndex(e => new { e.IdOuvinte, e.IdMusica }, "UQ_FavoritoMusica").IsUnique();

            entity.HasOne(d => d.IdMusicaNavigation).WithMany(p => p.FavoritoMusica)
                .HasForeignKey(d => d.IdMusica)
                .HasConstraintName("FK_FavoritoMusica_Musica");

            entity.HasOne(d => d.IdOuvinteNavigation).WithMany(p => p.FavoritoMusica)
                .HasForeignKey(d => d.IdOuvinte)
                .HasConstraintName("FK_FavoritoMusica_Ouvinte");
        });

        modelBuilder.Entity<GeneroMusical>(entity =>
        {
            entity.HasKey(e => e.IdGeneroMusical).HasName("PK__GeneroMu__9E64F6D05BD5C36D");

            entity.HasIndex(e => e.Nome, "UQ__GeneroMu__7D8FE3B265DFA04B").IsUnique();

            entity.Property(e => e.Nome)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Musica>(entity =>
        {
            entity.HasKey(e => e.IdMusica).HasName("PK__Musica__F026ACA788AEE0B9");

            entity.Property(e => e.ArquivoMusica)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.ImagemMusica)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.NomeMusica)
                .HasMaxLength(100)
                .IsUnicode(false);

            entity.HasOne(d => d.IdAlbumNavigation).WithMany(p => p.Musica)
                .HasForeignKey(d => d.IdAlbum)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("FK_Musica_Album");

            entity.HasMany(d => d.IdGeneroMusical).WithMany(p => p.IdMusica)
                .UsingEntity<Dictionary<string, object>>(
                    "MusicaGeneroMusical",
                    r => r.HasOne<GeneroMusical>().WithMany()
                        .HasForeignKey("IdGeneroMusical")
                        .HasConstraintName("FK_MusicaGenero_Genero"),
                    l => l.HasOne<Musica>().WithMany()
                        .HasForeignKey("IdMusica")
                        .HasConstraintName("FK_MusicaGenero_Musica"),
                    j =>
                    {
                        j.HasKey("IdMusica", "IdGeneroMusical").HasName("PK__MusicaGe__E9C0E3CA81EB39E6");
                    });
        });

        modelBuilder.Entity<Ouvinte>(entity =>
        {
            entity.HasKey(e => e.IdOuvinte).HasName("PK__Ouvinte__FD677C5E8996DEE2");

            entity.HasIndex(e => e.IdUsuario, "UQ__Ouvinte__5B65BF963AAE6DE2").IsUnique();

            entity.Property(e => e.Celular)
                .HasMaxLength(20)
                .IsUnicode(false);

            entity.HasOne(d => d.IdUsuarioNavigation).WithOne(p => p.Ouvinte)
                .HasForeignKey<Ouvinte>(d => d.IdUsuario)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Ouvinte_Usuario");
        });

        modelBuilder.Entity<Playlist>(entity =>
        {
            entity.HasKey(e => e.IdPlaylist).HasName("PK__Playlist__72ACF23BFCE4E93C");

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

            entity.HasOne(d => d.IdOuvinteNavigation).WithMany(p => p.Playlist)
                .HasForeignKey(d => d.IdOuvinte)
                .HasConstraintName("FK_Playlist_Ouvinte");

            entity.HasMany(d => d.IdMusica).WithMany(p => p.IdPlaylist)
                .UsingEntity<Dictionary<string, object>>(
                    "PlaylistMusica",
                    r => r.HasOne<Musica>().WithMany()
                        .HasForeignKey("IdMusica")
                        .HasConstraintName("FK_PlaylistMusica_Musica"),
                    l => l.HasOne<Playlist>().WithMany()
                        .HasForeignKey("IdPlaylist")
                        .HasConstraintName("FK_PlaylistMusica_Playlist"),
                    j =>
                    {
                        j.HasKey("IdPlaylist", "IdMusica").HasName("PK__Playlist__1DAE98F1C061F26E");
                    });
        });

        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.HasKey(e => e.IdUsuario).HasName("PK__Usuario__5B65BF979C385CAF");

            entity.HasIndex(e => e.Email, "UQ__Usuario__A9D10534C67F5C0B").IsUnique();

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
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
