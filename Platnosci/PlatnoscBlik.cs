namespace Kino.Platnosci;

/// <summary>Symuluje odpowiedź aplikacji bankowej na płatność BLIK.</summary>
public class PlatnoscBlik : IMetodaPlatnosci
{
    private readonly bool potwierdzonoWAplikacji;

    /// <summary>Zapisuje stan potwierdzenia dla jednej próby płatności.</summary>
    /// <param name="potwierdzonoWAplikacji">Czy klient zatwierdził płatność w aplikacji bankowej.</param>
    public PlatnoscBlik(bool potwierdzonoWAplikacji)
    {
        this.potwierdzonoWAplikacji = potwierdzonoWAplikacji;
    }

    /// <summary>Sprawdza, czy bilet można uznać za opłacony.</summary>
    /// <param name="kwota">Cena biletu w złotych.</param>
    /// <returns>true, jeśli kwota jest dodatnia i klient zatwierdził płatność.</returns>
    public bool Zaplac(decimal kwota)
    {
        return kwota > 0 && potwierdzonoWAplikacji;
    }
}
