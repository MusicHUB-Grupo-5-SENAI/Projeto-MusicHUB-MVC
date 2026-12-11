document.addEventListener("DOMContentLoaded", () => {

    const audio = document.querySelector("#player-audio");

    const player = window.musicHubPlayer;

    if (!audio || !player) return;

    function origemAlbum() {

        return location.pathname + location.search + "#album";
    }

    function buscarFaixas() {

        return Array.from(
            document.querySelectorAll(".faixa-album")
        ).map(faixa => ({

            id: faixa.dataset.id,
            audio: faixa.dataset.audio,
            titulo: faixa.dataset.titulo,
            artista: faixa.dataset.artista,
            capa: faixa.dataset.capa

        })).filter(musica => musica.audio);
    }

    function musicaAtual(musica) {

        return !!musica.audio &&
            audio.src === new URL(
                musica.audio,
                document.baseURI
            ).href;
    }

    document.addEventListener("click", evento => {

        const principal = evento.target.closest(".btn-play-album");

        const individual = evento.target.closest(".btn-play-faixa");

        const aleatorio = evento.target.closest(".btn-aleatorio-album");

        if (!principal && !individual && !aleatorio) return;

        const musicas = buscarFaixas();

        if (!musicas.length) return;

        const mesmaOrigem =
            player.obterOrigem() === origemAlbum();

        if (principal) {

            if (mesmaOrigem && musicas.some(musicaAtual)) {

                player.alternarReproducao();

            } else {

                player.reproduzirFila(
                    musicas, 0, origemAlbum()
                );
            }

            return;
        }

        if (individual) {

            const faixa = individual.closest(".faixa-album");

            if (!faixa) return;

            const indice = musicas.findIndex(
                musica => musica.id === faixa.dataset.id
            );

            if (indice < 0) return;

            if (mesmaOrigem && musicaAtual(musicas[indice])) {

                player.alternarReproducao();

            } else {

                player.reproduzirFila(
                    musicas, indice, origemAlbum()
                );
            }

            return;
        }

        if (aleatorio) {

            for (let i = musicas.length - 1; i > 0; i--) {

                const j = Math.floor(Math.random() * (i + 1));

                [musicas[i], musicas[j]] =
                    [musicas[j], musicas[i]];
            }

            const botao = document.querySelector("#player-aleatorio");

            if (botao?.classList.contains("ativo")) {

                botao.click();
            }

            player.reproduzirFila(
                musicas, 0, origemAlbum()
            );
        }

    });

    function atualizarIcones() {

        document.querySelectorAll(".faixa-album")
            .forEach(faixa => {

                const botao = faixa.querySelector(".btn-play-faixa");

                if (!botao) return;

                const atual = musicaAtual({
                    audio: faixa.dataset.audio
                });

                const tocando = atual && !audio.paused;

                faixa.classList.toggle("faixa-atual", atual);

                botao.classList.toggle("reproduzindo", tocando);

                const icone = botao.querySelector("i");

                icone?.classList.toggle("fa-play", !tocando);

                icone?.classList.toggle("fa-pause", tocando);

                botao.title = tocando
                    ? "Pausar " + faixa.dataset.titulo
                    : "Reproduzir " + faixa.dataset.titulo;
            });

        const botaoAlbum = document.querySelector(".btn-play-album");

        if (!botaoAlbum) return;

        const tocando =
            player.obterOrigem() === origemAlbum() &&
            buscarFaixas().some(musicaAtual) &&
            !audio.paused;

        const icone = botaoAlbum.querySelector("i");

        icone?.classList.toggle("fa-play", !tocando);

        icone?.classList.toggle("fa-pause", tocando);

        botaoAlbum.title = tocando
            ? "Pausar álbum"
            : "Reproduzir álbum";
    }

    audio.addEventListener("play", atualizarIcones);
    audio.addEventListener("pause", atualizarIcones);
    audio.addEventListener("ended", atualizarIcones);
    audio.addEventListener("loadstart", atualizarIcones);

    document.addEventListener(
        "musichub:navegacao", atualizarIcones
    );

    atualizarIcones();

});