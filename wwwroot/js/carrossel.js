document.addEventListener("DOMContentLoaded", () => {

    const carrosseis = document.querySelectorAll(".carrossel");

    carrosseis.forEach(carrossel => {

        const lista = carrossel.querySelector(".carrossel-lista");
        const controles = carrossel.querySelector(".carrossel-controles");
        const anterior = carrossel.querySelector(".carrossel-seta.anterior");
        const proximo = carrossel.querySelector(".carrossel-seta.proximo");

        if (!lista || !controles || !anterior || !proximo) {
            return;
        }

        function calcularLargura() {

            const gap = parseFloat(
                getComputedStyle(lista).columnGap
            ) || 0;

            return (lista.clientWidth + gap) / 4;
        }

        function atualizarSetas() {

            const totalCards = lista.children.length;
            const limite = Math.max(0, lista.scrollWidth - lista.clientWidth);

            const largura = calcularLargura();

            const posicaoAtual = largura > 0
                ? Math.round(lista.scrollLeft / largura)
                : 0;

            controles.hidden = totalCards <= 4;

            anterior.disabled = posicaoAtual <= 0;

            proximo.disabled = lista.scrollLeft >= limite - 2;
        }

        function moverCarrossel(direcao) {

            const largura = calcularLargura();

            if (largura <= 0) {
                return;
            }

            const posicaoAtual = Math.round(
                lista.scrollLeft / largura
            );

            const limite = Math.max(
                0, lista.scrollWidth - lista.clientWidth
            );

            const destino = Math.max(
                0,
                Math.min(
                    limite,
                    (posicaoAtual + direcao) * largura
                )
            );

            lista.scrollTo({
                left: destino,
                behavior: "smooth"
            });
        }

        anterior.addEventListener("click", () => {
            moverCarrossel(-1);
        });

        proximo.addEventListener("click", () => {
            moverCarrossel(1);
        });

        lista.addEventListener("scroll", atualizarSetas);

        window.addEventListener("resize", atualizarSetas);

        window.addEventListener("load", atualizarSetas);

        const observador = new MutationObserver(() => {

            if (lista.children.length <= 4) {

                lista.scrollTo({
                    left: 0,
                    behavior: "instant"
                });
            }

            atualizarSetas();
        });

        observador.observe(lista, {
            childList: true
        });

        atualizarSetas();

    });

});