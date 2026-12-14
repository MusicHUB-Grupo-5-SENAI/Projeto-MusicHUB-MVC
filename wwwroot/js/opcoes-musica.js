document.addEventListener("DOMContentLoaded", () => {

    const menu = document.getElementById("menu-opcoes-musica");
    const submenu = document.getElementById("submenu-playlists");
    const mensagem = document.getElementById("mensagem-opcoes-musica");

    if (!menu || !submenu || !mensagem) return;

    let idMusica = null;
    let linkCompartilhar = null;
    const opcaoFila = document.getElementById("opcao-adicionar-fila");
    const opcaoPlaylist = document.getElementById("opcao-adicionar-playlist");
    const textoCompartilhar = document.querySelector("#opcao-compartilhar span");
    let botaoAtual = null;
    let tempoMensagem;

    function mostrarMensagem(texto) {

        clearTimeout(tempoMensagem);

        mensagem.textContent = texto;
        mensagem.hidden = false;

        tempoMensagem = setTimeout(() => {

            mensagem.hidden = true;

        }, 3000);
    }

    function fecharMenu() {

        menu.hidden = true;
        submenu.hidden = true;

        submenu.replaceChildren();

        idMusica = null;
        linkCompartilhar = null;
        botaoAtual = null;
    }

    function posicionarMenu() {

        if (!botaoAtual) return;

        const posicao = botaoAtual.getBoundingClientRect();

        const esquerda = Math.max(
            10,
            Math.min(
                posicao.right - menu.offsetWidth,
                window.innerWidth - menu.offsetWidth - 10
            )
        );

        let topo = posicao.bottom + 8;

        if (topo + menu.offsetHeight > window.innerHeight - 10) {

            topo = posicao.top - menu.offsetHeight - 8;
        }

        menu.style.left = `${esquerda}px`;
        menu.style.top = `${Math.max(10, topo)}px`;
    }

    function buscarIdMusica(botao) {

        const notificacao = botao.closest(".opcoes-musica");

        if (notificacao?.dataset.id) {

            return notificacao.dataset.id;
        }

        const fila = botao.closest(".fila-item");

        if (fila?.dataset.id) {

            return fila.dataset.id;
        }

        const item = botao.closest(".item-player[data-id]");

        if (item) {

            return item.dataset.id;
        }

        const infos = botao.closest(".infos-icones");

        if (infos) {

            const play = infos.querySelector(
                ".btn-play-principal[data-id][data-audio]"
            );

            if (play && /^\/Musica(?:\/|$)/i.test(location.pathname)) {

                return play.dataset.id;
            }
        }

        return null;
    }

    document.addEventListener("click", evento => {

        if (menu.contains(evento.target)) return;

        const icone = evento.target.closest(".fa-ellipsis");

        const botao = evento.target.closest(".btn-compartilhar-conteudo")
            || evento.target.closest(".opcoes-musica")
            || icone?.closest("button")
            || icone;

        if (!botao) {

            fecharMenu();

            return;
        }

        const tipo = botao.dataset.compartilhar;
        const id = tipo ? null : buscarIdMusica(botao);

        if (!id && !tipo) {

            fecharMenu();

            return;
        }

        evento.preventDefault();

        if (!menu.hidden && botaoAtual === botao) {

            fecharMenu();

            return;
        }

        fecharMenu();

        idMusica = id ? Number(id) : null;
        linkCompartilhar = tipo ? location.origin + location.pathname + location.search : `${location.origin}/Musica/Index/${id}`;
        opcaoFila.hidden = !!tipo;
        opcaoPlaylist.hidden = !!tipo;
        textoCompartilhar.textContent = "Compartilhar " + (tipo || "música");
        botaoAtual = botao;

        menu.hidden = false;

        posicionarMenu();
    });


    // ADICIONAR À FILA

    document.getElementById("opcao-adicionar-fila")
        .addEventListener("click", async () => {

            const id = idMusica;

            fecharMenu();

            if (!id) return;

            try {

                const resposta = await fetch(
                    `/OpcoesMusica/BuscarMusica?id=${id}`
                );

                if (!resposta.ok) {

                    throw new Error("Erro ao buscar música.");
                }

                const musica = await resposta.json();

                if (!musica.audio) {

                    mostrarMensagem("Áudio indisponível.");

                    return;
                }

                if (!window.musicHubPlayer) {

                    mostrarMensagem("Player indisponível.");

                    return;
                }

                const fila = document.querySelectorAll(
                    "#player-fila .fila-item"
                );

                const existe = Array.from(fila).some(
                    item => Number(item.dataset.id) === id
                );

                if (existe) {

                    mostrarMensagem("Essa música já está na fila.");

                    return;
                }

                musica.id = String(musica.id);

                window.musicHubPlayer.adicionarNaFila(musica);

                mostrarMensagem("Música adicionada à fila!");

            } catch (erro) {

                console.error(erro);

                mostrarMensagem("Não foi possível adicionar à fila.");
            }
        });


    // LISTAR PLAYLISTS

    document.getElementById("opcao-adicionar-playlist")
        .addEventListener("click", async () => {

            if (!submenu.hidden) {

                submenu.hidden = true;

                posicionarMenu();

                return;
            }

            const id = idMusica;
            const botao = botaoAtual;

            submenu.hidden = false;
            submenu.textContent = "Carregando...";

            posicionarMenu();

            try {

                const resposta = await fetch(
                    "/OpcoesMusica/ListarPlaylists"
                );

                if (!resposta.ok) {

                    throw new Error("Erro ao buscar playlists.");
                }

                const playlists = await resposta.json();

                if (menu.hidden || botaoAtual !== botao ||
                    idMusica !== id) return;

                submenu.replaceChildren();

                if (!playlists.length) {

                    const texto = document.createElement("p");

                    texto.textContent = "Você ainda não possui playlists.";

                    submenu.appendChild(texto);
                }

                playlists.forEach(playlist => {

                    const opcao = document.createElement("button");

                    opcao.type = "button";

                    const icone = document.createElement("i");

                    icone.className = "fa-solid fa-music";

                    const nome = document.createElement("span");

                    nome.textContent = playlist.nome;

                    opcao.append(icone, nome);

                    opcao.addEventListener("click", () => {

                        adicionarNaPlaylist(playlist.id, id);
                    });

                    submenu.appendChild(opcao);
                });

                posicionarMenu();

            } catch (erro) {

                console.error(erro);

                if (botaoAtual === botao) {

                    submenu.textContent =
                        "Não foi possível carregar as playlists.";
                }
            }
        });


    // ADICIONAR À PLAYLIST

    async function adicionarNaPlaylist(idPlaylist, id) {

        const token = menu.querySelector(
            'input[name="__RequestVerificationToken"]'
        )?.value;

        fecharMenu();

        try {

            const dados = new URLSearchParams();

            dados.append("idPlaylist", idPlaylist);
            dados.append("idMusica", id);
            dados.append("__RequestVerificationToken", token);

            const resposta = await fetch(
                "/Playlist/AdicionarMusica",
                {
                    method: "POST",
                    body: dados
                }
            );

            if (!resposta.ok) {

                throw new Error("Erro ao adicionar música.");
            }

            const destino = new URL(resposta.url);

            if (!resposta.redirected ||
                !/^\/Playlist(?:\/|$)/i.test(destino.pathname)) {

                throw new Error("Adição não confirmada.");
            }

            mostrarMensagem("Música salva na playlist!");

        } catch (erro) {

            console.error(erro);

            mostrarMensagem(
                "Não foi possível adicionar à playlist."
            );
        }
    }


    // COMPARTILHAR

    document.getElementById("opcao-compartilhar")
        .addEventListener("click", async () => {

            const link = linkCompartilhar;
            fecharMenu();
            if (!link) return;

            try {

                await navigator.clipboard.writeText(link);

                mostrarMensagem("Link copiado!");

            } catch (erro) {

                console.error(erro);

                mostrarMensagem("Não foi possível copiar o link.");
            }
        });


    // FECHAR MENU

    document.addEventListener("keydown", evento => {

        if (evento.key === "Escape") {

            fecharMenu();
        }
    });

    document.addEventListener("musichub:saida", fecharMenu);

    document.addEventListener("musichub:navegacao", fecharMenu);

    window.addEventListener("resize", fecharMenu);

    document.addEventListener("scroll", evento => {

        if (!menu.contains(evento.target)) {

            fecharMenu();
        }

    }, true);

});