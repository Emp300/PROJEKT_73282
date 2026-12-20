using System.Globalization;
using Microsoft.Data.Sqlite;
using Zoo_Admin.Modele;

namespace Zoo_Admin.Dane;

public class Repozytorium_Zamowien
{
    private const string Format_Daty = "s";

    public List<Zamowienie> Pobierz_Wszystkie(IReadOnlyDictionary<int, Klient> Klienci, IReadOnlyDictionary<int, Produkt> Produkty)
    {
        List<Zamowienie> Wynik = new List<Zamowienie>();
        Dictionary<int, Zamowienie> Wedlug_Id = new Dictionary<int, Zamowienie>();

        using SqliteConnection Polaczenie = Baza_Danych.Otworz_Polaczenie();

        using (SqliteCommand Zapytanie = Baza_Danych.Utworz_Polecenie(Polaczenie, null,
            "SELECT Id, Klient_Id, Data_Zamowienia, Status FROM Zamowienia ORDER BY Id DESC;"))
        using (SqliteDataReader Czytnik = Zapytanie.ExecuteReader())
        {
            while (Czytnik.Read())
            {
                int Temp_Id = Czytnik.GetInt32(0);
                int Temp_Klient_Id = Czytnik.GetInt32(1);
                DateTime Temp_Data = DateTime.ParseExact(Czytnik.GetString(2), Format_Daty, CultureInfo.InvariantCulture);
                Status_Zamowienia Temp_Status = Enum.Parse<Status_Zamowienia>(Czytnik.GetString(3));

                if (!Klienci.TryGetValue(Temp_Klient_Id, out Klient? Temp_Klient))
                    continue;

                Zamowienie Wczytane = new Zamowienie(Temp_Id, Temp_Klient, Temp_Data, Temp_Status);
                Wynik.Add(Wczytane);
                Wedlug_Id[Temp_Id] = Wczytane;
            }
        }

        using (SqliteCommand Zapytanie = Baza_Danych.Utworz_Polecenie(Polaczenie, null,
            "SELECT Zamowienie_Id, Produkt_Id, Ilosc, Cena_Jednostkowa FROM Pozycje_Zamowien ORDER BY Id;"))
        using (SqliteDataReader Czytnik = Zapytanie.ExecuteReader())
        {
            while (Czytnik.Read())
            {
                int Temp_Zamowienie_Id = Czytnik.GetInt32(0);
                int Temp_Produkt_Id = Czytnik.GetInt32(1);

                if (!Wedlug_Id.TryGetValue(Temp_Zamowienie_Id, out Zamowienie? Docelowe))
                    continue;
                if (!Produkty.TryGetValue(Temp_Produkt_Id, out Produkt? Temp_Produkt))
                    continue;

                Docelowe.Dodaj_Pozycje(new Pozycja_Zamowienia(Temp_Produkt, Czytnik.GetInt32(2), Czytnik.GetDecimal(3)));
            }
        }

        return Wynik;
    }

