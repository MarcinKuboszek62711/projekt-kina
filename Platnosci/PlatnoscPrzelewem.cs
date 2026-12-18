namespace Kino.Platnosci;

/// <summary>Porównuje cenę biletu z kwotą zaksięgowaną na koncie.</summary>
public class PlatnoscPrzelewem : IMetodaPlatnosci
{
    private readonly decimal zaksiegowanaKwota;

    /// <summary>Przyjmuje kwotę wpłaty przypisanej do zakupu.</summary>
    /// <param name="zaksiegowanaKwota">Wartość zaksięgowanego przelewu w złotych.</param>
    public PlatnoscPrzelewem(decimal zaksiegowanaKwota)
    {
        this.zaksiegowanaKwota = zaksiegowanaKwota;
    }

    /// <summary>Sprawdza, czy bilet można uznać za opłacony.</summary>
    /// <param name="kwota">Cena biletu w złotych.</param>
    /// <returns>true, jeśli dodatnia cena biletu jest dokładnie równa wpłacie.</returns>
    public bool Zaplac(decimal kwota)
    {
        return kwota > 0 && kwota == zaksiegowanaKwota;
    }
}
