using Microsoft.Data.Sqlite;

namespace Lectia12;

internal sealed class ConectareaBD {
    private readonly string _directorBaza;
    private readonly string _sirConexiune;
    private bool _initializata;

    public ConectareaBD() {
        string directorDate = Environment.GetFolderPath(
            Environment.SpecialFolder.LocalApplicationData, Environment.SpecialFolderOption.DoNotVerify);
        _directorBaza = Path.Combine(directorDate, "Lectia12");
        string caleFisier = Path.Combine(_directorBaza, "ColegiuDB.sqlite");
        _sirConexiune = new SqliteConnectionStringBuilder {
            DataSource = caleFisier,
            ForeignKeys = true,
            DefaultTimeout = 3
        }.ToString();
    }

    private void DeschideConexiunea(SqliteConnection conexiune) {
        if (_initializata) {
            conexiune.Open();
            return;
        }

        if (OperatingSystem.IsWindows()) {
            Directory.CreateDirectory(_directorBaza);
        } else {
            Directory.CreateDirectory(_directorBaza, UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.UserExecute);
        }

        conexiune.Open();
        CreeazaSchemaDacaLipseste(conexiune);
        _initializata = true;
    }

    private static void CreeazaSchemaDacaLipseste(SqliteConnection conexiune) {
        using SqliteTransaction tranzactie = conexiune.BeginTransaction();
        using SqliteCommand comanda = conexiune.CreateCommand();
        comanda.Transaction = tranzactie;
        comanda.CommandText = "SELECT 1 FROM sqlite_schema WHERE type = 'table' AND name = 'Grupe';";
        if (comanda.ExecuteScalar() is null) {
            using Stream fisierSql = typeof(ConectareaBD).Assembly.GetManifestResourceStream("Lectia12.ColegiuDB.sql")
                ?? throw new IOException("Fișierul SQLite ColegiuDB.sql lipsește.");
            using StreamReader cititor = new(fisierSql);
            comanda.CommandText = cititor.ReadToEnd();
            comanda.ExecuteNonQuery();
        }

        tranzactie.Commit();
    }

    public List<Grupa> SelecteazaGrupe(string cautare = "", long? idSpecialitate = null, int? anStudiu = null) {
        using SqliteConnection conexiune = new(_sirConexiune);
        DeschideConexiunea(conexiune);
        using SqliteCommand comanda = conexiune.CreateCommand();
        comanda.CommandText = """
            SELECT g.IdGrupa, g.DenumireGrupa, g.IdSpecialitate, s.Denumire, g.AnStudiu
            FROM Grupe AS g JOIN Specialitati AS s ON s.IdSpecialitate = g.IdSpecialitate
            WHERE (contine(g.DenumireGrupa, $cautare) OR contine(s.Denumire, $cautare))
                AND ($specialitate IS NULL OR g.IdSpecialitate = $specialitate)
                AND ($an IS NULL OR g.AnStudiu = $an)
            ORDER BY g.IdGrupa;
            """;
        PregatesteCautarea(conexiune, comanda, cautare);
        comanda.Parameters.AddWithValue("$specialitate", (object?)idSpecialitate ?? DBNull.Value);
        comanda.Parameters.AddWithValue("$an", (object?)anStudiu ?? DBNull.Value);

        List<Grupa> grupe = new();
        using SqliteDataReader cititor = comanda.ExecuteReader();
        while (cititor.Read()) {
            grupe.Add(new Grupa(
                IdGrupa: cititor.GetInt64(0),
                DenumireGrupa: cititor.GetString(1),
                IdSpecialitate: cititor.GetInt64(2),
                DenumireSpecialitate: cititor.GetString(3),
                AnStudiu: cititor.GetInt32(4)));
        }

        return grupe;
    }

    public List<Elev> SelecteazaElevi(string cautare = "", long? idGrupa = null) {
        using SqliteConnection conexiune = new(_sirConexiune);
        DeschideConexiunea(conexiune);
        using SqliteCommand comanda = conexiune.CreateCommand();
        comanda.CommandText = """
            SELECT e.IdElev, e.Nume, e.Prenume, e.IdGrupa, g.DenumireGrupa
            FROM Elevi AS e JOIN Grupe AS g ON g.IdGrupa = e.IdGrupa
            WHERE contine(e.Nume || ' ' || e.Prenume, $cautare)
                AND ($grupa IS NULL OR e.IdGrupa = $grupa)
            ORDER BY e.IdElev;
            """;
        PregatesteCautarea(conexiune, comanda, cautare);
        comanda.Parameters.AddWithValue("$grupa", (object?)idGrupa ?? DBNull.Value);

        List<Elev> elevi = new();
        using SqliteDataReader cititor = comanda.ExecuteReader();
        while (cititor.Read()) {
            elevi.Add(new Elev(
                IdElev: cititor.GetInt64(0),
                Nume: cititor.GetString(1),
                Prenume: cititor.GetString(2),
                IdGrupa: cititor.GetInt64(3),
                DenumireGrupa: cititor.GetString(4)));
        }

        return elevi;
    }

