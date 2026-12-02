namespace VideoGamesCollection;
/*
    CONSIGNES
    Créer deux tableaux :
        1. gameTitles
        2. minutesPlayed
        
        Le premier tableau stocke 5 noms de jeux vidéos
        Le deuxième tableau stocke un nombre entier de minutes passées pour chaque jeu
        
    Grâce au principe des tableaux parallèles, afficher chaque jeu avec sa durée passée dessus
*/
class Program
{
    static void Main(string[] args)
    {
        string[] gameTitles = ["Subnautica", "God of War", "Kerbal Space Program", "Ark", "Portal 2"];
        int[] minutesPlayed = [27840, 8280, 24840, 36300, 2100];

        for (int i = 0; i < gameTitles.Length; i++)
        {
            Console.WriteLine($"J'ai dépensé {minutesPlayed[i]} minutes sur {gameTitles[i]}!");
        }
    }
}