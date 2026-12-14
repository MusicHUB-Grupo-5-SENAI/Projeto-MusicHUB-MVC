document.addEventListener("DOMContentLoaded", () => {
    const secoes = [
        ["artistas", "Artistas", "nome", "Artista", "idArtista"],
        ["musicas", "Músicas", "nomeMusica", "Musica", "idMusica"],
        ["albuns", "Álbuns", "tituloAlbum", "Album", "idAlbum"],
        ["estacoes", "Estações", "nomeEstacao", "Estacoes", "idEstacao"],
        ["playlists", "Playlists", "nomePlaylist", "Playlist", "idPlaylist"]
    ];
    let timer, requisicao;
    function fechar() {
        clearTimeout(timer);
        requisicao?.abort();
        document.querySelectorAll(".lista-busca").forEach(l => l.hidden = true);
    }
    function mensagem(lista, texto) {
        const li = document.createElement("li");
        li.className = "sem-resultado";
        li.textContent = texto;
        lista.replaceChildren(li);
        lista.hidden = false;
    }
    document.addEventListener("input", evento => {
        const input = evento.target.closest(".input-busca");
        if (!input) return;
        fechar();
        const div = input.closest(".busca");
        const lista = div.querySelector(".lista-busca");
        const texto = input.value.trim();
        if (texto.length < 2) return;
        timer = setTimeout(async () => {
            const controle = new AbortController();
            requisicao = controle;
            mensagem(lista, "Buscando...");
            try {
                const url = new URL(div.dataset.url, location.origin);
                url.searchParams.set("texto", texto);
                const resposta = await fetch(url, { signal: controle.signal });
                if (!resposta.ok) throw new Error("Falha na busca");
                const dados = await resposta.json();
                if (controle.signal.aborted || !div.isConnected) return;
                lista.replaceChildren();
                for (const [chave, titulo, nome, rota, id] of secoes) {
                    const itens = dados[chave] || [];
                    if (!itens.length) continue;
                    const cab = document.createElement("li");
                    cab.className = "titulo-secao";
                    cab.textContent = titulo;
                    lista.append(cab);
                    for (const item of itens) {
                        const li = document.createElement("li");
                        li.className = "item-busca";
                        const a = document.createElement("a");
                        a.href = `/${rota}/Index/${item[id]}`;
                        const img = document.createElement("img");
                        img.alt = "";
                        img.className = chave === "artistas" ? "busca-foto artista" : "busca-foto";
                        const caminho = (item.imagem || "").replace(/^~?\//, "");
                        if (caminho) img.src = "/" + (caminho.includes("/") ? caminho : "imgs/" + caminho);
                        else img.hidden = true;
                        img.addEventListener("error", () => img.hidden = true);
                        const bloco = document.createElement("span");
                        const forte = document.createElement("strong");
                        forte.textContent = item[nome];
                        bloco.append(forte);
                        if (item.artistas?.length) {
                            const sub = document.createElement("small");
                            sub.textContent = item.artistas.join(", ");
                            bloco.append(sub);
                        }
                        a.append(img, bloco); li.append(a); lista.append(li);
                    }
                }
                if (!lista.children.length) mensagem(lista, "Nenhum resultado encontrado");
                lista.hidden = false;
            } catch (erro) {
                if (!controle.signal.aborted) mensagem(lista, "Não foi possível realizar a busca.");
            }
        }, 250);
    });
    document.addEventListener("click", evento => {
        if (!evento.target.closest(".busca") || evento.target.closest(".lista-busca a")) fechar();
    });
    document.addEventListener("focusin", evento => {
        if (evento.target.matches(".input-busca") && evento.target.value.trim().length >= 2)
            evento.target.dispatchEvent(new Event("input", { bubbles: true }));
    });
    document.addEventListener("keydown", evento => { if (evento.key === "Escape") fechar(); });
    document.addEventListener("musichub:saida", fechar);
    document.addEventListener("musichub:navegacao", fechar);
});
