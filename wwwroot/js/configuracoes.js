document.addEventListener("DOMContentLoaded", function () {

    // =====================================
    // FORMULÁRIOS DE E-MAIL, SENHA E NOME
    // =====================================

    function configurarFormulario(botaoId, formularioId, cancelarId) {

        const botao = document.getElementById(botaoId);
        const formulario = document.getElementById(formularioId);
        const cancelar = document.getElementById(cancelarId);

        if (!botao || !formulario || !cancelar) return;

        const campos = formulario.querySelectorAll(
            'input:not([type="hidden"])'
        );

        const valoresOriginais = Array.from(campos).map(function (campo) {

            return campo.type === "password" ? "" : campo.value;

        });


        // Estado inicial do formulário

        botao.hidden = !formulario.hidden;

        botao.setAttribute(
            "aria-expanded",
            String(!formulario.hidden)
        );

        botao.setAttribute("aria-controls", formularioId);


        // Abrir formulário

        botao.addEventListener("click", function () {

            botao.hidden = true;
            formulario.hidden = false;

            botao.setAttribute("aria-expanded", "true");

            const primeiroCampo = campos[0];

            if (primeiroCampo) {

                primeiroCampo.focus();

                if (primeiroCampo.type !== "password") {
                    primeiroCampo.select();
                }

            }

        });


        // Cancelar edição

        cancelar.addEventListener("click", function () {

            formulario.hidden = true;
            botao.hidden = false;

            botao.setAttribute("aria-expanded", "false");


            // Restaurar os valores originais

            campos.forEach(function (campo, indice) {

                campo.value = valoresOriginais[indice] ?? "";

                campo.classList.remove("input-validation-error");

                campo.removeAttribute("aria-invalid");

            });


            // Limpar mensagens de erro

            formulario.querySelectorAll(".mensagem-erro")
                .forEach(function (mensagem) {

                    mensagem.textContent = "";

                });


            // Retornar o foco ao botão original

            botao.focus();

        });

    }


    // Formulário de e-mail

    configurarFormulario(
        "botao-alterar-email",
        "formulario-email",
        "cancelar-email"
    );


    // Formulário de senha

    configurarFormulario(
        "botao-alterar-senha",
        "formulario-senha",
        "cancelar-senha"
    );


    // Formulário de nome

    configurarFormulario(
        "botao-alterar-nome",
        "formulario-nome",
        "cancelar-nome"
    );


    // =====================================
    // SELEÇÃO DE IDIOMA
    // =====================================

    const botaoIdioma = document.getElementById("botao-idioma");
    const opcoesIdioma = document.getElementById("opcoes-idioma");
    const idiomaSelecionado = document.getElementById("idioma-selecionado");

    if (botaoIdioma && opcoesIdioma && idiomaSelecionado) {

        const opcoes = opcoesIdioma.querySelectorAll(".opcao-idioma");


        // Abrir ou fechar as opções

        botaoIdioma.addEventListener("click", function () {

            opcoesIdioma.hidden = !opcoesIdioma.hidden;

            botaoIdioma.setAttribute(
                "aria-expanded",
                String(!opcoesIdioma.hidden)
            );

        });


        // Selecionar idioma

        opcoes.forEach(function (opcao) {

            opcao.addEventListener("click", function () {

                idiomaSelecionado.textContent = opcao.dataset.idioma;

                opcoesIdioma.hidden = true;

                botaoIdioma.setAttribute("aria-expanded", "false");

                botaoIdioma.focus();

            });

        });


        // Fechar ao clicar fora

        document.addEventListener("click", function (evento) {

            if (
                !botaoIdioma.contains(evento.target) &&
                !opcoesIdioma.contains(evento.target)
            ) {

                opcoesIdioma.hidden = true;

                botaoIdioma.setAttribute("aria-expanded", "false");

            }

        });

    }


    // =====================================
    // PLANOS PLUS - MUSIC HUB
    // =====================================

    const botaoPlanos = document.getElementById("botao-planos");
    const opcoesPlanos = document.getElementById("opcoes-planos");

    const confirmacaoPlano = document.getElementById("confirmacao-plano");
    const textoConfirmacaoPlano = document.getElementById("texto-confirmacao-plano");

    const confirmarPlano = document.getElementById("confirmar-plano");
    const cancelarPlano = document.getElementById("cancelar-plano");

    const mensagemPlano = document.getElementById("mensagem-plano");

    let planoSelecionado = "";

    if (botaoPlanos && opcoesPlanos) {

        botaoPlanos.setAttribute("aria-controls", "opcoes-planos");

        botaoPlanos.setAttribute(
            "aria-expanded",
            String(!opcoesPlanos.hidden)
        );


        // Abrir ou fechar painel de planos

        botaoPlanos.addEventListener("click", function () {

            opcoesPlanos.hidden = !opcoesPlanos.hidden;

            botaoPlanos.setAttribute(
                "aria-expanded",
                String(!opcoesPlanos.hidden)
            );

            if (opcoesPlanos.hidden) {

                if (confirmacaoPlano) {
                    confirmacaoPlano.hidden = true;
                }

                if (mensagemPlano) {
                    mensagemPlano.hidden = true;
                }

                planoSelecionado = "";

            }

        });


        // Selecionar um plano

        opcoesPlanos
            .querySelectorAll(".botao-selecionar-plano[data-plano]")
            .forEach(function (botao) {

                botao.addEventListener("click", function () {

                    planoSelecionado = botao.dataset.plano;

                    if (textoConfirmacaoPlano && confirmacaoPlano) {

                        textoConfirmacaoPlano.textContent =
                            "Você selecionou o plano " +
                            planoSelecionado +
                            ". Deseja confirmar essa escolha?";

                        confirmacaoPlano.hidden = false;

                    }

                    if (mensagemPlano) {
                        mensagemPlano.hidden = true;
                    }

                });

            });


        // Confirmar plano

        if (confirmarPlano) {

            confirmarPlano.addEventListener("click", function () {

                if (planoSelecionado === "") return;

                if (mensagemPlano) {

                    mensagemPlano.textContent =
                        "Escolha fictícia do " +
                        planoSelecionado +
                        " confirmada com sucesso!";

                    mensagemPlano.hidden = false;

                }

                if (confirmacaoPlano) {
                    confirmacaoPlano.hidden = true;
                }

                planoSelecionado = "";

            });

        }


        // Cancelar seleção do plano

        if (cancelarPlano) {

            cancelarPlano.addEventListener("click", function () {

                if (confirmacaoPlano) {
                    confirmacaoPlano.hidden = true;
                }

                if (mensagemPlano) {
                    mensagemPlano.hidden = true;
                }

                planoSelecionado = "";

            });

        }

    }


    // =====================================
    // PRIVACIDADE E STATUS
    // =====================================

    function configurarSelecao(botaoId, opcoesId, textoId) {

        const botao = document.getElementById(botaoId);
        const menu = document.getElementById(opcoesId);
        const texto = document.getElementById(textoId);

        if (!botao || !menu || !texto) return;


        // Abrir ou fechar menu

        botao.addEventListener("click", function () {

            menu.hidden = !menu.hidden;

            botao.setAttribute(
                "aria-expanded",
                String(!menu.hidden)
            );

        });


        // Selecionar opção

        menu.querySelectorAll(".opcao-personalizar")
            .forEach(function (opcao) {

                opcao.addEventListener("click", function () {

                    texto.textContent = opcao.dataset.valor;

                    menu.hidden = true;

                    botao.setAttribute("aria-expanded", "false");

                    botao.focus();

                });

            });


        // Fechar ao clicar fora

        document.addEventListener("click", function (evento) {

            if (
                !botao.contains(evento.target) &&
                !menu.contains(evento.target)
            ) {

                menu.hidden = true;

                botao.setAttribute("aria-expanded", "false");

            }

        });

    }


    // Seleção de privacidade

    configurarSelecao(
        "botao-privacidade",
        "opcoes-privacidade",
        "privacidade-selecionada"
    );


    // Seleção de status

    configurarSelecao(
        "botao-status",
        "opcoes-status",
        "status-selecionado"
    );

});