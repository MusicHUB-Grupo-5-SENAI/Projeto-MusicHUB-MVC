<p align="center">
  <img src="wwwroot/imgs/Logo_superior_esquerdo-MusicHub.svg" alt="MusicHUB" width="220">
</p>

<h1 align="center">MusicHUB</h1>
<p align="center">Plataforma web de reprodução e descoberta musical</p>
<p align="center"><strong>Português</strong> | <a href="README.en.md">English</a></p>

<p align="center">
  <img src="https://img.shields.io/badge/C%23-512BD4?style=flat-square" alt="C#">
  <img src="https://img.shields.io/badge/ASP.NET%20Core%20MVC-1D3557?style=flat-square" alt="ASP.NET Core MVC">
  <img src="https://img.shields.io/badge/SQL%20Server-E63946?style=flat-square" alt="SQL Server">
  <img src="https://img.shields.io/badge/JavaScript-457B9D?style=flat-square" alt="JavaScript">
</p>

<p align="center">
  <a href="#sobre-o-musichub">Sobre</a> &nbsp;·&nbsp; <a href="#funcionalidades">Funcionalidades</a> &nbsp;·&nbsp; <a href="#identidade-visual">Style Guide</a> &nbsp;·&nbsp; <a href="#tecnologias">Tecnologias</a> &nbsp;·&nbsp; <a href="#como-executar">Como executar</a>
</p>

---

## Integrantes

