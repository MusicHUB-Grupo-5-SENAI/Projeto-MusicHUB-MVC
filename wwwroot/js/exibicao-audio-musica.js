
document.addEventListener("DOMContentLoaded", function () {
    const inputAudio = document.getElementById("arquivo-audio");
    const player = document.getElementById("pre-visualizacao-audio");
    const nomeArquivo = document.getElementById("nome-arquivo-audio");

    const botaoPlay = document.getElementById("botao-play-audio");
    const barraProgresso = document.getElementById("barra-progresso-audio");
    const barraVolume = document.getElementById("barra-volume-audio");

    const tempoAtual = document.getElementById("tempo-atual-audio");
    const duracaoAudio = document.getElementById("duracao-audio");

    if (
        !inputAudio || !player || !nomeArquivo ||
        !botaoPlay || !barraProgresso || !barraVolume
    ) {
        return;
    }

    const audio = new Audio();

    let urlAudio = null;

    function formatarTempo(segundos) {
        if (!Number.isFinite(segundos)) return "0:00";

        const minutos = Math.floor(segundos / 60);
        const segundosRestantes = Math.floor(segundos % 60);

        return `${minutos}:${String(segundosRestantes).padStart(2, "0")}`;
    }

    function atualizarBotaoPlay() {
        if (audio.paused) {
            botaoPlay.innerHTML = '<i class="fa-solid fa-play"></i>';
            botaoPlay.setAttribute("aria-label", "Reproduzir áudio");
        } else {
            botaoPlay.innerHTML = '<i class="fa-solid fa-pause"></i>';
            botaoPlay.setAttribute("aria-label", "Pausar áudio");
        }
    }

    inputAudio.addEventListener("change", function () {
        const arquivo = this.files[0];

        audio.pause();
        audio.removeAttribute("src");
        audio.load();

        if (urlAudio) {
            URL.revokeObjectURL(urlAudio);
            urlAudio = null;
        }

        player.classList.remove("visivel");
        nomeArquivo.classList.remove("visivel");

        if (!arquivo) return;

        const extensao = arquivo.name.split(".").pop().toLowerCase();

        if (extensao !== "mp3") {
            alert("Selecione um arquivo no formato MP3.");
            this.value = "";
            return;
        }

        urlAudio = URL.createObjectURL(arquivo);
        audio.src = urlAudio;
        audio.load();

        nomeArquivo.querySelector("span").textContent = arquivo.name;
        nomeArquivo.classList.add("visivel");

        player.classList.add("visivel");

        barraProgresso.value = 0;
        tempoAtual.textContent = "0:00";
        duracaoAudio.textContent = "0:00";

        atualizarBotaoPlay();
    });

    // Reproduzir e pausar.
    botaoPlay.addEventListener("click", function () {
        if (!audio.src) return;

        if (audio.paused) {
            audio.play().catch(() => {
                alert("Não foi possível reproduzir este arquivo de áudio.");
            });
        } else {
            audio.pause();
        }
    });

    // Atualizar botão.
    audio.addEventListener("play", atualizarBotaoPlay);
    audio.addEventListener("pause", atualizarBotaoPlay);

    // Carregar duração.
    audio.addEventListener("loadedmetadata", function () {
        duracaoAudio.textContent = formatarTempo(audio.duration);
    });

    // Atualizar progresso.
    audio.addEventListener("timeupdate", function () {
        if (!Number.isFinite(audio.duration) || audio.duration <= 0) return;

        const progresso = (audio.currentTime / audio.duration) * 100;

        barraProgresso.value = progresso;
        tempoAtual.textContent = formatarTempo(audio.currentTime);
    });

    // Avançar ou voltar na música.
    barraProgresso.addEventListener("input", function () {
        if (!Number.isFinite(audio.duration)) return;

        audio.currentTime = (Number(this.value) / 100) * audio.duration;
    });

    // Controle de volume.
    barraVolume.addEventListener("input", function () {
        audio.volume = Number(this.value);
    });

    // Quando a música terminar.
    audio.addEventListener("ended", function () {
        barraProgresso.value = 0;
        tempoAtual.textContent = "0:00";
        atualizarBotaoPlay();
    });
});
