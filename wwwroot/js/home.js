document.addEventListener("DOMContentLoaded", () => {

    // Notificações

    const sino = document.querySelector(".sino");

    if (sino) {
        sino.addEventListener("click", () => {
            sino.classList.toggle("ativo");
        });
    }

    // Carrossel principal

    const slides = document.querySelectorAll(".banner-slide");

    const anterior = document.querySelector(".banner-seta.esquerda");
    const proximo = document.querySelector(".banner-seta.direita");

    const titulo = document.querySelector(".banner-titulo");

    const internoEsq = document.querySelector(".banner-lateral.interno-esq");
    const internoDir = document.querySelector(".banner-lateral.interno-dir");

    const externoEsq = document.querySelector(".banner-lateral.externo-esq");
    const externoDir = document.querySelector(".banner-lateral.externo-dir");

    if (!slides.length || !anterior || !proximo || !titulo) {
        return;
    }

    let indiceAtual = 0;
    let intervalo;

    function buscarIndice(indice) {
        return (indice % slides.length + slides.length) % slides.length;
    }

    function buscarImagem(indice) {

        const slide = slides[buscarIndice(indice)];

        return slide.querySelector("img").src;
    }

    function atualizarCarrossel() {

        slides.forEach((slide, indice) => {

            slide.classList.toggle("ativo", indice === indiceAtual);

        });

        titulo.textContent = slides[indiceAtual].dataset.titulo;

        internoEsq.style.backgroundImage =
            `url("${buscarImagem(indiceAtual - 1)}")`;

        internoDir.style.backgroundImage =
            `url("${buscarImagem(indiceAtual + 1)}")`;

        externoEsq.style.backgroundImage =
            `url("${buscarImagem(indiceAtual - 2)}")`;

        externoDir.style.backgroundImage =
            `url("${buscarImagem(indiceAtual + 2)}")`;
    }

    function avancar() {

        indiceAtual = buscarIndice(indiceAtual + 1);

        atualizarCarrossel();
    }

    // Reprodução automática

    function iniciarAutomatico() {

        clearInterval(intervalo);

        intervalo = setInterval(avancar, 5000);
    }

    // Seta anterior

    anterior.addEventListener("click", () => {

        indiceAtual = buscarIndice(indiceAtual - 1);

        atualizarCarrossel();

        iniciarAutomatico();

    });

    // Seta próxima

    proximo.addEventListener("click", () => {

        avancar();

        iniciarAutomatico();

    });

    atualizarCarrossel();

    iniciarAutomatico();

});