    public List<Specialitate> SelecteazaSpecialitati(string cautare = "") {
        using SqliteConnection conexiune = new(_sirConexiune);
        DeschideConexiunea(conexiune);
        using SqliteCommand comanda = conexiune.CreateCommand();
        comanda.CommandText = """
            SELECT IdSpecialitate, Denumire FROM Specialitati
            WHERE contine(Denumire, $cautare)
            ORDER BY IdSpecialitate;
            """;
        PregatesteCautarea(conexiune, comanda, cautare);

        List<Specialitate> specialitati = new();
        using SqliteDataReader cititor = comanda.ExecuteReader();
        while (cititor.Read()) {
            specialitati.Add(new Specialitate(cititor.GetInt64(0), cititor.GetString(1)));
        }

        return specialitati;
    }

    private static void PregatesteCautarea(SqliteConnection conexiune, SqliteCommand comanda, string cautare) {
        // Compară și literele cu diacritice fără diferență între majuscule și minuscule.
        conexiune.CreateFunction("contine", (string text, string fragment) =>
            text.Contains(fragment, StringComparison.OrdinalIgnoreCase), isDeterministic: true);
        comanda.Parameters.AddWithValue("$cautare", cautare);
    }

    public bool AdaugaGrupa(string denumire, long idSpecialitate, int anStudiu) => Scrie(
        "INSERT INTO Grupe (DenumireGrupa, IdSpecialitate, AnStudiu) VALUES ($denumire, $specialitate, $an);",
        ("$denumire", denumire), ("$specialitate", idSpecialitate), ("$an", anStudiu));

    public bool ModificaGrupa(long id, string denumire, long idSpecialitate, int anStudiu) => Scrie(
        "UPDATE Grupe SET DenumireGrupa = $denumire, IdSpecialitate = $specialitate, AnStudiu = $an WHERE IdGrupa = $id;",
        ("$id", id), ("$denumire", denumire), ("$specialitate", idSpecialitate), ("$an", anStudiu));

    public bool StergeGrupa(long id) =>
        Scrie("DELETE FROM Grupe WHERE IdGrupa = $id;", ("$id", id));

    public bool AdaugaElev(string nume, string prenume, long idGrupa) => Scrie(
        "INSERT INTO Elevi (Nume, Prenume, IdGrupa) VALUES ($nume, $prenume, $grupa);",
        ("$nume", nume), ("$prenume", prenume), ("$grupa", idGrupa));

    public bool ModificaElev(long id, string nume, string prenume, long idGrupa) => Scrie(
        "UPDATE Elevi SET Nume = $nume, Prenume = $prenume, IdGrupa = $grupa WHERE IdElev = $id;",
        ("$id", id), ("$nume", nume), ("$prenume", prenume), ("$grupa", idGrupa));

    public bool StergeElev(long id) =>
        Scrie("DELETE FROM Elevi WHERE IdElev = $id;", ("$id", id));

    public bool AdaugaSpecialitate(string denumire) =>
        Scrie("INSERT INTO Specialitati (Denumire) VALUES ($denumire);", ("$denumire", denumire));

    public bool ModificaSpecialitate(long id, string denumire) => Scrie(
        "UPDATE Specialitati SET Denumire = $denumire WHERE IdSpecialitate = $id;",
        ("$id", id), ("$denumire", denumire));

    public bool StergeSpecialitate(long id) =>
        Scrie("DELETE FROM Specialitati WHERE IdSpecialitate = $id;", ("$id", id));

    private bool Scrie(string sql, params (string Nume, object Valoare)[] parametri) {
        using SqliteConnection conexiune = new(_sirConexiune);
        DeschideConexiunea(conexiune);
        using SqliteCommand comanda = conexiune.CreateCommand();
        comanda.CommandText = sql;
        foreach ((string nume, object valoare) in parametri) {
            comanda.Parameters.AddWithValue(nume, valoare);
        }

        return comanda.ExecuteNonQuery() > 0;
    }
}
