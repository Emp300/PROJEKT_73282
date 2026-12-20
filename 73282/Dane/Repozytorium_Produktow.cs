using Microsoft.Data.Sqlite;
using Zoo_Admin.Modele;

namespace Zoo_Admin.Dane;

public class Repozytorium_Produktow
{
    private const string Zapytanie_Wszystkie = @"
        SELECT
            p.Id,
            p.Typ_Produktu,
            p.Nazwa,
            p.Cena,
            p.Ilosc,
            k.Waga_Kg,
            k.Dla_Gatunku,
            a.Material,
            a.Rozmiar,
            z.Gatunek,
            z.Rasa,
            z.Wiek_Miesiace,
            z.Czy_Szczepione
        FROM Produkty p
        LEFT JOIN Karmy k ON p.Id = k.Produkt_Id
        LEFT JOIN Akcesoria a ON p.Id = a.Produkt_Id
        LEFT JOIN Zwierzeta z ON p.Id = z.Produkt_Id
        ORDER BY p.Id;";

    public List<Produkt> Pobierz_Wszystkie()
    {
        List<Produkt> Wynik = new List<Produkt>();

        using SqliteConnection Polaczenie = Baza_Danych.Otworz_Polaczenie();
        using SqliteCommand Zapytanie = Baza_Danych.Utworz_Polecenie(Polaczenie, null, Zapytanie_Wszystkie);
        using SqliteDataReader Czytnik = Zapytanie.ExecuteReader();

        while (Czytnik.Read())
            Wynik.Add(Utworz_Z_Czytnika(Czytnik));

        return Wynik;
    }

    public void Dodaj(Produkt Nowy_Produkt)
    {
        using SqliteConnection Polaczenie = Baza_Danych.Otworz_Polaczenie();
        using SqliteTransaction Transakcja = Polaczenie.BeginTransaction();

        using (SqliteCommand Polecenie = Baza_Danych.Utworz_Polecenie(Polaczenie, Transakcja,
            "INSERT INTO Produkty (Typ_Produktu, Nazwa, Cena, Ilosc) VALUES ($typ, $nazwa, $cena, $ilosc); SELECT last_insert_rowid();"))
        {
            Polecenie.Parameters.AddWithValue("$typ", Nowy_Produkt.Typ_Produktu);
            Polecenie.Parameters.AddWithValue("$nazwa", Nowy_Produkt.Nazwa);
            Polecenie.Parameters.AddWithValue("$cena", Nowy_Produkt.Cena);
            Polecenie.Parameters.AddWithValue("$ilosc", Nowy_Produkt.Ilosc);
            Nowy_Produkt.Id = Convert.ToInt32(Polecenie.ExecuteScalar());
        }

        Zapisz_Dane_Szczegolowe(Polaczenie, Transakcja, Nowy_Produkt, true);
        Transakcja.Commit();
    }

    public void Aktualizuj(Produkt Zmieniony_Produkt)
    {
        using SqliteConnection Polaczenie = Baza_Danych.Otworz_Polaczenie();
        using SqliteTransaction Transakcja = Polaczenie.BeginTransaction();

        using (SqliteCommand Polecenie = Baza_Danych.Utworz_Polecenie(Polaczenie, Transakcja,
            "UPDATE Produkty SET Nazwa = $nazwa, Cena = $cena, Ilosc = $ilosc WHERE Id = $id;"))
        {
            Polecenie.Parameters.AddWithValue("$nazwa", Zmieniony_Produkt.Nazwa);
            Polecenie.Parameters.AddWithValue("$cena", Zmieniony_Produkt.Cena);
            Polecenie.Parameters.AddWithValue("$ilosc", Zmieniony_Produkt.Ilosc);
            Polecenie.Parameters.AddWithValue("$id", Zmieniony_Produkt.Id);
            Polecenie.ExecuteNonQuery();
        }

        Zapisz_Dane_Szczegolowe(Polaczenie, Transakcja, Zmieniony_Produkt, false);
        Transakcja.Commit();
    }

    public void Usun(int Id_Produktu)
    {
        using SqliteConnection Polaczenie = Baza_Danych.Otworz_Polaczenie();
        using SqliteCommand Polecenie = Baza_Danych.Utworz_Polecenie(Polaczenie, null, "DELETE FROM Produkty WHERE Id = $id;");
        Polecenie.Parameters.AddWithValue("$id", Id_Produktu);
        Polecenie.ExecuteNonQuery();
    }

