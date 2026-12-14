namespace Kino.Repertuar;

public sealed class Seans
{
    public string Film { get; }
    public int Sala { get; }
    public DateTime Poczatek { get; }
    public DateTime Koniec { get; }

    public Seans(string film, int sala, DateTime poczatek, int czasTrwaniaMin)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(film);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(sala);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(czasTrwaniaMin);

        Film = film;
        Sala = sala;
        Poczatek = poczatek;
        Koniec = poczatek.AddMinutes(czasTrwaniaMin);
    }

    internal bool KolidujeZ(Seans inny)
    {
        return Sala == inny.Sala && Poczatek < inny.Koniec && inny.Poczatek < Koniec;
    }
}
