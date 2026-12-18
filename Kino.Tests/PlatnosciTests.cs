using Kino.Platnosci;
using NUnit.Framework;

namespace Kino.Tests;

internal class PlatnosciTests
{
    [Test]
    public void KartaPrzyjmujePlatnoscRownaLimitowi()
    {
        var platnosc = new Platnosc(new PlatnoscKarta(28.50m));

        bool oplacono = platnosc.WykonajPlatnosc(28.50m);

        Assert.That(oplacono, Is.True);
    }

    [Test]
    public void KartaOdrzucaKwotePrzekraczajacaLimitOGrosz()
    {
        var platnosc = new Platnosc(new PlatnoscKarta(28.50m));

        bool oplacono = platnosc.WykonajPlatnosc(28.51m);

        Assert.That(oplacono, Is.False);
    }

    [TestCase(true, true)]
    [TestCase(false, false)]
    public void BlikUwzgledniaPotwierdzenieWAplikacji(bool potwierdzono, bool oczekiwanyWynik)
    {
        var platnosc = new Platnosc(new PlatnoscBlik(potwierdzono));

        bool oplacono = platnosc.WykonajPlatnosc(28.50m);

        Assert.That(oplacono, Is.EqualTo(oczekiwanyWynik));
    }

    [Test]
    public void PrzelewPrzechodziPoWplacieDokladnejCenyBiletu()
    {
        var platnosc = new Platnosc(new PlatnoscPrzelewem(28.50m));

        bool oplacono = platnosc.WykonajPlatnosc(28.50m);

        Assert.That(oplacono, Is.True);
    }

    [TestCase(2849)]
    [TestCase(2851)]
    public void PrzelewOdrzucaWplateRoznaOdCenyBiletu(int wplataWGroszach)
    {
        var platnosc = new Platnosc(new PlatnoscPrzelewem(wplataWGroszach / 100m));

        bool oplacono = platnosc.WykonajPlatnosc(28.50m);

        Assert.That(oplacono, Is.False);
    }

    [TestCase(0)]
    [TestCase(-1)]
    public void PotwierdzonyBlikOdrzucaNiedodatniaKwote(int kwota)
    {
        var platnosc = new Platnosc(new PlatnoscBlik(true));

        bool oplacono = platnosc.WykonajPlatnosc(kwota);

        Assert.That(oplacono, Is.False);
    }

    [Test]
    public void PlatnoscWymagaWybraniaMetody()
    {
        IMetodaPlatnosci? metoda = null;

        TestDelegate utworzPlatnosc = () => _ = new Platnosc(metoda!);

        Assert.That(utworzPlatnosc, Throws.ArgumentNullException);
    }
}
