
document.addEventListener("DOMContentLoaded", function () {

    const inputAudio = document.getElementById("arquivo-audio");
    const player = document.getElementById("pre-visualizacao-audio");
    const nomeArquivo = document.getElementById("nome-arquivo-audio");

    const botaoPlay = document.getElementById("botao-play-audio");
    const barraProgresso = document.getElementById("barra-progresso-audio");
    const barraVolume = document.getElementById("barra-volume-audio");

    const tempoAtual = document.getElementById("tempo-atual-audio");
    const duracaoAudio = document.getElementById("duracao-audio");

    const duracaoMinutos = document.getElementById("DuracaoMinutos");
    const duracaoSegundos = document.getElementById("DuracaoSegundosParte");

    const textoDuracao = document.getElementById("texto-duracao-musica");

    if (
        !inputAudio || !player || !nomeArquivo ||
        !botaoPlay || !barraProgresso || !barraVolume ||
        !tempoAtual || !duracaoAudio ||
        !duracaoMinutos || !duracaoSegundos || !textoDuracao
    ) {
        return;
    }

    const formulario = inputAudio.closest("form");

    const audio = new Audio();

    audio.preload = "metadata";


    // =====================================
    // IDENTIFICAR CADASTRO OU EDIÇÃO
    // =====================================

    const modoEdicao =
        inputAudio.dataset.modoEdicao === "true";

    const audioAtual =
        inputAudio.dataset.audioAtual || "";

    const duracaoAtual =
        Number(inputAudio.dataset.duracaoAtual || 0);

    let urlAudio = null;

    let duracaoIdentificada = false;

    let reproduzindoArquivoAtual = false;

    const mensagemInicial =
        "A duração será identificada automaticamente ao selecionar o MP3.";


    // =====================================
    // FORMATAR TEMPO
    // =====================================

    function formatarTempo(segundos) {

        if (!Number.isFinite(segundos)) return "0:00";

        const minutos = Math.floor(segundos / 60);

        const segundosRestantes = Math.floor(segundos % 60);

        return `${minutos}:${String(segundosRestantes).padStart(2, "0")}`;

    }


    // =====================================
    // PREENCHER DURAÇÃO
    // =====================================

    function preencherDuracao(totalSegundos) {

        duracaoMinutos.value =
            Math.floor(totalSegundos / 60);

        duracaoSegundos.value =
            totalSegundos % 60;

        duracaoAudio.textContent =
            formatarTempo(totalSegundos);

    }


    // =====================================
    // ATUALIZAR BOTÃO PLAY
    // =====================================

    function atualizarBotaoPlay() {

        if (audio.paused) {

            botaoPlay.innerHTML =
                '<i class="fa-solid fa-play"></i>';

            botaoPlay.setAttribute(
                "aria-label",
                "Reproduzir áudio"
            );

        } else {

            botaoPlay.innerHTML =
                '<i class="fa-solid fa-pause"></i>';

            botaoPlay.setAttribute(
                "aria-label",
                "Pausar áudio"
            );

        }

    }


    // =====================================
    // LIMPAR ÁUDIO ANTERIOR
    // =====================================

    function limparAudio() {

        duracaoIdentificada = false;

        reproduzindoArquivoAtual = false;

        audio.pause();

        audio.removeAttribute("src");

        audio.load();

        if (urlAudio) {

            URL.revokeObjectURL(urlAudio);

            urlAudio = null;

        }

        player.classList.remove("visivel");

        nomeArquivo.classList.remove("visivel");

        nomeArquivo.querySelector("span").textContent =
            "Nenhum arquivo selecionado";

        barraProgresso.value = 0;

        tempoAtual.textContent = "0:00";

        duracaoAudio.textContent = "0:00";

        duracaoMinutos.value = 0;

        duracaoSegundos.value = 0;

        textoDuracao.textContent = mensagemInicial;

        botaoPlay.disabled = true;

        atualizarBotaoPlay();

    }


    // =====================================
    // CARREGAR ÁUDIO ATUAL DA MÚSICA
    // =====================================

    function carregarAudioAtual() {

        limparAudio();

        if (!modoEdicao || !audioAtual) {

            return;

        }

        reproduzindoArquivoAtual = true;

        preencherDuracao(duracaoAtual);

        nomeArquivo.querySelector("span").textContent =
            "Arquivo de áudio atual";

        nomeArquivo.classList.add("visivel");

        player.classList.add("visivel");

        textoDuracao.textContent =
            `Duração atual da música: ${formatarTempo(duracaoAtual)}.`;

        audio.src = audioAtual;

        audio.load();

    }


    // =====================================
    // RESTAURAR ÁUDIO EM CASO DE ERRO
    // =====================================

    function restaurarAudio(mensagem) {

        inputAudio.value = "";

        if (modoEdicao && audioAtual) {

            carregarAudioAtual();

            textoDuracao.textContent =
                mensagem + " O áudio original será mantido.";

        } else {

            limparAudio();

            textoDuracao.textContent = mensagem;

        }

    }


    // =====================================
    // SELECIONAR ARQUIVO MP3
    // =====================================

    inputAudio.addEventListener("change", function () {

        const arquivo = this.files[0];

        limparAudio();

        if (!arquivo) {

            if (modoEdicao) {

                carregarAudioAtual();

            }

            return;

        }

        const extensao = arquivo.name
            .split(".")
            .pop()
            .toLowerCase();

        if (extensao !== "mp3") {

            restaurarAudio(
                "Selecione um arquivo no formato MP3."
            );

            return;

        }

        textoDuracao.textContent =
            "Identificando a duração da música...";

        nomeArquivo.querySelector("span").textContent =
            arquivo.name;

        nomeArquivo.classList.add("visivel");

        urlAudio = URL.createObjectURL(arquivo);

        audio.src = urlAudio;

        audio.load();

    });


    // =====================================
    // IDENTIFICAR DURAÇÃO AUTOMATICAMENTE
    // =====================================

    audio.addEventListener("loadedmetadata", function () {

        if (!urlAudio && !reproduzindoArquivoAtual) {

            return;

        }

        if (!Number.isFinite(audio.duration) ||
            audio.duration <= 0) {

            if (reproduzindoArquivoAtual) {

                botaoPlay.disabled = true;

                textoDuracao.textContent =
                    "Não foi possível reproduzir o áudio atual. A duração cadastrada será mantida.";

                return;

            }

            restaurarAudio(
                "Não foi possível identificar a duração do arquivo."
            );

            return;

        }


        // Manter duração original durante a edição

        if (reproduzindoArquivoAtual) {

            preencherDuracao(duracaoAtual);

            duracaoIdentificada = true;

            botaoPlay.disabled = false;

            player.classList.add("visivel");

            return;

        }


        // Identificar duração do novo MP3

        const totalSegundos =
            Math.max(1, Math.floor(audio.duration));

        const minutos =
            Math.floor(totalSegundos / 60);

        if (minutos > 600) {

            restaurarAudio(
                "A duração da música ultrapassa o limite permitido."
            );

            return;

        }

        preencherDuracao(totalSegundos);

        textoDuracao.textContent =
            `Duração da música: ${formatarTempo(totalSegundos)} ` +
            "(identificada automaticamente).";

        duracaoIdentificada = true;

        botaoPlay.disabled = false;

        player.classList.add("visivel");

    });


    // =====================================
    // ERRO NO CARREGAMENTO
    // =====================================

    audio.addEventListener("error", function () {

        if (reproduzindoArquivoAtual) {

            duracaoIdentificada = false;

            botaoPlay.disabled = true;

            textoDuracao.textContent =
                "Não foi possível reproduzir o áudio atual. Você pode mantê-lo ou selecionar outro MP3.";

            return;

        }

        if (!urlAudio) return;

        restaurarAudio(
            "Não foi possível carregar o MP3. Selecione outro arquivo."
        );

    });


    // =====================================
    // REPRODUZIR E PAUSAR
    // =====================================

    botaoPlay.addEventListener("click", function () {

        if (!duracaoIdentificada) return;

        if (audio.paused) {

            audio.play().catch(function () {

                alert(
                    "Não foi possível reproduzir este arquivo de áudio."
                );

            });

        } else {

            audio.pause();

        }

    });

    audio.addEventListener("play", atualizarBotaoPlay);

    audio.addEventListener("pause", atualizarBotaoPlay);


    // =====================================
    // ATUALIZAR PROGRESSO
    // =====================================

    audio.addEventListener("timeupdate", function () {

        if (!Number.isFinite(audio.duration) ||
            audio.duration <= 0) {

            return;

        }

        barraProgresso.value =
            (audio.currentTime / audio.duration) * 100;

        tempoAtual.textContent =
            formatarTempo(audio.currentTime);

    });


    // =====================================
    // AVANÇAR OU VOLTAR NA MÚSICA
    // =====================================

    barraProgresso.addEventListener("input", function () {

        if (!duracaoIdentificada) return;

        if (!Number.isFinite(audio.duration) ||
            audio.duration <= 0) {

            return;

        }

        audio.currentTime =
            (Number(this.value) / 100) * audio.duration;

    });


    // =====================================
    // CONTROLE DE VOLUME
    // =====================================

    barraVolume.addEventListener("input", function () {

        audio.volume = Number(this.value);

    });

    audio.volume = Number(barraVolume.value);


    // =====================================
    // FINALIZAR REPRODUÇÃO
    // =====================================

    audio.addEventListener("ended", function () {

        audio.currentTime = 0;

        barraProgresso.value = 0;

        tempoAtual.textContent = "0:00";

        atualizarBotaoPlay();

    });


    // =====================================
    // VALIDAR ANTES DE SALVAR
    // =====================================

    if (formulario) {

        formulario.addEventListener("submit", function (evento) {

            const novoArquivo =
                inputAudio.files.length > 0;


            // Permitir edição sem alterar o MP3

            if (modoEdicao && !novoArquivo && audioAtual) {

                preencherDuracao(duracaoAtual);

                audio.pause();

                return;

            }


            // Validar novo arquivo selecionado

            if (!novoArquivo || !duracaoIdentificada) {

                evento.preventDefault();

                textoDuracao.textContent =
                    "Selecione um MP3 válido e aguarde a identificação da duração.";

                return;

            }

            audio.pause();

        });

    }


    // =====================================
    // LIMPAR PLAYER AO SAIR DA PÁGINA
    // =====================================

    document.addEventListener("musichub:saida", function () {

        limparAudio();

    }, { once: true });

    window.addEventListener("pagehide", function () {

        limparAudio();

    }, { once: true });


    // =====================================
    // INICIALIZAÇÃO
    // =====================================

    if (modoEdicao) {

        carregarAudioAtual();

    } else {

        limparAudio();

    }

});
