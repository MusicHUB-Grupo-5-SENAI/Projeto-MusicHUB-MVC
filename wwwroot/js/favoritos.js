const botoes = document.querySelectorAll(".btn-favorito");

botoes.forEach(botao => {
    botao.addEventListener("click", async () => {

        const id = botao.dataset.id;
        const url = botao.dataset.url;
        const parametro = botao.dataset.parametro;

        const token = document.querySelector(
            'input[name="__RequestVerificationToken"]'
        ).value;

        botao.disabled = true;

        try {
            const resposta = await fetch(url, {
                method: "POST",
                headers: {
                    "Content-Type": "application/x-www-form-urlencoded",
                    "RequestVerificationToken": token
                },
                body: new URLSearchParams({
                    [parametro]: id
                })
            });

            if (!resposta.ok) {
                throw new Error("Erro ao alterar favorito");
            }

            const dados = await resposta.json();

            botao.classList.toggle("favoritado", dados.favoritada);

            if (botao.dataset.tipo === "artista") {

                botao.textContent = dados.favoritada
                    ? "Inscrito"
                    : "Inscrever-se";

                const totalInscritos = document.querySelector("#total-inscritos");

                if (totalInscritos) {
                    totalInscritos.textContent = dados.totalInscritos + " Inscritos";
                }

            } else {

                const icone = botao.querySelector("i");

                if (icone) {
                    icone.classList.toggle("fa-solid", dados.favoritada);
                    icone.classList.toggle("fa-regular", !dados.favoritada);
                }

                botao.title = dados.favoritada
                    ? "Remover dos favoritos"
                    : "Adicionar aos favoritos";
            }

            if (!dados.favoritada && botao.dataset.removerCard === "true") {

                botao.closest(
                    ".musica-item, .artista-item, .albun-item, .estacao-item"
                )?.remove();

            }

        } catch (erro) {

            console.error(erro);
            alert("Não foi possível alterar o favorito.");

        } finally {

            botao.disabled = false;

        }
    });
});