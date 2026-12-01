namespace Kino.Platnosci;

public class Platnosc
{
    private readonly IMetodaPlatnosci metoda;

    public Platnosc(IMetodaPlatnosci metoda)
    {
        ArgumentNullException.ThrowIfNull(metoda);
        this.metoda = metoda;
    }

    public bool WykonajPlatnosc(decimal kwota)
    {
        return metoda.Zaplac(kwota);
    }
}
