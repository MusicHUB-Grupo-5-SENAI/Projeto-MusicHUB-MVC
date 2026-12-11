
document.addEventListener("DOMContentLoaded", function () {
    const inputFoto = document.getElementById("foto");
    const campoFoto = document.getElementById("campo-foto");
    const formularioFoto = document.getElementById("formulario-foto");
    const botaoEditarFoto = document.getElementById("botao-editar-foto");
    const botaoCancelarFoto = document.getElementById("cancelar-foto");

    if (
        !inputFoto ||
        !campoFoto ||
        !formularioFoto ||
        !botaoEditarFoto ||
        !botaoCancelarFoto
    ) {
        return;
    }

    botaoEditarFoto.addEventListener("click", function () {
        campoFoto.hidden = false;
        formularioFoto.hidden = false;

        campoFoto.innerHTML = `
            <div class="mensagem-pre-visualizacao">
                Pré-visualização da foto
            </div>
        `;

        botaoEditarFoto.hidden = true;

        inputFoto.click();
    });

    inputFoto.addEventListener("change", function () {
        const arquivo = this.files[0];

        if (!arquivo) {
            return;
        }

        const formatosPermitidos = [
            "image/jpeg",
            "image/png",
            "image/webp"
        ];

        if (!formatosPermitidos.includes(arquivo.type)) {
            alert("Selecione uma imagem JPG, PNG ou WEBP.");
            resetarFoto();
            return;
        }

        if (arquivo.size > 5 * 1024 * 1024) {
            alert("A imagem deve ter no máximo 5 MB.");
            resetarFoto();
            return;
        }

        const leitor = new FileReader();

        leitor.onload = function (evento) {
            campoFoto.innerHTML = `
                <img
                    src="${evento.target.result}"
                    class="foto-atual"
                    alt="Pré-visualização da nova foto">
            `;
        };

        leitor.onerror = function () {
            alert("Não foi possível carregar a imagem.");
            resetarFoto();
        };

        leitor.readAsDataURL(arquivo);
    });

    botaoCancelarFoto.addEventListener("click", function () {
        resetarFoto();
    });

    function resetarFoto() {
        inputFoto.value = "";
        campoFoto.innerHTML = "";
        campoFoto.hidden = true;
        formularioFoto.hidden = true;
        botaoEditarFoto.hidden = false;
    }
});
