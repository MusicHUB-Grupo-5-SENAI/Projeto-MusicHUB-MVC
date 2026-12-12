document.addEventListener("DOMContentLoaded", function () {

    const seletorGeneros = document.getElementById(
        "seletor-generos-estacao"
    );

    if (!seletorGeneros) return;


    // =====================================
    // ELEMENTOS DO SELETOR
    // =====================================

    const generos = Array.from(
        seletorGeneros.querySelectorAll(
            'input[name="GenerosSelecionados"]'
        )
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
    // EVENTOS
    // =====================================

    seletorGeneros.addEventListener(
        "change",
        atualizarLimiteGeneros
    );


    // Atualizar também ao remover um gênero
    // pelo botão dos itens selecionados

    const campoGeneros = seletorGeneros.closest(
        ".campo-formulario"
    );

    campoGeneros?.addEventListener("click", function () {

        queueMicrotask(atualizarLimiteGeneros);

    });


    // =====================================
    // INICIALIZAÇÃO
    // =====================================

    atualizarLimiteGeneros();

});