| Nome | Função | GitHub |
| --- | --- | --- |
| Alisson Almeida Gomes | Product Owner (PO) | [@alissonalmeida-dev7](https://github.com/alissonalmeida-dev7) |
| Guilherme Ferreira Oliveira | Desenvolvedor Full Stack | [@guilherme-fo](https://github.com/guilherme-fo) |
| Fabricio Honorato Gomes | Desenvolvedor Full Stack | [@FabricioHonorato](https://github.com/FabricioHonorato) |
| Nicolas Marcelino Lopes | Desenvolvedor Full Stack | [@nicolasmlopes7-educacional](https://github.com/nicolasmlopes7-educacional) |
| Vinicius Maniezo Alves | Scrum Master | [@viniciusmaniezo11](https://github.com/viniciusmaniezo11) |
| Heitor Barreto Silva | Desenvolvedor Full Stack | [@HeitorBarretoSilva](https://github.com/HeitorBarretoSilva) |

---

## Sobre o MusicHUB

O MusicHUB é uma plataforma web de streaming e descoberta musical desenvolvida pelo Grupo 5 da turma 2DT do curso Técnico em Desenvolvimento de Sistemas do SENAI. O projeto reúne em um único ambiente a reprodução de músicas, a exploração de novos artistas e a organização de uma biblioteca musical personalizada.

A proposta é oferecer uma experiência em que o ouvinte possa descobrir novos sons, acompanhar seus artistas favoritos e criar playlists para diferentes momentos do dia, sem precisar interromper a música enquanto navega pelo site.

## Conheça a plataforma

| Área | Experiência |
| --- | --- |
| Home | Descubra músicas, artistas, novidades e estações do catálogo. |
| Explore | Encontre novos sons a partir dos gêneros musicais. |
| Música, álbum e artista | Conheça faixas, discografias e recomendações relacionadas. |
| Favoritos e playlists | Organize sua biblioteca e monte suas próprias seleções. |
| Atividade Sonora | Acompanhe seu tempo de reprodução e seus destaques do mês. |
| Configurações | Personalize seu perfil e gerencie sua conta. |

---

## Funcionalidades

### Ouvinte

- **Reprodução contínua:** player com volume, progresso, repetição, modo aleatório e fila automática ou manual.
- **Descoberta musical:** busca dinâmica por músicas, artistas e álbuns, exploração por gêneros e estações e recomendações relacionadas ao conteúdo.
- **Biblioteca pessoal:** músicas, álbuns e estações favoritos, inscrição em artistas e criação, edição e exclusão de playlists, com adição e remoção de faixas.
- **Notificações:** acompanhe até quatro músicas recentes dos artistas que você segue.
- **Compartilhamento:** copie links de conteúdos e baixe músicas disponíveis.
- **Atividade Sonora:** acompanhe o tempo de reprodução, a música e o artista mais ouvidos no mês.
- **Conta:** cadastro, login, logout, alteração de nome, foto, e-mail e senha e exclusão da conta.

### Administrador

O painel administrativo permite manter o catálogo organizado e gerenciar os usuários da plataforma.

- CRUD completo de usuários, músicas, álbuns, estações e artistas (cadastro, consulta, edição e exclusão).
- Upload de imagens e arquivos de áudio.
- Associação de músicas, artistas, álbuns e gêneros musicais durante o gerenciamento do catálogo.
- Gerenciamento das faixas dos álbuns, com adição e remoção de músicas.
- Validações que exigem pelo menos uma faixa no cadastro e na edição do álbum e impedem a exclusão ou desvinculação da última faixa pelo CRUD de músicas.

## Identidade visual

A interface combina tons de azul, vermelho e verde-água com a tipografia Oswald, mantendo uma identidade consistente entre o catálogo, os menus e o player lateral.


### Paleta de cores

| Azul escuro | Azul secundário | Verde-água | Vermelho | Fundo escuro |
| :---: | :---: | :---: | :---: | :---: |
| ![#1D3557](https://img.shields.io/badge/%20%20%20%20%20-1D3557?style=for-the-badge) | ![#457B9D](https://img.shields.io/badge/%20%20%20%20%20-457B9D?style=for-the-badge) | ![#A0EEE4](https://img.shields.io/badge/%20%20%20%20%20-A0EEE4?style=for-the-badge) | ![#E63946](https://img.shields.io/badge/%20%20%20%20%20-E63946?style=for-the-badge) | ![#0A1622](https://img.shields.io/badge/%20%20%20%20%20-0A1622?style=for-the-badge) |
| `#1D3557` | `#457B9D` | `#A0EEE4` | `#E63946` | `#0A1622` |

### Tipografia

**[Oswald](https://fonts.google.com/specimen/Oswald)** — fonte principal, escolhida pela legibilidade e pelo visual moderno.

| Regular | Medium | SemiBold |
| :---: | :---: | :---: |
| 400 | 500 | 600 |

---

## Tecnologias

| Tecnologia | Aplicação |
| --- | --- |
| C# / .NET 10 / ASP.NET Core MVC | Backend, regras de negócio e organização da aplicação |
| SQL Server | Banco de dados relacional |
| Entity Framework Core 10 / LINQ | Acesso ao banco, consultas e relacionamentos |
| Razor / HTML5 / CSS3 / JavaScript | Interface e interações |
| HTML5 Audio | Reprodução e eventos de áudio |
| Fetch API / JSON | Comunicação assíncrona com o backend |
| DOMParser / View Transition API | Navegação dinâmica e transições visuais |
| SessionStorage / LocalStorage | Estado do player e estatísticas locais |
| Clipboard API | Compartilhamento de links |
| DotNetEnv | Configuração da conexão por variáveis de ambiente |
| Git / GitHub | Controle de versão e colaboração |

## Como a plataforma funciona

**Player contínuo:** a navegação utiliza Fetch e DOMParser para substituir o conteúdo da página, preservando o player. A View Transition API permite transições suaves em navegadores compatíveis. O SessionStorage guarda a fila, posição e configurações de reprodução na sessão da aba.

**Recomendações:** consultas LINQ relacionam músicas por artistas, álbuns e gêneros, considerando favoritos conforme a tela. Na página da música, o JavaScript utiliza as recomendações exibidas para montar a fila. Não há uso de inteligência artificial ou de API externa de streaming.

**Notificações:** ao abrir o painel, o frontend consulta o backend, que retorna as músicas mais recentes dos artistas seguidos, limitadas a quatro registros.

**Atividade Sonora:** eventos do HTML5 Audio alimentam estatísticas mensais armazenadas em JSON no LocalStorage, separadas por usuário. Os dados não são sincronizados entre navegadores. O cartão do mês anterior contém dados demonstrativos nesta versão.

**Segurança:** autenticação por cookies, hash de senhas com PasswordHasher, autorização por perfil, validação de formulários e proteção antifalsificação nas ações que a utilizam.

---

## Arquitetura

```text
Controllers/   # Requisições e regras da aplicação
Data/          # AppDbContext e mapeamento do banco
Database/      # Scripts DDL e DML
Models/        # Entidades do domínio
ViewModels/    # Dados organizados para cada tela
Views/         # Interfaces Razor
Helpers/       # Métodos reutilizáveis
wwwroot/       # CSS, JavaScript, imagens e áudios
Program.cs     # Configuração e inicialização
.env.example   # Exemplo de configuração da conexão
```

O Controller consulta os Models por meio do Entity Framework Core e prepara os dados para a View. Os ViewModels reúnem informações específicas de cada tela; o `AlbumViewModel`, por exemplo, reúne dados do álbum, artistas e faixas. O `DuracaoHelper` centraliza a formatação da duração das músicas.

O banco relaciona usuários e perfis, artistas, músicas, álbuns, gêneros, estações, playlists e favoritos por meio de chaves primárias, estrangeiras e tabelas associativas.

---

## Como executar

**Pré-requisitos:** SDK do .NET 10, SQL Server e uma ferramenta para executar scripts SQL (como o SQL Server Management Studio).

1. Clone ou baixe este repositório e abra a pasta que contém o arquivo `.csproj`.
2. Execute o script DDL do projeto para criar o banco `MusicHubDB_GP5_2DT` e, em seguida, o DML para povoá-lo. Os scripts estão na pasta [Database](Database/).
3. Crie um arquivo `.env` na raiz, seguindo `.env.example`. Escolha apenas uma modalidade de autenticação. Exemplo com autenticação do Windows:

   ```env
   ConnectionStrings__ConexaoPadrao="Server=SEU_SERVIDOR;Database=MusicHubDB_GP5_2DT;Trusted_Connection=True;TrustServerCertificate=True"
   ```

4. Restaure as dependências e execute a aplicação:

   ```bash
   dotnet restore
   dotnet run
   ```

5. Abra o endereço indicado no terminal. Para reproduzir as faixas, os arquivos de áudio devem estar disponíveis nos caminhos cadastrados no banco, dentro de `wwwroot`.

Não publique o arquivo `.env` com credenciais reais.

## Desenvolvimento

Projeto acadêmico — SENAI | Técnico em Desenvolvimento de Sistemas | Grupo 5 — 2DT.
