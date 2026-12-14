(() => {

    const usuario = document.body.dataset.usuarioId;

    if (!usuario) return;

    const chave = "musicHubAtividade_" + usuario;

    let dados = {};
    let pendente = 0;

    const cacheArtistas = new Map();

    try {

        dados = JSON.parse(localStorage.getItem(chave)) || {};

    } catch (erro) {

        console.error(erro);
    }


    // ATIVIDADE DO MES ATUAL

    function obterAtividade() {

        const agora = new Date();

        const mes = agora.getFullYear() + "-" +
            String(agora.getMonth() + 1).padStart(2, "0");

        if (!dados[mes]) {

            dados[mes] = {
                segundos: 0,
                musicas: {},
                artistas: {}
            };
        }

        return dados[mes];
    }


    // SALVAR ATIVIDADE

    function salvar() {

        if (!pendente) return;

        try {

            localStorage.setItem(chave, JSON.stringify(dados));

            pendente = 0;

        } catch (erro) {

            console.error(erro);
        }
    }


    // BUSCAR ARTISTAS DA MUSICA

    function artistasDaMusica(id) {

        if (!id) return Promise.resolve([]);

        const chaveMusica = String(id);

        if (!cacheArtistas.has(chaveMusica)) {

            const requisicao = fetch(
                "/Capsula/ArtistasDaMusica?id=" +
                encodeURIComponent(id)
            )
                .then(resposta => {

                    if (!resposta.ok) {

                        throw new Error("Erro ao buscar artistas");
                    }

                    return resposta.json();
                })
                .catch(erro => {

                    console.error(erro);

                    cacheArtistas.delete(chaveMusica);

                    return [];
                });

            cacheArtistas.set(chaveMusica, requisicao);
        }

        return cacheArtistas.get(chaveMusica);
    }


    // REGISTRAR REPRODUCAO

    function registrar(musica, segundos) {

        if (!musica.id || segundos <= 0) return;

        const atividade = obterAtividade();

        atividade.segundos += segundos;

        const id = musica.id;

        if (!atividade.musicas[id]) {

            atividade.musicas[id] = {
                id: id,
                titulo: musica.titulo,
                capa: musica.capa,
                segundos: 0
            };
        }

        atividade.musicas[id].segundos += segundos;

        const artistas = (musica.artista || "")
            .split(",")
            .map(nome => nome.trim())
            .filter(Boolean);

        [...new Set(artistas)].forEach(nome => {

            if (!atividade.artistas[nome]) {

                atividade.artistas[nome] = {
                    nome: nome,
                    musicaId: musica.id,
                    segundos: 0
                };
            }

            atividade.artistas[nome].musicaId = musica.id;

            atividade.artistas[nome].segundos += segundos;
        });

        pendente += segundos;

        if (pendente >= 5) {

            salvar();
            atualizarTela();
        }
    }


    // ATUALIZAR TELA

    async function atualizarTela() {

        const minutos = document.querySelector(
            "#atividade-minutos"
        );

        if (!minutos) return;

        const atividade = obterAtividade();

        const musica = Object.values(atividade.musicas)
            .sort((a, b) => b.segundos - a.segundos)[0];

        const artista = Object.values(atividade.artistas)
            .sort((a, b) => b.segundos - a.segundos)[0];

        const total = Math.floor(atividade.segundos);

        minutos.textContent =
            Math.floor(total / 60) + " min e " +
            total % 60 + " seg";


        // MUSICA MAIS OUVIDA

        const nomeMusica = document.querySelector(
            "#atividade-musica"
        );

        const linkMusica = document.querySelector(
            "#atividade-link-musica"
        );

        const capa = document.querySelector(
            "#atividade-capa"
        );

        nomeMusica.textContent =
            musica?.titulo || "Sem atividade";

        if (musica) {

            linkMusica.href = "/Musica/Index/" +
                encodeURIComponent(musica.id);

        } else {

            linkMusica.removeAttribute("href");
        }

        if (musica?.capa) {

            capa.src = musica.capa;
            capa.hidden = false;

        } else {

            capa.removeAttribute("src");
            capa.hidden = true;
        }


        // ARTISTA MAIS OUVIDO

        const nomeArtista = document.querySelector(
            "#atividade-artista"
        );

        const linkArtista = document.querySelector(
            "#atividade-link-artista"
        );

        const fotoArtista = document.querySelector(
            "#atividade-foto-artista"
        );

        if (!nomeArtista || !linkArtista || !fotoArtista) return;

        if (nomeArtista.textContent !== artista?.nome) {

            linkArtista.removeAttribute("href");

            fotoArtista.removeAttribute("src");

            fotoArtista.hidden = true;
        }

        nomeArtista.textContent =
            artista?.nome || "Sem atividade";

        if (!artista) return;

        const idMusica = artista.musicaId || musica?.id;

        if (!idMusica) return;

        const lista = await artistasDaMusica(idMusica);

        if (!nomeArtista.isConnected ||
            nomeArtista.textContent !== artista.nome) return;

        const encontrado = lista.find(item =>
            item.nome.trim().toLowerCase() ===
            artista.nome.trim().toLowerCase()
        );

        if (encontrado) {

            linkArtista.href = encontrado.url;

            if (encontrado.imagem) {

                fotoArtista.src = encontrado.imagem;

                fotoArtista.hidden = false;

            } else {

                fotoArtista.hidden = true;
            }

        } else {

            linkArtista.removeAttribute("href");

            fotoArtista.hidden = true;
        }
    }


    // API DA ATIVIDADE SONORA

    window.atividadeSonora = {

        registrar,

        atualizarTela,

        artistasDaMusica
    };


    // EVENTOS

    document.addEventListener(
        "DOMContentLoaded",
        atualizarTela
    );

    document.addEventListener(
        "musichub:navegacao",
        atualizarTela
    );

    window.addEventListener("pagehide", salvar);

    document.addEventListener("visibilitychange", () => {

        if (document.hidden) salvar();
    });

    setInterval(() => {

        salvar();

        atualizarTela();

    }, 5000);

})();