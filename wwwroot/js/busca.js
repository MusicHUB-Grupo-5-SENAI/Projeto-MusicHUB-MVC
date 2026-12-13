//* Pega as classes de cada tag do HTML.
const div = document.querySelector('.busca')
const input = document.querySelector('.input-busca')
const lista = document.querySelector('.lista-busca')

const url = div.dataset.url;

const secoes = [
    { chave: 'artistas', titulo: 'Artistas', texto: i => i.nome, url: i => '/Artista/Index/' + i.idArtista },
    { chave: 'musicas', titulo: 'Músicas', texto: i => i.nomeMusica, url: i => '/Musica/Index/' + i.idMusica },
    { chave: 'albuns', titulo: 'Álbuns', texto: i => i.tituloAlbum, url: i => '/Albuns/Index/' + i.idAlbum },
    { chave: 'estacoes', titulo: 'Estações', texto: i => i.nomeEstacao, url: i => '/Estacoes/Index/' + i.idEstacao },
    { chave: 'playlists', titulo: 'Playlists', texto: i => i.nomePlaylist, url: i => '/Playlist/Index/' + i.idPlaylist },
]

let timer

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
    lista.innerHTML = '';
    for (const secao of secoes) {
        const itens = dados[secao.chave] ?? [];

        if (itens.length === 0) {
            continue
        }

        const titulo = document.createElement('li') //* Cria o titulo dos resultados da pesquisa
        titulo.classList.add('titulo-secao')
        titulo.textContent = secao.titulo
        lista.appendChild(titulo)

        for (const item of itens) { //* Adiciona os resultados abaixo do titulo
            const linha = document.createElement('li')
            linha.classList.add('item-busca')

            const link = document.createElement('a')
            link.href = secao.url(item)
            link.textContent = secao.texto(item)

            lista.append(link)
            lista.appendChild(linha)
        }
    }

    if (lista.children.length === 0) { //* Caso não tenha nenhum resultado
        const nenhumResultado = document.createElement('li')
        nenhumResultado.classList.add('sem-resultado')
        nenhumResultado.textContent = "Nenhum resultado encontrado"
        lista.appendChild(nenhumResultado)
    }

    lista.hidden = false;
}

document.addEventListener('click', function (evento) { //* Faz com que ao clicar fora da barra de pesquisa ele esconda o quadrado
    if (!div.contains(evento.target)) {
        lista.hidden = true;
    }
});

input.addEventListener('focus', function () { //* Se você tiver escrito algo e fechado a barra de pesquisa ele abre ela novamente ao clicar caso ainda tenha algo escrito
    if (lista.children.length > 0 && input.value.trim().length >= 2) {
        lista.hidden = false;
    }
});