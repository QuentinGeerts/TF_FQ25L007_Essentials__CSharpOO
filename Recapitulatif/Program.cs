using Recapitulatif.Exceptions;
using Recapitulatif.Interfaces;
using Recapitulatif.Models;



Vehicule vehicule =  new Vehicule();

Voiture voiture = new Voiture();

Vehicule vehicule1 = new Voiture(); // Polymorphisme (cast implicite)
Voiture voiture1 = (Voiture)vehicule1; // Cast explicite

Garage garage = new Garage();
garage.AjouterVehicule(voiture);
Vehicule tank = garage.AjouterVehicule(new Tank());
Vehicule avion = garage.AjouterVehicule(new Avion());


garage.InformationsVehicules();

try
{
    garage.AjouterVehicule(tank);
    //int.Parse("a");

}
catch (ArgumentNullException)
{
    Console.WriteLine($"He coco, t'as rentré un null !!!!");
}
catch (AlreadyInGarageException ex)
{
    Console.WriteLine($"Le véhicule est déjà dans le garage !!!");
    Console.WriteLine($"Exception récupée: {ex.Message}");
}
catch (Exception)
{
    Console.WriteLine($"Attention, une exception s'est produite !");
}



IRoue vehiculeRoulant1 = new Voiture();
vehiculeRoulant1.Rouler();


garage.ChangerRoue(voiture);
garage.ChangerRoue(new VehiculeAmphibie());
//garage.ChangerRoue(new Avion());