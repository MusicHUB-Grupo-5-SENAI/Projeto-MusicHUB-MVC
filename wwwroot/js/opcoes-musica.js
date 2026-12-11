document.addEventListener('click', (e) => {
    // 1. Clique no botão "Mais opções"
    const btnOpcoes = e.target.closest('[aria-label="Mais opções"]');
    if (btnOpcoes) {
        e.stopPropagation();
        const menu = btnOpcoes.nextElementSibling;
        if (!menu || !menu.classList.contains('menu-opcoes')) return;

        const estavaAberto = menu.classList.contains('aberto');

        document.querySelectorAll('.menu-opcoes.aberto').forEach(m => m.classList.remove('aberto'));

        if (!estavaAberto) {
            const pos = btnOpcoes.getBoundingClientRect();
            menu.style.top = (pos.bottom + 4) + 'px';
            menu.style.left = (pos.right - 210) + 'px';
            menu.classList.add('aberto');
        }
        return;
    }

    // 2. Clique em "Adicionar a Playlist"
    const btnVerPlaylists = e.target.closest('.btn-ver-playlists');
    if (btnVerPlaylists) {
        e.stopPropagation();
        btnVerPlaylists.nextElementSibling.classList.toggle('aberto');
        return;
    }

    // 3. Clique no (+) para adicionar na playlist
    const btnAdd = e.target.closest('.btn-add-playlist');
    if (btnAdd) {
        e.stopPropagation();
        const idPlaylist = btnAdd.closest('.playlist-linha').dataset.idPlaylist;
        const idMusica = btnAdd.closest('[data-id-musica]').dataset.idMusica;

        btnAdd.classList.add('adicionado');
        btnAdd.innerHTML = '<i class="fa-solid fa-circle-check"></i>';

        fetch('/Playlist/AdicionarMusica', {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify({ idPlaylist, idMusica })
        });
        return;
    }

    // 4. Clique fora fecha o menu
    if (!e.target.closest('.menu-opcoes')) {
        document.querySelectorAll('.menu-opcoes.aberto').forEach(m => m.classList.remove('aberto'));
    }
});


// ESSA SERIA PARA USAR EM TODAS AS FUNÇÕES DE OPÇÕES, MAS ELA SO VAI QUANDO O JS DE NOTIFICAÇAO ESTA COMENTADO