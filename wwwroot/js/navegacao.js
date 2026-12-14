document.addEventListener("DOMContentLoaded", () => {

    const player = document.querySelector(".player-lateral");

    if (!player) return;

    let carregando = false;

    const telasPermitidas = [
        /^\/$/,
        /^\/Home\/?$/i,
        /^\/Home\/(Index|Explore|Favorito)\/?$/i,
        /^\/(Musica|Album|Artista|Playlist|Estacoes)(\/Index)?(\/\d+)?\/?$/i,
        /^\/Capsula(\/Index)?\/?$/i,
        /^\/Configuracoes\/(Conta|Personalizar|Informacoes)\/?$/i
    ];

    function paginaPermitida(url) {

        return url.origin === location.origin &&
            telasPermitidas.some(regra =>
                regra.test(url.pathname)
            );
    }


    // PREPARAR ESTILOS

    async function prepararEstilos(pagina, url) {

        const atuais = Array.from(
            document.querySelectorAll('head link[rel="stylesheet"]')
        );

        const novos = Array.from(
            pagina.querySelectorAll('head link[rel="stylesheet"]')
        );

        const caminhos = novos.map(link =>
            new URL(link.getAttribute("href"), url).href
        );

        const preparados = [];

        await Promise.all(novos.map(link => {

            const caminho = new URL(
                link.getAttribute("href"), url
            ).href;

            if (atuais.some(atual => atual.href === caminho)) {

                return Promise.resolve();
            }

            return new Promise((resolve, reject) => {

                const estilo = document.importNode(link, true);

                estilo.href = caminho;

                const mediaOriginal = link.getAttribute("media");

                estilo.media = "not all";

                estilo.onload = resolve;
                estilo.onerror = reject;

                preparados.push({
                    estilo,
                    mediaOriginal
                });

                document.head.appendChild(estilo);

            });

        }));

        return {

            remover: atuais.filter(link =>
                !caminhos.includes(link.href)
            ),

            adicionar: preparados
        };
    }


    // APLICAR ESTILOS

    function aplicarEstilos(estilos) {

        estilos.remover.forEach(link => {

            link.remove();

        });

        estilos.adicionar.forEach(item => {

            if (item.mediaOriginal === null) {

                item.estilo.removeAttribute("media");

            } else {

                item.estilo.media = item.mediaOriginal;
            }

        });
    }


    // ATUALIZAR MENU LATERAL

    function atualizarMenu(pagina) {

        const menuAtual = document.querySelector(
            ".menu-lateral-esquerdo"
        );

        const menuNovo = pagina.querySelector(
            ".menu-lateral-esquerdo"
        );

        if (menuAtual && menuNovo) {

            menuAtual.replaceWith(menuNovo);
        }
    }


    // NAVEGACAO

    async function navegar(url, salvarHistorico = true) {

        if (carregando) return;

        carregando = true;

        try {

            const resposta = await fetch(url, {

                credentials: "same-origin"
            });

            if (!resposta.ok || resposta.redirected) {

                location.href = resposta.url || url;
                return;
            }

            const html = await resposta.text();

            const pagina = new DOMParser()
                .parseFromString(html, "text/html");

            const conteudo = pagina.querySelector(
                ".conteudo-principal"
            );

            const atual = document.querySelector(
                ".conteudo-principal"
            );

            if (
                !conteudo ||
                !atual ||
                !pagina.querySelector(".player-lateral")
            ) {

                location.href = url;
                return;
            }

            const estilos = await prepararEstilos(
                pagina, resposta.url
            );


            // TROCAR CONTEUDO

            function trocarConteudo() {

                document.dispatchEvent(
                    new CustomEvent("musichub:saida")
                );

                if (salvarHistorico) {

                    history.pushState({}, "", url);
                }

                aplicarEstilos(estilos);

                atual.replaceWith(conteudo);

                atualizarMenu(pagina);

                document.title = pagina.title;

                conteudo.scrollTop = 0;

                window.scrollTo(0, 0);

                window.musicHubPlayer?.atualizarIcones?.();

                document.dispatchEvent(
                    new CustomEvent("musichub:navegacao")
                );
            }


            // TRANSICAO SUAVE

            const reduzirMovimento = window.matchMedia(
                "(prefers-reduced-motion: reduce)"
            ).matches;

            if (document.startViewTransition && !reduzirMovimento) {

                const transicao = document.startViewTransition(() => {

                    trocarConteudo();

                });

                await transicao.updateCallbackDone;

                await transicao.finished;

            } else {

                trocarConteudo();

                if (!reduzirMovimento && conteudo.animate) {

                    conteudo.animate(
                        [
                            {
                                opacity: 0.25,
                                transform: "translateY(6px)"
                            },
                            {
                                opacity: 1,
                                transform: "translateY(0)"
                            }
                        ],
                        {
                            duration: 320,
                            easing: "ease-out"
                        }
                    );
                }
            }

        } catch (erro) {

            console.error("Erro na navegação:", erro);

            location.href = url;

        } finally {

            carregando = false;
        }
    }


    // LINKS INTERNOS

    document.addEventListener("click", evento => {

        const link = evento.target.closest("a[href]");

        if (
            !link ||
            evento.defaultPrevented ||
            evento.button !== 0 ||
            evento.ctrlKey ||
            evento.shiftKey ||
            evento.altKey ||
            evento.metaKey ||
            link.hasAttribute("download") ||
            (link.target && link.target !== "_self")
        ) return;

        const url = new URL(link.href);

        if (!paginaPermitida(url) || url.hash) return;

        evento.preventDefault();

        navegar(url.href);

    });


    // HISTORICO DO NAVEGADOR

    window.addEventListener("popstate", () => {

        const url = new URL(location.href);

        if (carregando) {

            location.reload();
            return;
        }

        if (paginaPermitida(url)) {

            navegar(url.href, false);

        } else {

            location.reload();
        }

    });

});