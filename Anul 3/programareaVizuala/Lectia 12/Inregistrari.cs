namespace Lectia12;

internal sealed record Grupa(
    long IdGrupa, string DenumireGrupa, long IdSpecialitate, string DenumireSpecialitate, int AnStudiu);

internal sealed record Elev(long IdElev, string Nume, string Prenume, long IdGrupa, string DenumireGrupa);

internal sealed record Specialitate(long IdSpecialitate, string Denumire);

internal sealed record OptiuneFiltru(long? Id, string Denumire);
