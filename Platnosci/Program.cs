using System.Globalization;
using Kino.Platnosci;

CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("pl-PL");
const decimal cenaBiletu = 28.50m;

PokazWynik("Karta (limit 50 zł)", new PlatnoscKarta(50m), cenaBiletu);
PokazWynik("BLIK bez potwierdzenia", new PlatnoscBlik(false), cenaBiletu);
PokazWynik("BLIK po potwierdzeniu", new PlatnoscBlik(true), cenaBiletu);
PokazWynik("Przelew (wpłynęło 28,50 zł)", new PlatnoscPrzelewem(28.50m), cenaBiletu);

static void PokazWynik(string opis, IMetodaPlatnosci metoda, decimal kwota)
{
    var platnosc = new Platnosc(metoda);
    bool oplacono = platnosc.WykonajPlatnosc(kwota);
    string wynik = oplacono ? "bilet opłacony" : "bilet nieopłacony";
    Console.WriteLine($"{opis}, bilet za {kwota:F2} zł – {wynik}");
}
