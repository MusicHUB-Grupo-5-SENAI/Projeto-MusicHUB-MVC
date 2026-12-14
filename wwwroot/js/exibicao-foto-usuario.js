function iniciarExibicaoFoto() {

    const inputFoto = document.getElementById("foto");

    const campoFoto = document.getElementById("campo-foto");

    if (!inputFoto || !campoFoto) return;

    if (inputFoto.dataset.iniciado === "true") return;

    inputFoto.dataset.iniciado = "true";

    const conteudoOriginal = campoFoto.innerHTML;

    const formatosPermitidos = [
        "image/jpeg",
        "image/png",
        "image/webp"
    ];

    inputFoto.addEventListener("change", function () {

        const arquivo = this.files[0];

        if (!arquivo) {

            campoFoto.innerHTML = conteudoOriginal;
            return;
        }

        if (!formatosPermitidos.includes(arquivo.type)) {

            alert("Selecione uma imagem JPG, PNG ou WEBP.");

            this.value = "";

            campoFoto.innerHTML = conteudoOriginal;

            return;
        }

        if (arquivo.size > 5 * 1024 * 1024) {

            alert("A imagem deve ter no máximo 5 MB.");

            this.value = "";

            campoFoto.innerHTML = conteudoOriginal;

            return;
        }

        const leitor = new FileReader();

        leitor.onload = function (evento) {

            campoFoto.innerHTML = `
                <img
                    src="${evento.target.result}"
                    class="foto-atual"
                    alt="Pré-visualização da foto">
            `;
        };

        leitor.onerror = function () {

            alert("Não foi possível carregar a imagem.");

            inputFoto.value = "";

            campoFoto.innerHTML = conteudoOriginal;
        };

        leitor.readAsDataURL(arquivo);

    });
}

document.addEventListener(
    "DOMContentLoaded", iniciarExibicaoFoto
);

document.addEventListener(
    "musichub:navegacao", iniciarExibicaoFoto
);