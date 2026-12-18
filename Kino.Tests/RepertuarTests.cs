using Kino.Repertuar;
using NUnit.Framework;

namespace Kino.Tests;

internal class RepertuarTests
{
    private static readonly DateTime Start = new(2027, 1, 15, 18, 0, 0);

    [Test]
    public void NowySeansPojawiaSieWRepertuarze()
    {
        var repertuar = new RepertuarKina();
        var seans = new Seans("Rejs", 1, Start, 65);

        bool dodano = repertuar.SprobujDodac(seans);

        Assert.That(dodano, Is.True);
        Assert.That(repertuar.Seanse, Is.EqualTo(new[] { seans }));
        Assert.That(seans.Koniec, Is.EqualTo(Start.AddMinutes(65)));
    }

    [TestCase(-30, 45)]
    [TestCase(59, 30)]
    [TestCase(0, 60)]
    [TestCase(15, 30)]
    [TestCase(-15, 90)]
    public void KonfliktWSaliNieZmieniaRepertuaru(int przesuniecieMin, int czasTrwaniaMin)
    {
        var repertuar = new RepertuarKina();
        var pierwszy = new Seans("A", 1, Start, 60);
        repertuar.SprobujDodac(pierwszy);
        var drugi = new Seans("B", 1, Start.AddMinutes(przesuniecieMin), czasTrwaniaMin);

        bool dodano = repertuar.SprobujDodac(drugi);

        Assert.That(dodano, Is.False);
        Assert.That(repertuar.Seanse, Is.EqualTo(new[] { pierwszy }));
    }

    [TestCase(-60)]
    [TestCase(60)]
    public void SeanseMogaStykacSieGodzinaZakonczenia(int przesuniecieMin)
    {
        var repertuar = new RepertuarKina();
        repertuar.SprobujDodac(new Seans("A", 1, Start, 60));
        var drugi = new Seans("B", 1, Start.AddMinutes(przesuniecieMin), 60);

        bool dodano = repertuar.SprobujDodac(drugi);

        Assert.That(dodano, Is.True);
        Assert.That(repertuar.Seanse, Has.Count.EqualTo(2));
    }

    [Test]
    public void TenSamTerminJestDostepnyWInnejSali()
    {
        var repertuar = new RepertuarKina();
        repertuar.SprobujDodac(new Seans("A", 1, Start, 60));
        var drugaSala = new Seans("B", 2, Start, 90);

        bool dodano = repertuar.SprobujDodac(drugaSala);

        Assert.That(dodano, Is.True);
        Assert.That(repertuar.Seanse, Does.Contain(drugaSala));
    }

    [TestCase(0)]
    [TestCase(-10)]
    public void SeansWymagaDodatniegoCzasuTrwania(int czasTrwaniaMin)
    {
        const int sala = 1;

        TestDelegate utworzSeans = () => _ = new Seans("Rejs", sala, Start, czasTrwaniaMin);

        Assert.That(utworzSeans, Throws.TypeOf<ArgumentOutOfRangeException>());
    }
}
