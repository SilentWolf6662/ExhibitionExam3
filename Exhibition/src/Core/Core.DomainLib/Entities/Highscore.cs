namespace Core.DomainLib.Entities;

public class Highscore
{
    public string Player { get; set; } // skal ændres til at være guid i stedet
    public int TotalScore { get; set; }
}