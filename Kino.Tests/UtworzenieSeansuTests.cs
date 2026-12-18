using Kino.Repertuar;
using NUnit.Framework;

namespace Kino.Tests;

internal class UtworzenieSeansuTests
{
    [Test]
    [Category("Functional")]
    public void PoKonflikciePracownikZmieniaSaleIPublikujeSeans()
    {
        // Pierwszy film zajmuje salę 1 od 18:00 do 19:30.
        using var polecenia = new StringReader("""
            dodaj 1 1 2027-01-15 18:00
            dodaj 2 1 2027-01-15 19:00
            dodaj 2 2 2027-01-15 19:00
            lista
            koniec
            """);
        using var ekran = new StringWriter();

        PanelPracownika.Uruchom(polecenia, ekran);

        string[] wynik = ekran.ToString().Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);
        int pierwszaOperacja = Array.IndexOf(wynik, "Zapisano seans.");
        Assert.That(pierwszaOperacja, Is.GreaterThanOrEqualTo(0));
        Assert.That(wynik[pierwszaOperacja..], Is.EqualTo(new[]
        {
            "Zapisano seans.",
            "Sala jest zajęta. Wybierz inną salę lub termin.",
            "Zapisano seans.",
            "Liczba seansów: 2",
            "2027-01-15 18:00 | sala 1 | Ostatni tramwaj",
            "2027-01-15 19:00 | sala 2 | Za rzeką"
        }));
    }
}
