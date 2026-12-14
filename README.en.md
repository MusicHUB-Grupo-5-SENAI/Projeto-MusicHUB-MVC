<p align="center">
  <img src="wwwroot/imgs/Logo_superior_esquerdo-MusicHub.svg" alt="MusicHUB" width="220">
</p>

<h1 align="center">MusicHUB</h1>
<p align="center">Web platform for music playback and discovery</p>
<p align="center"><a href="README.md">Português</a> | <strong>English</strong></p>

<p align="center">
  <img src="https://img.shields.io/badge/C%23-512BD4?style=flat-square" alt="C#">
  <img src="https://img.shields.io/badge/ASP.NET%20Core%20MVC-1D3557?style=flat-square" alt="ASP.NET Core MVC">
  <img src="https://img.shields.io/badge/SQL%20Server-E63946?style=flat-square" alt="SQL Server">
  <img src="https://img.shields.io/badge/JavaScript-457B9D?style=flat-square" alt="JavaScript">
</p>

<p align="center">
  <a href="#about-musichub">About</a> &nbsp;·&nbsp; <a href="#features">Features</a> &nbsp;·&nbsp; <a href="#visual-identity">Style Guide</a> &nbsp;·&nbsp; <a href="#technologies">Technologies</a> &nbsp;·&nbsp; <a href="#getting-started">Getting started</a>
</p>

---

## Team members

