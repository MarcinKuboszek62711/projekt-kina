namespace Kino.Platnosci;

/// <summary>Wspólny sposób sprawdzenia, czy wybrana metoda przyjmuje płatność za bilet.</summary>
public interface IMetodaPlatnosci
{
    /// <summary>Sprawdza płatność według zasad wybranej metody.</summary>
    /// <param name="kwota">Cena biletu w złotych.</param>
    /// <returns>true dla zaakceptowanej płatności, false dla odrzuconej.</returns>
    bool Zaplac(decimal kwota);
}
