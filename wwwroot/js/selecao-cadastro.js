document.addEventListener("DOMContentLoaded", function () {

    const selectCadastro = document.getElementById("tipo-cadastro");

    if (!selectCadastro) return;

    const rotas = {
        artista: "/Artista/Cadastrar",
        album: "/Album/Cadastrar",
        estacao: "/Estacoes/Cadastrar",
        musica: "/Musica/Cadastrar"
    };


    // =====================================
    // NAVEGAÇÃO ENTRE CADASTROS
    // =====================================

    selectCadastro.addEventListener("change", function () {

        const rota = rotas[this.value];

        if (rota) {

            window.location.href = rota;

        }

    });


    // =====================================
    // CRIAR SELETOR PERSONALIZADO
    // =====================================

    const campo = selectCadastro.closest(".campo-formulario");

    if (!campo) return;

    const seletor = document.createElement("div");

    seletor.className =
        "seletor-personalizado seletor-tipo-cadastro";


    // =====================================
    // BOTÃO DE ABERTURA
    // =====================================

    const botao = document.createElement("button");

    botao.type = "button";

    botao.id = "botao-tipo-cadastro";

    botao.className = "seletor-botao";

    botao.setAttribute("aria-expanded", "false");

    botao.setAttribute(
        "aria-controls",
        "painel-tipo-cadastro"
    );

    const texto = document.createElement("span");

    const opcaoAtual =
        selectCadastro.options[selectCadastro.selectedIndex];

    texto.textContent = opcaoAtual?.value
        ? opcaoAtual.textContent.trim()
        : "Selecione uma opção";

    const seta = document.createElement("i");

    seta.className = "fa-solid fa-chevron-down";

    seta.setAttribute("aria-hidden", "true");

    botao.append(texto, seta);


    // =====================================
    // PAINEL DE OPÇÕES
    // =====================================

    const painel = document.createElement("div");

    painel.id = "painel-tipo-cadastro";

    painel.className = "seletor-painel";

    painel.hidden = true;

    const lista = document.createElement("div");

    lista.className = "seletor-opcoes";


    // =====================================
    // ABRIR E FECHAR
    // =====================================

    function alterarEstado(aberto) {

        painel.hidden = !aberto;

        seletor.classList.toggle("aberto", aberto);

        botao.setAttribute(
            "aria-expanded",
            String(aberto)
        );

    }

    botao.addEventListener("click", function () {

        alterarEstado(painel.hidden);

    });


    // =====================================
    // ATUALIZAR OPÇÃO SELECIONADA
    // =====================================

    function atualizarSelecao() {

        const opcaoSelecionada =
            selectCadastro.options[selectCadastro.selectedIndex];

        texto.textContent = opcaoSelecionada?.value
            ? opcaoSelecionada.textContent.trim()
            : "Selecione uma opção";

        lista.querySelectorAll(".seletor-opcao").forEach(function (item) {

            const selecionado =
                item.dataset.valor === selectCadastro.value;

            item.classList.toggle(
                "selecionado",
                selecionado
            );

            item.setAttribute(
                "aria-pressed",
                String(selecionado)
            );

            const icone = item.querySelector("i");

            icone.className = selecionado
                ? "fa-solid fa-circle-check"
                : "fa-regular fa-circle";

        });

    }


    // =====================================
    // CRIAR OPÇÕES
    // =====================================

    Array.from(selectCadastro.options).forEach(function (opcao) {

        // Não exibir opções vazias ou desabilitadas

        if (!opcao.value || opcao.disabled || opcao.hidden) {

            return;

        }

        const item = document.createElement("button");

        item.type = "button";

        item.className = "seletor-opcao";

        item.dataset.valor = opcao.value;

        const icone = document.createElement("i");

        icone.setAttribute("aria-hidden", "true");

        const nome = document.createElement("span");

        nome.textContent = opcao.textContent.trim();

        item.append(icone, nome);


        // Selecionar e navegar

        item.addEventListener("click", function () {

            const valorAnterior = selectCadastro.value;

            selectCadastro.value = opcao.value;

            atualizarSelecao();

            alterarEstado(false);

            botao.focus();

            if (valorAnterior !== opcao.value) {

                selectCadastro.dispatchEvent(
                    new Event("change", { bubbles: true })
                );

            }

        });

        lista.appendChild(item);

    });


    // =====================================
    // MONTAR SELETOR
    // =====================================

    painel.appendChild(lista);

    seletor.append(botao, painel);

    selectCadastro.insertAdjacentElement(
        "afterend",
        seletor
    );

    selectCadastro.hidden = true;


    // Associar label ao botão personalizado

    const label = campo.querySelector(
        'label[for="tipo-cadastro"]'
    );

    if (label) {

        label.htmlFor = botao.id;

    }


    // =====================================
    // FECHAR AO CLICAR FORA
    // =====================================

    document.addEventListener("click", function (evento) {

        if (!painel.hidden && !campo.contains(evento.target)) {

            alterarEstado(false);

        }

    });


    // =====================================
    // FECHAR COM ESCAPE
    // =====================================

    seletor.addEventListener("keydown", function (evento) {

        if (evento.key === "Escape" && !painel.hidden) {

            evento.preventDefault();

            alterarEstado(false);

            botao.focus();

        }

    });


    // =====================================
    // INICIALIZAÇÃO
    // =====================================

    atualizarSelecao();

});