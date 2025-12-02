using Recapitulatif.Interfaces;

namespace Recapitulatif.Models;

internal class Bateau : Vehicule, IGouvernail
{

    public void Naviguer ()
    {
        Console.WriteLine($"Le bateau navigue.");
    }

}
