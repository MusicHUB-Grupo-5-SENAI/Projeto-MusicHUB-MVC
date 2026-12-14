namespace Projeto_MusicHUB_MVC_1.Helpers;

public static class DuracaoHelper
{
    public static string Musica(int segundos) =>
        TimeSpan.FromSeconds(segundos).ToString(@"m\:ss");

    public static string Total(int segundos) =>
        $"{segundos / 60} min {segundos % 60} s";
}