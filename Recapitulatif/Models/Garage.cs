using Recapitulatif.Exceptions;
using Recapitulatif.Interfaces;

namespace Recapitulatif.Models;

internal class Garage
{

    private List<Vehicule> Vehicules { get; init; }

    public Garage()
    {
        Vehicules = new List<Vehicule>();
    }

    //public void test ()
    //{
    //    Vehicules = new List<Vehicule>();
    //}

    public Vehicule AjouterVehicule (Vehicule v)
    {
        if (v == null) throw new ArgumentNullException();
        if (Vehicules.Contains(v)) throw new AlreadyInGarageException();

        Vehicules.Add(v);
        return v;
    }

    public void InformationsVehicules ()
    {
        foreach (Vehicule v in Vehicules)
        {
            Console.WriteLine($"Marque: {v.Marque}");
            Console.WriteLine($"Modèle: {v.Modele}");
            
            //if (v is Voiture)
            //{
            //    Console.WriteLine($"Manuel: {((Voiture)v).EstManuel}");
            //}
            //else if (v is Tank tank)
            //{
            //    Console.WriteLine($"Longueur du canon: {tank.LongueurCanon}");
            //}
            //else if (v is Avion avion)
            //{
            //    Console.WriteLine($"Longueur de l'aile: {avion.LongueurAile}");
            //}

            switch (v)
            {
                case Voiture voiture:
                    Console.WriteLine($"Manuel: {voiture.EstManuel}"); break;
                case Tank tank:
                    Console.WriteLine($"Longueur du canon: {tank.LongueurCanon}"); break;
                case Avion avion:
                    Console.WriteLine($"Longueur de l'aile: {avion.LongueurAile}"); break;
                case VehiculeAmphibie va:
                    va.Rouler();
                    break;
            }
        }
    }

    public void Entretien (Vehicule v)
    {
        if (v is IRoue)
        {
            // ...
        }
        else if (v is IGouvernail)
        {
            // ...
        }
    }

    public void ChangerRoue(IRoue v)
    {
        if (v == null) throw new ArgumentNullException();

        Vehicule vehicule = (Vehicule)v;
        Console.WriteLine($"Changement des roues du véhicule {vehicule.Marque} {vehicule.Modele}");
    }

}
