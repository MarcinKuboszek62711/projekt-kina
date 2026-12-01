namespace Kino.Platnosci;

public class PlatnoscKarta : IMetodaPlatnosci
{
    private readonly decimal limitTransakcji;

    public PlatnoscKarta(decimal limitTransakcji)
    {
        this.limitTransakcji = limitTransakcji;
    }

    public bool Zaplac(decimal kwota)
    {
        return kwota > 0 && kwota <= limitTransakcji;
    }
}
