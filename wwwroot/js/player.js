document.addEventListener("DOMContentLoaded", () => {

    const audio = document.querySelector("#player-audio");

    if (!audio) return;

    const capa = document.querySelector("#player-capa");
    const titulo = document.querySelector("#player-titulo");
    const artista = document.querySelector("#player-artista");
    const progresso = document.querySelector("#player-progresso");
    const tempoAtual = document.querySelector("#player-tempo-atual");
    const duracao = document.querySelector("#player-duracao");
    const volume = document.querySelector("#player-volume");
    const botaoPlay = document.querySelector("#player-play");
    const botaoAnterior = document.querySelector("#player-anterior");
    const botaoProximo = document.querySelector("#player-proximo");
    const botaoAleatorio = document.querySelector("#player-aleatorio");
    const botaoRepetir = document.querySelector("#player-repetir");
    const botaoSilenciar = document.querySelector("#player-silenciar");
    const elementoFila = document.querySelector("#player-fila");

    let fila = [];
    let indiceAtual = -1;
    let aleatorio = false;
    let repeticao = 0;
    let historico = [];
    let reproduzidas = new Set();
    let origem = "";
    let restaurando = false;
    let ultimaPosicaoAtividade = 0;
    let ultimaMusicaAtividade = null;

    const chave = "musicHubPlayerEstado";

    audio.volume = Number(volume.value) / 100;


    // FORMATAR TEMPO

    function formatarTempo(segundos) {

        if (!Number.isFinite(segundos)) return "0:00";

        const minutos = Math.floor(segundos / 60);
        const restante = Math.floor(segundos % 60);

        return minutos + ":" + String(restante).padStart(2, "0");
    }


    // BUSCAR DADOS

    function buscarDados(elemento) {

        return {
            id: elemento.dataset.id,
            audio: elemento.dataset.audio,
            titulo: elemento.dataset.titulo,
            artista: elemento.dataset.artista,
            capa: elemento.dataset.capa
        };
    }


    // SALVAR ESTADO

    function salvarEstado() {

        if (restaurando) return;

        const estado = {
            fila,
            indiceAtual,
            aleatorio,
            repeticao,
            historico,
            reproduzidas: [...reproduzidas],
            origem,
            volume: audio.volume,
            silenciado: audio.muted,
            tempo: audio.currentTime,
            tocando: !audio.paused
        };

        try {

            sessionStorage.setItem(
                chave,
                JSON.stringify(estado)
            );

        } catch (erro) {

            console.error(erro);
        }
    }


    // ATUALIZAR FILA

    function atualizarFila() {

        elementoFila.replaceChildren();

        if (!fila.length) {

            const vazio = document.createElement("li");

            vazio.className = "fila-vazia";
            vazio.textContent = "Nenhuma música na fila.";

            elementoFila.appendChild(vazio);

            return;
        }

        fila.forEach((musica, indice) => {

            const item = document.createElement("li");

            item.className = "fila-item";
            item.dataset.id = musica.id;

            item.classList.toggle(
                "musica-atual",
                indice === indiceAtual
            );

            const imagem = document.createElement("img");

            imagem.src = musica.capa;
            imagem.alt = musica.titulo;

            const info = document.createElement("div");

            info.className = "fila-info";

            const nome = document.createElement("strong");

            nome.textContent = musica.titulo;

            const nomeArtista = document.createElement("span");

            nomeArtista.textContent = musica.artista;

            const opcoes = document.createElement("button");

            opcoes.type = "button";
            opcoes.title = "Mais opções";
            opcoes.innerHTML = '<i class="fa-solid fa-ellipsis"></i>';

            info.append(nome, nomeArtista);

            item.append(imagem, info, opcoes);

            item.addEventListener("click", evento => {

                if (evento.target.closest("button")) return;

                if (indice === indiceAtual) {

                    alternarReproducao();

                } else {

                    if (indiceAtual >= 0) {

                        historico.push(indiceAtual);
                    }

                    reproduzirMusica(indice);
                }
            });

            elementoFila.appendChild(item);
        });
    }


    // ATUALIZAR ICONES

    function atualizarIcones() {

        botaoPlay.innerHTML = audio.paused
            ? '<i class="fa-solid fa-play"></i>'
            : '<i class="fa-solid fa-pause"></i>';

        botaoPlay.setAttribute(
            "aria-label",
            audio.paused ? "Reproduzir" : "Pausar"
        );

        botaoAleatorio.classList.toggle("ativo", aleatorio);

        botaoAleatorio.setAttribute(
            "aria-pressed",
            String(aleatorio)
        );

        botaoRepetir.classList.toggle(
            "ativo",
            repeticao !== 0
        );

        botaoRepetir.classList.toggle(
            "repetir-musica",
            repeticao === 2
        );

        botaoRepetir.title = [
            "Repetição desativada",
            "Repetir fila",
            "Repetir música"
        ][repeticao];

        document.querySelectorAll(".btn-play-principal")
            .forEach(botao => {

                const icone = botao.querySelector("i");

                const atual = botao.dataset.audio &&
                    audio.src === new URL(
                        botao.dataset.audio,
                        document.baseURI
                    ).href;

                const tocando = atual && !audio.paused;

                if (icone) {

                    icone.classList.toggle("fa-play", !tocando);
                    icone.classList.toggle("fa-pause", tocando);
                }
            });
    }


    // ATUALIZAR VOLUME

    function atualizarVolume() {

        volume.value = audio.volume * 100;

        let icone = "fa-volume-high";

        if (audio.muted || audio.volume === 0) {

            icone = "fa-volume-xmark";

        } else if (audio.volume < 0.5) {

            icone = "fa-volume-low";
        }

        botaoSilenciar.innerHTML =
            `<i class="fa-solid ${icone}"></i>`;
    }


    // CARREGAR MUSICA

    function carregarMusica(indice) {

        if (indice < 0 || indice >= fila.length) return false;

        indiceAtual = indice;

        const musica = fila[indice];

        reproduzidas.add(indice);

        audio.src = musica.audio;

        capa.src = musica.capa;
        capa.alt = musica.titulo;

        titulo.textContent = musica.titulo;
        artista.textContent = musica.artista;

        window.atividadeSonora?.artistasDaMusica(musica.id)
            .then(lista => {

                if (fila[indiceAtual]?.id !== musica.id) return;

                if (!lista.length) return;

                artista.replaceChildren();

                lista.forEach((item, i) => {

                    if (i > 0) {

                        artista.append(
                            document.createTextNode(", ")
                        );
                    }

                    const link = document.createElement("a");

                    link.href = item.url;

                    link.textContent = item.nome;

                    link.style.color = "inherit";

                    artista.append(link);
                });
            });

        progresso.value = 0;

        tempoAtual.textContent = "0:00";

        duracao.textContent = "0:00";

        atualizarFila();

        atualizarIcones();

        return true;
    }


    // REPRODUZIR MUSICA

    async function reproduzirMusica(indice) {

        if (!carregarMusica(indice)) return;

        try {

            await audio.play();

        } catch (erro) {

            console.error("Não foi possível reproduzir:", erro);
        }

        salvarEstado();
    }


    // PLAY E PAUSE

    async function alternarReproducao() {

        if (indiceAtual < 0) return;

        if (audio.paused) {

            try {

                await audio.play();

            } catch (erro) {

                console.error(erro);
            }

        } else {

            audio.pause();
        }

        salvarEstado();
    }


    // PROXIMA MUSICA

    function proximaMusica() {

        if (!fila.length) return;

        let proximo;

        if (aleatorio) {

            let disponiveis = fila
                .map((_, indice) => indice)
                .filter(indice => !reproduzidas.has(indice));

            if (!disponiveis.length) {

                if (repeticao !== 1) {

                    audio.pause();
                    return;
                }

                reproduzidas.clear();
                reproduzidas.add(indiceAtual);

                disponiveis = fila
                    .map((_, indice) => indice)
                    .filter(indice => indice !== indiceAtual);

                if (!disponiveis.length) {

                    disponiveis = [indiceAtual];
                }
            }

            proximo = disponiveis[
                Math.floor(Math.random() * disponiveis.length)
            ];

        } else {

            proximo = indiceAtual + 1;

            if (proximo >= fila.length) {

                if (repeticao === 1) {

                    proximo = 0;

                } else {

                    audio.pause();
                    return;
                }
            }
        }

        historico.push(indiceAtual);

        reproduzirMusica(proximo);
    }


    // MUSICA ANTERIOR

    function musicaAnterior() {

        if (indiceAtual < 0) return;

        if (audio.currentTime > 3) {

            audio.currentTime = 0;
            return;
        }

        if (historico.length) {

            reproduzirMusica(historico.pop());

        } else if (indiceAtual > 0) {

            reproduzirMusica(indiceAtual - 1);

        } else {

            audio.currentTime = 0;
        }
    }


    // REPRODUZIR NOVA FILA

    function reproduzirFila(musicas, indice = 0, novaOrigem = "") {

        if (!musicas.length) return;

        fila = [...musicas];

        historico = [];
        reproduzidas.clear();

        origem = novaOrigem;

        reproduzirMusica(indice);
    }


    // PLAY DA TELA INDIVIDUAL

    document.addEventListener("click", evento => {

        const botao = evento.target.closest(".btn-play-principal");

        if (!botao || !botao.dataset.audio) return;

        const musica = buscarDados(botao);

        const novaOrigem = "musica:" + musica.id;

        if (
            origem === novaOrigem &&
            fila[indiceAtual]?.id === musica.id
        ) {

            alternarReproducao();
            return;
        }

        const recomendacoes = Array.from(
            document.querySelectorAll(".musica-fila")
        ).map(buscarDados);

        const musicas = [musica, ...recomendacoes]
            .filter(item => item.audio)
            .filter((item, indice, lista) =>
                lista.findIndex(m => m.id === item.id) === indice
            );

        reproduzirFila(musicas, 0, novaOrigem);
    });


    // CONTROLES DO PLAYER

    botaoPlay.addEventListener("click", alternarReproducao);

    botaoProximo.addEventListener("click", proximaMusica);

    botaoAnterior.addEventListener("click", musicaAnterior);

    botaoAleatorio.addEventListener("click", () => {

        aleatorio = !aleatorio;

        reproduzidas.clear();

        if (indiceAtual >= 0) {

            reproduzidas.add(indiceAtual);
        }

        atualizarIcones();
        salvarEstado();
    });

    botaoRepetir.addEventListener("click", () => {

        repeticao = (repeticao + 1) % 3;

        atualizarIcones();
        salvarEstado();
    });

    volume.addEventListener("input", () => {

        audio.volume = Number(volume.value) / 100;
        audio.muted = false;

        salvarEstado();
    });

    botaoSilenciar.addEventListener("click", () => {

        audio.muted = !audio.muted;

        salvarEstado();
    });

    progresso.addEventListener("input", () => {

        if (Number.isFinite(audio.duration)) {

            audio.currentTime =
                Number(progresso.value) / 100 * audio.duration;
        }

        salvarEstado();
    });


    // EVENTOS DO AUDIO

    audio.addEventListener("loadedmetadata", () => {

        duracao.textContent = formatarTempo(audio.duration);
    });

    audio.addEventListener("seeking", () => {
        ultimaPosicaoAtividade = audio.currentTime;
    });

    audio.addEventListener("seeked", () => {
        ultimaPosicaoAtividade = audio.currentTime;
    });

    audio.addEventListener("loadedmetadata", () => {
        ultimaPosicaoAtividade = audio.currentTime;
        ultimaMusicaAtividade = null;
    });

    audio.addEventListener("timeupdate", () => {

        const musicaAtual = fila[indiceAtual];
        const posicaoAtual = audio.currentTime;

        if (musicaAtual && !audio.paused && !audio.seeking && !restaurando &&
            ultimaMusicaAtividade === musicaAtual.id) {

            const diferenca = posicaoAtual - ultimaPosicaoAtividade;

            if (diferenca > 0 && diferenca <= 1.5) {
                window.atividadeSonora?.registrar(musicaAtual, diferenca);
            }
        }

        ultimaMusicaAtividade = musicaAtual?.id ?? null;
        ultimaPosicaoAtividade = posicaoAtual;

        tempoAtual.textContent = formatarTempo(audio.currentTime);

        if (audio.duration) {

            progresso.value =
                audio.currentTime / audio.duration * 100;
        }

        salvarEstado();
    });

    audio.addEventListener("volumechange", () => {

        atualizarVolume();
        salvarEstado();
    });

    audio.addEventListener("play", () => {

        atualizarIcones();
        salvarEstado();
    });

    audio.addEventListener("pause", () => {

        atualizarIcones();
        salvarEstado();
    });

    audio.addEventListener("ended", () => {

        if (repeticao === 2) {

            audio.currentTime = 0;

            alternarReproducao();

        } else {

            proximaMusica();
        }
    });

    window.addEventListener("pagehide", salvarEstado);


    // API PARA OUTRAS TELAS

    window.musicHubPlayer = {

        reproduzirFila,

        alternarReproducao,

        atualizarIcones,

        obterOrigem() {

            return origem;
        },

        adicionarNaFila(musica) {

            if (!musica.audio) return;

            if (fila.some(item => item.id === musica.id)) return;

            fila.push(musica);

            atualizarFila();
            salvarEstado();
        }
    };


    // RESTAURAR ESTADO

    function restaurarEstado() {

        try {

            const estado = JSON.parse(
                sessionStorage.getItem(chave)
            );

            if (!estado) return;

            restaurando = true;

            fila = estado.fila || [];
            aleatorio = estado.aleatorio || false;
            repeticao = estado.repeticao || 0;
            historico = estado.historico || [];
            reproduzidas = new Set(estado.reproduzidas || []);
            origem = estado.origem || "";

            audio.volume = estado.volume ?? 0.6;
            audio.muted = estado.silenciado || false;

            if (!carregarMusica(estado.indiceAtual)) {

                restaurando = false;
                atualizarVolume();
                atualizarIcones();

                return;
            }

            audio.addEventListener("loadedmetadata", async () => {

                audio.currentTime = Math.min(
                    estado.tempo || 0,
                    audio.duration
                );

                restaurando = false;

                if (estado.tocando) {

                    try {

                        await audio.play();

                    } catch (erro) {

                        console.log("Clique no Play para continuar.");
                    }
                }

                atualizarIcones();
                salvarEstado();

            }, { once: true });

        } catch (erro) {

            restaurando = false;

            console.error(erro);
        }
    }

    restaurarEstado();

    atualizarVolume();
    atualizarIcones();

});