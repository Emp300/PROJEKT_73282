using System.Windows;
using System.Windows.Controls;
using Zoo_Admin.Modele;
using Zoo_Admin.Narzedzia;

namespace Zoo_Admin;

public partial class MainWindow
{
    private void Wczytaj_Produkty()
    {
        Produkty.Clear();
        foreach (Produkt Wczytany in Repo_Produktow.Pobierz_Wszystkie())
            Produkty.Add(Wczytany);
    }

    private bool Filtruj_Produkt(object Element)
    {
        if (Element is not Produkt Sprawdzany)
            return false;

        string Fraza = Tekst_Szukaj_Produktu.Text.Trim();
        return Fraza.Length == 0 || Sprawdzany.Nazwa.Contains(Fraza, StringComparison.CurrentCultureIgnoreCase);
    }

    private void Zmiana_Filtra_Produktow(object sender, TextChangedEventArgs e)
    {
        Widok_Produktow?.Refresh();
    }

    private void Zmiana_Typu_Produktu(object sender, SelectionChangedEventArgs e)
    {
        string? Typ = Lista_Typow_Produktow.SelectedItem as string;

        Panel_Karma.Visibility = Typ == Typy_Produktow.Karma ? Visibility.Visible : Visibility.Collapsed;
        Panel_Akcesorium.Visibility = Typ == Typy_Produktow.Akcesorium ? Visibility.Visible : Visibility.Collapsed;
        Panel_Zwierze.Visibility = Typ == Typy_Produktow.Zwierze ? Visibility.Visible : Visibility.Collapsed;
    }

    private void Zmiana_Zaznaczenia_Produktu(object sender, SelectionChangedEventArgs e)
    {
        if (Tabela_Produktow.SelectedItem is not Produkt Wybrany)
            return;

        Lista_Typow_Produktow.SelectedItem = Wybrany.Typ_Produktu;
        Tekst_Nazwa_Produktu.Text = Wybrany.Nazwa;
        Tekst_Cena.Text = Wybrany.Cena.ToString("0.00");
        Tekst_Ilosc.Text = Wybrany.Ilosc.ToString();

        switch (Wybrany)
        {
            case Karma Wybrana_Karma:
                Tekst_Waga.Text = Wybrana_Karma.Waga_Kg.ToString();
                Lista_Gatunkow_Karmy.SelectedItem = Wybrana_Karma.Dla_Gatunku;
                break;

            case Akcesorium Wybrane_Akcesorium:
                Tekst_Material.Text = Wybrane_Akcesorium.Material;
                Tekst_Rozmiar.Text = Wybrane_Akcesorium.Rozmiar;
                break;

            case Zwierze Wybrane_Zwierze:
                Lista_Gatunkow_Zwierzat.SelectedItem = Wybrane_Zwierze.Gatunek;
                Tekst_Rasa.Text = Wybrane_Zwierze.Rasa;
                Tekst_Wiek.Text = Wybrane_Zwierze.Wiek_Miesiace.ToString();
                Pole_Szczepione.IsChecked = Wybrane_Zwierze.Czy_Szczepione;
                break;
        }
    }

