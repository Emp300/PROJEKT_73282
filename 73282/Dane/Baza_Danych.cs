using Microsoft.Data.Sqlite;
using Zoo_Admin.Modele;

namespace Zoo_Admin.Dane;

public static class Baza_Danych
{
    public const string Connection_String = "Data Source=Zoo_Admin.db";

    private const string Struktura_Bazy = @"
        CREATE TABLE IF NOT EXISTS Produkty (
            Id INTEGER PRIMARY KEY AUTOINCREMENT,
            Typ_Produktu TEXT NOT NULL,
            Nazwa TEXT NOT NULL,
            Cena REAL NOT NULL,
            Ilosc INTEGER NOT NULL
        );

        CREATE TABLE IF NOT EXISTS Karmy (
            Produkt_Id INTEGER PRIMARY KEY,
            Waga_Kg REAL NOT NULL,
            Dla_Gatunku TEXT NOT NULL,
            FOREIGN KEY (Produkt_Id) REFERENCES Produkty (Id) ON DELETE CASCADE
        );

        CREATE TABLE IF NOT EXISTS Akcesoria (
            Produkt_Id INTEGER PRIMARY KEY,
            Material TEXT NOT NULL,
            Rozmiar TEXT NOT NULL,
            FOREIGN KEY (Produkt_Id) REFERENCES Produkty (Id) ON DELETE CASCADE
        );

        CREATE TABLE IF NOT EXISTS Zwierzeta (
            Produkt_Id INTEGER PRIMARY KEY,
            Gatunek TEXT NOT NULL,
            Rasa TEXT NOT NULL,
            Wiek_Miesiace INTEGER NOT NULL,
            Czy_Szczepione INTEGER NOT NULL,
            FOREIGN KEY (Produkt_Id) REFERENCES Produkty (Id) ON DELETE CASCADE
        );

        CREATE TABLE IF NOT EXISTS Klienci (
            Id INTEGER PRIMARY KEY AUTOINCREMENT,
            Imie TEXT NOT NULL,
            Nazwisko TEXT NOT NULL,
            Email TEXT NOT NULL,
            Telefon TEXT NOT NULL
        );

        CREATE TABLE IF NOT EXISTS Zamowienia (
            Id INTEGER PRIMARY KEY AUTOINCREMENT,
            Klient_Id INTEGER NOT NULL,
            Data_Zamowienia TEXT NOT NULL,
            Status TEXT NOT NULL,
            FOREIGN KEY (Klient_Id) REFERENCES Klienci (Id) ON DELETE RESTRICT
        );

        CREATE TABLE IF NOT EXISTS Pozycje_Zamowien (
            Id INTEGER PRIMARY KEY AUTOINCREMENT,
            Zamowienie_Id INTEGER NOT NULL,
            Produkt_Id INTEGER NOT NULL,
            Ilosc INTEGER NOT NULL,
            Cena_Jednostkowa REAL NOT NULL,
            FOREIGN KEY (Zamowienie_Id) REFERENCES Zamowienia (Id) ON DELETE CASCADE,
            FOREIGN KEY (Produkt_Id) REFERENCES Produkty (Id) ON DELETE RESTRICT
        );";

    public static SqliteConnection Otworz_Polaczenie()
    {
        SqliteConnection Polaczenie = new SqliteConnection(Connection_String);
        Polaczenie.Open();

        using (SqliteCommand Wlacz_Klucze = Polaczenie.CreateCommand())
        {
            Wlacz_Klucze.CommandText = "PRAGMA foreign_keys = ON;";
            Wlacz_Klucze.ExecuteNonQuery();
        }

        return Polaczenie;
    }

    public static SqliteCommand Utworz_Polecenie(SqliteConnection Polaczenie, SqliteTransaction? Transakcja, string Zapytanie_Sql)
    {
        SqliteCommand Polecenie = Polaczenie.CreateCommand();
        Polecenie.Transaction = Transakcja;
        Polecenie.CommandText = Zapytanie_Sql;
        return Polecenie;
    }

    public static void Inicjalizuj()
    {
        using (SqliteConnection Polaczenie = Otworz_Polaczenie())
        using (SqliteCommand Polecenie = Utworz_Polecenie(Polaczenie, null, Struktura_Bazy))
        {
            Polecenie.ExecuteNonQuery();
        }

        Wstaw_Dane_Przykladowe();
    }

    private static void Wstaw_Dane_Przykladowe()
    {
        long Liczba_Produktow;
        long Liczba_Klientow;

        using (SqliteConnection Polaczenie = Otworz_Polaczenie())
        {
            using (SqliteCommand Polecenie = Utworz_Polecenie(Polaczenie, null, "SELECT COUNT(*) FROM Produkty;"))
                Liczba_Produktow = Convert.ToInt64(Polecenie.ExecuteScalar());

            using (SqliteCommand Polecenie = Utworz_Polecenie(Polaczenie, null, "SELECT COUNT(*) FROM Klienci;"))
                Liczba_Klientow = Convert.ToInt64(Polecenie.ExecuteScalar());
        }

        if (Liczba_Produktow == 0)
        {
            Repozytorium_Produktow Repo = new Repozytorium_Produktow();
            Repo.Dodaj(new Karma(0, "Karma sucha dla psa Adult", 129.00m, 20, 15m, Gatunek_Zwierzecia.Pies));
            Repo.Dodaj(new Karma(0, "Karma mokra dla kota – łosoś", 4.50m, 100, 0.4m, Gatunek_Zwierzecia.Kot));
            Repo.Dodaj(new Karma(0, "Pokarm dla papużek falistych", 12.90m, 40, 1m, Gatunek_Zwierzecia.Ptak));
            Repo.Dodaj(new Akcesorium(0, "Smycz regulowana", 24.90m, 35, "Nylon", "M"));
            Repo.Dodaj(new Akcesorium(0, "Legowisko pluszowe", 89.00m, 8, "Pluszowa tkanina", "L"));
            Repo.Dodaj(new Akcesorium(0, "Klatka dla chomika", 139.00m, 5, "Metal i plastik", "60 cm"));
            Repo.Dodaj(new Zwierze(0, "Chomik syryjski", 25.00m, 6, Gatunek_Zwierzecia.Gryzon, "syryjski", 3, false));
            Repo.Dodaj(new Zwierze(0, "Kot brytyjski krótkowłosy", 1200.00m, 2, Gatunek_Zwierzecia.Kot, "brytyjski krótkowłosy", 4, true));
        }

        if (Liczba_Klientow == 0)
        {
            Repozytorium_Klientow Repo = new Repozytorium_Klientow();
            Repo.Dodaj(new Klient(0, "Anna", "Kowalska", "anna.kowalska@example.com", "501 234 567"));
            Repo.Dodaj(new Klient(0, "Jan", "Nowak", "jan.nowak@example.com", "602 345 678"));
        }
    }
}
