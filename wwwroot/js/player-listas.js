document.addEventListener("DOMContentLoaded", () => {

    const audio = document.querySelector("#player-audio");

    if (!audio || !window.musicHubPlayer) return;

    const player = window.musicHubPlayer;

    function buscarOrigem(lista) {

        return location.pathname +
            location.search + "#" + lista.id;
    }

    function buscarMusicas(lista) {

        if (!lista) return [];

        return Array.from(
            lista.querySelectorAll(".item-player")
        ).map(item => ({

            id: item.dataset.id,
            audio: item.dataset.audio,
            titulo: item.dataset.titulo,
            artista: item.dataset.artista,
            capa: item.dataset.capa

        })).filter(musica => musica.audio);
    }

    function musicaAtual(musica) {

        return !!musica.audio &&
            audio.src === new URL(
                musica.audio,
                document.baseURI
            ).href;
    }

    function embaralhar(musicas) {

        const resultado = [...musicas];

        for (let i = resultado.length - 1; i > 0; i--) {

            const j = Math.floor(Math.random() * (i + 1));

            [resultado[i], resultado[j]] =
                [resultado[j], resultado[i]];
        }

        return resultado;
    }

    function reproduzirLista(lista, indice = 0, aleatorio = false) {

        let musicas = buscarMusicas(lista);

        if (!musicas.length) return;

        if (aleatorio) {

            musicas = embaralhar(musicas);

            const botao = document.querySelector("#player-aleatorio");

            if (botao?.classList.contains("ativo")) {

                botao.click();
            }
        }

        player.reproduzirFila(
            musicas,
            indice,
            buscarOrigem(lista)
        );
    }

    document.addEventListener("click", evento => {

        const principal = evento.target.closest(".btn-play-lista");

        const aleatorio = evento.target.closest(".btn-aleatorio-lista");

        const individual = evento.target.closest(".btn-play-item");

        if (principal) {

            const lista = document.getElementById(
                principal.dataset.lista
            );

            if (!lista) return;

            if (
                player.obterOrigem() === buscarOrigem(lista) &&
                buscarMusicas(lista).some(musicaAtual)
            ) {

                player.alternarReproducao();

            } else {

                reproduzirLista(lista);
            }

            return;
        }

        if (aleatorio) {

            const lista = document.getElementById(
                aleatorio.dataset.lista
            );

            if (lista) {

                reproduzirLista(lista, 0, true);
            }

            return;
        }

        if (individual) {

            const item = individual.closest(".item-player");

            const lista = item?.parentElement.closest("[id]");

            if (!lista) return;

            const musicas = buscarMusicas(lista);

            const indice = musicas.findIndex(
                musica => musica.id === item.dataset.id
            );

            if (indice < 0) return;

            if (
                player.obterOrigem() === buscarOrigem(lista) &&
                musicaAtual(musicas[indice])
            ) {

                player.alternarReproducao();

            } else {

                reproduzirLista(lista, indice);
            }
        }
    });

    function atualizarIcones() {

        document.querySelectorAll(".item-player")
            .forEach(item => {

                const botao = item.querySelector(".btn-play-item");

                if (!botao) return;

                const atual = musicaAtual({
                    audio: item.dataset.audio
                });

                const tocando = atual && !audio.paused;

                item.classList.toggle("item-atual", atual);

                botao.classList.toggle("reproduzindo", tocando);

                const icone = botao.querySelector("i");

                if (icone) {

                    icone.classList.toggle("fa-play", !tocando);

                    icone.classList.toggle("fa-pause", tocando);
                }

                botao.title = tocando
                    ? "Pausar " + item.dataset.titulo
                    : "Reproduzir " + item.dataset.titulo;
            });

        document.querySelectorAll(".btn-play-lista")
            .forEach(botao => {

                const lista = document.getElementById(
                    botao.dataset.lista
                );

                if (!lista) return;

                const tocando =
                    player.obterOrigem() === buscarOrigem(lista) &&
                    buscarMusicas(lista).some(musicaAtual) &&
                    !audio.paused;

                const icone = botao.querySelector("i");

                if (icone) {

                    icone.classList.toggle("fa-play", !tocando);

                    icone.classList.toggle("fa-pause", tocando);
                }
            });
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