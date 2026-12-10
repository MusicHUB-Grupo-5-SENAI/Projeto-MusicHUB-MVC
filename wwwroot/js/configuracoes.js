
document.addEventListener("DOMContentLoaded", function () {

    // =====================================
    // FORMULÁRIOS DE E-MAIL, SENHA E NOME
    // =====================================

    function configurarFormulario(botaoId, formularioId, cancelarId) {

        const botao = document.getElementById(botaoId);
        const formulario = document.getElementById(formularioId);
        const cancelar = document.getElementById(cancelarId);

        if (!botao || !formulario || !cancelar) return;

        const campos = formulario.querySelectorAll("input");

        const valoresOriginais = Array.from(campos).map(campo => campo.value);

        botao.addEventListener("click", function () {

            formulario.hidden = !formulario.hidden;

            if (!formulario.hidden) {

                const primeiroCampo = formulario.querySelector("input");

                if (primeiroCampo) {
                    primeiroCampo.focus();
                    primeiroCampo.select();
                }

            }

        });

        cancelar.addEventListener("click", function () {

            formulario.hidden = true;

            formulario.querySelectorAll("input").forEach(function (campo, indice) {
                campo.value = valoresOriginais[indice] ?? "";
            });

            formulario.querySelectorAll(".mensagem-erro").forEach(function (mensagem) {
                mensagem.textContent = "";
            });

        });

    }

    configurarFormulario("botao-alterar-email", "formulario-email", "cancelar-email");

    configurarFormulario("botao-alterar-senha", "formulario-senha", "cancelar-senha");

    configurarFormulario("botao-alterar-nome", "formulario-nome", "cancelar-nome");


    // =====================================
    // FOTO DE PERFIL
    // =====================================

    const botaoEditarFoto = document.getElementById("botao-editar-foto");
    const formularioFoto = document.getElementById("formulario-foto");
    const inputFoto = document.getElementById("foto");
    const cancelarFoto = document.getElementById("cancelar-foto");

    if (botaoEditarFoto && formularioFoto && inputFoto && cancelarFoto) {

        botaoEditarFoto.addEventListener("click", function () {

            formularioFoto.hidden = false;

            inputFoto.click();

        });

        cancelarFoto.addEventListener("click", function () {

            inputFoto.value = "";

            inputFoto.dispatchEvent(new Event("change"));

            formularioFoto.hidden = true;

        });

    }


    // =====================================
    // SELEÇÃO DE IDIOMA
    // =====================================

    const botaoIdioma = document.getElementById("botao-idioma");
    const opcoesIdioma = document.getElementById("opcoes-idioma");
    const idiomaSelecionado = document.getElementById("idioma-selecionado");

    const opcoes = document.querySelectorAll(".opcao-idioma");

    if (botaoIdioma && opcoesIdioma && idiomaSelecionado) {

        botaoIdioma.addEventListener("click", function () {

            opcoesIdioma.hidden = !opcoesIdioma.hidden;

            botaoIdioma.setAttribute(
                "aria-expanded",
                String(!opcoesIdioma.hidden)
            );

        });

        opcoes.forEach(function (opcao) {

            opcao.addEventListener("click", function () {

                idiomaSelecionado.textContent = opcao.dataset.idioma;

                opcoesIdioma.hidden = true;

                botaoIdioma.setAttribute("aria-expanded", "false");

            });

        });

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

        botaoPlanos.addEventListener("click", function () {

            opcoesPlanos.hidden = !opcoesPlanos.hidden;

            if (opcoesPlanos.hidden && confirmacaoPlano) {
                confirmacaoPlano.hidden = true;
            }

        });

        document.querySelectorAll(".botao-selecionar-plano[data-plano]")
            .forEach(function (botao) {

                botao.addEventListener("click", function () {

                    planoSelecionado = botao.dataset.plano;

                    if (textoConfirmacaoPlano && confirmacaoPlano) {

                        textoConfirmacaoPlano.textContent =
                            "Você selecionou o plano " + planoSelecionado +
                            ". Deseja confirmar essa escolha?";

                        confirmacaoPlano.hidden = false;
                    }

                    if (mensagemPlano) {
                        mensagemPlano.hidden = true;
                    }

                });

            });

        if (confirmarPlano) {

            confirmarPlano.addEventListener("click", function () {

                if (planoSelecionado === "") return;

                if (mensagemPlano) {

                    mensagemPlano.textContent =
                        "Escolha fictícia do " + planoSelecionado +
                        " confirmada com sucesso!";

                    mensagemPlano.hidden = false;
                }

                if (confirmacaoPlano) {
                    confirmacaoPlano.hidden = true;
                }

                planoSelecionado = "";

            });

        }

        if (cancelarPlano) {

            cancelarPlano.addEventListener("click", function () {

                if (confirmacaoPlano) {
                    confirmacaoPlano.hidden = true;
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

        botao.addEventListener("click", function () {

            menu.hidden = !menu.hidden;

            botao.setAttribute(
                "aria-expanded",
                String(!menu.hidden)
            );

        });

        menu.querySelectorAll(".opcao-personalizar").forEach(function (opcao) {

            opcao.addEventListener("click", function () {

                texto.textContent = opcao.dataset.valor;

                menu.hidden = true;

                botao.setAttribute("aria-expanded", "false");

            });

        });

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

    configurarSelecao(
        "botao-privacidade",
        "opcoes-privacidade",
        "privacidade-selecionada"
    );

    configurarSelecao(
        "botao-status",
        "opcoes-status",
        "status-selecionado"
    );

});
