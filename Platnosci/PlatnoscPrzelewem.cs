namespace Kino.Platnosci;

public class PlatnoscPrzelewem : IMetodaPlatnosci
{
    private readonly decimal zaksiegowanaKwota;

    public PlatnoscPrzelewem(decimal zaksiegowanaKwota)
    {
        this.zaksiegowanaKwota = zaksiegowanaKwota;
    }

    public bool Zaplac(decimal kwota)
    {
        return kwota > 0 && kwota == zaksiegowanaKwota;
    }
}