    public void Dodaj(Zamowienie Nowe_Zamowienie)
    {
        if (Nowe_Zamowienie.Pozycje.Count == 0)
            throw new ArgumentException("Zamówienie musi zawierać co najmniej jedną pozycję.");

        using SqliteConnection Polaczenie = Baza_Danych.Otworz_Polaczenie();
        using SqliteTransaction Transakcja = Polaczenie.BeginTransaction();

        int Nowe_Id;

        using (SqliteCommand Polecenie = Baza_Danych.Utworz_Polecenie(Polaczenie, Transakcja,
            "INSERT INTO Zamowienia (Klient_Id, Data_Zamowienia, Status) VALUES ($klient, $data, $status); SELECT last_insert_rowid();"))
        {
            Polecenie.Parameters.AddWithValue("$klient", Nowe_Zamowienie.Klient.Id);
            Polecenie.Parameters.AddWithValue("$data", Nowe_Zamowienie.Data_Zamowienia.ToString(Format_Daty, CultureInfo.InvariantCulture));
            Polecenie.Parameters.AddWithValue("$status", Nowe_Zamowienie.Status.ToString());
            Nowe_Id = Convert.ToInt32(Polecenie.ExecuteScalar());
        }

        foreach (Pozycja_Zamowienia Pozycja in Nowe_Zamowienie.Pozycje)
        {
            using (SqliteCommand Zmniejszenie = Baza_Danych.Utworz_Polecenie(Polaczenie, Transakcja,
                "UPDATE Produkty SET Ilosc = Ilosc - $ilosc WHERE Id = $id AND Ilosc >= $ilosc;"))
            {
                Zmniejszenie.Parameters.AddWithValue("$ilosc", Pozycja.Ilosc);
                Zmniejszenie.Parameters.AddWithValue("$id", Pozycja.Produkt.Id);

                if (Zmniejszenie.ExecuteNonQuery() == 0)
                    throw new InvalidOperationException($"Brak wystarczającej ilości produktu „{Pozycja.Nazwa_Produktu}” w magazynie.");
            }

            using (SqliteCommand Wstawienie = Baza_Danych.Utworz_Polecenie(Polaczenie, Transakcja,
                "INSERT INTO Pozycje_Zamowien (Zamowienie_Id, Produkt_Id, Ilosc, Cena_Jednostkowa) VALUES ($zamowienie, $produkt, $ilosc, $cena);"))
            {
                Wstawienie.Parameters.AddWithValue("$zamowienie", Nowe_Id);
                Wstawienie.Parameters.AddWithValue("$produkt", Pozycja.Produkt.Id);
                Wstawienie.Parameters.AddWithValue("$ilosc", Pozycja.Ilosc);
                Wstawienie.Parameters.AddWithValue("$cena", Pozycja.Cena_Jednostkowa);
                Wstawienie.ExecuteNonQuery();
            }
        }

        Transakcja.Commit();
        Nowe_Zamowienie.Id = Nowe_Id;
    }

    public void Zmien_Status(Zamowienie Edytowane_Zamowienie, Status_Zamowienia Nowy_Status)
    {
        Edytowane_Zamowienie.Sprawdz_Zmiane_Statusu(Nowy_Status);
        bool Czy_Zwrocic_Towar = Edytowane_Zamowienie.Rezerwuje_Towar && Nowy_Status == Status_Zamowienia.Anulowane;

        using SqliteConnection Polaczenie = Baza_Danych.Otworz_Polaczenie();
        using SqliteTransaction Transakcja = Polaczenie.BeginTransaction();

        using (SqliteCommand Polecenie = Baza_Danych.Utworz_Polecenie(Polaczenie, Transakcja,
            "UPDATE Zamowienia SET Status = $status WHERE Id = $id;"))
        {
            Polecenie.Parameters.AddWithValue("$status", Nowy_Status.ToString());
            Polecenie.Parameters.AddWithValue("$id", Edytowane_Zamowienie.Id);
            Polecenie.ExecuteNonQuery();
        }

        if (Czy_Zwrocic_Towar)
            Zwroc_Towar_Do_Magazynu(Polaczenie, Transakcja, Edytowane_Zamowienie);

        Transakcja.Commit();
        Edytowane_Zamowienie.Zmien_Status(Nowy_Status);
    }

    public void Usun(Zamowienie Usuwane_Zamowienie)
    {
        using SqliteConnection Polaczenie = Baza_Danych.Otworz_Polaczenie();
        using SqliteTransaction Transakcja = Polaczenie.BeginTransaction();

        if (Usuwane_Zamowienie.Rezerwuje_Towar)
            Zwroc_Towar_Do_Magazynu(Polaczenie, Transakcja, Usuwane_Zamowienie);

        using (SqliteCommand Polecenie = Baza_Danych.Utworz_Polecenie(Polaczenie, Transakcja,
            "DELETE FROM Zamowienia WHERE Id = $id;"))
        {
            Polecenie.Parameters.AddWithValue("$id", Usuwane_Zamowienie.Id);
            Polecenie.ExecuteNonQuery();
        }

        Transakcja.Commit();
    }

    private static void Zwroc_Towar_Do_Magazynu(SqliteConnection Polaczenie, SqliteTransaction Transakcja, Zamowienie Zamowienie_Zrodlowe)
    {
        foreach (Pozycja_Zamowienia Pozycja in Zamowienie_Zrodlowe.Pozycje)
        {
            using SqliteCommand Polecenie = Baza_Danych.Utworz_Polecenie(Polaczenie, Transakcja,
                "UPDATE Produkty SET Ilosc = Ilosc + $ilosc WHERE Id = $id;");
            Polecenie.Parameters.AddWithValue("$ilosc", Pozycja.Ilosc);
            Polecenie.Parameters.AddWithValue("$id", Pozycja.Produkt.Id);
            Polecenie.ExecuteNonQuery();
        }
    }
}
