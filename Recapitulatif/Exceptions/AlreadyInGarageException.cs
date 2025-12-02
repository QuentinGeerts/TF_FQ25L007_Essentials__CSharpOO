namespace Recapitulatif.Exceptions;

internal class AlreadyInGarageException : Exception
{
    public AlreadyInGarageException(string message = "Le véhicule est déjà dans le garage") 
        : base(message)
    {
        //Message = message;// Impossible car lecture seule → passage en constructeur
    }
}
