using Recapitulatif.Interfaces;

namespace Recapitulatif.Models;

internal class VehiculeAmphibie : Vehicule, IRoue, IGouvernail
{
    public void Naviguer()
    {
        Console.WriteLine($"La voiture amphibie navigue.");
    }

    public void Rouler()
    {
        Console.WriteLine($"La voiture amphibie roule.");
    }

    public void Rouler(double distance)
    {
        Console.WriteLine($"La voiture amphibie roule une distance...");
    }
}