    private static Produkt Utworz_Z_Czytnika(SqliteDataReader Czytnik)
    {
        int Temp_Id = Czytnik.GetInt32(0);
        string Temp_Typ = Czytnik.GetString(1);
        string Temp_Nazwa = Czytnik.GetString(2);
        decimal Temp_Cena = Czytnik.GetDecimal(3);
        int Temp_Ilosc = Czytnik.GetInt32(4);

        return Temp_Typ switch
        {
            Typy_Produktow.Karma => new Karma(Temp_Id, Temp_Nazwa, Temp_Cena, Temp_Ilosc,
                Czytnik.GetDecimal(5),
                Enum.Parse<Gatunek_Zwierzecia>(Czytnik.GetString(6))),

            Typy_Produktow.Akcesorium => new Akcesorium(Temp_Id, Temp_Nazwa, Temp_Cena, Temp_Ilosc,
                Czytnik.GetString(7),
                Czytnik.GetString(8)),

            Typy_Produktow.Zwierze => new Zwierze(Temp_Id, Temp_Nazwa, Temp_Cena, Temp_Ilosc,
                Enum.Parse<Gatunek_Zwierzecia>(Czytnik.GetString(9)),
                Czytnik.GetString(10),
                Czytnik.GetInt32(11),
                Czytnik.GetInt32(12) == 1),

            _ => throw new InvalidOperationException($"Nieznany typ produktu w bazie danych: {Temp_Typ}")
        };
    }

    private static void Zapisz_Dane_Szczegolowe(SqliteConnection Polaczenie, SqliteTransaction Transakcja,
                                                Produkt Produkt_Do_Zapisu, bool Czy_Nowy)
    {
        string Zapytanie_Sql;

        switch (Produkt_Do_Zapisu)
        {
            case Karma Karma_Do_Zapisu:
                Zapytanie_Sql = Czy_Nowy
                    ? "INSERT INTO Karmy (Produkt_Id, Waga_Kg, Dla_Gatunku) VALUES ($id, $waga, $gatunek);"
                    : "UPDATE Karmy SET Waga_Kg = $waga, Dla_Gatunku = $gatunek WHERE Produkt_Id = $id;";
                using (SqliteCommand Polecenie = Baza_Danych.Utworz_Polecenie(Polaczenie, Transakcja, Zapytanie_Sql))
                {
                    Polecenie.Parameters.AddWithValue("$id", Karma_Do_Zapisu.Id);
                    Polecenie.Parameters.AddWithValue("$waga", Karma_Do_Zapisu.Waga_Kg);
                    Polecenie.Parameters.AddWithValue("$gatunek", Karma_Do_Zapisu.Dla_Gatunku.ToString());
                    Polecenie.ExecuteNonQuery();
                }
                break;

            case Akcesorium Akcesorium_Do_Zapisu:
                Zapytanie_Sql = Czy_Nowy
                    ? "INSERT INTO Akcesoria (Produkt_Id, Material, Rozmiar) VALUES ($id, $material, $rozmiar);"
                    : "UPDATE Akcesoria SET Material = $material, Rozmiar = $rozmiar WHERE Produkt_Id = $id;";
                using (SqliteCommand Polecenie = Baza_Danych.Utworz_Polecenie(Polaczenie, Transakcja, Zapytanie_Sql))
                {
                    Polecenie.Parameters.AddWithValue("$id", Akcesorium_Do_Zapisu.Id);
                    Polecenie.Parameters.AddWithValue("$material", Akcesorium_Do_Zapisu.Material);
                    Polecenie.Parameters.AddWithValue("$rozmiar", Akcesorium_Do_Zapisu.Rozmiar);
                    Polecenie.ExecuteNonQuery();
                }
                break;

            case Zwierze Zwierze_Do_Zapisu:
                Zapytanie_Sql = Czy_Nowy
                    ? "INSERT INTO Zwierzeta (Produkt_Id, Gatunek, Rasa, Wiek_Miesiace, Czy_Szczepione) VALUES ($id, $gatunek, $rasa, $wiek, $szczepione);"
                    : "UPDATE Zwierzeta SET Gatunek = $gatunek, Rasa = $rasa, Wiek_Miesiace = $wiek, Czy_Szczepione = $szczepione WHERE Produkt_Id = $id;";
                using (SqliteCommand Polecenie = Baza_Danych.Utworz_Polecenie(Polaczenie, Transakcja, Zapytanie_Sql))
                {
                    Polecenie.Parameters.AddWithValue("$id", Zwierze_Do_Zapisu.Id);
                    Polecenie.Parameters.AddWithValue("$gatunek", Zwierze_Do_Zapisu.Gatunek.ToString());
                    Polecenie.Parameters.AddWithValue("$rasa", Zwierze_Do_Zapisu.Rasa);
                    Polecenie.Parameters.AddWithValue("$wiek", Zwierze_Do_Zapisu.Wiek_Miesiace);
                    Polecenie.Parameters.AddWithValue("$szczepione", Zwierze_Do_Zapisu.Czy_Szczepione ? 1 : 0);
                    Polecenie.ExecuteNonQuery();
                }
                break;

            default:
                throw new InvalidOperationException("Nieobsługiwany typ produktu.");
        }
    }
}
