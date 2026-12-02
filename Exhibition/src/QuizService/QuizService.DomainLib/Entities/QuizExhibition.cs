namespace QuizService.DomainLib.Entities
{
    // Kobler en quiz til en udstilling i Core-servicen (kun Id, ingen fremmednøgle på tværs af services)
    public class QuizExhibition
    {
        public Guid ExhibitionId { get; private set; }

        private QuizExhibition() { } // Til EF Core

        // Kun Quiz må oprette koblingen
        internal QuizExhibition(Guid exhibitionId)
        {
            ExhibitionId = exhibitionId;
        }
    }
}
