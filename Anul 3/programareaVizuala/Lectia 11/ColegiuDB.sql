CREATE TABLE Specialitati (
    IdSpecialitate INTEGER PRIMARY KEY AUTOINCREMENT,
    Denumire TEXT NOT NULL CHECK (length(trim(Denumire)) BETWEEN 1 AND 100)
) STRICT;

CREATE TABLE Grupe (
    IdGrupa INTEGER PRIMARY KEY AUTOINCREMENT,
    DenumireGrupa TEXT NOT NULL CHECK (length(trim(DenumireGrupa)) BETWEEN 1 AND 50),
    IdSpecialitate INTEGER NOT NULL REFERENCES Specialitati(IdSpecialitate) ON DELETE NO ACTION,
    AnStudiu INTEGER NOT NULL CHECK (AnStudiu BETWEEN 1 AND 4)
) STRICT;

CREATE TABLE Elevi (
    IdElev INTEGER PRIMARY KEY AUTOINCREMENT,
    Nume TEXT NOT NULL CHECK (length(trim(Nume)) BETWEEN 1 AND 50),
    Prenume TEXT NOT NULL CHECK (length(trim(Prenume)) BETWEEN 1 AND 50),
    IdGrupa INTEGER NOT NULL REFERENCES Grupe(IdGrupa) ON DELETE CASCADE
) STRICT;

CREATE INDEX IX_Grupe_IdSpecialitate ON Grupe(IdSpecialitate);
CREATE INDEX IX_Elevi_IdGrupa ON Elevi(IdGrupa);

INSERT INTO Specialitati (Denumire) VALUES
    ('Programarea și analiza produselor software'),
    ('Dezvoltarea aplicațiilor Web');

INSERT INTO Grupe (DenumireGrupa, IdSpecialitate, AnStudiu) VALUES
    ('P-2141', 1, 3),
    ('W-2211', 2, 2);

INSERT INTO Elevi (Nume, Prenume, IdGrupa) VALUES
    ('Popescu', 'Andrei', 1),
    ('Ionescu', 'Elena', 1),
    ('Rusu', 'Maxim', 2);
