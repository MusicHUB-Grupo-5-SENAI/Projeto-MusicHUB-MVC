document.addEventListener("DOMContentLoaded", function () {
    const inputFoto = document.getElementById("foto");
    const campoFoto = document.getElementById("campo-foto");

    // A página pode não possuir um campo de foto.
    if (!inputFoto || !campoFoto) return;

    const conteudoOriginal = campoFoto.innerHTML;
    const formatosPermitidos = ["image/jpeg", "image/png", "image/webp"];
    const tamanhoMaximo = 5 * 1024 * 1024; // 5 MB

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

        if (arquivo.size > tamanhoMaximo) {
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
});
