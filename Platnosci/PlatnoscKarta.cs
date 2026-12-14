namespace Kino.Platnosci;

/// <summary>Symuluje sprawdzenie limitu pojedynczej transakcji kartą.</summary>
public class PlatnoscKarta : IMetodaPlatnosci
{
    private readonly decimal limitTransakcji;

    /// <summary>Ustawia limit transakcji używany w przykładzie.</summary>
    /// <param name="limitTransakcji">Maksymalna kwota pojedynczej transakcji w złotych.</param>
    public PlatnoscKarta(decimal limitTransakcji)
    {
        this.limitTransakcji = limitTransakcji;
    }

    /// <summary>Sprawdza, czy bilet można uznać za opłacony.</summary>
    /// <param name="kwota">Cena biletu w złotych.</param>
    /// <returns>true, jeśli kwota jest dodatnia i mieści się w limicie, włącznie z jego górną granicą.</returns>
    public bool Zaplac(decimal kwota)
    {
        return kwota > 0 && kwota <= limitTransakcji;
    }
}
