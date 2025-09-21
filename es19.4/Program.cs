// See https://aka.ms/new-console-template for more information
using System.Collections;

ArrayList Persone = new ArrayList();

for (int i = 0; i < 10; i++)
{
    Console.WriteLine($"inserisci il {i + 1}");
    Persone.Add(Console.ReadLine());
}

Console.WriteLine("inserisci posizione");
int posizione;
while (!int.TryParse(Console.ReadLine(), out posizione))
{
    Console.WriteLine("errore");

}
int c = 0;
foreach (string s in Persone)
{
    c++;
    if (posizione == c)
    {
        Console.WriteLine($"il giocatore alla {posizione} posizione è {s}");
    }
}
