namespace Kino.Repertuar;

/// <summary>Przechowuje seanse w pamięci na czas jednej sesji.</summary>
public sealed class RepertuarKina
{
    private readonly List<Seans> seanse = [];
    private readonly object blokada = new();

    /// <summary>Kopia listy seansów w kolejności ich dodania.</summary>
    public IReadOnlyList<Seans> Seanse
    {
        get
        {
            lock (blokada)
            {
                return seanse.ToArray();
            }
        }
    }

    /// <summary>Dodaje seans, jeśli jego termin jest wolny w wybranej sali.</summary>
    /// <param name="seans">Pokaz, który pracownik chce dopisać do repertuaru.</param>
    /// <returns>true po zapisaniu seansu. W razie konfliktu zwraca false i zachowuje dotychczasową listę.</returns>
    /// <exception cref="ArgumentNullException">Nie podano seansu.</exception>
    public bool SprobujDodac(Seans seans)
    {
        ArgumentNullException.ThrowIfNull(seans);

        lock (blokada)
        {
            if (seanse.Any(seans.KolidujeZ))
            {
                return false;
            }

            seanse.Add(seans);
            return true;
        }
    }
}
