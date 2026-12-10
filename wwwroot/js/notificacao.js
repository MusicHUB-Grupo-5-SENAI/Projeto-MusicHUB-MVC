// Caixa de notificações (Views/Shared/_Notificacoes.cshtml)
// Só controla abrir/fechar a caixa.

document.addEventListener('DOMContentLoaded', () => {
    const botaoAbrir = document.getElementById('abrir-notificacoes');
    const botaoFechar = document.getElementById('fechar-notificacoes');
    const caixa = document.getElementById('caixa-notificacoes');

    if (!botaoAbrir || !botaoFechar || !caixa) return;

    const estaAberta = () => caixa.classList.contains('aberto');

    function definirAberta(aberta) {
        caixa.classList.toggle('aberto', aberta);
        botaoAbrir.setAttribute('aria-expanded', aberta);
    }

    // Abre/fecha pelo sino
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
