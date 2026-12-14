<p align="center">
  <img src="wwwroot/imgs/Logo_superior_esquerdo-MusicHub.svg" alt="MusicHUB" width="220">
</p>

<h1 align="center">MusicHUB</h1>
<p align="center">Web platform for music playback and discovery</p>
<p align="center"><a href="README.md">Português</a> | <strong>English</strong></p>

## Team members

| Name | GitHub |
| --- | --- |
| Alisson Almeida Gomes | [@alissonalmeida-dev7](https://github.com/alissonalmeida-dev7) |
| Guilherme Ferreira Oliveira | [@guilherme-fo](https://github.com/guilherme-fo) |
| Fabricio Honorato Gomes | [@FabricioHonorato](https://github.com/FabricioHonorato) |
| Nicolas Marcelino Lopes | [@nicolasmlopes7-educacional](https://github.com/nicolasmlopes7-educacional) |
| Vinicius Maniezo Alves | [@viniciusmaniezo11](https://github.com/viniciusmaniezo11) |
| Heitor Barreto Silva | [@HeitorBarretoSilva](https://github.com/HeitorBarretoSilva) |

## About the project

MusicHUB is an academic project developed by Group 5, class 2DT, of SENAI's technical program in Systems Development. It aims to provide an integrated music experience, bringing together playback, artist discovery, albums, stations and playlist management in one platform.

The application uses ASP.NET Core MVC and SQL Server, with a dynamic interface that allows users to navigate between pages without interrupting playback.

## Features

### Listener

- Account registration, login and logout.
- Music playback with volume, progress, repeat and shuffle controls.
- Automatic playback queue and manual track additions.
- Dynamic search for songs, artists and albums.
- Catalog exploration by genre and music station.
- Recommendations based on artists, albums, genres and favorites.
- Favorite songs, albums and stations; follow artists.
- Create, edit and delete playlists, and add or remove tracks.
- Notifications showing up to four recent songs from followed artists.
- Link sharing and downloading available songs.
- Listening Activity: monthly listening time, most-played song and artist.
- Profile customization, name, photo, email and password updates, and account deletion.

### Administrator

- User registration and management, including editing and deletion.
- Registration of songs, artists, albums and stations.
- Image and audio file uploads.
- Full CRUD for songs, albums, stations and artists: creation, retrieval, update and deletion, following the user management pattern.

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

## Technical highlights

**Continuous playback:** navigation uses Fetch and DOMParser to replace page content while preserving the player. The View Transition API enables smooth transitions in compatible browsers. SessionStorage retains the queue, playback position and settings within the tab session.

**Recommendations:** LINQ queries relate songs by artist, album and genre, taking favorites into account depending on the page. On the song page, JavaScript uses the displayed recommendations to build the queue. No artificial intelligence or external streaming API is used.

**Notifications:** when the panel opens, the frontend requests the latest songs from followed artists, limited to four records.

**Listening Activity:** HTML5 Audio events feed monthly statistics stored as JSON in LocalStorage, separately for each user. Data is not synchronized across browsers. The previous-month card contains demonstration data in this version.

**Security:** cookie authentication, password hashing with PasswordHasher, role-based authorization, form validation and antiforgery protection on actions that use it.

## Architecture

```text
Controllers/   # Requests and application logic
Data/          # AppDbContext and database mapping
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

## Getting started

**Requirements:** .NET 10 SDK, SQL Server and a tool for executing SQL scripts (such as SQL Server Management Studio).

1. Clone or download this repository and open the folder containing the `.csproj` file.
2. Run the project's DDL script to create the `MusicHubDB_GP5_2DT` database, followed by the DML script to populate it. These scripts are distributed separately in this version.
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
