document.addEventListener("DOMContentLoaded", function () {

    const seletores = document.querySelectorAll(
        ".seletor-personalizado:not(.seletor-tipo-cadastro)"
    );


    // =====================================
    // NORMALIZAR TEXTO DA PESQUISA
    // =====================================

    function normalizarTexto(texto) {

        return texto
            .normalize("NFD")
            .replace(/[\u0300-\u036f]/g, "")
            .toLowerCase()
            .trim();

    }


    // =====================================
    // CONFIGURAR SELETORES
    // =====================================

    seletores.forEach(function (seletor) {

        const botao = seletor.querySelector(".seletor-botao");
        const painel = seletor.querySelector(".seletor-painel");
        const pesquisa = seletor.querySelector(".seletor-pesquisa input");
        const confirmar = seletor.querySelector(".seletor-confirmar");
        const semResultados = seletor.querySelector(".seletor-sem-resultados");

        const campo = seletor.closest(".campo-formulario");

        if (!botao || !painel || !campo) return;

        const contador = campo.querySelector(".seletor-contador");
        const selecionados = campo.querySelector(".seletor-selecionados");
        const limiteMensagem = campo.querySelector(".seletor-limite");

        const opcoes = Array.from(
            seletor.querySelectorAll(".seletor-opcao")
        );

        const inputs = Array.from(
            seletor.querySelectorAll(
                'input[type="checkbox"], input[type="radio"]'
            )
        );

        const limite = Number(seletor.dataset.limite) || Infinity;

        const singular = seletor.dataset.singular || "item";
        const plural = seletor.dataset.plural || "itens";

        const selecaoUnica = inputs.some(
            input => input.type === "radio"
        );

        const desabilitadosPeloLimite = new Set();


        // =====================================
        // ABRIR E FECHAR
        // =====================================

        function fecharSeletor() {

            painel.hidden = true;

            seletor.classList.remove("aberto");

            botao.setAttribute("aria-expanded", "false");

            if (pesquisa) {

                pesquisa.value = "";

                filtrarOpcoes();

            }

        }

        function abrirSeletor() {

            if (botao.disabled) return;

            painel.hidden = false;

            seletor.classList.add("aberto");

            botao.setAttribute("aria-expanded", "true");

            if (pesquisa) {

                pesquisa.focus();

            }

        }

        botao.addEventListener("click", function () {

            if (painel.hidden) {

                abrirSeletor();

            } else {

                fecharSeletor();

            }

        });


        // =====================================
        // PESQUISAR OPÇÕES
        // =====================================

        function filtrarOpcoes() {

            const termo = normalizarTexto(
                pesquisa?.value || ""
            );

            let quantidadeVisivel = 0;

            opcoes.forEach(function (opcao) {

                const texto = normalizarTexto(
                    opcao.textContent
                );

                const corresponde = texto.includes(termo);

                opcao.hidden = !corresponde;

                if (corresponde) {

                    quantidadeVisivel++;

                }

            });

            if (semResultados) {

                semResultados.hidden = quantidadeVisivel > 0;

            }

        }

        if (pesquisa) {

            pesquisa.addEventListener("input", filtrarOpcoes);

            pesquisa.addEventListener("keydown", function (evento) {

                if (evento.key === "Enter") {

                    evento.preventDefault();

                }

            });

        }


        // =====================================
        // EXIBIR ITENS SELECIONADOS
        // =====================================

        function exibirSelecionados(marcados) {

            if (!selecionados) return;

            selecionados.replaceChildren();

            marcados.forEach(function (input) {

                const nome = input.dataset.nome ||
                    input.closest(".seletor-opcao")
                        ?.textContent.trim() ||
                    input.value;

                const item = document.createElement("span");

                item.className = "seletor-item-selecionado";

                const texto = document.createElement("span");

                texto.textContent = nome;

                const remover = document.createElement("button");

                remover.type = "button";

                remover.className = "seletor-remover";

                remover.setAttribute(
                    "aria-label",
                    `Remover ${nome}`
                );

                remover.innerHTML =
                    '<i class="fa-solid fa-xmark"></i>';

                remover.addEventListener("click", function () {

                    input.checked = false;

                    input.dispatchEvent(
                        new Event("change", { bubbles: true })
                    );

                });

                item.append(texto, remover);

                selecionados.appendChild(item);

            });

        }


        // =====================================
        // ATUALIZAR SELEÇÃO
        // =====================================

        function atualizarSelecao() {

            const marcados = inputs.filter(
                input => input.checked
            );

            const quantidade = marcados.length;

            const limiteAtingido = quantidade >= limite;


            // Contador

            if (contador) {

                const feminino =
                    singular === "música" ||
                    singular === "estação";

                const palavra = quantidade === 1
                    ? singular
                    : plural;

                const sufixo = feminino
                    ? quantidade === 1
                        ? "selecionada"
                        : "selecionadas"
                    : quantidade === 1
                        ? "selecionado"
                        : "selecionados";

                contador.textContent =
                    `${quantidade} ${palavra} ${sufixo}`;

            }


            // Botão confirmar

            if (confirmar) {

                confirmar.disabled = quantidade === 0;

            }


            // Limite de seleção

            inputs.forEach(function (input) {

                if (input.type !== "checkbox") return;

                if (limiteAtingido && !input.checked) {

                    if (!input.disabled) {

                        input.disabled = true;

                        desabilitadosPeloLimite.add(input);

                    }

                } else if (desabilitadosPeloLimite.has(input)) {

                    input.disabled = false;

                    desabilitadosPeloLimite.delete(input);

                }

            });


            // Mensagem do limite

            if (limiteMensagem) {

                limiteMensagem.hidden =
                    !Number.isFinite(limite) || selecaoUnica;

                if (Number.isFinite(limite)) {

                    limiteMensagem.textContent =
                        `Selecione até ${limite} ${plural}.`;

                }

            }

            exibirSelecionados(marcados);

        }


        // =====================================
        // EVENTOS DE SELEÇÃO
        // =====================================

        inputs.forEach(function (input) {

            input.addEventListener(
                "change",
                atualizarSelecao
            );

        });

        if (confirmar) {

            confirmar.addEventListener("click", function () {

                fecharSeletor();

                botao.focus();

            });

        }


        // =====================================
        // FECHAR AO CLICAR FORA
        // =====================================

        document.addEventListener("click", function (evento) {

            if (!painel.hidden && !campo.contains(evento.target)) {

                fecharSeletor();

            }

        });


        // =====================================
        // FECHAR COM ESCAPE
        // =====================================

        seletor.addEventListener("keydown", function (evento) {

            if (evento.key === "Escape" && !painel.hidden) {

                evento.preventDefault();

                fecharSeletor();

                botao.focus();

            }

        });


        // =====================================
        // INICIALIZAÇÃO
        // =====================================

        painel.hidden = true;

        botao.setAttribute("aria-expanded", "false");

        seletor.classList.remove("aberto");

        atualizarSelecao();

        filtrarOpcoes();

    });

});