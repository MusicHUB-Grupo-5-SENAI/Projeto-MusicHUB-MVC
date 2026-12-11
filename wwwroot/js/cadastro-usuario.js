document.addEventListener("DOMContentLoaded", function () {

    const seletor = document.getElementById("seletor-tipo-usuario");

    if (!seletor) return;

    const botao = seletor.querySelector(".seletor-botao");
    const painel = seletor.querySelector(".seletor-painel");

    const textoTipo = document.getElementById("texto-tipo-usuario");

    const tiposUsuario = seletor.querySelectorAll(
        'input[name="TipoUsuario"]'
    );

    const formulario = seletor.closest("form");

    const camposOuvinte = formulario.querySelectorAll(".campo-ouvinte");
    const camposAdmin = formulario.querySelectorAll(".campo-administrador");
    const camposAcesso = formulario.querySelectorAll(".campo-acesso");


    // =====================================
    // EXIBIR OU OCULTAR CAMPOS
    // =====================================

    function configurarCampos(campos, visivel) {

        campos.forEach(function (campo) {

            campo.style.display = visivel ? "flex" : "none";

            campo.querySelectorAll("input").forEach(function (input) {

                input.disabled = !visivel;

            });

        });

    }


    // =====================================
    // ATUALIZAR TIPO DE USUÁRIO
    // =====================================

    function atualizarCampos() {

        const selecionado = seletor.querySelector(
            'input[name="TipoUsuario"]:checked'
        );

        const tipo = selecionado?.value || "";

        const ouvinte = tipo === "Ouvinte";
        const administrador = tipo === "Administrador";

        configurarCampos(
            camposAcesso,
            ouvinte || administrador
        );

        configurarCampos(camposOuvinte, ouvinte);

        configurarCampos(camposAdmin, administrador);

        textoTipo.textContent =
            tipo || "Selecione o tipo de usuário";

        textoTipo.style.color = tipo
            ? "var(--texto-principal)"
            : "#AAB7C4";

    }


    // =====================================
    // FECHAR APÓS SELECIONAR
    // =====================================

    function fecharSeletor() {

        painel.hidden = true;

        seletor.classList.remove("aberto");

        botao.setAttribute("aria-expanded", "false");

        botao.focus();

    }


    // =====================================
    // ALTERAÇÃO DO TIPO DE USUÁRIO
    // =====================================

    tiposUsuario.forEach(function (input) {

        input.addEventListener("change", function () {

            atualizarCampos();

            fecharSeletor();

        });

    });


    // =====================================
    // INICIALIZAÇÃO
    // =====================================

    atualizarCampos();

});