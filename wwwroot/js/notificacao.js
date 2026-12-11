document.addEventListener('DOMContentLoaded', () => {
    const botaoAbrir = document.getElementById('abrir-notificacoes');
    const botaoFechar = document.getElementById('fechar-notificacoes');
    const caixa = document.getElementById('caixa-notificacoes');
    const listaNotificacoes = caixa ? caixa.querySelector('.lista-notificacoes') : null;

    if (!botaoAbrir || !botaoFechar || !caixa) return;

    const estaAberta = () => caixa.classList.contains('aberto');

    function fecharMenusOpcoes() {
        document.querySelectorAll('.menu-opcoes.aberto').forEach(menu => {
            menu.classList.remove('aberto');
        });
    }

    function definirAberta(aberta) {
        caixa.classList.toggle('aberto', aberta);
        botaoAbrir.setAttribute('aria-expanded', aberta);
        if (!aberta) fecharMenusOpcoes();
    }

    // Abre/fecha pelo sino
    botaoAbrir.addEventListener('click', (e) => {
        e.stopPropagation();
        definirAberta(!estaAberta());
    });

    // Fecha pelo X
    botaoFechar.addEventListener('click', () => definirAberta(false));

    // Fecha os menus flutuantes ao rolar a lista de notificações
    if (listaNotificacoes) {
        listaNotificacoes.addEventListener('scroll', fecharMenusOpcoes);
    }

    // Cliques nos três pontinhos (abre/fecha a caixinha fora do scroll)
    caixa.querySelectorAll('.opcoes-notificacao').forEach(btn => {
        btn.addEventListener('click', (e) => {
            e.stopPropagation();
            const menu = btn.nextElementSibling;
            const estavaAberto = menu.classList.contains('aberto');

            fecharMenusOpcoes();

            if (!estavaAberto) {
                const pos = btn.getBoundingClientRect();
                menu.style.top = (pos.bottom + 4) + 'px';
                menu.style.left = (pos.right - 210) + 'px';
                menu.classList.add('aberto');
            }
        });
    });

    // Clique em "Adicionar a Playlist" (expande a lista de playlists)
    caixa.querySelectorAll('.btn-ver-playlists').forEach(btn => {
        btn.addEventListener('click', (e) => {
            e.stopPropagation();
            const boxPlaylists = btn.nextElementSibling;
            boxPlaylists.classList.toggle('aberto');
        });
    });

    // Clique no (+) para adicionar na playlist
    caixa.querySelectorAll('.btn-add-playlist').forEach(btn => {
        btn.addEventListener('click', (e) => {
            e.stopPropagation();
            const idPlaylist = btn.closest('.playlist-linha').dataset.idPlaylist;
            const idMusica = btn.closest('.item-notificacao').dataset.idMusica;

            btn.classList.add('adicionado');
            btn.innerHTML = '<i class="fa-solid fa-circle-check"></i>';

            fetch('/Playlist/AdicionarMusica', {
                method: 'POST',
                headers: { 'Content-Type': 'application/json' },
                body: JSON.stringify({ idPlaylist, idMusica })
            });
        });
    });

    // Impede que cliques dentro do menu fechem a caixa principal
    caixa.querySelectorAll('.menu-opcoes').forEach(menu => {
        menu.addEventListener('click', (e) => e.stopPropagation());
    });

    // Fecha ao clicar fora
    document.addEventListener('click', (e) => {
        const clicouFora = !caixa.contains(e.target) && !botaoAbrir.contains(e.target);
        if (estaAberta() && clicouFora) {
            definirAberta(false);
        } else if (!e.target.closest('.menu-opcoes') && !e.target.closest('.opcoes-notificacao')) {
            fecharMenusOpcoes();
        }
    });

    // Fecha com ESC
    document.addEventListener('keydown', (e) => {
        if (e.key === 'Escape' && estaAberta()) definirAberta(false);
    });
});