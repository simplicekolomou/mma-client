DROP TABLE IF EXISTS members;
DROP TABLE IF EXISTS rooms;
DROP TABLE IF EXISTS services;
DROP TABLE IF EXISTS reservations;
DROP TABLE IF EXISTS reservations_services;

CREATE TABLE IF NOT EXISTS members (
    matricule TEXT PRIMARY KEY,
    first_name TEXT,
    last_name TEXT,
    email TEXT
);

CREATE TABLE IF NOT EXISTS rooms (
    id_room TEXT PRIMARY KEY,
    name TEXT,
    capacity INTEGER
);

CREATE TABLE IF NOT EXISTS reservations (
    id INTEGER PRIMARY KEY AUTOINCREMENT,
    matricule TEXT,
    id_room TEXT,
    date_start TEXT,
    start_time TEXT,
    end_time TEXT,
    description TEXT,
    number_of_people INTEGER,
    FOREIGN KEY (matricule) REFERENCES members(matricule),
    FOREIGN KEY (id_room) REFERENCES rooms(id_room)
);

CREATE TABLE IF NOT EXISTS services (
    id INTEGER PRIMARY KEY AUTOINCREMENT,
    description TEXT
);

CREATE TABLE IF NOT EXISTS reservations_services (
    id INTEGER PRIMARY KEY AUTOINCREMENT,
    id_reservation INTEGER,
    id_service INTEGER,
    FOREIGN KEY (id_reservation) REFERENCES reservations(id) ON DELETE CASCADE,
    FOREIGN KEY (id_service) REFERENCES services(id)
);