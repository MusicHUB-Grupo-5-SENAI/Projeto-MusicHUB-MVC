document.addEventListener("DOMContentLoaded", function () {

    const seletorGeneros = document.getElementById(
        "seletor-generos-estacao"
    );

    const seletorMusicas = document.getElementById(
        "seletor-musicas-estacao"
    );

    const aviso = document.getElementById(
        "aviso-musicas-estacao"
    );

    if (!seletorGeneros || !seletorMusicas) return;


    // =====================================
    // ELEMENTOS DOS SELETORES
    // =====================================

    const generos = Array.from(
        seletorGeneros.querySelectorAll(
            'input[name="GenerosSelecionados"]'
        )
    );

    const opcoesMusicas = Array.from(
        seletorMusicas.querySelectorAll(".seletor-opcao")
    );

    const botaoMusicas = seletorMusicas.querySelector(
        ".seletor-botao"
    );

    const painelMusicas = seletorMusicas.querySelector(
        ".seletor-painel"
    );

    const pesquisaMusicas = seletorMusicas.querySelector(
        ".seletor-pesquisa input"
    );

    const semResultados = seletorMusicas.querySelector(
        ".seletor-sem-resultados"
    );


    // =====================================
    // BUSCAR GÊNEROS SELECIONADOS
    // =====================================

    function obterGenerosSelecionados() {

        return generos
            .filter(genero => genero.checked)
            .map(genero => genero.value);

    }


    // =====================================
    // LIMITAR A DOIS GÊNEROS
    // =====================================

    function atualizarLimiteGeneros() {

        const selecionados = obterGenerosSelecionados();

        generos.forEach(function (genero) {

            genero.disabled =
                selecionados.length >= 2 && !genero.checked;

        });

    }


    // =====================================
    // NORMALIZAR TEXTO DA PESQUISA
    // =====================================

    function normalizar(texto) {

        return texto
            .normalize("NFD")
            .replace(/[\u0300-\u036f]/g, "")
            .toLowerCase()
            .trim();

    }


    // =====================================
    // FILTRAR MÚSICAS
    // =====================================

    function filtrarMusicas() {

        const generosSelecionados = obterGenerosSelecionados();

        const pesquisa = normalizar(
            pesquisaMusicas?.value || ""
        );

        let quantidadeDisponivel = 0;

        let quantidadeVisivel = 0;


        opcoesMusicas.forEach(function (opcao) {

            const input = opcao.querySelector(
                'input[type="checkbox"]'
            );

            if (!input) return;

            const generosMusica = (opcao.dataset.generos || "")
                .split(",")
                .filter(Boolean);


            // Verificar se a música pertence aos gêneros

            const pertenceAoGenero = generosMusica.some(
                genero => generosSelecionados.includes(genero)
            );


            // Verificar pesquisa

            const correspondePesquisa = normalizar(
                input.dataset.nome || ""
            ).includes(pesquisa);


            // Desmarcar músicas incompatíveis

            if (!pertenceAoGenero && input.checked) {

                input.checked = false;

                input.dispatchEvent(
                    new Event("change", { bubbles: true })
                );

            }


            // Impedir seleção de músicas incompatíveis

            input.disabled = !pertenceAoGenero;


            // Controlar exibição

            const visivel =
                pertenceAoGenero && correspondePesquisa;

            opcao.hidden = !visivel;

            opcao.style.display = visivel ? "" : "none";


            if (pertenceAoGenero) {

                quantidadeDisponivel++;

            }

            if (visivel) {

                quantidadeVisivel++;

            }

        });


        // =====================================
        // CONTROLAR ABERTURA DO SELETOR
        // =====================================

        const possuiGeneros = generosSelecionados.length > 0;

        botaoMusicas.disabled = !possuiGeneros;

        if (!possuiGeneros) {

            painelMusicas.hidden = true;

            seletorMusicas.classList.remove("aberto");

            botaoMusicas.setAttribute(
                "aria-expanded",
                "false"
            );

        }


        // =====================================
        // MENSAGENS
        // =====================================

        if (semResultados) {

            semResultados.hidden = quantidadeVisivel > 0;

            semResultados.style.display =
                quantidadeVisivel > 0 ? "none" : "";

        }

        if (aviso) {

            if (!possuiGeneros) {

                aviso.textContent =
                    "Selecione os gêneros musicais primeiro.";

            } else if (quantidadeDisponivel === 0) {

                aviso.textContent =
                    "Nenhuma música disponível para os gêneros selecionados.";

            } else {

                aviso.textContent =
                    quantidadeDisponivel === 1
                        ? "1 música disponível."
                        : `${quantidadeDisponivel} músicas disponíveis.`;

            }

        }

    }


    // =====================================
    // ATUALIZAR FORMULÁRIO
    // =====================================

    function atualizarFormulario() {

        atualizarLimiteGeneros();

        filtrarMusicas();

    }


    // =====================================
    // EVENTOS
    // =====================================

    seletorGeneros.addEventListener(
        "change",
        atualizarFormulario
    );


    // Atualizar também ao remover um gênero
    // pelo botão dos itens selecionados

    const campoGeneros = seletorGeneros.closest(
        ".campo-formulario"
    );

    campoGeneros?.addEventListener("click", function () {

        queueMicrotask(atualizarFormulario);

    });


    // Pesquisa de músicas

    pesquisaMusicas?.addEventListener("input", function () {

        filtrarMusicas();

    });


    // =====================================
    // INICIALIZAÇÃO
    // =====================================

    atualizarFormulario();

});