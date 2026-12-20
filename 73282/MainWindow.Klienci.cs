using System.Windows;
using System.Windows.Controls;
using Zoo_Admin.Modele;

namespace Zoo_Admin;

public partial class MainWindow
{
    private void Wczytaj_Klientow()
    {
        Klienci.Clear();
        foreach (Klient Wczytany in Repo_Klientow.Pobierz_Wszystkich())
            Klienci.Add(Wczytany);
    }

    private void Zmiana_Zaznaczenia_Klienta(object sender, SelectionChangedEventArgs e)
    {
        if (Tabela_Klientow.SelectedItem is not Klient Wybrany)
            return;

        Tekst_Imie.Text = Wybrany.Imie;
        Tekst_Nazwisko.Text = Wybrany.Nazwisko;
        Tekst_Email.Text = Wybrany.Email;
        Tekst_Telefon.Text = Wybrany.Telefon;
    }

    private Klient Utworz_Klienta_Z_Formularza(int Id_Klienta)
    {
        return new Klient(Id_Klienta, Tekst_Imie.Text, Tekst_Nazwisko.Text, Tekst_Email.Text, Tekst_Telefon.Text);
    }

    private void Dodaj_Klienta(object sender, RoutedEventArgs e)
    {
        Wykonaj_Bezpiecznie(() =>
        {
            Klient Nowy = Utworz_Klienta_Z_Formularza(0);
            Repo_Klientow.Dodaj(Nowy);
            Klienci.Add(Nowy);

            Wyczysc_Formularz_Klienta();
            Odswiez_Statystyki();
        });
    }

    private void Edytuj_Klienta(object sender, RoutedEventArgs e)
    {
        Wykonaj_Bezpiecznie(() =>
        {
            if (Tabela_Klientow.SelectedItem is not Klient Wybrany)
                throw new InvalidOperationException("Zaznacz klienta w tabeli, którego dane chcesz zmienić.");

            Klient Zmieniony = Utworz_Klienta_Z_Formularza(Wybrany.Id);
            Repo_Klientow.Aktualizuj(Zmieniony);

            int Indeks = Klienci.IndexOf(Wybrany);
            Klienci[Indeks] = Zmieniony;

            Wczytaj_Zamowienia();
            Odswiez_Statystyki();
            Tabela_Klientow.SelectedItem = Zmieniony;
        });
    }

    private void Usun_Klienta(object sender, RoutedEventArgs e)
    {
        Wykonaj_Bezpiecznie(() =>
        {
            if (Tabela_Klientow.SelectedItem is not Klient Wybrany)
                throw new InvalidOperationException("Zaznacz klienta w tabeli, którego chcesz usunąć.");

            if (!Potwierdz($"Czy na pewno usunąć klienta „{Wybrany.Pelne_Nazwisko}”?"))
                return;

            Repo_Klientow.Usun(Wybrany.Id);
            Klienci.Remove(Wybrany);

            Wyczysc_Formularz_Klienta();
            Odswiez_Statystyki();
        });
    }

    private void Wyczysc_Formularz_Klienta_Klik(object sender, RoutedEventArgs e)
    {
        Wyczysc_Formularz_Klienta();
    }

    private void Wyczysc_Formularz_Klienta()
    {
        Tabela_Klientow.SelectedItem = null;
        Tekst_Imie.Clear();
        Tekst_Nazwisko.Clear();
        Tekst_Email.Clear();
        Tekst_Telefon.Clear();
    }
}
