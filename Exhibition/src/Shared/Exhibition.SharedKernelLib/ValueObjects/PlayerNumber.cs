namespace Exhibition.SharedKernelLib.ValueObjects;

// Spillerens nummer, fx "Spiller 4821", i stedet for et kaldenavn, så der ingen personlige oplysninger gemmes.
// Beregnes ud fra spillerens Id, så Player (QuizService) og Highscore (Core) altid viser samme nummer
public readonly record struct PlayerNumber(int Value)
{
    public static PlayerNumber From(Guid playerId)
    {
        // Samme Id giver altid samme nummer, men Id'et er tilfældigt, så nummeret er det også
        var number = BitConverter.ToUInt32(playerId.ToByteArray(), 0) % 9000 + 1000; // Altid 4 cifre (1000-9999)
        return new PlayerNumber((int)number);
    }

    public override string ToString() => $"Spiller {Value}";
}
