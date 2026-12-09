
document.addEventListener("DOMContentLoaded", function () {
    const selectTipo = document.getElementById("tipo-usuario");

    const camposOuvinte = document.querySelectorAll(".campo-ouvinte");
    const camposAdmin = document.querySelectorAll(".campo-administrador");
    const camposArtista = document.querySelectorAll(".campo-artista");
    const camposAcesso = document.querySelectorAll(".campo-acesso");

    if (!selectTipo) return;

    function atualizarCampos() {
        const tipo = selectTipo.value;

        // E-mail e senha: apenas Ouvinte e Administrador
        camposAcesso.forEach(campo => {
            campo.style.display =
                tipo === "Ouvinte" || tipo === "Administrador"
                    ? "flex"
                    : "none";
        });

        // Campos do ouvinte
        camposOuvinte.forEach(campo => {
            campo.style.display = tipo === "Ouvinte" ? "flex" : "none";
        });

        // Campos do administrador
        camposAdmin.forEach(campo => {
            campo.style.display = tipo === "Administrador" ? "flex" : "none";
        });

        // Campos do artista
        camposArtista.forEach(campo => {
            campo.style.display = tipo === "Artista" ? "flex" : "none";
        });
    }

    atualizarCampos();
    selectTipo.addEventListener("change", atualizarCampos);
});
