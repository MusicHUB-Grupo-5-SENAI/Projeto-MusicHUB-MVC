<p align="center">
  <img src="wwwroot/imgs/Logo_superior_esquerdo-MusicHub.svg" alt="MusicHUB" width="220">
</p>

<h1 align="center">MusicHUB</h1>
<p align="center">Plataforma web de reprodução e descoberta musical</p>
<p align="center"><strong>Português</strong> | <a href="README.en.md">English</a></p>

## Integrantes

| Nome | GitHub |
| --- | --- |
| Alisson Almeida Gomes | [@alissonalmeida-dev7](https://github.com/alissonalmeida-dev7) |
| Guilherme Ferreira Oliveira | [@guilherme-fo](https://github.com/guilherme-fo) |
| Fabricio Honorato Gomes | [@FabricioHonorato](https://github.com/FabricioHonorato) |
| Nicolas Marcelino Lopes | [@nicolasmlopes7-educacional](https://github.com/nicolasmlopes7-educacional) |
| Vinicius Maniezo Alves | [@viniciusmaniezo11](https://github.com/viniciusmaniezo11) |
| Heitor Barreto Silva | [@HeitorBarretoSilva](https://github.com/HeitorBarretoSilva) |

## Sobre o projeto

O MusicHUB é um projeto acadêmico desenvolvido pelo Grupo 5 da turma 2DT do curso Técnico em Desenvolvimento de Sistemas do SENAI. A proposta é oferecer uma experiência musical integrada, reunindo reprodução de músicas, descoberta de artistas, álbuns, estações e organização de playlists em uma única plataforma.

A aplicação utiliza ASP.NET Core MVC e SQL Server, com uma interface dinâmica que permite navegar entre as páginas sem interromper a reprodução.

## Funcionalidades

### Ouvinte

- Cadastro, login e logout.
- Reprodução de músicas com controles de volume, progresso, repetição e modo aleatório.
- Fila de reprodução automática e inclusão manual de faixas.
- Busca dinâmica de músicas, artistas e álbuns.
- Exploração do catálogo por gêneros e estações musicais.
- Recomendações baseadas nos artistas, álbuns, gêneros e favoritos.
- Favoritos de músicas, álbuns e estações; inscrição em artistas.
- Criação, edição e exclusão de playlists, com adição e remoção de músicas.
- Notificações com até quatro músicas recentes dos artistas seguidos.
- Compartilhamento de links e download de músicas disponíveis.
- Atividade Sonora: tempo de reprodução, música e artista mais ouvidos no mês.
- Personalização do perfil, alteração de nome, foto, e-mail e senha e exclusão da conta.

### Administrador

- Cadastro e gerenciamento de usuários, incluindo edição e exclusão.
- Cadastro de músicas, artistas, álbuns e estações.
- Upload de imagens e arquivos de áudio.
- CRUD completo de músicas, álbuns, estações e artistas: cadastro, consulta, edição e exclusão, seguindo o padrão de gerenciamento de usuários.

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

## Diferenciais técnicos

**Player contínuo:** a navegação utiliza Fetch e DOMParser para substituir o conteúdo da página, preservando o player. A View Transition API permite transições suaves em navegadores compatíveis. O SessionStorage guarda a fila, posição e configurações de reprodução na sessão da aba.

**Recomendações:** consultas LINQ relacionam músicas por artistas, álbuns e gêneros, considerando favoritos conforme a tela. Na página da música, o JavaScript utiliza as recomendações exibidas para montar a fila. Não há uso de inteligência artificial ou de API externa de streaming.

**Notificações:** ao abrir o painel, o frontend consulta o backend, que retorna as músicas mais recentes dos artistas seguidos, limitadas a quatro registros.

**Atividade Sonora:** eventos do HTML5 Audio alimentam estatísticas mensais armazenadas em JSON no LocalStorage, separadas por usuário. Os dados não são sincronizados entre navegadores. O cartão do mês anterior contém dados demonstrativos nesta versão.

**Segurança:** autenticação por cookies, hash de senhas com PasswordHasher, autorização por perfil, validação de formulários e proteção antifalsificação nas ações que a utilizam.

## Arquitetura

```text
Controllers/   # Requisições e regras da aplicação
Data/          # AppDbContext e mapeamento do banco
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

## Como executar

**Pré-requisitos:** SDK do .NET 10, SQL Server e uma ferramenta para executar scripts SQL (como o SQL Server Management Studio).

1. Clone ou baixe este repositório e abra a pasta que contém o arquivo `.csproj`.
2. Execute o script DDL do projeto para criar o banco `MusicHubDB_GP5_2DT` e, em seguida, o DML para povoá-lo. Os scripts são distribuídos separadamente nesta versão.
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
