using Recapitulatif.Interfaces;

namespace Recapitulatif.Models;

internal class Voiture : Vehicule, IRoue
{
    public bool EstManuel { get; set; }

    public void Rouler()
    {
        Console.WriteLine($"La voiture roule.");
    }

    public void Rouler(double distance)
    {
        Console.WriteLine($"La voiture roule {distance} km");
    }
}
