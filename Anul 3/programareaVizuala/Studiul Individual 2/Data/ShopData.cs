using System.Globalization;
using BarberDesk.Models;
using Microsoft.Data.Sqlite;
using static BarberDesk.Data.ShopDatabase;

namespace BarberDesk.Data;

public class ShopData {
    private const string StaleRecord = "Înregistrarea a fost modificată sau ștearsă. Redeschideți formularul.";
    private const string AppointmentSelect = """
        SELECT a.id, a.revision, a.client, a.phone, b.id, b.name, a.service_id, a.service_name,
               a.service_minutes, a.service_price_bani, a.appointment_date, a.start_minute, a.status, a.notes
        FROM appointments a
        JOIN barbers b ON b.id = a.barber_id
        """;

    private readonly ShopDatabase database;

    public ShopData() : this(DefaultDatabasePath()) {
    }

    private static string DefaultDatabasePath() {
        string? configuredPath = Environment.GetEnvironmentVariable("BARBERDESK_DATABASE");
        return string.IsNullOrWhiteSpace(configuredPath)
            ? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "TuraBarbershop", "barbershop.sqlite")
            : configuredPath;
    }

    public ShopData(string databasePath) {
        database = new ShopDatabase(databasePath);
    }

    public string DatabasePath => database.Path;

    public void Initialize() => database.Initialize();

    public void CheckConnection() => database.CheckConnection();

    public (List<Appointment> Appointments, long Total) GetAppointments(DateTime? date,
        long? barberId, string? status, string searchText) {
        using SqliteConnection connection = database.Open();
        connection.CreateFunction("contains_name", (string name, string search) =>
            name.Contains(search, StringComparison.OrdinalIgnoreCase), isDeterministic: true);

        using SqliteTransaction transaction = connection.BeginTransaction(deferred: true);
        using SqliteCommand count = Command(connection, "SELECT COUNT(*) FROM appointments;", transaction);
        long total = (long)count.ExecuteScalar()!;

        using SqliteCommand command = Command(connection, AppointmentSelect + "\n" + """
            WHERE ($date IS NULL OR a.appointment_date = $date)
              AND ($barber_id IS NULL OR a.barber_id = $barber_id)
              AND ($status IS NULL OR a.status = $status)
              AND ($search = '' OR contains_name(a.client, $search) OR instr(a.phone, $search) > 0)
            ORDER BY a.appointment_date, a.start_minute, a.id;
            """, transaction);
        command.Parameters.AddWithValue("$date", date.HasValue ? FormatDate(date.Value) : DBNull.Value);
        command.Parameters.AddWithValue("$barber_id", (object?)barberId ?? DBNull.Value);
        command.Parameters.AddWithValue("$status", (object?)status ?? DBNull.Value);
        command.Parameters.AddWithValue("$search", searchText);

        List<Appointment> appointments = [];
        using (SqliteDataReader reader = command.ExecuteReader()) {
            while (reader.Read()) {
                appointments.Add(ReadAppointment(reader));
            }
        }

        transaction.Commit();
        return (appointments, total);
    }

    public List<Barber> GetBarbers() {
        using SqliteConnection connection = database.Open();
        return ReadBarbers(connection);
    }

    public List<Service> GetServices() {
        using SqliteConnection connection = database.Open();
        return ReadServices(connection);
    }

    public string? SaveAppointment(Appointment appointment, Appointment? original) {
        string? validationError = ValidateAppointmentFields(appointment);
        if (validationError != null) {
            return validationError;
        }

        return database.Write((connection, transaction) => {
            using SqliteCommand existing = Command(connection, AppointmentSelect + "\nWHERE a.id = $id;", transaction);
            existing.Parameters.AddWithValue("$id", original?.Id ?? 0);

            Appointment? current;
            using (SqliteDataReader reader = existing.ExecuteReader()) {
                current = reader.Read() ? ReadAppointment(reader) : null;
            }

            if (original != null && current?.Revision != original.Revision) {
                return StaleRecord;
            }

            if (!ReadBarbers(connection, transaction).Any(barber => barber.Id == appointment.BarberId)) {
                return "Frizerul selectat a fost șters. Redeschideți formularul.";
            }

            // Dacă serviciul a fost șters, păstrăm copia rezervată și referința NULL.
            Service bookedService = appointment.Service;
            if (original != null && bookedService.Matches(original.Service) && current != null) {
                bookedService = current.Service;
            } else if (!ReadServices(connection, transaction).Any(service => service.Matches(bookedService))) {
                return "Serviciul selectat s-a schimbat. Redeschideți formularul.";
            }

            string? conflict = FindConflict(connection, transaction, appointment, original?.Id ?? 0);
            if (conflict != null) {
                return conflict;
            }

            string sql = original == null ? """
                INSERT INTO appointments (client, phone, barber_id, service_id, service_name, service_minutes,
                    service_price_bani, appointment_date, start_minute, status, notes)
                VALUES ($client, $phone, $barber_id, $service_id, $service_name, $minutes,
                    $price, $date, $start, $status, $notes);
                """ : """
                UPDATE appointments
                SET client = $client, phone = $phone, barber_id = $barber_id, service_id = $service_id,
                    service_name = $service_name, service_minutes = $minutes, service_price_bani = $price,
                    appointment_date = $date, start_minute = $start, status = $status, notes = $notes,
                    revision = revision + 1
                WHERE id = $id;
                """;

            using SqliteCommand command = Command(connection, sql, transaction);
            command.Parameters.AddWithValue("$client", appointment.Client);
            command.Parameters.AddWithValue("$phone", appointment.Phone);
            command.Parameters.AddWithValue("$barber_id", appointment.BarberId);
            command.Parameters.AddWithValue("$service_id", (object?)bookedService.Id ?? DBNull.Value);
            command.Parameters.AddWithValue("$service_name", bookedService.Name);
            command.Parameters.AddWithValue("$minutes", bookedService.Minutes);
            command.Parameters.AddWithValue("$price", ToBani(bookedService.Price));
            command.Parameters.AddWithValue("$date", FormatDate(appointment.Date));
            command.Parameters.AddWithValue("$start", (int)appointment.Time.TotalMinutes);
            command.Parameters.AddWithValue("$status", appointment.Status);
            command.Parameters.AddWithValue("$notes", appointment.Notes);
            if (original != null) {
                command.Parameters.AddWithValue("$id", original.Id);
            }

            command.ExecuteNonQuery();
            return null;
        });
    }

    public string? DeleteAppointment(Appointment appointment) {
        return database.Write((connection, transaction) => {
            using SqliteCommand command = Command(connection,
                "DELETE FROM appointments WHERE id = $id AND revision = $revision;", transaction);
            command.Parameters.AddWithValue("$id", appointment.Id);
            command.Parameters.AddWithValue("$revision", appointment.Revision);
            return command.ExecuteNonQuery() == 1 ? null : StaleRecord;
        });
    }

    public string? SaveService(Service service, Service? original) {
        return database.Write((connection, transaction) => {
            List<Service> services = ReadServices(connection, transaction);
            if (original != null && !services.Any(service => service.Matches(original))) {
                return StaleRecord;
            }

            if (services.Any(item => item.Id != original?.Id
                && item.Name.Equals(service.Name, StringComparison.OrdinalIgnoreCase))) {
                return "Există deja un serviciu cu această denumire.";
            }

            string sql = original == null
                ? "INSERT INTO services (name, minutes, price_bani) VALUES ($name, $minutes, $price);"
                : "UPDATE services SET name = $name, minutes = $minutes, price_bani = $price WHERE id = $id;";
            using SqliteCommand command = Command(connection, sql, transaction);
            command.Parameters.AddWithValue("$name", service.Name);
            command.Parameters.AddWithValue("$minutes", service.Minutes);
            command.Parameters.AddWithValue("$price", ToBani(service.Price));
            if (original != null) {
                command.Parameters.AddWithValue("$id", original.Id!.Value);
            }

            command.ExecuteNonQuery();
            return null;
        });
    }

    public string? DeleteService(Service service) {
        return database.Write((connection, transaction) => {
            List<Service> services = ReadServices(connection, transaction);
            if (!services.Any(item => item.Matches(service))) {
                return StaleRecord;
            }

            if (services.Count == 1) {
                return "Păstrați cel puțin un serviciu în catalog.";
            }

            using SqliteCommand command = Command(connection, "DELETE FROM services WHERE id = $id;", transaction);
            command.Parameters.AddWithValue("$id", service.Id!.Value);
            command.ExecuteNonQuery();
            return null;
        });
    }

    public string? SaveBarber(string name, Barber? original) {
        return database.Write((connection, transaction) => {
            List<Barber> barbers = ReadBarbers(connection, transaction);
            if (original != null && !barbers.Contains(original)) {
                return StaleRecord;
            }

            if (barbers.Any(item => item.Id != original?.Id
                && item.Name.Equals(name, StringComparison.OrdinalIgnoreCase))) {
                return "Există deja un frizer cu acest nume.";
            }

            string sql = original == null
                ? "INSERT INTO barbers (name) VALUES ($name);"
                : "UPDATE barbers SET name = $name WHERE id = $id;";
            using SqliteCommand command = Command(connection, sql, transaction);
            command.Parameters.AddWithValue("$name", name);
            if (original != null) {
                command.Parameters.AddWithValue("$id", original.Id);
            }

            command.ExecuteNonQuery();
            return null;
        });
    }

    public string? DeleteBarber(Barber barber) {
        return database.Write((connection, transaction) => {
            List<Barber> barbers = ReadBarbers(connection, transaction);
            if (!barbers.Contains(barber)) {
                return StaleRecord;
            }

            if (barbers.Count == 1) {
                return "Păstrați cel puțin un frizer.";
            }

            using SqliteCommand command = Command(connection,
                "SELECT EXISTS (SELECT 1 FROM appointments WHERE barber_id = $id);", transaction);
            command.Parameters.AddWithValue("$id", barber.Id);
            if ((long)command.ExecuteScalar()! == 1) {
                return "Frizerul are programări în listă și nu poate fi șters.";
            }

            command.CommandText = "DELETE FROM barbers WHERE id = $id;";
            command.ExecuteNonQuery();
            return null;
        });
    }

    private static List<Barber> ReadBarbers(SqliteConnection connection, SqliteTransaction? transaction = null) {
        using SqliteCommand command = Command(connection, "SELECT id, name FROM barbers ORDER BY id;", transaction);
        using SqliteDataReader reader = command.ExecuteReader();
        List<Barber> barbers = [];
        while (reader.Read()) {
            barbers.Add(new Barber(reader.GetInt64(0), reader.GetString(1)));
        }

        return barbers;
    }

    private static List<Service> ReadServices(SqliteConnection connection, SqliteTransaction? transaction = null) {
        using SqliteCommand command = Command(connection,
            "SELECT id, name, minutes, price_bani FROM services ORDER BY id;", transaction);
        using SqliteDataReader reader = command.ExecuteReader();
        List<Service> services = [];
        while (reader.Read()) {
            services.Add(new Service {
                Id = reader.GetInt64(0),
                Name = reader.GetString(1),
                Minutes = reader.GetInt32(2),
                Price = reader.GetInt32(3) / 100m
            });
        }

        return services;
    }

    private static Appointment ReadAppointment(SqliteDataReader reader) {
        if (!DateTime.TryParseExact(reader.GetString(10), "yyyy-MM-dd",
            CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime date)) {
            throw new InvalidDataException("Fișierul conține o programare cu o dată invalidă.");
        }

        return new Appointment {
            Id = reader.GetInt64(0),
            Revision = reader.GetInt64(1),
            Client = reader.GetString(2),
            Phone = reader.GetString(3),
            BarberId = reader.GetInt64(4),
            Barber = reader.GetString(5),
            Service = new Service {
                Id = reader.IsDBNull(6) ? null : reader.GetInt64(6),
                Name = reader.GetString(7),
                Minutes = reader.GetInt32(8),
                Price = reader.GetInt32(9) / 100m
            },
            Date = date,
            Time = TimeSpan.FromMinutes(reader.GetInt32(11)),
            Status = reader.GetString(12),
            Notes = reader.GetString(13)
        };
    }

    private static string? ValidateAppointmentFields(Appointment appointment) {
        if (appointment.Client.Trim().Length < 2) {
            return "Introduceți numele clientului (cel puțin două caractere).";
        }

        // Telefonul rămâne string pentru a păstra zero-ul inițial.
        string digits = appointment.Phone.StartsWith('+') ? appointment.Phone[1..] : appointment.Phone;
        if (digits.Length is < 8 or > 15 || digits.Any(character => !char.IsAsciiDigit(character))) {
            return "Telefonul trebuie să conțină între 8 și 15 cifre, cu + opțional la început.";
        }

        TimeSpan appointmentEnd = appointment.Time + TimeSpan.FromMinutes(appointment.Service.Minutes);
        if (appointment.Time < TimeSpan.FromHours(9) || appointmentEnd > TimeSpan.FromHours(18)) {
            return "Programarea trebuie să înceapă și să se termine între 09:00 și 18:00.";
        }

        return null;
    }

    private static string? FindConflict(SqliteConnection connection, SqliteTransaction transaction,
        Appointment appointment, long originalId) {
        if (appointment.Status == "Anulată") {
            return null;
        }

        using SqliteCommand command = Command(connection, """
            SELECT barber_id
            FROM appointments
            WHERE id <> $id AND appointment_date = $date AND status <> 'Anulată'
              AND start_minute < $end AND start_minute + service_minutes > $start
              AND (barber_id = $barber_id OR phone = $phone)
            ORDER BY id
            LIMIT 1;
            """, transaction);
        int startMinute = (int)appointment.Time.TotalMinutes;
        command.Parameters.AddWithValue("$id", originalId);
        command.Parameters.AddWithValue("$date", FormatDate(appointment.Date));
        command.Parameters.AddWithValue("$start", startMinute);
        command.Parameters.AddWithValue("$end", startMinute + appointment.Service.Minutes);
        command.Parameters.AddWithValue("$barber_id", appointment.BarberId);
        command.Parameters.AddWithValue("$phone", appointment.Phone);

        return command.ExecuteScalar() switch {
            long barberId when barberId == appointment.BarberId => "Frizerul are deja o programare în acest interval.",
            long => "Clientul are deja o programare în acest interval.",
            _ => null
        };
    }

    private static long ToBani(decimal price) => (long)(price * 100);

    private static string FormatDate(DateTime date) => date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
}
