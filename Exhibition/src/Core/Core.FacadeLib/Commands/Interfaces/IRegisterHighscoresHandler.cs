using Core.FacadeLib.Commands.DTOs;

namespace Core.FacadeLib.Commands.Interfaces
{
    public interface IRegisterHighscoresHandler
    {
        // Opretter highscoren, eller opdaterer den hvis spilleren har et bedre resultat. Returnerer Id (= PlayerId)
        Task<Guid> HandleAsync(HighscoreRegisterCommand command);
    }
}
