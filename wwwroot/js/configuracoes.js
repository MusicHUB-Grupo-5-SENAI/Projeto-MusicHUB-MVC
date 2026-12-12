function iniciarConfiguracoes() {

    const pagina = document.querySelector(".conteudo-principal");

    if (!pagina) return;

    if (!/^\/Configuracoes\//i.test(location.pathname)) return;

    if (pagina.dataset.configuracoesIniciadas === "true") return;

    pagina.dataset.configuracoesIniciadas = "true";

    const controlador = new AbortController();

    const signal = controlador.signal;

    document.addEventListener("musichub:saida", () => {

        controlador.abort();

    }, { once: true });


    // FORMULARIOS DE EMAIL, SENHA E NOME

    function configurarFormulario(botaoId, formularioId, cancelarId) {

        const botao = document.getElementById(botaoId);
        const formulario = document.getElementById(formularioId);
        const cancelar = document.getElementById(cancelarId);

        if (!botao || !formulario || !cancelar) return;

        const campos = formulario.querySelectorAll(
            'input:not([type="hidden"])'
        );

        const valoresOriginais = Array.from(campos).map(campo => {

            return campo.type === "password" ? "" : campo.value;

        });

        botao.hidden = !formulario.hidden;

        botao.setAttribute(
            "aria-expanded",
            String(!formulario.hidden)
        );

        botao.setAttribute("aria-controls", formularioId);


        // Abrir formulario

        botao.addEventListener("click", () => {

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

        }, { signal });


        // Cancelar edicao

        cancelar.addEventListener("click", () => {

            formulario.hidden = true;
            botao.hidden = false;

            botao.setAttribute("aria-expanded", "false");

            campos.forEach((campo, indice) => {

                campo.value = valoresOriginais[indice] ?? "";

                campo.classList.remove("input-validation-error");

                campo.removeAttribute("aria-invalid");

            });

            formulario.querySelectorAll(".mensagem-erro")
                .forEach(mensagem => {

                    mensagem.textContent = "";

                });

            botao.focus();

        }, { signal });
    }


    configurarFormulario(
        "botao-alterar-email",
        "formulario-email",
        "cancelar-email"
    );

    configurarFormulario(
        "botao-alterar-senha",
        "formulario-senha",
        "cancelar-senha"
    );

    configurarFormulario(
        "botao-alterar-nome",
        "formulario-nome",
        "cancelar-nome"
    );


    // SELECAO DE IDIOMA

    const botaoIdioma = document.getElementById("botao-idioma");
    const opcoesIdioma = document.getElementById("opcoes-idioma");
    const idiomaSelecionado = document.getElementById("idioma-selecionado");

    if (botaoIdioma && opcoesIdioma && idiomaSelecionado) {

        const opcoes = opcoesIdioma.querySelectorAll(".opcao-idioma");

        botaoIdioma.addEventListener("click", () => {

            opcoesIdioma.hidden = !opcoesIdioma.hidden;

            botaoIdioma.setAttribute(
                "aria-expanded",
                String(!opcoesIdioma.hidden)
            );

        }, { signal });

        opcoes.forEach(opcao => {

            opcao.addEventListener("click", () => {

                idiomaSelecionado.textContent = opcao.dataset.idioma;

                opcoesIdioma.hidden = true;

                botaoIdioma.setAttribute("aria-expanded", "false");

                botaoIdioma.focus();

            }, { signal });

        });

        document.addEventListener("click", evento => {

            if (
                !botaoIdioma.contains(evento.target) &&
                !opcoesIdioma.contains(evento.target)
            ) {

                opcoesIdioma.hidden = true;

                botaoIdioma.setAttribute("aria-expanded", "false");
            }

        }, { signal });
    }


    // PLANOS PLUS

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


        // Abrir ou fechar planos

        botaoPlanos.addEventListener("click", () => {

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

        }, { signal });


        // Selecionar plano

        opcoesPlanos
            .querySelectorAll(".botao-selecionar-plano[data-plano]")
            .forEach(botao => {

                botao.addEventListener("click", () => {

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

                }, { signal });

            });


        // Confirmar plano

        if (confirmarPlano) {

            confirmarPlano.addEventListener("click", () => {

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

            }, { signal });
        }


        // Cancelar plano

        if (cancelarPlano) {

            cancelarPlano.addEventListener("click", () => {

                if (confirmacaoPlano) {

                    confirmacaoPlano.hidden = true;
                }

                if (mensagemPlano) {

                    mensagemPlano.hidden = true;
                }

                planoSelecionado = "";

            }, { signal });
        }
    }


    // PRIVACIDADE E STATUS

    function configurarSelecao(botaoId, opcoesId, textoId) {

        const botao = document.getElementById(botaoId);
        const menu = document.getElementById(opcoesId);
        const texto = document.getElementById(textoId);

        if (!botao || !menu || !texto) return;


        // Abrir ou fechar menu

        botao.addEventListener("click", () => {

            menu.hidden = !menu.hidden;

            botao.setAttribute(
                "aria-expanded",
                String(!menu.hidden)
            );

        }, { signal });


        // Selecionar opcao

        menu.querySelectorAll(".opcao-personalizar")
            .forEach(opcao => {

                opcao.addEventListener("click", () => {

                    texto.textContent = opcao.dataset.valor;

                    menu.hidden = true;

                    botao.setAttribute("aria-expanded", "false");

                    botao.focus();

                }, { signal });

            });


        // Fechar ao clicar fora

        document.addEventListener("click", evento => {

            if (
                !botao.contains(evento.target) &&
                !menu.contains(evento.target)
            ) {

                menu.hidden = true;

                botao.setAttribute("aria-expanded", "false");
            }

        }, { signal });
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
}

document.addEventListener(
    "DOMContentLoaded", iniciarConfiguracoes
);

document.addEventListener(
    "musichub:navegacao", iniciarConfiguracoes
);