using Microsoft.Data.Sqlite;

namespace BarberDesk.Data;

internal sealed class ShopDatabase(string path) {
    public string Path { get; } = System.IO.Path.GetFullPath(path);

    public void Initialize() {
        string directory = System.IO.Path.GetDirectoryName(Path)!;
        if (OperatingSystem.IsWindows()) {
            Directory.CreateDirectory(directory);
        } else {
            Directory.CreateDirectory(directory,
                UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.UserExecute);
        }

        using SqliteConnection connection = Open(create: true);
        using SqliteTransaction transaction = connection.BeginTransaction();
        using SqliteCommand command = Command(connection, "PRAGMA user_version;", transaction);

        switch (command.ExecuteScalar()) {
            case 0L:
                command.CommandText = "SELECT EXISTS (SELECT 1 FROM sqlite_schema WHERE name NOT GLOB 'sqlite_*');";
                if (command.ExecuteScalar() is 1L) {
                    throw new InvalidDataException("Fișierul nu este o bază de date Tura Barbershop.");
                }

                using (StreamReader schema = new(typeof(ShopDatabase).Assembly
                    .GetManifestResourceStream("BarberDesk.Data.Schema.sql")!)) {
                    command.CommandText = schema.ReadToEnd();
                    command.ExecuteNonQuery();
                }
                break;
            case 1L:
                break;
            default:
                throw new InvalidDataException("Versiunea bazei de date nu este compatibilă.");
        }

        transaction.Commit();
    }

    public void CheckConnection() {
        using SqliteConnection connection = Open();
        using SqliteCommand command = Command(connection, """
            SELECT (SELECT COUNT(*) FROM barbers)
                 + (SELECT COUNT(*) FROM services)
                 + (SELECT COUNT(*) FROM appointments);
            """);
        command.ExecuteScalar();

        command.CommandText = "PRAGMA quick_check;";
        if (!Equals(command.ExecuteScalar(), "ok")) {
            throw new InvalidDataException("Verificarea de integritate SQLite a eșuat.");
        }

        command.CommandText = "PRAGMA foreign_key_check;";
        using SqliteDataReader reader = command.ExecuteReader();
        if (reader.Read()) {
            throw new InvalidDataException("Baza conține legături între înregistrări care nu sunt valide.");
        }
    }

    public SqliteConnection Open(bool create = false) {
        string connectionString = new SqliteConnectionStringBuilder {
            DataSource = Path,
            Mode = create ? SqliteOpenMode.ReadWriteCreate : SqliteOpenMode.ReadWrite,
            ForeignKeys = true,
            Pooling = false,
            DefaultTimeout = 3
        }.ToString();

        SqliteConnection connection = new(connectionString);
        try {
            connection.Open();
            return connection;
        } catch {
            connection.Dispose();
            throw;
        }
    }

    public string? Write(Func<SqliteConnection, SqliteTransaction, string?> operation) {
        try {
            using SqliteConnection connection = Open();
            using SqliteTransaction transaction = connection.BeginTransaction();
            string? error = operation(connection, transaction);

            if (error == null) {
                transaction.Commit();
            }

            return error;
        } catch (Exception error) when (IsStorageError(error)) {
            return ErrorMessage(error);
        }
    }

    public static SqliteCommand Command(SqliteConnection connection, string sql,
        SqliteTransaction? transaction = null) {
        SqliteCommand command = connection.CreateCommand();
        command.Transaction = transaction;
        command.CommandText = sql;
        return command;
    }

    public static bool IsStorageError(Exception error) {
        return error is SqliteException or IOException or UnauthorizedAccessException or InvalidDataException;
    }

    public static string ErrorMessage(Exception error) {
        return error switch {
            SqliteException { SqliteErrorCode: 5 or 6 } => "Baza de date este ocupată. Încercați din nou.",
            InvalidDataException => error.Message,
            _ => "Baza de date nu este disponibilă. Verificați fișierul și drepturile de acces."
        };
    }
}
