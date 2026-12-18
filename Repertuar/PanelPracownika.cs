using System.Globalization;

namespace Kino.Repertuar;

/// <summary>Przyjmuje polecenia pracownika i pokazuje repertuar bieżącej sesji.</summary>
public static class PanelPracownika
{
    private static readonly (string Tytul, int Minuty)[] Filmy =
    [
        ("Ostatni tramwaj", 90),
        ("Za rzeką", 70)
    ];

    /// <summary>Otwiera pusty repertuar. Polecenie „dodaj” zapisuje seans, „lista” pokazuje zapisane seanse, a „koniec” zamyka sesję.</summary>
    /// <param name="wejscie">Źródło poleceń, po jednym w wierszu.</param>
    /// <param name="wyjscie">Miejsce zapisu potwierdzeń, błędów i listy seansów.</param>
    public static void Uruchom(TextReader wejscie, TextWriter wyjscie)
    {
        var repertuar = new RepertuarKina();
        for (int i = 0; i < Filmy.Length; i++)
        {
            wyjscie.WriteLine($"{i + 1}. {Filmy[i].Tytul} ({Filmy[i].Minuty} min)");
        }

        wyjscie.WriteLine("Sale: 1 i 2. Polecenia: dodaj <nr filmu> <sala> <rrrr-MM-dd> <GG:mm>, lista, koniec.");
        while (wejscie.ReadLine() is string wiersz)
        {
            string polecenie = wiersz.Trim();
            if (polecenie == "koniec")
                return;

            if (polecenie == "lista")
            {
                var seanse = repertuar.Seanse;
                wyjscie.WriteLine($"Liczba seansów: {seanse.Count}");
                foreach (var seans in seanse)
                    wyjscie.WriteLine($"{seans.Poczatek:yyyy-MM-dd HH:mm} | sala {seans.Sala} | {seans.Film}");
                continue;
            }

            var nowy = OdczytajSeans(polecenie);
            if (nowy is null)
            {
                wyjscie.WriteLine("Sprawdź numer filmu, salę i termin. Przykład: dodaj 1 1 2027-01-15 18:00");
                continue;
            }

            wyjscie.WriteLine(repertuar.SprobujDodac(nowy)
                ? "Zapisano seans."
                : "Sala jest zajęta. Wybierz inną salę lub termin.");
        }
    }

    private static Seans? OdczytajSeans(string polecenie)
    {
        var pola = polecenie.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (pola.Length != 5 || pola[0] != "dodaj")
            return null;

        if (!int.TryParse(pola[1], out int numerFilmu) || numerFilmu < 1 || numerFilmu > Filmy.Length ||
            !int.TryParse(pola[2], out int sala) || sala is < 1 or > 2)
            return null;

        string termin = $"{pola[3]} {pola[4]}";
        if (!DateTime.TryParseExact(termin, "yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture,
                DateTimeStyles.None, out var poczatek))
            return null;

        var film = Filmy[numerFilmu - 1];
        if (poczatek > DateTime.MaxValue.AddMinutes(-film.Minuty))
            return null;

        return new Seans(film.Tytul, sala, poczatek, film.Minuty);
    }
}
