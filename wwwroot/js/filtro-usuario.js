document.addEventListener('DOMContentLoaded', () => {
    const botaoAbrir = document.getElementById('abrir-filtros');
    const botaoFechar = document.getElementById('fechar-filtros');
    const caixa = document.getElementById('caixa-filtros');

    if (!botaoAbrir || !botaoFechar || !caixa) return;

    const estaAberta = () => caixa.classList.contains('aberto');

    function definirAberta(aberta) {
        caixa.classList.toggle('aberto', aberta);
        botaoAbrir.setAttribute('aria-expanded', aberta);
    }

    // Abre/fecha pelo botão "Filtros"
    botaoAbrir.addEventListener('click', () => definirAberta(!estaAberta()));

    // Fecha pelo X
    botaoFechar.addEventListener('click', () => definirAberta(false));

    // Fecha ao clicar fora da caixa
    document.addEventListener('click', (e) => {
        const clicouFora = !caixa.contains(e.target) && !botaoAbrir.contains(e.target);
        if (estaAberta() && clicouFora) definirAberta(false);
    });

    // Fecha com ESC
    document.addEventListener('keydown', (e) => {
        if (e.key === 'Escape' && estaAberta()) definirAberta(false);
    });
});
