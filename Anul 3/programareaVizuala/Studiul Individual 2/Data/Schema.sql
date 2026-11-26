CREATE TABLE barbers (
    id INTEGER PRIMARY KEY AUTOINCREMENT,
    name TEXT NOT NULL UNIQUE CHECK (length(trim(name)) >= 2)
);

CREATE TABLE services (
    id INTEGER PRIMARY KEY AUTOINCREMENT,
    name TEXT NOT NULL UNIQUE CHECK (length(trim(name)) >= 2),
    minutes INTEGER NOT NULL CHECK (minutes BETWEEN 5 AND 180),
    price_bani INTEGER NOT NULL CHECK (price_bani BETWEEN 1 AND 1000000)
);

CREATE TABLE appointments (
    id INTEGER PRIMARY KEY AUTOINCREMENT,
    revision INTEGER NOT NULL DEFAULT 1,
    client TEXT NOT NULL CHECK (length(trim(client)) >= 2),
    phone TEXT NOT NULL,
    barber_id INTEGER NOT NULL REFERENCES barbers(id) ON DELETE RESTRICT,
    service_id INTEGER REFERENCES services(id) ON DELETE SET NULL,
    service_name TEXT NOT NULL,
    service_minutes INTEGER NOT NULL CHECK (service_minutes BETWEEN 5 AND 180),
    service_price_bani INTEGER NOT NULL CHECK (service_price_bani BETWEEN 1 AND 1000000),
    appointment_date TEXT NOT NULL,
    start_minute INTEGER NOT NULL CHECK (
        start_minute >= 540 AND start_minute + service_minutes <= 1080
    ),
    status TEXT NOT NULL CHECK (status IN ('Programată', 'Finalizată', 'Anulată')),
    notes TEXT NOT NULL DEFAULT ''
);

CREATE INDEX appointments_by_date ON appointments (appointment_date, start_minute);
CREATE INDEX appointments_by_barber ON appointments (barber_id);
CREATE INDEX appointments_by_service ON appointments (service_id);

INSERT INTO barbers (name) VALUES ('Andrei'), ('Mihai'), ('Victor');
INSERT INTO services (name, minutes, price_bani)
VALUES ('Tuns', 30, 15000), ('Aranjat barbă', 15, 8000), ('Tuns și barbă', 45, 21000);

INSERT INTO appointments (client, phone, barber_id, service_id, service_name, service_minutes,
    service_price_bani, appointment_date, start_minute, status)
VALUES
    ('Ion Rusu', '060000001', 1, 1, 'Tuns', 30, 15000, date('now', 'localtime'), 600, 'Programată'),
    ('Dan Munteanu', '060000002', 2, 3, 'Tuns și barbă', 45, 21000, date('now', 'localtime'), 660, 'Programată'),
    ('Alex Popa', '060000003', 3, 2, 'Aranjat barbă', 15, 8000, date('now', 'localtime'), 870, 'Programată');

PRAGMA user_version = 1;
