using Microsoft.Data.Sqlite;

namespace Lectia11;

internal sealed class ConectareaBD {
    private readonly string _director;
    private readonly string _connectionString;
    private bool _initializata;

    public ConectareaBD() {
        string directorDate = Environment.GetFolderPath(
            Environment.SpecialFolder.LocalApplicationData, Environment.SpecialFolderOption.DoNotVerify);
        _director = Path.Combine(directorDate, "Lectia11");
        string caleFisier = Path.Combine(_director, "ColegiuDB.sqlite");
        _connectionString = new SqliteConnectionStringBuilder {
            DataSource = caleFisier,
            ForeignKeys = true,
            DefaultTimeout = 3
        }.ToString();
    }

    private void DeschideConexiunea(SqliteConnection connection) {
        if (_initializata) {
            connection.Open();
            return;
        }

        if (OperatingSystem.IsWindows()) {
            Directory.CreateDirectory(_director);
        } else {
            Directory.CreateDirectory(_director, UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.UserExecute);
        }

        connection.Open();
        using SqliteTransaction transaction = connection.BeginTransaction();
        using SqliteCommand command = connection.CreateCommand();
        command.Transaction = transaction;
        command.CommandText = "SELECT name FROM sqlite_schema WHERE type = 'table' AND name = 'Grupe';";

        if (command.ExecuteScalar() == null) {
            using Stream schema = typeof(ConectareaBD).Assembly.GetManifestResourceStream("Lectia11.ColegiuDB.sql")
                ?? throw new IOException("Schema SQLite lipsește.");
            using StreamReader reader = new(schema);
            command.CommandText = reader.ReadToEnd();
            command.ExecuteNonQuery();
        }

        transaction.Commit();
        _initializata = true;
    }

    public List<Grupa> SelecteazaGrupe() {
        using SqliteConnection connection = new(_connectionString);
        DeschideConexiunea(connection);
        using SqliteCommand command = connection.CreateCommand();
        command.CommandText = """
            SELECT g.IdGrupa, g.DenumireGrupa, g.IdSpecialitate, s.Denumire, g.AnStudiu
            FROM Grupe AS g JOIN Specialitati AS s ON s.IdSpecialitate = g.IdSpecialitate
            ORDER BY g.IdGrupa;
            """;

        List<Grupa> grupe = new();
        using SqliteDataReader reader = command.ExecuteReader();
        while (reader.Read()) {
            grupe.Add(new Grupa(
                IdGrupa: reader.GetInt64(0),
                DenumireGrupa: reader.GetString(1),
                IdSpecialitate: reader.GetInt64(2),
                DenumireSpecialitate: reader.GetString(3),
                AnStudiu: reader.GetInt32(4)));
        }

        return grupe;
    }

    public List<Elev> SelecteazaElevi() {
        using SqliteConnection connection = new(_connectionString);
        DeschideConexiunea(connection);
        using SqliteCommand command = connection.CreateCommand();
        command.CommandText = """
            SELECT e.IdElev, e.Nume, e.Prenume, e.IdGrupa, g.DenumireGrupa
            FROM Elevi AS e JOIN Grupe AS g ON g.IdGrupa = e.IdGrupa
            ORDER BY e.IdElev;
            """;

        List<Elev> elevi = new();
        using SqliteDataReader reader = command.ExecuteReader();
        while (reader.Read()) {
            elevi.Add(new Elev(
                IdElev: reader.GetInt64(0),
                Nume: reader.GetString(1),
                Prenume: reader.GetString(2),
                IdGrupa: reader.GetInt64(3),
                DenumireGrupa: reader.GetString(4)));
        }

        return elevi;
    }

    public List<Specialitate> SelecteazaSpecialitati() {
        using SqliteConnection connection = new(_connectionString);
        DeschideConexiunea(connection);
        using SqliteCommand command = connection.CreateCommand();
        command.CommandText = "SELECT IdSpecialitate, Denumire FROM Specialitati ORDER BY IdSpecialitate;";

        List<Specialitate> specialitati = new();
        using SqliteDataReader reader = command.ExecuteReader();
        while (reader.Read()) {
            specialitati.Add(new Specialitate(reader.GetInt64(0), reader.GetString(1)));
        }

        return specialitati;
    }

    public bool AdaugaGrupa(string denumire, long idSpecialitate, int anStudiu) => Scrie(
        "INSERT INTO Grupe (DenumireGrupa, IdSpecialitate, AnStudiu) VALUES ($denumire, $specialitate, $an);",
        new SqliteParameter("$denumire", denumire), new SqliteParameter("$specialitate", idSpecialitate),
        new SqliteParameter("$an", anStudiu));

    public bool ModificaGrupa(long id, string denumire, long idSpecialitate, int anStudiu) => Scrie(
        "UPDATE Grupe SET DenumireGrupa = $denumire, IdSpecialitate = $specialitate, AnStudiu = $an WHERE IdGrupa = $id;",
        new SqliteParameter("$id", id), new SqliteParameter("$denumire", denumire),
        new SqliteParameter("$specialitate", idSpecialitate), new SqliteParameter("$an", anStudiu));

    public bool StergeGrupa(long id) => Scrie(
        "DELETE FROM Grupe WHERE IdGrupa = $id;", new SqliteParameter("$id", id));

    public bool AdaugaElev(string nume, string prenume, long idGrupa) => Scrie(
        "INSERT INTO Elevi (Nume, Prenume, IdGrupa) VALUES ($nume, $prenume, $grupa);",
        new SqliteParameter("$nume", nume), new SqliteParameter("$prenume", prenume),
        new SqliteParameter("$grupa", idGrupa));

    public bool ModificaElev(long id, string nume, string prenume, long idGrupa) => Scrie(
        "UPDATE Elevi SET Nume = $nume, Prenume = $prenume, IdGrupa = $grupa WHERE IdElev = $id;",
        new SqliteParameter("$id", id), new SqliteParameter("$nume", nume),
        new SqliteParameter("$prenume", prenume), new SqliteParameter("$grupa", idGrupa));

    public bool StergeElev(long id) => Scrie(
        "DELETE FROM Elevi WHERE IdElev = $id;", new SqliteParameter("$id", id));

    public bool AdaugaSpecialitate(string denumire) => Scrie(
        "INSERT INTO Specialitati (Denumire) VALUES ($denumire);", new SqliteParameter("$denumire", denumire));

    public bool ModificaSpecialitate(long id, string denumire) => Scrie(
        "UPDATE Specialitati SET Denumire = $denumire WHERE IdSpecialitate = $id;",
        new SqliteParameter("$id", id), new SqliteParameter("$denumire", denumire));

    public bool StergeSpecialitate(long id) => Scrie(
        "DELETE FROM Specialitati WHERE IdSpecialitate = $id;", new SqliteParameter("$id", id));

    private bool Scrie(string sql, params SqliteParameter[] parametri) {
        using SqliteConnection connection = new(_connectionString);
        DeschideConexiunea(connection);
        using SqliteCommand command = connection.CreateCommand();
        command.CommandText = sql;
        command.Parameters.AddRange(parametri);

        return command.ExecuteNonQuery() > 0;
    }
}
