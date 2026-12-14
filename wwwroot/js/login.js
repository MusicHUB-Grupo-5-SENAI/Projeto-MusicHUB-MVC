const campoSenha = document.getElementById("senha")
const btnSenha = document.querySelector("#mostrar-senha")

// Risco diagonal desenhado por cima do olho (comprimento da linha 2,2 -> 22,22)
const TAMANHO_RISCO = 28.3
const risco = document.createElementNS("http://www.w3.org/2000/svg", "path")

risco.setAttribute("d", "m2 2 20 20")
risco.style.strokeDasharray = TAMANHO_RISCO
risco.style.strokeDashoffset = TAMANHO_RISCO
risco.style.transition = "stroke-dashoffset 0.3s ease"
btnSenha.querySelector("svg").appendChild(risco)

btnSenha.addEventListener("click", function () {
    campoSenha.type = campoSenha.type == "password" ? "text" : "password"

    // Senha visível -> olho riscado | Senha oculta -> olho aberto
    const visivel = campoSenha.type == "text"

    risco.style.strokeDashoffset = visivel ? 0 : TAMANHO_RISCO
    btnSenha.setAttribute("aria-label", visivel ? "Ocultar senha" : "Mostrar senha")
})