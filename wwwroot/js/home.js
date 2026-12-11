function iniciarHome() {

    const sino = document.querySelector(".sino");

    if (sino && sino.dataset.iniciado !== "true") {

        sino.dataset.iniciado = "true";

        sino.addEventListener("click", () => {
            sino.classList.toggle("ativo");
        });
    }

    const slides = document.querySelectorAll(".banner-slide");

    const anterior = document.querySelector(".banner-seta.esquerda");
    const proximo = document.querySelector(".banner-seta.direita");

    const titulo = document.querySelector(".banner-titulo");

    const internoEsq = document.querySelector(".banner-lateral.interno-esq");
    const internoDir = document.querySelector(".banner-lateral.interno-dir");

    const externoEsq = document.querySelector(".banner-lateral.externo-esq");
    const externoDir = document.querySelector(".banner-lateral.externo-dir");

    if (!slides.length || !anterior || !proximo || !titulo) return;

    if (anterior.dataset.iniciado === "true") return;

    anterior.dataset.iniciado = "true";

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

    function iniciarAutomatico() {

        clearInterval(intervalo);

        intervalo = setInterval(() => {

            if (!slides[0].isConnected) {

                clearInterval(intervalo);
                return;
            }

            avancar();

        }, 5000);
    }

    anterior.addEventListener("click", () => {

        indiceAtual = buscarIndice(indiceAtual - 1);

        atualizarCarrossel();

        iniciarAutomatico();
    });

    proximo.addEventListener("click", () => {

        avancar();

        iniciarAutomatico();
    });

    document.addEventListener("musichub:saida", () => {

        clearInterval(intervalo);

    }, { once: true });

    atualizarCarrossel();

    iniciarAutomatico();
}

document.addEventListener("DOMContentLoaded", iniciarHome);

document.addEventListener("musichub:navegacao", iniciarHome);