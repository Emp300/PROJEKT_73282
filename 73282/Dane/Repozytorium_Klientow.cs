using Microsoft.Data.Sqlite;
using Zoo_Admin.Modele;

namespace Zoo_Admin.Dane;

public class Repozytorium_Klientow
{
    public List<Klient> Pobierz_Wszystkich()
    {
        List<Klient> Wynik = new List<Klient>();

        using SqliteConnection Polaczenie = Baza_Danych.Otworz_Polaczenie();
        using SqliteCommand Zapytanie = Baza_Danych.Utworz_Polecenie(Polaczenie, null,
            "SELECT Id, Imie, Nazwisko, Email, Telefon FROM Klienci ORDER BY Nazwisko, Imie;");
        using SqliteDataReader Czytnik = Zapytanie.ExecuteReader();

        while (Czytnik.Read())
        {
            Wynik.Add(new Klient(
                Czytnik.GetInt32(0),
                Czytnik.GetString(1),
                Czytnik.GetString(2),
                Czytnik.GetString(3),
                Czytnik.GetString(4)));
        }

        return Wynik;
    }

    public void Dodaj(Klient Nowy_Klient)
    {
        using SqliteConnection Polaczenie = Baza_Danych.Otworz_Polaczenie();
        using SqliteCommand Polecenie = Baza_Danych.Utworz_Polecenie(Polaczenie, null,
            "INSERT INTO Klienci (Imie, Nazwisko, Email, Telefon) VALUES ($imie, $nazwisko, $email, $telefon); SELECT last_insert_rowid();");

        Polecenie.Parameters.AddWithValue("$imie", Nowy_Klient.Imie);
        Polecenie.Parameters.AddWithValue("$nazwisko", Nowy_Klient.Nazwisko);
        Polecenie.Parameters.AddWithValue("$email", Nowy_Klient.Email);
        Polecenie.Parameters.AddWithValue("$telefon", Nowy_Klient.Telefon);

        Nowy_Klient.Id = Convert.ToInt32(Polecenie.ExecuteScalar());
    }

    public void Aktualizuj(Klient Zmieniony_Klient)
    {
        using SqliteConnection Polaczenie = Baza_Danych.Otworz_Polaczenie();
        using SqliteCommand Polecenie = Baza_Danych.Utworz_Polecenie(Polaczenie, null,
            "UPDATE Klienci SET Imie = $imie, Nazwisko = $nazwisko, Email = $email, Telefon = $telefon WHERE Id = $id;");

        Polecenie.Parameters.AddWithValue("$imie", Zmieniony_Klient.Imie);
        Polecenie.Parameters.AddWithValue("$nazwisko", Zmieniony_Klient.Nazwisko);
        Polecenie.Parameters.AddWithValue("$email", Zmieniony_Klient.Email);
        Polecenie.Parameters.AddWithValue("$telefon", Zmieniony_Klient.Telefon);
        Polecenie.Parameters.AddWithValue("$id", Zmieniony_Klient.Id);

        Polecenie.ExecuteNonQuery();
    }

    public void Usun(int Id_Klienta)
    {
        using SqliteConnection Polaczenie = Baza_Danych.Otworz_Polaczenie();
        using SqliteCommand Polecenie = Baza_Danych.Utworz_Polecenie(Polaczenie, null, "DELETE FROM Klienci WHERE Id = $id;");
        Polecenie.Parameters.AddWithValue("$id", Id_Klienta);
        Polecenie.ExecuteNonQuery();
    }
}
