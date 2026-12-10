
document.addEventListener("DOMContentLoaded", function () {
    const selectCadastro = document.getElementById("tipo-cadastro");

    if (!selectCadastro) return;

    const rotas = {
        artista: "/Artista/Cadastrar",
        album: "/Album/Cadastrar",
        estacao: "/Estacoes/Cadastrar",
        musica: "/Musica/Cadastrar"
    };

    selectCadastro.addEventListener("change", function () {
        const tipoSelecionado = this.value;

        if (!tipoSelecionado) return;

        const rota = rotas[tipoSelecionado];

        if (rota) {
            window.location.href = rota;
        }
    });
});
