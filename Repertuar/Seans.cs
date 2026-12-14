namespace Kino.Repertuar;

/// <summary>Jeden pokaz filmu w określonej sali i terminie.</summary>
public sealed class Seans
{
    /// <summary>Tytuł wybranego filmu.</summary>
    public string Film { get; }
    /// <summary>Numer sali kinowej.</summary>
    public int Sala { get; }
    /// <summary>Początek seansu według czasu lokalnego kina.</summary>
    public DateTime Poczatek { get; }
    /// <summary>Chwila zwolnienia sali. Następny seans może się wtedy rozpocząć.</summary>
    public DateTime Koniec { get; }

    /// <summary>Wyznacza przedział zajętości sali na podstawie czasu trwania filmu.</summary>
    /// <param name="film">Niepusty tytuł filmu.</param>
    /// <param name="sala">Numer sali, liczony od 1.</param>
    /// <param name="poczatek">Data i godzina rozpoczęcia w kinie.</param>
    /// <param name="czasTrwaniaMin">Czas trwania filmu w pełnych minutach.</param>
    /// <exception cref="ArgumentException">Brak tytułu filmu.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Numer sali lub czas trwania nie jest dodatni albo koniec seansu wypada poza zakresem dat.</exception>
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
