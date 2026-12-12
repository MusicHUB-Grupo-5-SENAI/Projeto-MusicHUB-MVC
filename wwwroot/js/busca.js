//* Pega as classes de cada tag do HTML.
const div = document.querySelector('.busca')
const input = document.querySelector('.input-busca')
const lista = document.querySelector('.lista-busca')

const url = div.dataset.url;

let timer

console.log(url)

input.addEventListener('input', function () {
    clearTimeout(timer);
    const texto = input.value.trim();

    if (texto.length < 2) {
        lista.hidden = true;
        return;
    }

    timer = setTimeout(() => {
        console.log(texto)
    }, 250);
})