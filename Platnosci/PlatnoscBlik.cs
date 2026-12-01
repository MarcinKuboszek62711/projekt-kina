namespace Kino.Platnosci;

public class PlatnoscBlik : IMetodaPlatnosci
{
    private readonly bool potwierdzonoWAplikacji;

    public PlatnoscBlik(bool potwierdzonoWAplikacji)
    {
        this.potwierdzonoWAplikacji = potwierdzonoWAplikacji;
    }

    public bool Zaplac(decimal kwota)
    {
        return kwota > 0 && potwierdzonoWAplikacji;
    }
}
