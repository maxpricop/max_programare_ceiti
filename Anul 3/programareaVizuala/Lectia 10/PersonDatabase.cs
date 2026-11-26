using System;
using System.Collections.Generic;
using Microsoft.Data.Sqlite;

namespace Lectia10;

public sealed record Person(long Id, string Name, int Age);

internal sealed class PersonDatabase(string databasePath) {
    private readonly string _connectionString = new SqliteConnectionStringBuilder {
        DataSource = databasePath,
        DefaultTimeout = 3
    }.ToString();

    public void Initialize() {
        using SqliteConnection connection = new(_connectionString);
        connection.Open();

        using SqliteTransaction transaction = connection.BeginTransaction();
        using SqliteCommand command = connection.CreateCommand();
        command.Transaction = transaction;
        command.CommandText = "PRAGMA user_version;";

        // Versiunea 1 marchează inițializarea, chiar dacă utilizatorul șterge toate rândurile.
        if (command.ExecuteScalar() is 0L) {
            command.CommandText = """
                CREATE TABLE IF NOT EXISTS Persoane (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Nume TEXT NOT NULL CHECK (length(trim(Nume)) > 0),
                    Varsta INTEGER NOT NULL CHECK (Varsta >= 0)
                );
                INSERT INTO Persoane (Nume, Varsta)
                VALUES ('Ion Popescu', 25), ('Maria Ionescu', 30), ('Andrei Rusu', 22);
                PRAGMA user_version = 1;
                """;
            command.ExecuteNonQuery();
        }

        transaction.Commit();
    }

    public List<Person> FindPeople(string name) {
        using SqliteConnection connection = new(_connectionString);
        connection.Open();
        // Compară și literele cu diacritice fără a ține cont de majuscule.
        connection.CreateFunction("contine", (string text, string query) =>
            text.Contains(query, StringComparison.OrdinalIgnoreCase));

        using SqliteCommand command = connection.CreateCommand();
        command.CommandText = """
            SELECT Id, Nume, Varsta
            FROM Persoane
            WHERE contine(Nume, $nume)
            ORDER BY Id;
            """;
        command.Parameters.AddWithValue("$nume", name);

        List<Person> people = [];
        using SqliteDataReader reader = command.ExecuteReader();
        while (reader.Read()) {
            people.Add(new Person(reader.GetInt64(0), reader.GetString(1), reader.GetInt32(2)));
        }

        return people;
    }

    public void InsertPerson(string name, int age) {
        using SqliteConnection connection = new(_connectionString);
        connection.Open();

        using SqliteCommand command = connection.CreateCommand();
        command.CommandText = "INSERT INTO Persoane (Nume, Varsta) VALUES ($nume, $varsta);";
        command.Parameters.AddWithValue("$nume", name);
        command.Parameters.AddWithValue("$varsta", age);
        command.ExecuteNonQuery();
    }

    public bool UpdatePerson(long id, string name, int age) {
        using SqliteConnection connection = new(_connectionString);
        connection.Open();

        using SqliteCommand command = connection.CreateCommand();
        command.CommandText = "UPDATE Persoane SET Nume = $nume, Varsta = $varsta WHERE Id = $id;";
        command.Parameters.AddWithValue("$id", id);
        command.Parameters.AddWithValue("$nume", name);
        command.Parameters.AddWithValue("$varsta", age);
        return command.ExecuteNonQuery() > 0;
    }

    public bool DeletePerson(long id) {
        using SqliteConnection connection = new(_connectionString);
        connection.Open();

        using SqliteCommand command = connection.CreateCommand();
        command.CommandText = "DELETE FROM Persoane WHERE Id = $id;";
        command.Parameters.AddWithValue("$id", id);
        return command.ExecuteNonQuery() > 0;
    }
}