    private Produkt Utworz_Produkt_Z_Formularza(int Id_Produktu)
    {
        string Typ = Lista_Typow_Produktow.SelectedItem as string
            ?? throw new InvalidOperationException("Wybierz typ produktu.");

        string Nazwa = Tekst_Nazwa_Produktu.Text;
        decimal Cena = Parsowanie.Pobierz_Liczbe_Dziesietna(Tekst_Cena.Text, "Cena netto");
        int Ilosc = Parsowanie.Pobierz_Liczbe_Calkowita(Tekst_Ilosc.Text, "Ilość w magazynie");

        return Typ switch
        {
            Typy_Produktow.Karma => new Karma(Id_Produktu, Nazwa, Cena, Ilosc,
                Parsowanie.Pobierz_Liczbe_Dziesietna(Tekst_Waga.Text, "Waga opakowania"),
                (Gatunek_Zwierzecia)Lista_Gatunkow_Karmy.SelectedItem),

            Typy_Produktow.Akcesorium => new Akcesorium(Id_Produktu, Nazwa, Cena, Ilosc,
                Tekst_Material.Text,
                Tekst_Rozmiar.Text),

            Typy_Produktow.Zwierze => new Zwierze(Id_Produktu, Nazwa, Cena, Ilosc,
                (Gatunek_Zwierzecia)Lista_Gatunkow_Zwierzat.SelectedItem,
                Tekst_Rasa.Text,
                Parsowanie.Pobierz_Liczbe_Calkowita(Tekst_Wiek.Text, "Wiek"),
                Pole_Szczepione.IsChecked == true),

            _ => throw new InvalidOperationException("Nieznany typ produktu.")
        };
    }

    private void Dodaj_Produkt(object sender, RoutedEventArgs e)
    {
        Wykonaj_Bezpiecznie(() =>
        {
            Produkt Nowy = Utworz_Produkt_Z_Formularza(0);
            Repo_Produktow.Dodaj(Nowy);
            Produkty.Add(Nowy);

            Wyczysc_Formularz_Produktu();
            Odswiez_Statystyki();
        });
    }

    private void Edytuj_Produkt(object sender, RoutedEventArgs e)
    {
        Wykonaj_Bezpiecznie(() =>
        {
            if (Tabela_Produktow.SelectedItem is not Produkt Wybrany)
                throw new InvalidOperationException("Zaznacz produkt w tabeli, który chcesz zmienić.");

            if ((Lista_Typow_Produktow.SelectedItem as string) != Wybrany.Typ_Produktu)
                throw new InvalidOperationException("Nie można zmienić typu istniejącego produktu. Dodaj nowy produkt albo usuń ten.");

            Produkt Zmieniony = Utworz_Produkt_Z_Formularza(Wybrany.Id);
            Repo_Produktow.Aktualizuj(Zmieniony);

            int Indeks = Produkty.IndexOf(Wybrany);
            Produkty[Indeks] = Zmieniony;

            Wczytaj_Zamowienia();
            Odswiez_Statystyki();
            Tabela_Produktow.SelectedItem = Zmieniony;
        });
    }

    private void Usun_Produkt(object sender, RoutedEventArgs e)
    {
        Wykonaj_Bezpiecznie(() =>
        {
            if (Tabela_Produktow.SelectedItem is not Produkt Wybrany)
                throw new InvalidOperationException("Zaznacz produkt w tabeli, który chcesz usunąć.");

            if (!Potwierdz($"Czy na pewno usunąć produkt „{Wybrany.Nazwa}”?"))
                return;

            Repo_Produktow.Usun(Wybrany.Id);
            Produkty.Remove(Wybrany);

            Wyczysc_Formularz_Produktu();
            Odswiez_Statystyki();
        });
    }

    private void Wyczysc_Formularz_Produktu_Klik(object sender, RoutedEventArgs e)
    {
        Wyczysc_Formularz_Produktu();
    }

    private void Wyczysc_Formularz_Produktu()
    {
        Tabela_Produktow.SelectedItem = null;

        Tekst_Nazwa_Produktu.Clear();
        Tekst_Cena.Clear();
        Tekst_Ilosc.Clear();
        Tekst_Waga.Clear();
        Tekst_Material.Clear();
        Tekst_Rozmiar.Clear();
        Tekst_Rasa.Clear();
        Tekst_Wiek.Clear();
        Pole_Szczepione.IsChecked = false;

        Lista_Typow_Produktow.SelectedIndex = 0;
        Lista_Gatunkow_Karmy.SelectedIndex = 0;
        Lista_Gatunkow_Zwierzat.SelectedIndex = 0;
    }
}
