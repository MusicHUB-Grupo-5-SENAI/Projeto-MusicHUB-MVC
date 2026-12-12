document.addEventListener("DOMContentLoaded", () => {

    function definirAberta(aberta) {

        const caixa = document.getElementById("caixa-notificacoes");
        const botao = document.getElementById("abrir-notificacoes");

        if (!caixa || !botao) return;

        caixa.classList.toggle("aberto", aberta);
        botao.classList.toggle("ativo", aberta);
        botao.setAttribute("aria-expanded", aberta);
    }

    function exibirMensagem(lista, mensagem) {

        lista.replaceChildren();

        const item = document.createElement("li");

        item.className = "mensagem-notificacao";
        item.textContent = mensagem;

        lista.appendChild(item);
    }

    async function carregarNotificacoes() {

        const caixa = document.getElementById("caixa-notificacoes");
        const lista = document.getElementById("lista-notificacoes");

        if (!caixa || !lista) return;

        exibirMensagem(lista, "Carregando novidades...");

        try {

            const resposta = await fetch(caixa.dataset.url);

            if (!resposta.ok) {
                throw new Error("Erro ao carregar notificações.");
            }

            const musicas = await resposta.json();

            lista.replaceChildren();

            if (musicas.length === 0) {

                exibirMensagem(
                    lista,
                    "Nenhuma novidade dos artistas que você segue."
                );

                return;
            }

            musicas.forEach(musica => {

                const item = document.createElement("li");

                item.className = "item-notificacao";

                const imagem = document.createElement("img");

                imagem.src = musica.capa;
                imagem.alt = musica.titulo;

                const info = document.createElement("div");

                info.className = "info-notificacao";

                const titulo = document.createElement("h4");

                const link = document.createElement("a");

                link.href = `/Musica/Index/${musica.id}`;
                link.textContent = musica.titulo;

                titulo.appendChild(link);

                const artista = document.createElement("p");

                artista.textContent = musica.artista;

                const opcoes = document.createElement("button");

                opcoes.type = "button";
                opcoes.className = "opcoes-notificacao opcoes-musica";

                opcoes.setAttribute("aria-label", "Mais opções");

                opcoes.innerHTML =
                    '<i class="fa-solid fa-ellipsis"></i>';

                opcoes.dataset.id = musica.id;
                opcoes.dataset.titulo = musica.titulo;
                opcoes.dataset.artista = musica.artista;
                opcoes.dataset.capa = musica.capa;
                opcoes.dataset.audio = musica.audio;

                info.append(titulo, artista);

                item.append(imagem, info, opcoes);

                lista.appendChild(item);
            });

        } catch (erro) {

            exibirMensagem(
                lista,
                "Não foi possível carregar as novidades."
            );

            console.error(erro);
        }
    }

    document.addEventListener("click", evento => {

        const caixa = document.getElementById("caixa-notificacoes");

        if (!caixa) return;

        if (evento.target.closest("#abrir-notificacoes")) {

            const aberta = caixa.classList.contains("aberto");

            definirAberta(!aberta);

            if (!aberta) {
                carregarNotificacoes();
            }

            return;
        }

        if (evento.target.closest("#fechar-notificacoes")) {

            definirAberta(false);

            return;
        }

        if (evento.target.closest(".info-notificacao a")) {

            definirAberta(false);

            return;
        }

        if (!evento.target.closest(
            ".area-notificacao, #menu-opcoes-musica"
        )) {

            definirAberta(false);
        }
    });

    document.addEventListener("keydown", evento => {

        if (evento.key === "Escape") {

            definirAberta(false);
        }
    });

    document.addEventListener("musichub:saida", () => {

        definirAberta(false);
    });

});