| Name | Role | GitHub |
| --- | --- | --- |
| Alisson Almeida Gomes | Product Owner (PO) | [@alissonalmeida-dev7](https://github.com/alissonalmeida-dev7) |
| Guilherme Ferreira Oliveira | Full-stack Developer | [@guilherme-fo](https://github.com/guilherme-fo) |
| Fabricio Honorato Gomes | Full-stack Developer | [@FabricioHonorato](https://github.com/FabricioHonorato) |
| Nicolas Marcelino Lopes | Full-stack Developer | [@nicolasmlopes7-educacional](https://github.com/nicolasmlopes7-educacional) |
| Vinicius Maniezo Alves | Scrum Master | [@viniciusmaniezo11](https://github.com/viniciusmaniezo11) |
| Heitor Barreto Silva | Full-stack Developer | [@HeitorBarretoSilva](https://github.com/HeitorBarretoSilva) |

---

## About MusicHUB

MusicHUB is a web platform for music streaming and discovery developed by Group 5, class 2DT, of SENAI's technical program in Systems Development. It brings music playback, artist discovery and a personalized music library together in one place.

The goal is to let listeners discover new sounds, follow their favorite artists and create playlists for different moments of the day without interrupting playback while browsing the platform.

## Explore the platform

| Area | Experience |
| --- | --- |
| Home | Discover songs, artists, recent releases and stations from the catalog. |
| Explore | Find new sounds by music genre. |
| Song, album and artist pages | Discover tracks, discographies and related recommendations. |
| Favorites and playlists | Organize your library and create your own collections. |
| Listening Activity | Track your listening time and monthly highlights. |
| Settings | Customize your profile and manage your account. |

---

## Features

### Listener

- **Continuous playback:** player with volume, progress, repeat, shuffle and automatic or manual queues.
- **Music discovery:** dynamic search for songs, artists and albums, genre and station exploration, and related recommendations.
- **Personal library:** favorite songs, albums and stations, follow artists, and create, edit or delete playlists with track additions and removals.
- **Notifications:** discover up to four recent songs from artists you follow.
- **Sharing:** copy content links and download available songs.
- **Listening Activity:** track monthly listening time, most-played song and artist.
- **Account:** registration, login, logout, name, photo, email and password updates, and account deletion.

### Administrator

The administration panel helps maintain the music catalog and manage platform users.

- Full CRUD for users, songs, albums, stations and artists (create, read, update and delete).
- Image and audio file uploads.
- Association of songs, artists, albums and music genres during catalog management.
- Album track management, including adding and removing songs.
- Validation requiring at least one track when creating or editing an album and preventing deletion or reassignment of its last track.

## Visual identity

The interface combines shades of blue, red and aqua with Oswald typography, maintaining a consistent identity across the catalog, menus and side player.


### Color palette

| Dark blue | Secondary blue | Aqua | Red | Dark background |
| :---: | :---: | :---: | :---: | :---: |
| ![#1D3557](https://img.shields.io/badge/%20%20%20%20%20-1D3557?style=for-the-badge) | ![#457B9D](https://img.shields.io/badge/%20%20%20%20%20-457B9D?style=for-the-badge) | ![#A0EEE4](https://img.shields.io/badge/%20%20%20%20%20-A0EEE4?style=for-the-badge) | ![#E63946](https://img.shields.io/badge/%20%20%20%20%20-E63946?style=for-the-badge) | ![#0A1622](https://img.shields.io/badge/%20%20%20%20%20-0A1622?style=for-the-badge) |
| `#1D3557` | `#457B9D` | `#A0EEE4` | `#E63946` | `#0A1622` |

### Typography

**[Oswald](https://fonts.google.com/specimen/Oswald)** — the primary typeface, chosen for readability and a modern visual identity.

| Regular | Medium | SemiBold |
| :---: | :---: | :---: |
| 400 | 500 | 600 |

---

## Technologies

| Technology | Purpose |
| --- | --- |
| C# / .NET 10 / ASP.NET Core MVC | Backend, business logic and application structure |
| SQL Server | Relational database |
| Entity Framework Core 10 / LINQ | Database access, queries and relationships |
| Razor / HTML5 / CSS3 / JavaScript | User interface and interactions |
| HTML5 Audio | Audio playback and events |
| Fetch API / JSON | Asynchronous backend communication |
| DOMParser / View Transition API | Dynamic navigation and visual transitions |
| SessionStorage / LocalStorage | Player state and local statistics |
| Clipboard API | Link sharing |
| DotNetEnv | Connection configuration through environment variables |
| Git / GitHub | Version control and collaboration |

## How the platform works

**Continuous playback:** navigation uses Fetch and DOMParser to replace page content while preserving the player. The View Transition API enables smooth transitions in compatible browsers. SessionStorage retains the queue, playback position and settings within the tab session.

**Recommendations:** LINQ queries relate songs by artist, album and genre, taking favorites into account depending on the page. On the song page, JavaScript uses the displayed recommendations to build the queue. No artificial intelligence or external streaming API is used.

**Notifications:** when the panel opens, the frontend requests the latest songs from followed artists, limited to four records.

**Listening Activity:** HTML5 Audio events feed monthly statistics stored as JSON in LocalStorage, separately for each user. Data is not synchronized across browsers. The previous-month card contains demonstration data in this version.

**Security:** cookie authentication, password hashing with PasswordHasher, role-based authorization, form validation and antiforgery protection on actions that use it.

---

## Architecture

```text
Controllers/   # Requests and application logic
Data/          # AppDbContext and database mapping
Database/      # DDL and DML scripts
Models/        # Domain entities
ViewModels/    # Data organized for individual views
Views/         # Razor interfaces
Helpers/       # Reusable methods
wwwroot/       # CSS, JavaScript, images and audio
Program.cs     # Configuration and startup
.env.example   # Sample connection configuration
```

Controllers query Models through Entity Framework Core and prepare data for Views. ViewModels combine the information required by individual screens; for example, `AlbumViewModel` brings together album, artist and track data. `DuracaoHelper` centralizes track duration formatting.

The database connects users and profiles, artists, songs, albums, genres, stations, playlists and favorites through primary keys, foreign keys and junction tables.

---

## Getting started

**Requirements:** .NET 10 SDK, SQL Server and a tool for executing SQL scripts (such as SQL Server Management Studio).

1. Clone or download this repository and open the folder containing the `.csproj` file.
2. Run the project's DDL script to create the `MusicHubDB_GP5_2DT` database, followed by the DML script to populate it. The scripts are available in the [Database](Database/) folder.
3. Create a `.env` file in the project root using `.env.example` as a reference. Choose only one authentication method. Example using Windows authentication:

   ```env
   ConnectionStrings__ConexaoPadrao="Server=SEU_SERVIDOR;Database=MusicHubDB_GP5_2DT;Trusted_Connection=True;TrustServerCertificate=True"
   ```

4. Restore dependencies and run the application:

   ```bash
   dotnet restore
   dotnet run
   ```

5. Open the address displayed in the terminal. To play tracks, audio files must be available at the paths registered in the database, inside `wwwroot`.

Do not publish the `.env` file with real credentials.

## Development

Academic project — SENAI | Technical Program in Systems Development | Group 5 — 2DT.
