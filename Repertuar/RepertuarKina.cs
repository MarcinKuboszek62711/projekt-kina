namespace Kino.Repertuar;

public sealed class RepertuarKina
{
    private readonly List<Seans> seanse = [];
    private readonly object blokada = new();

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
