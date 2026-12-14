namespace Kino.Platnosci;

/// <summary>Przekazuje cenę biletu do metody płatności wybranej przy zakupie.</summary>
public class Platnosc
{
    private readonly IMetodaPlatnosci metoda;

    /// <summary>Przypisuje metodę do tej płatności.</summary>
    /// <param name="metoda">Strategia wybrana przez klienta.</param>
    /// <exception cref="ArgumentNullException">Nie podano metody płatności.</exception>
    public Platnosc(IMetodaPlatnosci metoda)
    {
        ArgumentNullException.ThrowIfNull(metoda);
        this.metoda = metoda;
    }

    /// <summary>Zleca sprawdzenie kwoty wybranej strategii.</summary>
    /// <param name="kwota">Cena biletu w złotych.</param>
    /// <returns>Wynik zwrócony przez wybraną metodę płatności.</returns>
    public bool WykonajPlatnosc(decimal kwota)
    {
        return metoda.Zaplac(kwota);
    }
}
