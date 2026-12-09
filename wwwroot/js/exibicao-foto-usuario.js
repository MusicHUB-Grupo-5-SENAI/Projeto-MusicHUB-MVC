
document.addEventListener("DOMContentLoaded", function () {
    const inputFoto = document.getElementById("foto");
    const campoFoto = document.getElementById("campo-foto");

    if (!inputFoto || !campoFoto) return;

    const conteudoOriginal = campoFoto.innerHTML;

    inputFoto.addEventListener("change", function () {
        const arquivo = this.files[0];

        if (!arquivo) {
            campoFoto.innerHTML = conteudoOriginal;
            return;
        }

        const formatosPermitidos = [
            "image/jpeg",
            "image/png",
            "image/webp"
        ];

        if (!formatosPermitidos.includes(arquivo.type)) {
            alert("Selecione uma imagem JPG, PNG ou WEBP.");
            this.value = "";
            campoFoto.innerHTML = conteudoOriginal;
            return;
        }

        const leitor = new FileReader();

        leitor.onload = function (e) {
            campoFoto.innerHTML = `
                <img
                    src="${e.target.result}"
                    class="foto-atual"
                    alt="Pré-visualização da foto do usuário">
            `;
        };

        leitor.readAsDataURL(arquivo);
    });
});
