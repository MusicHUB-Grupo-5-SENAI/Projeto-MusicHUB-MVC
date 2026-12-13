//* Pega as classes de cada tag do HTML.
const div = document.querySelector('.busca')
const input = document.querySelector('.input-busca')
const lista = document.querySelector('.lista-busca')

const url = div.dataset.url;

const secoes = [
    { chave: 'artistas', titulo: 'Artistas', texto: i => i.nome },
    { chave: 'musicas', titulo: 'Musicas', texto: i => i.nomeMusica },
    { chave: 'albuns', titulo: 'Albuns', texto: i => i.tituloAlbum },
    { chave: 'estacoes', titulo: 'Estações', texto: i => i.nomeEstacao },
    { chave: 'playlists', titulo: 'Playlists', texto: i => i.nomePlaylist },
]

let timer

console.log(url)

input.addEventListener('input', function () {
    clearTimeout(timer);
    const texto = input.value.trim();

    if (texto.length < 2) {
        lista.hidden = true;
        return;
    }

    timer = setTimeout(async () => {
        const resposta = await fetch(url + '?texto=' + encodeURIComponent(texto)); //* Monta a URL pronta para a requisição, fetch pede dados ao servidos
        const dados = await resposta.json(); //* await -> faz com que uma função seja realizada por vez, primeiro ele faz o fetch, depois o json etc...
        renderizar(dados);

    }, 250);
})

function renderizar(dados) {

}